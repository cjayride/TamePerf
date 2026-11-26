using System.Collections.Generic;
using UnityEngine;

namespace Cjayride.TamePerf
{
    internal static class Troughs
    {
        private static readonly List<Vector3> Positions = new List<Vector3>(32);
        private static float _builtAt = -999f;
        private const float RebuildSeconds = 2f;

        internal static void Ensure()
        {
            if (Time.time - _builtAt < RebuildSeconds)
            {
                return;
            }

            _builtAt = Time.time;
            Positions.Clear();
            List<Piece> pieces = Piece.s_allPieces;
            if (pieces == null)
            {
                return;
            }

            string[] tokens = ModConfig.TroughTokens;
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece p = pieces[i];
                if (p == null || p.gameObject == null)
                {
                    continue;
                }

                string name = PrefabName(p.gameObject);
                if (Matches(name, tokens) || Matches(p.gameObject.name, tokens))
                {
                    Positions.Add(p.transform.position);
                }
            }
        }

        internal static bool NearTrough(Vector3 pos, float radius)
        {
            Ensure();
            float r2 = radius * radius;
            for (int i = 0; i < Positions.Count; i++)
            {
                if ((Positions[i] - pos).sqrMagnitude <= r2)
                {
                    return true;
                }
            }

            return false;
        }

        private static string PrefabName(GameObject go)
        {
            string n = go.name;
            int i = n.IndexOf("(Clone)", System.StringComparison.Ordinal);
            if (i > 0)
            {
                return n.Substring(0, i);
            }

            return n;
        }

        private static bool Matches(string name, string[] tokens)
        {
            if (string.IsNullOrEmpty(name) || tokens == null)
            {
                return false;
            }

            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i];
                if (t.Length > 0 && name.IndexOf(t, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
