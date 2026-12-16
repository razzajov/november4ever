using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace NovemberForever.Game
{
    /// <summary>
    /// The game scene: loads the simulation and the town, spawns the player and the locals,
    /// and runs the walk-and-talk. All game state lives in the simulation; this is presentation.
    /// The parts that belong to a played life (phone, money, the place menu) are in GameRoot.Life.cs.
    /// </summary>
    public sealed partial class GameRoot : MonoBehaviour
    {
        public const string TownScene = "CoreStrip";
        public const float TalkRange = 3.2f;
        public const float WalkOffRange = 8f;

        public GameSession Session { get; private set; }
        public PlayerController Player { get; private set; }
        public readonly List<LocalActor> Locals = new List<LocalActor>();
        public bool Ready { get; private set; }

        /// <summary>The local we are talking with, or null.</summary>
        public LocalActor Partner { get; private set; }
        /// <summary>A model call is in flight for the next line.</summary>
        public bool Waiting { get; private set; }
        public bool Typing { get; private set; }
        public string Typed = "";

        readonly Dictionary<string, Vector3> fallbackAnchors = new Dictionary<string, Vector3>();
        Transform townAnchors;
        Camera cam;
        DayNight dayNight;
        bool menuOpen;
        bool sleeping;
        bool typedWhileWalking;
        int typingOpenedFrame;
        string startError;

        static bool Arg(string flag) { return Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0; }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            bool autoplay = Arg("-nf-autoplay") || Arg("-nf-fillershots");
            bool goalShots = Arg("-nf-goalshots");
            string dataDir = Path.Combine(Application.streamingAssetsPath, "Data");
            // A build that sits inside the project reads the project's own data files, so edits made
            // there (by hand or in the Brain Editor) reach the game without a rebuild.
            string usingProjectData = null;
            if (!Application.isEditor)
            {
                string up = Path.GetDirectoryName(Application.dataPath);
                for (int i = 0; i < 4 && !string.IsNullOrEmpty(up); i++, up = Path.GetDirectoryName(up))
                {
                    string candidate = Path.Combine(up, "Assets", "StreamingAssets", "Data");
                    if (File.Exists(Path.Combine(candidate, "world.json"))) { dataDir = candidate; usingProjectData = candidate; break; }
                }
            }
            string envFile = EnvFile.FindUpwards(Path.GetDirectoryName(Application.dataPath), ".env.local", 5);
            string savePath = Path.Combine(Application.persistentDataPath, autoplay ? "autoplay-save.json" : goalShots ? "goalshots-save.json" : "save.json");

            try
            {
                Session = GameSession.Load(dataDir, envFile, savePath);
            }
            catch (Exception e)
            {
                startError = "Could not load the game data: " + e.Message;
                Debug.LogError(startError);
                yield break;
            }
            if (autoplay || goalShots || Arg("-nf-newgame")) { if (File.Exists(savePath)) File.Delete(savePath); }
            bool loaded = Session.TryLoadSave();
            StartLife(loaded);
            Session.Residents.Noted += Toast;
            StartDebugLog();
            Debug.Log("[data] " + dataDir);
            if (usingProjectData != null) Toast("Reading the project's data files: " + usingProjectData);
            Session.Conversation.Problem += p => { Debug.LogWarning("[conversation] " + p); Toast("(" + p + ")"); };
            if (Session.Llm != null && Session.Llm.Problem() != null) Toast("Language model is not set up: " + Session.Llm.Problem());

            // The town is another scene, owned elsewhere. Without it, stand on a plain slab.
            if (Application.CanStreamedLevelBeLoaded(TownScene))
            {
                yield return SceneManager.LoadSceneAsync(TownScene, LoadSceneMode.Additive);
                yield return null;
                var anchors = GameObject.Find("TownAnchors");
                if (anchors != null) townAnchors = anchors.transform;
            }
            if (townAnchors == null) BuildFallbackGround();
            else BuildTownMap();

            // A place the town does not have a spot for yet cannot be somewhere to meet: nobody could get there.
            var missing = new System.Collections.Generic.List<string>();
            foreach (var place in Session.World.Places)
            {
                bool hasSpot = townAnchors != null ? townAnchors.Find(place.Id) != null : fallbackAnchors.ContainsKey(place.Id);
                if (hasSpot || !place.Visible)
                {
                    // Somewhere out of sight still needs a way out of sight: its own anchor, or another place's.
                    if (!hasSpot && (string.IsNullOrEmpty(place.At) || !HasAnchor(place.At)))
                        Debug.LogWarning("[town] '" + place.Id + "' has no anchor and no usable \"at\" in world.json. Locals due there stay where they are, out of sight.");
                    continue;
                }
                missing.Add(place.Id);
                place.Public = false;
            }
            if (missing.Count > 0) Debug.Log("[town] No spot in the town yet for: " + string.Join(", ", missing.ToArray()) + ". They are left out of places to meet.");

            // Player.
            var playerObject = new GameObject("Player");
            var controller = playerObject.AddComponent<CharacterController>();
            controller.height = 1.8f; controller.radius = 0.35f; controller.center = new Vector3(0, 0.9f, 0);
            controller.stepOffset = 0.35f;
            controller.skinWidth = 0.03f;
            controller.minMoveDistance = 0f;
            Player = playerObject.AddComponent<PlayerController>();
            playerObject.AddComponent<NovemberForever.Town.DoorUser>();   // doors open as the player walks up; the player carries no keys
            // The controller rides its skin width above the ground, so the body is sunk by that much to stand on it.
            var body = new GameObject("Body");
            body.transform.SetParent(playerObject.transform, false);
            body.transform.localPosition = new Vector3(0, -controller.skinWidth, 0);
            // The player's own model, when there is one at Resources/Characters/<name>; a capsule until then.
            var playerPrefab = Resources.Load<GameObject>("Characters/" + Session.Player.Name.Trim().ToLowerInvariant());
            if (playerPrefab != null)
            {
                var model = Instantiate(playerPrefab, body.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                foreach (var c in model.GetComponentsInChildren<Collider>()) Destroy(c);
                Player.Body = model.GetComponentInChildren<Animator>();
            }
            else
            {
                var shape = Box(PrimitiveType.Capsule, body.transform, new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.9f, 0.6f), new Color(0.32f, 0.33f, 0.36f));
                Destroy(shape.GetComponent<Collider>());
                // A dark patch under it, so it reads as standing on the ground. The real model brings its own shadow.
                var patch = Box(PrimitiveType.Cylinder, body.transform, new Vector3(0, 0.012f, 0), new Vector3(0.78f, 0.004f, 0.78f), new Color(0.07f, 0.07f, 0.08f));
                Destroy(patch.GetComponent<Collider>());
            }
            // A played life starts where its file says, which is at home; the placeholder at the town's spawn point.
            string startPlace = Session.Life == null ? null : (string.IsNullOrEmpty(Session.Life.StartPlace) ? Session.Life.Home : Session.Life.StartPlace);
            Vector3 spawn = AnchorPosition(startPlace != null && HasAnchor(startPlace) ? startPlace : "player_spawn");
            if (loaded && Session.HasPlayerPosition)
            {
                Vector3 ground;
                if (GroundAt(Session.PlayerX, Session.PlayerZ, out ground)) spawn = ground;
            }
            Player.Teleport(spawn + Vector3.up * 0.1f, 90f);

            // Camera.
            var camObject = new GameObject("Main Camera");
            camObject.tag = "MainCamera";
            cam = camObject.AddComponent<Camera>();
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 400f;
            camObject.AddComponent<AudioListener>();
            camObject.AddComponent<FollowCamera>().Target = Player;

            // Light follows the clock: day, dusk, sodium lamps at night.
            dayNight = gameObject.AddComponent<DayNight>();
            dayNight.Init(Session.Daylight, () => Session.Clock.MinuteOfDay, cam, townAnchors);

            // Locals.
            int index = 0;
            foreach (var id in Session.World.Locals)
            {
                if (!Session.Residents.Defs.ContainsKey(id)) continue;   // The local being played is the player.
                var actor = new GameObject().AddComponent<LocalActor>();
                actor.Init(this, Session.Residents.Defs[id], index++);
                actor.Warp();
                Locals.Add(actor);
            }

            StartFillers();

            Ready = true;
            if (Arg("-nf-fillershots")) gameObject.AddComponent<FillerShots>().Run(this);
            else if (autoplay) gameObject.AddComponent<Autoplay>().Run(this);
            else if (goalShots) gameObject.AddComponent<GoalShots>().Run(this);
        }

        void Update()
        {
            if (!Ready) return;
            var keys = Keyboard.current;
            // Once the character has left or died, the ending has the screen and nothing else moves.
            if (Session.Ending != null && !sleeping) { UpdateEnding(keys); return; }

            bool wantPause = menuOpen || sleeping;
            Time.timeScale = wantPause ? 0f : (Typing ? (float)Session.World.Clock.TypingTimeScale : 1f) * ObserverSpeed;
            Session.Advance(Time.deltaTime);

            UpdateLife();
            UpdateDoors();
            if (!sleeping) UpdateFillers();
            UpdateAftermath();
            UpdateOnboarding();
            UpdateGoals();

            Player.InputEnabled = !Observing && !Typing && !menuOpen && !sleeping && WaitPlace == null && !ListOpen && !PhoneOpen && !MapOpen && payDue == null;
            Player.Coast = Typing;
            if (GetComponent<Autoplay>() == null && GetComponent<FillerShots>() == null)
                Cursor.lockState = Player.InputEnabled || (Observing && !MapOpen && !menuOpen) ? CursorLockMode.Locked : CursorLockMode.None;

            if (Partner != null && !sleeping)
            {
                float gap = Vector3.Distance(Player.transform.position, Partner.transform.position);
                if (gap > WalkOffRange && !Typing) EndConversation("player_walked_off");
            }

            if (!sleeping && !Observing) UpdateGreetings();
            if (!sleeping) UpdateIntentions();
            if (!sleeping) UpdateLocalChatter();
            if (keys != null) UpdateDebugKeys(keys);
            if (keys == null || sleeping) return;
            if (WaitPlace != null) { UpdateWaitChooser(keys); return; }
            if (MapOpen) { UpdateMap(keys); return; }
            if (Observing) { UpdateObserver(keys); return; }
            if (ListOpen) { UpdateList(keys); return; }
            if (PhoneOpen) { UpdatePhone(keys); return; }
            if (payDue != null) { UpdatePay(keys); return; }
            if (keys.escapeKey.wasPressedThisFrame)
            {
                if (Typing) CloseInput();
                else if (Partner != null) EndConversation("goodbye");
                else menuOpen = !menuOpen;
            }
            if (menuOpen) return;
            if (keys.eKey.wasPressedThisFrame && !Typing) Interact();
            if (keys.fKey.wasPressedThisFrame && !Typing) DoWork();
            if ((keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame) && !Typing) OpenInput();
            if (Partner != null && !Typing && !Waiting)
            {
                if (keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame) PickSuggestion(0);
                else if (keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame) PickSuggestion(1);
                else if (keys.digit3Key.wasPressedThisFrame || keys.numpad3Key.wasPressedThisFrame) PickSuggestion(2);
            }
            if (keys.tabKey.wasPressedThisFrame && !Typing) OpenPhone();
            if (keys.mKey.wasPressedThisFrame && !Typing) OpenMap();
            if (keys.gKey.wasPressedThisFrame && !Typing && !Waiting)
            {
                if (Carrying) OpenHands();
                else if (OwedToPartner() != null) OpenPay(OwedToPartner());
            }
            if (keys.qKey.wasPressedThisFrame && Partner != null && !Typing && !Waiting && CanAsk()) OpenAskList();
            if (keys.f5Key.wasPressedThisFrame) { SaveNow(); Toast("Saved."); }
        }

        /// <summary>
        /// Where a person could stand at x, z. The town has hills, so look down from high above, and
        /// take the lowest surface with room to stand on it: a floor rather than the roof over it.
        /// </summary>
        bool GroundAt(float x, float z, out Vector3 point)
        {
            point = Vector3.zero;
            var hits = Physics.RaycastAll(new Vector3(x, 500f, z), Vector3.down, 1000f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.point.y.CompareTo(b.point.y));
            foreach (var hit in hits)
            {
                if (Player != null && hit.collider.transform.IsChildOf(Player.transform)) continue;
                if (hit.normal.y < 0.5f) continue;   // a wall or a steep face, not somewhere to stand
                Vector3 feet = hit.point + Vector3.up * 0.4f, head = hit.point + Vector3.up * 1.5f;
                bool blocked = false;
                foreach (var c in Physics.OverlapCapsule(feet, head, 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    if (Player == null || !c.transform.IsChildOf(Player.transform)) { blocked = true; break; }
                if (blocked) continue;
                point = hit.point;
                return true;
            }
            return false;
        }

        // ---- What the player can do ----

        /// <summary>The nearest visible local within reach, or null.</summary>
        public LocalActor NearestLocal()
        {
            LocalActor best = null;
            float bestGap = TalkRange;
            foreach (var actor in Locals)
            {
                if (!actor.Visible) continue;
                float gap = Vector3.Distance(Player.transform.position, actor.transform.position);
                if (gap < bestGap) { bestGap = gap; best = actor; }
            }
            return best;
        }

        public bool NearHome()
        {
            string home = HomeNow();
            return !string.IsNullOrEmpty(home) && HasAnchor(home) && Vector3.Distance(Player.transform.position, AnchorPosition(home)) < 2.5f;
        }

        public void Interact()
        {
            if (Partner != null || Waiting || sleeping) return;
            // At work the menu comes first: the kitchen is never empty, and the people in it are rows on the menu.
            if (AtWork()) { OpenPlaceMenu(); return; }
            var near = NearestLocal();
            if (near != null) { BeginConversation(near); return; }
            // One of the rest of the town: one line back, and no conversation.
            var filler = NearestFiller();
            if (filler != null) { SpeakToFiller(filler); return; }
            if (HasPlaceMenu()) { OpenPlaceMenu(); return; }
            if (NearHome()) { StartCoroutine(SleepRoutine()); return; }
            var spot = NearWaitSpot();
            // On a seat already: E waits where that means something, and otherwise gets up. On foot: sit first.
            if (Player.Seated) { if (spot != null) OpenWait(spot); else Player.StandUp(); return; }
            if (SitDown()) return;
            if (spot != null) OpenWait(spot);
        }

        // ---- Locals calling out as the player comes near ----

        /// <summary>The local whose hello is still hanging in the air, or null.</summary>
        public LocalActor Greeter { get; private set; }
        public string GreetingLine { get; private set; }
        float greetingUntil;
        readonly HashSet<string> nearby = new HashSet<string>();
        const float GreetRange = 6f, GreetGoneRange = 11f, GreetingSeconds = 9f;

        void UpdateGreetings()
        {
            // Who has just come within earshot? The sim decides whether they say anything.
            foreach (var actor in Locals)
            {
                bool near = actor.Visible && Vector3.Distance(Player.transform.position, actor.transform.position) < GreetRange;
                if (!near) { nearby.Remove(actor.Id); continue; }
                if (!nearby.Add(actor.Id)) continue;
                if (Partner != null || Waiting || Greeter != null || WaitPlace != null || ListOpen || PhoneOpen || MapOpen) continue;
                if (actor.Approaching) continue;   // Coming over to talk: they say it when they get there.
                string line = Session.Residents.TryGreet(actor.Id);
                if (line == null) continue;
                Greeter = actor;
                GreetingLine = line;
                greetingUntil = Time.unscaledTime + GreetingSeconds;
                ShowSubtitle(OutLoudSpeaker(actor.Def.Name, line), line, false);
            }

            if (Greeter == null) return;
            if (Partner != null) { Greeter = null; return; }   // The player walked up and talked: answered.
            if (Typing) { greetingUntil = Time.unscaledTime + 2f; return; }
            bool gone = !Greeter.Visible || Vector3.Distance(Player.transform.position, Greeter.transform.position) > GreetGoneRange;
            if (gone || Time.unscaledTime > greetingUntil)
            {
                Session.Residents.GreetingIgnored(Greeter.Id);
                Greeter = null;
            }
        }

        /// <summary>
        /// Who an out-loud line is shown as coming from. Outside a conversation it has to be plain
        /// that the line is meant for the player: "Rick to Riley", unless the line already uses their name.
        /// </summary>
        public string OutLoudSpeaker(string speaker, string line)
        {
            string player = Session.Player.Name;
            bool named = !string.IsNullOrEmpty(player) && System.Text.RegularExpressions.Regex.IsMatch(line ?? "", @"\b" + System.Text.RegularExpressions.Regex.Escape(player) + @"\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return named ? speaker : speaker + " to " + player;
        }

        /// <summary>The player answers a hello: a real conversation starts, with the hello as its first line.</summary>
        public void AnswerGreeting(string text, bool walking)
        {
            var actor = Greeter;
            string line = ConversationEngine.CleanPlayerLine(text);
            if (actor == null || Partner != null || Waiting || line.Length == 0) return;
            try { Session.Conversation.BeginFromGreeting(actor.Id, GreetingLine); }
            catch (Exception e) { Debug.LogException(e); return; }
            Greeter = null;
            Partner = actor;
            actor.InConversation = true;
            actor.MoveTag = "stop";
            LastReply = null;
            portraitShown = null;
            SayLine(line, walking);
        }

        // ---- Waiting: the way to skip time between scenes ----

        /// <summary>The place the player is choosing how long to wait at, or null.</summary>
        public PlaceDef WaitPlace { get; private set; }
        /// <summary>The time being chosen, in minutes since the start of day 1.</summary>
        public double WaitTarget { get; private set; }
        const float WaitRange = 3f;
        const int WaitStepMinutes = 15, WaitLongestMinutes = 12 * 60;

        /// <summary>A bench, shelter or counter within reach, or null.</summary>
        public PlaceDef NearWaitSpot()
        {
            PlaceDef best = null;
            float bestGap = WaitRange;
            foreach (var place in Session.World.Places)
            {
                if (!place.Wait || !HasAnchor(place.Id)) continue;
                float gap = Vector3.Distance(Player.transform.position, AnchorPosition(place.Id));
                if (gap < bestGap) { bestGap = gap; best = place; }
            }
            return best;
        }

        public void OpenWait(PlaceDef place)
        {
            WaitPlace = place;
            // The next quarter hour that is at least half an hour off.
            WaitTarget = Math.Ceiling((Session.Clock.AbsMinute + 30) / WaitStepMinutes) * WaitStepMinutes;
        }

        public void CloseWait() { WaitPlace = null; }

        void UpdateWaitChooser(Keyboard keys)
        {
            double now = Session.Clock.AbsMinute;
            if (keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame) WaitTarget += WaitStepMinutes;
            if (keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame) WaitTarget -= WaitStepMinutes;
            if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame) WaitTarget += 60;
            if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) WaitTarget -= 60;
            double least = Math.Ceiling((now + 1) / WaitStepMinutes) * WaitStepMinutes;
            WaitTarget = Math.Max(least, Math.Min(Math.Floor((now + WaitLongestMinutes) / WaitStepMinutes) * WaitStepMinutes, WaitTarget));

            if (keys.escapeKey.wasPressedThisFrame) { CloseWait(); return; }
            if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.eKey.wasPressedThisFrame)
                StartCoroutine(WaitRoutine(WaitPlace, WaitTarget));
        }

        IEnumerator WaitRoutine(PlaceDef place, double target)
        {
            WaitPlace = null;
            return SkipRoutine(() => Session.WaitUntil(GameClock.DayOf(target), GameClock.MinuteOf(target), place.Id));
        }

        /// <summary>Wait with no fade. Used by the fade above and by the scripted play-through.</summary>
        public WaitResult WaitNow(string placeId, int day, int minute)
        {
            var result = Session.WaitUntil(day, minute, placeId);
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            SaveNow();
            return result;
        }

        public string DescribeWait(WaitResult result)
        {
            string now = TimeUtil.FormatHm(Session.Clock.MinuteOfDay);
            if (result.Reason == "local") return Session.Residents.Defs[result.LocalId].Name + " turns up. It is " + now + ".";
            if (result.Reason == "plan")
            {
                var place = Session.World.Place(result.Plan.Place);
                return "It is " + now + ". You said you would meet " + Session.Residents.Defs[result.LocalId].Name + " at " + (place != null ? place.Name : result.Plan.Place) + " at " + TimeUtil.FormatHm(result.Plan.Minute) + ".";
            }
            // A text or something on the calendar: what it was is told separately.
            if (result.Reason == "text" || result.Reason == "event") return "It is " + now + ".";
            return "It is " + now + ".";
        }

        bool HasAnchor(string id)
        {
            return townAnchors != null ? townAnchors.Find(id) != null : fallbackAnchors.ContainsKey(id);
        }

        // ---- Where a local stands for a place ----

        readonly Dictionary<string, Vector3> standSpots = new Dictionary<string, Vector3>();
        readonly HashSet<string> noStandSpot = new HashSet<string>();
        Roads roads;

        /// <summary>
        /// A spot in a place that is one local's own: the anchor named "<place>_<local>", such as
        /// diner_rick at the flat-top. Everyone else at the place stands at the place's anchor.
        /// </summary>
        public bool OwnSpot(string placeId, string localId, out Vector3 spot)
        {
            spot = Vector3.zero;
            if (string.IsNullOrEmpty(placeId) || !HasAnchor(placeId + "_" + localId)) return false;
            spot = AnchorPosition(placeId + "_" + localId);
            return true;
        }

        /// <summary>
        /// Where a local goes for a place: its own anchor, or the anchor the place names under "at"
        /// when the town has no spot for it (a school in the next town, a moving bus). False when
        /// there is nowhere, and then the local must not be sent anywhere at all. A spot that turns
        /// out to be in a carriageway is moved to the kerb, so nobody is stood in the road.
        /// </summary>
        /// <summary>Where a local stands in their own home, when the home is built inside (anchor home_&lt;local&gt;).</summary>
        public bool HomeSpot(string localId, out Vector3 spot)
        {
            spot = Vector3.zero;
            string anchor = "home_" + localId;
            if (!HasAnchor(anchor)) return false;
            spot = AnchorPosition(anchor);
            return true;
        }

        public bool StandSpot(string placeId, out Vector3 spot)
        {
            spot = Vector3.zero;
            if (string.IsNullOrEmpty(placeId) || noStandSpot.Contains(placeId)) return false;
            if (standSpots.TryGetValue(placeId, out spot)) return true;

            var place = Session.World.Place(placeId);
            string anchorId = HasAnchor(placeId) ? placeId : place != null && !string.IsNullOrEmpty(place.At) && HasAnchor(place.At) ? place.At : null;
            if (anchorId == null)
            {
                noStandSpot.Add(placeId);
                Debug.LogWarning("[town] Nowhere to stand for '" + placeId + "'. Locals due there stay out of sight. Give it an anchor, or an \"at\" in world.json.");
                return false;
            }
            spot = AnchorPosition(anchorId);

            // Only where people stand in view. Somewhere they are only last seen can be anywhere.
            if (place != null && place.Visible && TownRoads() != null)
            {
                var town = NovemberForever.Town.TownRoot.Current.transform;
                Vector3 local = town.InverseTransformPoint(spot);
                double x = local.x, z = local.z;
                if (roads.OffRoad(ref x, ref z))
                {
                    Vector3 moved = town.TransformPoint(new Vector3((float)x, local.y, (float)z));
                    Vector3 ground;
                    if (GroundAt(moved.x, moved.z, out ground)) moved = ground;
                    Debug.LogWarning("[town] The spot for '" + placeId + "' is in the road. Locals stand at the kerb instead.");
                    spot = moved;
                }
            }
            standSpots[placeId] = spot;
            return true;
        }

        /// <summary>The town's carriageways from its layout, or null when there is no town.</summary>
        Roads TownRoads()
        {
            if (roads != null) return roads;
            var town = NovemberForever.Town.TownRoot.Current;
            if (town == null || town.Layout == null || town.Layout.Streets == null) return null;
            roads = new Roads();
            foreach (var street in town.Layout.Streets)
            {
                if (street == null || street.Start == null || street.End == null || street.Start.Length < 2 || street.End.Length < 2) continue;
                var line = street.Line();                   // a street the plan bends is one carriageway per straight piece
                for (int i = 0; i + 1 < line.Count; i++)
                    roads.Add(line[i].x, line[i].y, line[i + 1].x, line[i + 1].y, street.RoadWidth);
            }
            return roads;
        }

        /// <summary>sought: the local walked over on purpose and opens with what was on their mind.</summary>
        async void BeginConversation(LocalActor actor, bool sought = false)
        {
            Partner = actor;
            actor.InConversation = true;
            actor.MoveTag = "stop";
            Waiting = true;
            ClearSubtitle();
            LastReply = null;
            portraitShown = null;
            try
            {
                var reply = sought ? await Session.Conversation.BeginSought(actor.Id) : await Session.Conversation.Begin(actor.Id);
                Hear(actor, reply);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Waiting = false;
                EndConversation("goodbye");
            }
        }

        public void OpenInput()
        {
            bool texting = PhoneOpen && PhoneThread != null && !PhoneSending;
            if ((Partner == null && Greeter == null && !texting) || Waiting || Typing || sleeping) return;
            Typing = true;
            Typed = "";
            typingOpenedFrame = Time.frameCount;
            typedWhileWalking = Time.unscaledTime - Player.LastWalkTime < 0.6f;
        }

        public void CloseInput() { Typing = false; Typed = ""; }

        public async void SubmitInput()
        {
            bool texting = PhoneOpen && PhoneThread != null;
            if (!Typing || (Partner == null && Greeter == null && !texting)) return;
            string line = Typed;
            bool walking = typedWhileWalking;
            CloseInput();
            if (texting) SendTextNow(PhoneThread, line);
            else if (Partner == null) AnswerGreeting(line, walking);
            else SayLine(line, walking);
        }

        /// <summary>Say one of the suggested lines. The same as typing it. Index counts from 0.</summary>
        public void PickSuggestion(int index)
        {
            if (Partner == null || Waiting || Typing || sleeping || LastReply == null) return;
            if (index < 0 || index >= LastReply.Replies.Count) return;
            SayLine(LastReply.Replies[index], Time.unscaledTime - Player.LastWalkTime < 0.6f);
        }

        async void SayLine(string text, bool walking)
        {
            if (Partner == null || Waiting) return;
            string line = ConversationEngine.CleanPlayerLine(text);
            if (line.Length == 0) return;

            var actor = Partner;
            ShowSubtitle(Session.Player.Name, line, true);
            Waiting = true;
            try
            {
                var reply = await Session.Conversation.Say(line, walking);
                Hear(actor, reply);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Waiting = false;
            }
        }

        void Hear(LocalActor actor, Reply reply)
        {
            Waiting = false;
            if (Partner != actor) return; // The conversation ended while they were thinking.
            actor.MoveTag = reply.Move;
            ShowSubtitle(reply.Speaker, reply.Say, false);
            LastReply = reply;
            if (reply.Move == "leave") EndConversation("local_left");
            else HeardAsk(actor, reply);
        }

        public void EndConversation(string reason)
        {
            if (Partner == null) return;
            var actor = Partner;
            Partner = null;
            actor.InConversation = false;
            Typing = false;
            Waiting = false;
            payDue = null;
            portraitHold = Time.unscaledTime + 3f;
            OverhearConversation(actor, new List<Turn>(Session.Conversation.Turns));
            RememberAndSave(reason);
        }

        async void RememberAndSave(string reason)
        {
            try { await Session.Conversation.End(reason); }
            catch (Exception e) { Debug.LogException(e); }
            SaveNow();
        }

        IEnumerator SleepRoutine()
        {
            sleeping = true;
            fadeText = "";
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime * 1.5f) { fade = t; yield return null; }
            fade = 1f;
            // The day's texts become what people remember, before the night.
            var remember = Session.RememberTexts();
            float waited = 0f;
            while (!remember.IsCompleted && waited < 40f) { waited += Time.unscaledDeltaTime; yield return null; }
            if (remember.IsFaulted) Debug.LogWarning("[texts] " + remember.Exception.GetBaseException().Message);
            Session.SleepUntilMorning();
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            SaveNow();
            if (Session.Ending != null) { sleeping = false; yield break; }   // The ending takes the screen from here.
            PutPlayerAtSimPlace();
            fadeText = "Day " + Session.Clock.Day + "\n" + Session.Clock.Weekday + ", still November";
            yield return new WaitForSecondsRealtime(2.2f);
            for (float t = 1f; t > 0f; t -= Time.unscaledDeltaTime * 1.5f) { fade = t; yield return null; }
            fade = 0f;
            sleeping = false;
        }

        /// <summary>Sleep with no fade. Used by the scripted play-through.</summary>
        public void SleepNow()
        {
            Session.SleepUntilMorning();
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            PutPlayerAtSimPlace();
            SaveNow();
        }

        public void SaveNow()
        {
            if (Player != null)
            {
                Session.PlayerX = Player.transform.position.x;
                Session.PlayerZ = Player.transform.position.z;
                Session.HasPlayerPosition = true;
            }
            try { Session.Save(); }
            catch (Exception e) { Debug.LogWarning("Save failed: " + e.Message); Toast("(Could not save.)"); }
        }

        void NewGame()
        {
            if (File.Exists(Session.SavePath)) File.Delete(Session.SavePath);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void OnApplicationQuit()
        {
            if (Ready) SaveNow();
        }

        // ---- The world ----

        public Vector3 AnchorPosition(string id)
        {
            if (townAnchors != null)
            {
                var anchor = townAnchors.Find(id);
                if (anchor != null) return anchor.position;
            }
            Vector3 p;
            if (id != null && fallbackAnchors.TryGetValue(id, out p)) return p;
            return townAnchors != null ? townAnchors.position : Vector3.zero;
        }

        /// <summary>A bare slab with markers, used only when the town scene is not in the build.</summary>
        void BuildFallbackGround()
        {
            var ground = Box(PrimitiveType.Cube, null, new Vector3(0, -0.5f, 0), new Vector3(220, 1, 30), new Color(0.38f, 0.38f, 0.38f));
            ground.name = "FallbackGround";
            var light = new GameObject("FallbackLight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
            light.intensity = 0.8f;
            light.transform.rotation = Quaternion.Euler(60, 30, 0);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f;
            RenderSettings.fogColor = new Color(0.62f, 0.62f, 0.6f);

            float x = -80f;
            string[] ids = { "flats_tyler_door", "diner_door", "diner", "bus_stop", "laundromat_door", "player_home_door", "player_spawn", "bench", "library_door", "library", "flats_elena_door" };
            foreach (var id in ids)
            {
                bool north = id == "diner" || id == "library";
                var pos = new Vector3(x, 0, north ? 9f : 5f);
                if (!north) x += 18f;
                fallbackAnchors[id] = pos;
                var post = Box(PrimitiveType.Cube, null, pos + new Vector3(0, 1.5f, 2.5f), new Vector3(0.3f, 3f, 0.3f), new Color(0.5f, 0.5f, 0.45f));
                post.name = "Marker_" + id;
            }
        }

        static Material greyBox;

        public static GameObject Box(PrimitiveType type, Transform parent, Vector3 localPosition, Vector3 scale, Color color)
        {
            var o = GameObject.CreatePrimitive(type);
            if (parent != null) o.transform.SetParent(parent, false);
            o.transform.localPosition = localPosition;
            o.transform.localScale = scale;
            var renderer = o.GetComponent<Renderer>();
            if (greyBox == null) greyBox = Resources.Load<Material>("GreyBox");
            if (greyBox != null) renderer.sharedMaterial = greyBox;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            block.SetColor("_Color", color);
            renderer.SetPropertyBlock(block);
            return o;
        }
    }
}
