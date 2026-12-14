using System;
using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Buying at a counter, what is in the player's hands, and handing a thing to a local. All of
    /// the rules are in the simulation (Things); this shows them and passes on what the player picks:
    /// the counter's rows in the E place menu, G for what is being carried, and the hand-over itself.
    /// </summary>
    public sealed partial class GameRoot
    {
        /// <summary>Whether the place has a counter that sells anything.</summary>
        bool HasCounter(string place)
        {
            return Session.Things != null && Session.Things.OnSale(place).Count > 0;
        }

        /// <summary>The counter's rows in the place menu: one per thing sold, dimmed with the reason when it cannot be bought.</summary>
        void AddCounterRows(string place)
        {
            var things = Session.Things;
            if (things == null) return;
            foreach (var sell in things.OnSale(place))
            {
                var s = sell;
                var item = things.Settings.Item(s.Item);
                string problem = things.CannotBuy(place, s.Item);
                list.Add(new ListItem
                {
                    Label = "Buy " + item.Name + ", " + Money.Format(Money.Cents(s.Price)) + (problem == null ? "" : "  (" + ShortReason(problem) + ")"),
                    Dim = problem != null,
                    Keep = true,
                    Do = () => { string p = things.Buy(place, s.Item); Toast(p ?? "You buy " + item.Name + "."); UpdateHeld(); SaveNow(); },
                });
            }
        }

        static string ShortReason(string problem)
        {
            problem = problem.TrimEnd('.');
            return problem.Length == 0 ? "" : char.ToLower(problem[0]) + problem.Substring(1);
        }

        public bool Carrying { get { return HasLife && Session.Things != null && Session.Things.All().Count > 0; } }

        /// <summary>G: what the player is carrying, and what can be done with each thing right now.</summary>
        public void OpenHands()
        {
            if (!Carrying || Waiting || sleeping) return;
            var things = Session.Things;
            var near = Partner ?? NearestLocal();
            list = new List<ListItem>();
            listIndex = 0;
            listTitle = "What you are carrying";
            foreach (var held in things.All())
            {
                var h = held;
                var item = things.Settings.Item(h.Item);
                if (item == null) continue;
                var one = item.GivenAs.Length > 0 ? things.Settings.Item(item.GivenAs) : item;
                string the = item.GivenAs.Length > 0 ? one.Name : "the " + Sim.Things.Bare(item);
                if (near != null)
                {
                    var who = near;
                    list.Add(new ListItem { Label = "Give " + who.Def.Name + " " + the + (things.IsCold(h) ? "  (gone cold)" : ""), Do = () => GiveThing(who, h) });
                }
                if (Session.Player.Age >= one.MinAge)
                {
                    string verb = one.Hands == "eat" ? "Eat" : one.Hands == "smoke" ? "Smoke" : "Drink";
                    list.Add(new ListItem { Label = verb + " " + the, Do = () => { string told = things.Use(h); if (told != null) Toast(told); UpdateHeld(); SaveNow(); } });
                }
                if (things.InHand(h))
                    list.Add(new ListItem { Label = "Leave the " + Sim.Things.Bare(item) + " behind", Do = () => { things.Drop(h); UpdateHeld(); SaveNow(); } });
            }
            var owed = OwedToPartner();
            if (owed != null) list.Add(new ListItem { Label = "Give " + Partner.Def.Name + " money", Do = () => OpenPay(owed) });
            list.Add(new ListItem { Label = "Never mind", Do = () => { } });
        }

        /// <summary>
        /// Hold a thing out to a local. The simulation decides whether they take it and what it means;
        /// then they answer it: in the conversation already going, or by starting one with it.
        /// </summary>
        public void GiveThing(LocalActor actor, HeldItem held)
        {
            if (actor == null || held == null || Waiting || sleeping) return;
            bool there = actor.Visible && Vector3.Distance(Player.transform.position, actor.transform.position) < TalkRange + 1f;
            string from = held.From;
            var result = Session.Things.Give(actor.Id, held, there);
            if (result.Problem != null) { Toast(result.Problem); return; }
            Toast(result.Line);
            UpdateHeld();
            SaveNow();
            string words = Session.Conversation.HandOverWords(actor.Id, result, from);
            if (words == null) return;
            if (Partner == actor) HandOverLine(actor, words);
            else if (Partner == null)
            {
                Session.Conversation.HappensFirst(words);
                Think(Session.Story.InnerVoice(actor.Id));
                BeginConversation(actor);
            }
        }

        async void HandOverLine(LocalActor actor, string words)
        {
            Waiting = true;
            try
            {
                var reply = await Session.Conversation.Happens(words);
                Hear(actor, reply);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Waiting = false;
            }
        }

        /// <summary>What shows in the player's hand: the right hand's thing, or the left's when the right is empty.</summary>
        void UpdateHeld()
        {
            if (Player == null || Session == null || Session.Things == null) return;
            var carry = Session.Things.Carry;
            var held = carry.Right ?? carry.Left;
            var item = held == null ? null : Session.Things.Settings.Item(held.Item);
            Player.HeldProp = item == null ? "" : item.Prop ?? "";
            Player.HeldHands = item == null ? BodyActions.NoHands : item.Hands;
        }

        /// <summary>Under the money, top right: what is in each hand and the pocket, and the key for it.</summary>
        void DrawHands(float W, ref float y)
        {
            UpdateHeld();
            if (!Carrying) return;
            var things = Session.Things;
            var small = new GUIStyle(clockStyle) { fontSize = 18, fontStyle = FontStyle.Normal };
            var parts = new List<string>();
            foreach (var held in things.All()) parts.Add(things.Describe(held));
            Outlined(new Rect(W - 920, y, 896, 28), "G   " + string.Join("     ", parts.ToArray()), small, new Color(1, 1, 1, 0.75f));
            y += 26;
        }
    }
}
