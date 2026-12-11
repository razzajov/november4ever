using System;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The county bus, driving its loop round the town and pulling in at each shelter.
    /// It is only what you see in the street: who rides it, what it costs and when it runs belong to the
    /// simulation, which can hold it at a stop (Hold), park it (Running) or listen for Arrived and Departed.
    /// </summary>
    public class TownBus : MonoBehaviour
    {
        public static TownBus Current { get; private set; }

        /// <summary>The loop in world space, closed: the last point joins the first.</summary>
        public Vector3[] Path = new Vector3[0];
        /// <summary>Where along the loop each stop is, in metres from the first point, and its id.</summary>
        public float[] StopAt = new float[0];
        public string[] StopIds = new string[0];
        public float Speed = 9f;
        public float CornerSpeed = 3.5f;
        public float StopSeconds = 18f;
        public bool Running = true;
        /// <summary>While true the bus stays at the stop it is at, however long it has waited.</summary>
        public bool Hold;

        /// <summary>The stop the bus is standing at, or null while it is moving.</summary>
        public string AtStop { get; private set; }
        public string NextStop { get { return StopIds.Length > 0 ? StopIds[_next] : null; } }
        public event Action<string> Arrived;
        public event Action<string> Departed;

        float[] _cum;
        float _length, _dist, _speed, _wait;
        int _next;

        void Awake() { Current = this; }
        void OnDestroy() { if (Current == this) Current = null; }

        /// <summary>Call after setting Path and the stops. Puts the bus at its first stop.</summary>
        public void Begin()
        {
            _cum = new float[Path.Length + 1];
            for (int i = 0; i < Path.Length; i++) _cum[i + 1] = _cum[i] + Vector3.Distance(Path[i], Path[(i + 1) % Path.Length]);
            _length = _cum[Path.Length];
            _next = 0;
            if (StopAt.Length > 0)
            {
                _dist = StopAt[0];
                AtStop = StopIds[0];
                _wait = StopSeconds;
                _next = StopAt.Length > 1 ? 1 : 0;
            }
            Place(true);
        }

        /// <summary>Puts the bus at a stop at once, waiting there. For loading a save or starting a day.</summary>
        public bool JumpTo(string stopId)
        {
            int i = Array.IndexOf(StopIds, stopId);
            if (i < 0 || _cum == null) return false;
            _dist = StopAt[i]; _speed = 0; _wait = StopSeconds; AtStop = stopId;
            _next = (i + 1) % StopIds.Length;
            Place(true);
            return true;
        }

        void Update()
        {
            if (_cum == null || _length < 1f) return;
            float dt = Time.deltaTime;
            if (AtStop != null)
            {
                _wait -= dt;
                if (_wait > 0 || Hold || !Running) return;
                string left = AtStop;
                AtStop = null;
                if (Departed != null) Departed(left);
            }
            if (!Running && StopAt.Length == 0) return;

            float limit = Speed;
            // Slow for the corner ahead and the one just behind.
            int seg = Segment(_dist);
            float toCorner = _cum[seg + 1] - _dist, fromCorner = _dist - _cum[seg];
            limit = Mathf.Min(limit, Mathf.Lerp(CornerSpeed, Speed, Mathf.Clamp01((Mathf.Min(toCorner, fromCorner + 6f) - 3f) / 22f)));
            float toStop = float.MaxValue;
            if (StopAt.Length > 0)
            {
                toStop = Mathf.Repeat(StopAt[_next] - _dist, _length);
                limit = Mathf.Min(limit, Mathf.Max(0.8f, Mathf.Sqrt(2f * 1.3f * toStop)));
            }
            _speed = Mathf.MoveTowards(_speed, limit, (limit < _speed ? 3.5f : 1.4f) * dt);
            float step = _speed * dt;
            if (step >= toStop - 0.05f)
            {
                _dist = StopAt[_next];
                _speed = 0;
                _wait = StopSeconds;
                AtStop = StopIds[_next];
                _next = (_next + 1) % StopAt.Length;
                Place(false);
                if (Arrived != null) Arrived(AtStop);
                return;
            }
            _dist = Mathf.Repeat(_dist + step, _length);
            Place(false);
        }

        int Segment(float dist)
        {
            for (int i = 0; i < Path.Length; i++) if (dist < _cum[i + 1]) return i;
            return Path.Length - 1;
        }

        Vector3 PointAt(float dist)
        {
            dist = Mathf.Repeat(dist, _length);
            int i = Segment(dist);
            float len = _cum[i + 1] - _cum[i];
            return Vector3.Lerp(Path[i], Path[(i + 1) % Path.Length], len > 0.001f ? (dist - _cum[i]) / len : 0);
        }

        void Place(bool snap)
        {
            // Steer by the axles: the body lies along the line from a point behind to a point ahead.
            // The loop's corners are on the ground, but the road between them rises and falls: ride the terrain.
            Vector3 rear = PointAt(_dist - 3f), front = PointAt(_dist + 3f);
            var up = transform.parent != null ? transform.parent : transform;
            Vector3 lr = up.InverseTransformPoint(rear), lf = up.InverseTransformPoint(front);
            rear.y += TownTerrain.Height(lr.x, lr.z) - lr.y;
            front.y += TownTerrain.Height(lf.x, lf.z) - lf.y;
            transform.position = (rear + front) * 0.5f;
            var dir = front - rear;
            if (dir.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
