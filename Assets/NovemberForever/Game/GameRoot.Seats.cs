using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>The player and the town's seats: sitting down on a bench, a stool, a chair or in a booth.</summary>
    public sealed partial class GameRoot
    {
        /// <summary>How near a seat has to be to sit on it.</summary>
        const float SitRange = 1.5f;

        /// <summary>
        /// Whether anyone sits at all: body_actions.json's "seats", or the game started with -nf-seats or
        /// -nf-actions to look at the sitting while it is switched off in the data.
        /// </summary>
        public bool SeatsOpen
        {
            get
            {
                if (Session == null) return false;
                if (!seatsOpen.HasValue) seatsOpen = Arg("-nf-seats") || Arg("-nf-actions") || (Session.Doings != null && Session.Doings.Seats);
                return seatsOpen.Value;
            }
        }
        bool? seatsOpen;

        /// <summary>
        /// May anyone sit on this seat now? Seats must be open, and when body_actions.json's "seats" is a list of kinds, the
        /// seat's kind must be on it (also with -nf-seats or -nf-actions).
        /// </summary>
        public bool SeatOpen(TownSeats.Seat seat)
        {
            if (seat == null || !SeatsOpen) return false;
            var doings = Session.Doings;
            return doings == null || doings.SeatKinds == null || doings.SeatKindOpen(seat.Kind);
        }

        /// <summary>A free seat within reach of the player, or null. Beds are not for sitting.</summary>
        public TownSeats.Seat NearSeat()
        {
            var seats = TownSeats.Current;
            if (seats == null || Player == null || Player.Seated || !SeatsOpen) return null;
            // Reach is measured to where the sitter would be and to where they would step on from, whichever is nearer.
            TownSeats.Seat best = null;
            float bestGap = SitRange;
            Vector3 at = Player.transform.position;
            foreach (var seat in seats.Seats)
            {
                if (seat.Pose != TownSeats.Sit || !seat.Free || !SeatOpen(seat)) continue;
                if (Mathf.Abs(seat.Position.y - at.y) > 1.2f) continue;
                float gap = Mathf.Min(FlatGap(seat.Position - at), FlatGap(seat.Approach - at));
                if (gap < bestGap) { bestGap = gap; best = seat; }
            }
            return best;
        }

        /// <summary>How someone sits on this counter stool: their own way, unless whoever is on a stool beside it sits like that already.</summary>
        public NovemberForever.Sim.Sitter StyleOn(string id, TownSeats.Seat seat)
        {
            if (Session == null || Session.Doings == null || seat == null || !seat.AtCounter) return null;
            var beside = new System.Collections.Generic.List<string>();
            foreach (var other in TownSeats.Current.Seats)
                if (other != seat && other.AtCounter && !other.Free && other.HowTheySit != null && (other.Position - seat.Position).magnitude < 1.4f) beside.Add(other.HowTheySit);
            var style = Session.Doings.SitterBeside(id, beside);
            seat.HowTheySit = style.Pose;
            return style;
        }

        static float FlatGap(Vector3 v) { v.y = 0; return v.magnitude; }

        /// <summary>Sit on the nearest free seat. False when there is none in reach.</summary>
        public bool SitDown()
        {
            var seat = NearSeat();
            if (seat == null) return false;
            seat.Occupant = Player;
            Player.Style = StyleOn(Session.Player.Name.Trim().ToLowerInvariant(), seat);
            Player.SitDown(seat);
            return true;
        }
    }
}
