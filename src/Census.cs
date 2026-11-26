using System.Collections.Generic;
using UnityEngine;

namespace Cjayride.TamePerf
{
    internal static class Census
    {
        private struct Entry
        {
            public Vector3 Pos;
            public bool ReadyForProcreation;
            public bool EventCreature;
        }

        private static readonly Dictionary<string, List<Entry>> ByCloneName = new Dictionary<string, List<Entry>>();
        private static float _builtAt = -999f;
        private const float RebuildSeconds = 0.35f;

        internal static void Ensure()
        {
            if (Time.time - _builtAt < RebuildSeconds)
            {
                return;
            }

            _builtAt = Time.time;
            foreach (var list in ByCloneName.Values)
            {
                list.Clear();
            }

            List<BaseAI> ais = BaseAI.BaseAIInstances;
            if (ais == null)
            {
                return;
            }

            for (int i = 0; i < ais.Count; i++)
            {
                BaseAI ai = ais[i];
                if (ai == null)
                {
                    continue;
                }

                string name = ai.gameObject.name;
                if (!ByCloneName.TryGetValue(name, out List<Entry> list))
                {
                    list = new List<Entry>(16);
                    ByCloneName[name] = list;
                }

                bool ready = false;
                Procreation proc = ai.GetComponent<Procreation>();
                if (proc != null)
                {
                    ready = proc.ReadyForProcreation();
                }

                bool ev = false;
                MonsterAI mai = ai as MonsterAI;
                if (mai != null)
                {
                    ev = mai.IsEventCreature();
                }

                list.Add(new Entry
                {
                    Pos = ai.transform.position,
                    ReadyForProcreation = ready,
                    EventCreature = ev
                });
            }
        }

        internal static int Count(string cloneName, Vector3 center, float maxRange, bool eventCreaturesOnly, bool procreationOnly)
        {
            Ensure();
            if (!ByCloneName.TryGetValue(cloneName, out List<Entry> list) || list.Count == 0)
            {
                return 0;
            }

            int n = 0;
            for (int i = 0; i < list.Count; i++)
            {
                Entry e = list[i];
                if (maxRange > 0f && Vector3.Distance(center, e.Pos) > maxRange)
                {
                    continue;
                }

                if (eventCreaturesOnly && !e.EventCreature)
                {
                    continue;
                }

                if (procreationOnly && !e.ReadyForProcreation)
                {
                    continue;
                }

                n++;
            }

            return n;
        }
    }
}
