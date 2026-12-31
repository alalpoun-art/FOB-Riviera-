using System;
using System.Collections.Generic;
using UnityEngine;

namespace FOBRiviera
{
    public enum FOBSeason { Spring, Summer, Autumn, Winter }

    [Flags]
    public enum FOBSeasonMask
    {
        None = 0, Spring = 1, Summer = 2, Autumn = 4, Winter = 8,
        All = Spring | Summer | Autumn | Winter
    }

    [Serializable]
    public class FOBRandomEventDefinition
    {
        public string eventId = "road_accident";
        public string displayName = "Accident de la route";
        [TextArea] public string description = "Un incident se produit sur une route.";
        public FOBSeasonMask seasons = FOBSeasonMask.All;
        [Min(0f)] public float weight = 1f;
        [Min(1f)] public float minDurationMinutes = 30f;
        [Min(1f)] public float maxDurationMinutes = 90f;
    }

    /// <summary>
    /// Calendar, four seasons and weighted random event scheduler.
    /// Events are currently logged and exposed through C# events; scene
    /// spawning and gameplay consequences are connected in the next stage.
    /// </summary>
    public class FOBSeasonalEventDirector : MonoBehaviour
    {
        [Header("Game calendar")]
        [SerializeField] private int startYear = 2026;
        [SerializeField, Range(1, 12)] private int startMonth = 1;
        [SerializeField, Range(1, 28)] private int startDay = 1;
        [Tooltip("In-game minutes passing per real second.")]
        [SerializeField, Min(0.01f)] private float gameMinutesPerRealSecond = 0.5f;

        [Header("Dynamic event frequency")]
        [SerializeField, Min(1f)] private float minMinutesBetweenEvents = 90f;
        [SerializeField, Min(1f)] private float maxMinutesBetweenEvents = 180f;
        [SerializeField] private bool avoidImmediateRepeat = true;

        [Header("Event catalogue")]
        [SerializeField] private List<FOBRandomEventDefinition> events = new List<FOBRandomEventDefinition>
        {
            new FOBRandomEventDefinition { eventId="road_accident", displayName="Accident de la route", description="Un accident perturbe la circulation.", seasons=FOBSeasonMask.All, weight=3f, minDurationMinutes=30f, maxDurationMinutes=90f },
            new FOBRandomEventDefinition { eventId="vehicle_breakdown", displayName="Panne de véhicule", description="Un véhicule est immobilisé sur le bord de la route.", seasons=FOBSeasonMask.All, weight=4f, minDurationMinutes=20f, maxDurationMinutes=60f },
            new FOBRandomEventDefinition { eventId="local_market", displayName="Marché local", description="Un marché anime le centre-ville.", seasons=FOBSeasonMask.All, weight=2f, minDurationMinutes=120f, maxDurationMinutes=360f },
            new FOBRandomEventDefinition { eventId="summer_festival", displayName="Festival d'été", description="Un festival attire des visiteurs.", seasons=FOBSeasonMask.Summer, weight=3f, minDurationMinutes=180f, maxDurationMinutes=480f },
            new FOBRandomEventDefinition { eventId="beach_crowd", displayName="Forte affluence sur la plage", description="La circulation est plus dense près du littoral.", seasons=FOBSeasonMask.Summer, weight=4f, minDurationMinutes=120f, maxDurationMinutes=300f },
            new FOBRandomEventDefinition { eventId="storm", displayName="Orage méditerranéen", description="Un épisode orageux traverse la région.", seasons=FOBSeasonMask.Spring | FOBSeasonMask.Autumn, weight=2f, minDurationMinutes=45f, maxDurationMinutes=150f },
            new FOBRandomEventDefinition { eventId="flooding", displayName="Inondation localisée", description="Une route basse est temporairement perturbée.", seasons=FOBSeasonMask.Autumn, weight=1f, minDurationMinutes=60f, maxDurationMinutes=180f },
            new FOBRandomEventDefinition { eventId="winter_market", displayName="Marché d'hiver", description="Un marché saisonnier se tient dans une commune.", seasons=FOBSeasonMask.Winter, weight=2f, minDurationMinutes=120f, maxDurationMinutes=300f },
            new FOBRandomEventDefinition { eventId="forest_fire_alert", displayName="Alerte incendie", description="Une alerte est signalée dans l'arrière-pays.", seasons=FOBSeasonMask.Summer, weight=1f, minDurationMinutes=60f, maxDurationMinutes=180f }
        };

        public DateTime GameDateTime { get; private set; }
        public FOBSeason CurrentSeason { get; private set; }
        public bool HasActiveEvent { get; private set; }
        public FOBRandomEventDefinition ActiveEvent { get; private set; }

        public event Action<FOBSeason> SeasonChanged;
        public event Action<FOBRandomEventDefinition> RandomEventStarted;
        public event Action<FOBRandomEventDefinition> RandomEventEnded;

        private float minuteAccumulator;
        private float minutesUntilNextEvent;
        private float activeEventRemainingMinutes;
        private string lastEventId = string.Empty;
        private System.Random random;

