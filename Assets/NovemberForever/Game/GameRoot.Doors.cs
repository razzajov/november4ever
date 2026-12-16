using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Doors and opening hours. A place's front door is locked to the player while daylight.json's
    /// rooms.hours says it is shut, the same hours its lights follow. Staff and residents have keys, so
    /// locals still come and go; the player's own workplace and home are never locked to them; and a locked
    /// door always opens from inside, so nobody is shut in at closing time.
    /// </summary>
    public sealed partial class GameRoot
    {
        float doorsCheckedAt = -10f, shutToastAt = -100f;
        TownDoor shutToastDoor;

        void UpdateDoors()
        {
            NoticeShutDoor();
            if (Time.unscaledTime - doorsCheckedAt < 1f) return;
            doorsCheckedAt = Time.unscaledTime;
            if (Session == null || Session.Daylight == null) return;
            double minute = Session.Clock.MinuteOfDay;
            string work = Session.Life != null && Session.Life.Job != null ? Session.Life.Job.Place : null;
            string home = Session.Life != null ? Session.Life.Home : null;
            // A life's home is its door's anchor (flats_tyler_door): the place is the building it opens.
            if (home != null && home.EndsWith("_door")) home = home.Substring(0, home.Length - 5);
            foreach (var door in TownDoor.All)
            {
                if (string.IsNullOrEmpty(door.Place) || !(door.Entrance || door.Back)) continue;
                bool own = door.Place == work || door.Place == home;
                // A staff or residents' back door is shut to anyone without keys at every hour; one anyone uses (the
                // Wash-O-Mat's, the Annex's) keeps the place's hours, like its front door.
                bool keyed = door.Back && (door.Who == "staff" || door.Who == "residents");
                door.Locked = !own && (keyed || !Session.Daylight.RoomOpen(door.Place, minute));
            }
        }

        /// <summary>Walking into a locked front door: say it is shut and when it opens, once, not every frame.</summary>
        void NoticeShutDoor()
        {
            if (Player == null || !Player.IsWalking) return;
            foreach (var door in TownDoor.All)
            {
                if (!door.Locked || !door.IsShut) continue;
                Vector3 p = door.transform.InverseTransformPoint(Player.transform.position);
                if (p.z < 0f || p.z > 0.9f || Mathf.Abs(p.x) > door.Width * 0.5f || Mathf.Abs(p.y) > 1.2f) continue;
                if (door == shutToastDoor && Time.unscaledTime - shutToastAt < 20f) return;
                shutToastDoor = door;
                shutToastAt = Time.unscaledTime;
                var place = Session.World.Place(door.Place);
                string name = place != null && !string.IsNullOrEmpty(place.Name) ? place.Name : "It";
                string known = place != null && !string.IsNullOrEmpty(place.Name) ? place.Name : null;
                if (door.Back && door.Who == "staff") { Toast(known != null ? "That's " + known + "'s back door. Staff only, and it's locked." : "A back door. Staff only, and it's locked."); return; }
                if (door.Back && door.Who == "residents") { Toast("The back door. It's locked, and you don't have a key."); return; }
                string hours;
                string opens = Session.Daylight.Rooms.Hours != null && Session.Daylight.Rooms.Hours.TryGetValue(door.Place, out hours) && hours.Contains("-") ? hours.Split('-')[0] : null;
                Toast(opens != null ? name + " is shut. It opens at " + opens + "." : name + " is shut.");
                return;
            }
        }
    }
}
