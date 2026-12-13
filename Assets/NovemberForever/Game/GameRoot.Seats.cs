using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>The player and the town's seats: sitting down on a bench, a stool, a chair or in a booth.</summary>
    public sealed partial class GameRoot
    {
        /// <summary>How near a seat has to be to sit on it.</summary>
        const float SitRange = 1.5f;

        /// <summary>A free seat within reach of the player, or null. Beds are not for sitting.</summary>
        public TownSeats.Seat NearSeat()
        {
            var seats = TownSeats.Current;
            if (seats == null || Player == null || Player.Seated) return null;
            // Reach is measured to where the sitter would be and to where they would step on from, whichever is nearer.
            TownSeats.Seat best = null;
            float bestGap = SitRange;
            Vector3 at = Player.transform.position;
            foreach (var seat in seats.Seats)
            {
                if (seat.Pose != TownSeats.Sit || !seat.Free) continue;
                if (Mathf.Abs(seat.Position.y - at.y) > 1.2f) continue;
                float gap = Mathf.Min(FlatGap(seat.Position - at), FlatGap(seat.Approach - at));
                if (gap < bestGap) { bestGap = gap; best = seat; }
            }
            return best;
        }

        static float FlatGap(Vector3 v) { v.y = 0; return v.magnitude; }

        /// <summary>Sit on the nearest free seat. False when there is none in reach.</summary>
        public bool SitDown()
        {
            var seat = NearSeat();
            if (seat == null) return false;
            seat.Occupant = Player;
            Player.SitDown(seat);
            return true;
        }
    }
}
