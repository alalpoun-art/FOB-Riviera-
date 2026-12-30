using UnityEngine;

namespace FOBRiviera.World
{
    /// <summary>
    /// Reports when the tracked transform crosses a sector boundary.
    /// This component does not load or unload scenes yet.
    /// </summary>
    public sealed class FOBWorldSectorTracker : MonoBehaviour
    {
        [SerializeField] private FOBWorldConfig worldConfig;
        [SerializeField] private Transform target;
        [SerializeField] private bool logSectorChanges = true;

        private FOBSectorId currentSector;
        private bool hasSector;

        public FOBSectorId CurrentSector => currentSector;
        public bool HasSector => hasSector;

        private void Update()
        {
            if (worldConfig == null || target == null)
                return;

            if (!FOBWorldCoordinates.TryGetSector(
                    target.position,
                    worldConfig.worldSizeX,
                    worldConfig.worldSizeZ,
                    worldConfig.sectorsX,
                    worldConfig.sectorsZ,
                    out FOBSectorId nextSector))
            {
                if (hasSector && logSectorChanges)
                    Debug.Log("FOB RIVIERA: target is outside configured world bounds.", this);

                hasSector = false;
                return;
            }

            if (!hasSector || nextSector != currentSector)
            {
                currentSector = nextSector;
                hasSector = true;

                if (logSectorChanges)
                    Debug.Log($"FOB RIVIERA: entered {currentSector}.", this);
            }
        }

        private void OnValidate()
        {
            if (worldConfig == null)
                return;

            worldConfig.sectorsX = Mathf.Max(1, worldConfig.sectorsX);
            worldConfig.sectorsZ = Mathf.Max(1, worldConfig.sectorsZ);
        }
    }
}