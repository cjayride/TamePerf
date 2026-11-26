using System.Collections.Generic;
using UnityEngine;

namespace Cjayride.TamePerf
{
    internal static class IdleGate
    {
        private static readonly Dictionary<int, float> Acc = new Dictionary<int, float>();

        internal static bool TryThrottle(BaseAI ai, ref float dt)
        {
            if (!ModConfig.Enabled.Value || !ModConfig.RestIdleTames.Value)
            {
                return false;
            }

            if (Plugin.IdleBeastsPresent && ModConfig.DeferRestToIdleBeasts.Value)
            {
                return false;
            }

            if (!IsIdleTame(ai, out float interval))
            {
                Acc.Remove(ai.GetInstanceID());
                return false;
            }

            int id = ai.GetInstanceID();
            Acc.TryGetValue(id, out float a);
            a += dt;
            if (a < interval)
            {
                Acc[id] = a;
                return true;
            }

            dt = a;
            Acc[id] = 0f;
            return false;
        }

        internal static bool ShouldMuteIdleSound(BaseAI ai)
        {
            if (!ModConfig.Enabled.Value || !ModConfig.ThrottleIdleSounds.Value || ai == null)
            {
                return false;
            }

            Character ch = ai.m_character;
            if (ch == null)
            {
                return false;
            }

            bool horse = NameLooksLikeHorse(ai.gameObject.name);
            float limit = (horse && ModConfig.MuteHorseIdleSoundsWhenIdle.Value && ch.IsTamed())
                ? ModConfig.WakeDistance.Value
                : ModConfig.IdleSoundPlayerDistance.Value;

            return !PlayerWithin(ai.transform.position, limit);
        }

        private static bool IsIdleTame(BaseAI ai, out float interval)
        {
            interval = ModConfig.RestInterval.Value;
            if (ai == null || ai.m_nview == null || !ai.m_nview.IsValid() || !ai.m_nview.IsOwner())
            {
                return false;
            }

            Character ch = ai.m_character;
            if (ch == null || !ch.IsTamed() || ch.IsDead())
            {
                return false;
            }

            if (ai.IsAlerted() || ai.m_timeSinceHurt < 10f)
            {
                return false;
            }

            if (ch.IsSwimming() || ch.IsFlying() || ch.GetStandingOnShip() != null)
            {
                return false;
            }

            Tameable tame = ai.m_tamable;
            if (tame != null)
            {
                if (tame.HaveRider() || tame.IsHungry())
                {
                    return false;
                }
            }

            MonsterAI mai = ai as MonsterAI;
            if (mai != null && mai.GetFollowTarget() != null)
            {
                return false;
            }

            Vector3 pos = ai.transform.position;
            float nearest = NearestPlayer(pos);
            if (nearest < ModConfig.WakeDistance.Value)
            {
                return false;
            }

            bool far = nearest >= ModConfig.FarDistance.Value;
            bool atRanch = !ModConfig.RequireTrough.Value
                || Troughs.NearTrough(pos, ModConfig.TroughRadius.Value);

            if (far)
            {
                interval = Mathf.Max(ModConfig.FarInterval.Value, 0.05f);
                return true;
            }

            if (!atRanch)
            {
                return false;
            }

            interval = Mathf.Max(ModConfig.RestInterval.Value, 0.1f);
            return true;
        }

        private static bool NameLooksLikeHorse(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return name.IndexOf("horse", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("OdinHorse", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("M2Horse", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal static bool PlayerWithin(Vector3 pos, float metres)
        {
            return NearestPlayer(pos) <= metres;
        }

        private static float NearestPlayer(Vector3 pos)
        {
            List<Player> players = Player.GetAllPlayers();
            if (players == null || players.Count == 0)
            {
                return 99999f;
            }

            float best = 99999f;
            for (int i = 0; i < players.Count; i++)
            {
                Player p = players[i];
                if (p == null)
                {
                    continue;
                }

                float d = Vector3.Distance(pos, p.transform.position);
                if (d < best)
                {
                    best = d;
                }
            }

            return best;
        }
    }
}