        private void Awake()
        {
            startMonth = Mathf.Clamp(startMonth, 1, 12);
            startDay = Mathf.Clamp(startDay, 1, DateTime.DaysInMonth(startYear, startMonth));
            GameDateTime = new DateTime(startYear, startMonth, startDay, 8, 0, 0);
            CurrentSeason = GetSeason(GameDateTime.Month);
            random = new System.Random(Environment.TickCount);
            ScheduleNextEvent();
            Debug.Log($"[FOB RIVIERA] Calendrier : {GameDateTime:dd/MM/yyyy HH:mm} — {CurrentSeason}.");
        }

        private void Update()
        {
            if (gameMinutesPerRealSecond <= 0f) return;
            minuteAccumulator += Time.deltaTime * gameMinutesPerRealSecond;
            while (minuteAccumulator >= 1f)
            {
                minuteAccumulator -= 1f;
                AdvanceOneGameMinute();
            }
        }

        private void AdvanceOneGameMinute()
        {
            GameDateTime = GameDateTime.AddMinutes(1);
            FOBSeason season = GetSeason(GameDateTime.Month);
            if (season != CurrentSeason)
            {
                CurrentSeason = season;
                Debug.Log($"[FOB RIVIERA] Nouvelle saison : {CurrentSeason}.");
                SeasonChanged?.Invoke(CurrentSeason);
            }

            if (HasActiveEvent)
            {
                activeEventRemainingMinutes -= 1f;
                if (activeEventRemainingMinutes <= 0f) EndActiveEvent();
                return;
            }

            minutesUntilNextEvent -= 1f;
            if (minutesUntilNextEvent <= 0f) StartRandomEvent();
        }

        private void ScheduleNextEvent()
        {
            float min = Mathf.Max(1f, minMinutesBetweenEvents);
            float max = Mathf.Max(min, maxMinutesBetweenEvents);
            minutesUntilNextEvent = RandomRange(min, max);
        }

        private void StartRandomEvent()
        {
            List<FOBRandomEventDefinition> candidates = new List<FOBRandomEventDefinition>();
            FOBSeasonMask mask = ToMask(CurrentSeason);
            foreach (FOBRandomEventDefinition item in events)
                if (item != null && item.weight > 0f && (item.seasons & mask) != 0)
                    candidates.Add(item);

            if (avoidImmediateRepeat && candidates.Count > 1)
                candidates.RemoveAll(item => item.eventId == lastEventId);

            float totalWeight = 0f;
            foreach (FOBRandomEventDefinition item in candidates) totalWeight += item.weight;
            if (candidates.Count == 0 || totalWeight <= 0f)
            {
                ScheduleNextEvent();
                Debug.LogWarning("[FOB RIVIERA] Aucun événement disponible pour cette saison.");
                return;
            }

            float roll = RandomRange(0f, totalWeight);
            FOBRandomEventDefinition selected = candidates[candidates.Count - 1];
            foreach (FOBRandomEventDefinition item in candidates)
            {
                roll -= item.weight;
                if (roll <= 0f) { selected = item; break; }
            }

            ActiveEvent = selected;
            HasActiveEvent = true;
            float minDuration = Mathf.Max(1f, selected.minDurationMinutes);
            activeEventRemainingMinutes = RandomRange(minDuration, Mathf.Max(minDuration, selected.maxDurationMinutes));
            lastEventId = selected.eventId;
            Debug.Log($"[FOB RIVIERA] ÉVÉNEMENT : {selected.displayName} — {selected.description} (durée : {activeEventRemainingMinutes:F0} min de jeu).");
            RandomEventStarted?.Invoke(selected);
        }

        private void EndActiveEvent()
        {
            FOBRandomEventDefinition ended = ActiveEvent;
            HasActiveEvent = false;
            ActiveEvent = null;
            activeEventRemainingMinutes = 0f;
            Debug.Log($"[FOB RIVIERA] Fin de l'événement : {ended.displayName}.");
            RandomEventEnded?.Invoke(ended);
            ScheduleNextEvent();
        }

        private float RandomRange(float min, float max)
        {
            if (random == null) random = new System.Random(Environment.TickCount);
            return min >= max ? min : min + (float)random.NextDouble() * (max - min);
        }

        private static FOBSeason GetSeason(int month)
        {
            if (month >= 3 && month <= 5) return FOBSeason.Spring;
            if (month >= 6 && month <= 8) return FOBSeason.Summer;
            if (month >= 9 && month <= 11) return FOBSeason.Autumn;
            return FOBSeason.Winter;
        }

        private static FOBSeasonMask ToMask(FOBSeason season)
        {
            switch (season)
            {
                case FOBSeason.Spring: return FOBSeasonMask.Spring;
                case FOBSeason.Summer: return FOBSeasonMask.Summer;
                case FOBSeason.Autumn: return FOBSeasonMask.Autumn;
                default: return FOBSeasonMask.Winter;
            }
        }

        [ContextMenu("FOB RIVIERA/Trigger random event now (test)")]
        private void TriggerRandomEventNow()
        {
            if (HasActiveEvent) EndActiveEvent();
            minutesUntilNextEvent = 0f;
            StartRandomEvent();
        }
    }
}