using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Locals' idle words. What is said comes from Sim/IdleLife.cs and Data/idle.json; this decides whether the
    /// player could hear it and whether anything more important is on the screen.
    /// </summary>
    public sealed partial class GameRoot
    {
        /// <summary>Seconds between one local's mutter and the next ambient line of any kind, so a crowd is a murmur and not a ticker.</summary>
        const float LocalMutterGap = 8f;
        const float MutterEarshot = 7f;

        /// <summary>Whether a spot is close enough to whoever the game is listening for to hear someone talking to themselves.</summary>
        public bool CanOverhear(Vector3 spot)
        {
            if (sleeping || Player == null) return false;
            return Vector3.Distance(ListenPoint, spot) <= MutterEarshot;
        }

        /// <summary>A local says something to themselves. True when it was put on screen, false when it was not (try again shortly).</summary>
        public bool LocalMutters(LocalActor actor, string line)
        {
            if (string.IsNullOrEmpty(line) || sleeping) return false;
            if (Partner != null || Greeter != null || Typing || Waiting || ListOpen || PhoneOpen || MapOpen) return false;
            if (Time.unscaledTime - fillerSpokeAt < LocalMutterGap) return false;
            if (subtitleLine != null && Time.unscaledTime < subtitleUntil) return false;
            if (!CanOverhear(actor.transform.position)) return false;
            fillerSpokeAt = Time.unscaledTime;
            ShowSubtitle(actor.Def.Name, line, false);
            if (FillerSpoke != null) FillerSpoke(actor.Def.Name, line);
            return true;
        }
    }
}
