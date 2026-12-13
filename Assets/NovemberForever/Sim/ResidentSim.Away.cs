using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>Someone who is not in town: in a hospital bed, in the lockup, or dead.</summary>
    public sealed class Absence
    {
        public string Place;
        public string Activity = "";
        /// <summary>When they are back, in absolute game minutes. Not looked at for the dead.</summary>
        public double Until;
        public bool Dead;
        /// <summary>Texts to them are never answered.</summary>
        public bool NoPhone;
    }

    /// <summary>Somewhere a local is for a while instead of where their routine would put them, and why.</summary>
    public sealed class Staying
    {
        public string Place;
        public string Activity = "";
        public double Until;
    }

    public sealed partial class ResidentSim
    {
        /// <summary>Locals who are out of town or dead. Stark events keep this and save it.</summary>
        public readonly Dictionary<string, Absence> Away = new Dictionary<string, Absence>();
        /// <summary>Locals who have lost their job for now: wherever a shift would have put them, they are at home.</summary>
        public readonly Dictionary<string, Staying> OutOfWork = new Dictionary<string, Staying>();
        /// <summary>Locals whose home is gone for now, and where they are staying. Kept apart from an eviction's Rehomed, which housing owns.</summary>
        public readonly Dictionary<string, Staying> Displaced = new Dictionary<string, Staying>();

        public bool IsDead(string localId)
        {
            Absence gone;
            return localId != null && Away.TryGetValue(localId, out gone) && gone.Dead;
        }

        /// <summary>Dead, or out of town at this time: not there to meet, to ask, or to be told anything.</summary>
        public bool IsAway(string localId, double abs)
        {
            Absence gone;
            return localId != null && Away.TryGetValue(localId, out gone) && (gone.Dead || abs < gone.Until);
        }

        public bool IsAway(string localId) { return IsAway(localId, Clock.AbsMinute); }

        /// <summary>A text to them gets no answer, now or ever: they are dead, or somewhere without a phone.</summary>
        public bool Unreachable(string localId, double abs)
        {
            Absence gone;
            return localId != null && Away.TryGetValue(localId, out gone) && (gone.Dead || (gone.NoPhone && abs < gone.Until));
        }

        bool Idle(string localId, double abs, out Staying idle)
        {
            return OutOfWork.TryGetValue(localId, out idle) && abs < idle.Until;
        }
    }
}
