using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// The shift worked by hand. The rules are all in Sim/ShiftWork.cs; this finds which step the
    /// player is standing at, does it on F, and keeps the open orders in the corner of the screen.
    /// </summary>
    public partial class GameRoot
    {
        /// <summary>How close to a station the player has to stand to work at it.</summary>
        const float StationRange = 1.7f;

        /// <summary>
        /// The step the player could do where they stand, or null. One that can be done now comes
        /// before one that cannot yet. A station the town has no anchor for can be worked from
        /// anywhere in the place, so the shift is never stuck on a missing marker.
        /// </summary>
        public WorkStep NearStep()
        {
            if (!HasLife || !Session.Economy.OnShift || sleeping) return null;
            WorkStep waiting = null;
            foreach (var step in Session.Shift.Steps())
            {
                if (!AtStation(step.Station)) continue;
                if (step.NotYet == null) return step;
                if (waiting == null) waiting = step;
            }
            return waiting;
        }

        bool AtStation(string station)
        {
            string anchor = Session.Shift.AnchorOf(station);
            if (anchor != null && HasAnchor(anchor))
                return Vector3.Distance(Player.transform.position, AnchorPosition(anchor)) < StationRange;
            return Here() == Session.Life.Job.Place;
        }

        /// <summary>At the job's place, on the clock or able to clock in. E opens the place menu there before it talks to anyone.</summary>
        public bool AtWork()
        {
            if (!HasLife || Session.Life.Job == null || Here() != Session.Life.Job.Place) return false;
            return Session.Economy.OnShift || Session.Economy.CannotClockIn() == null;
        }

        /// <summary>F: do the step the player is standing at.</summary>
        public void DoWork()
        {
            var step = NearStep();
            if (step == null) return;
            string problem = Session.Shift.Do(step.Key);
            if (problem != null) Toast(problem);
            else SaveNow();
        }

        string WorkHint()
        {
            var step = NearStep();
            if (step == null) return null;
            return step.NotYet == null ? "F   " + step.Label : step.NotYet;
        }

        /// <summary>The rail: what is up, oldest first, and any chore that is wanted. Small, top right, under the money.</summary>
        void DrawRail(float W, ref float y, GUIStyle small)
        {
            if (!Session.Economy.OnShift || !Session.Shift.Has) return;
            var shift = Session.Economy.Shift(Session.Economy.WorkingDay);
            double now = Session.Clock.AbsMinute;
            foreach (var t in Session.Shift.Open())
            {
                string item = char.ToUpper(t.Item[0]) + t.Item.Substring(1) + (t.For.Length > 0 ? ", " + t.For : "");
                bool done = t.Stage == "down" && now >= t.DownAbs + Session.Shift.Def.Cook;
                string state = t.Stage == "up" ? "on the rail" : t.Stage == "basket" ? "in your hand" : done ? "done" : "in the oil";
                bool late = now > GameClock.Abs(shift.Day, t.Minute) + Session.Shift.Def.Patience;
                Outlined(new Rect(W - 720, y, 696, 28), item + "   " + state, small, late || done ? new Color(1f, 0.55f, 0.4f) : new Color(1, 1, 1, 0.85f));
                y += 26;
            }
            foreach (var c in shift.Chores)
            {
                if (c.Done || c.Missed) continue;
                var def = Session.Shift.Def.Chores.Find(x => x.Id == c.Id);
                if (def == null) continue;
                Outlined(new Rect(W - 720, y, 696, 28), def.Label, small, new Color(1, 1, 1, 0.85f));
                y += 26;
            }
        }

        /// <summary>The rows of the place menu for someone on the clock.</summary>
        void AddShiftRows(List<ListItem> rows, int to)
        {
            var work = Session.Shift;
            if (!work.Has)
            {
                rows.Add(new ListItem { Label = "Back to work, until something happens", Do = () => StartCoroutine(SkipRoutine(() => Session.Work(to))) });
                return;
            }
            // An order on the rail or in the hand is the player's to do; walking away from it is a choice, not a menu row.
            bool waitingOnPlayer = work.Open().Exists(t => t.Stage != "down");
            rows.Add(new ListItem
            {
                Label = waitingOnPlayer ? "Keep your head down  (there is an order up)" : "Keep your head down until the next order",
                Dim = waitingOnPlayer,
                Do = () => StartCoroutine(SkipRoutine(() => Session.Work(to, true)))
            });
            if (work.CanSkipShift)
                rows.Add(new ListItem { Label = "Back to the fryer, until something happens", Do = () => StartCoroutine(SkipRoutine(() => Session.Work(to))) });
        }
    }
}
