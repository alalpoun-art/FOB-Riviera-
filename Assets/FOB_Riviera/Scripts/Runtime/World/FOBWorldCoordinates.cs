using UnityEngine;

namespace FOBRiviera.World
{
    /// <summary>Converts world positions to sector coordinates for the configured region.</summary>
    public static class FOBWorldCoordinates
    {
        public static bool TryGetSector(
            Vector3 worldPosition,
            float worldSizeX,
            float worldSizeZ,
            int sectorsX,
            int sectorsZ,
            out FOBSectorId sectorId)
        {
            sectorId = default;

            if (worldSizeX <= 0f || worldSizeZ <= 0f || sectorsX <= 0 || sectorsZ <= 0)
                return false;

            if (worldPosition.x < 0f || worldPosition.z < 0f ||
                worldPosition.x >= worldSizeX || worldPosition.z >= worldSizeZ)
                return false;

            float sectorSizeX = worldSizeX / sectorsX;
            float sectorSizeZ = worldSizeZ / sectorsZ;

            int x = Mathf.FloorToInt(worldPosition.x / sectorSizeX);
            int z = Mathf.FloorToInt(worldPosition.z / sectorSizeZ);

            sectorId = new FOBSectorId(
                Mathf.Clamp(x, 0, sectorsX - 1),
                Mathf.Clamp(z, 0, sectorsZ - 1));

            return true;
        }

        public static Vector3 GetWorldCenter(
            FOBSectorId sectorId,
            float worldSizeX,
            float worldSizeZ,
            int sectorsX,
            int sectorsZ)
        {
            float sizeX = worldSizeX / Mathf.Max(1, sectorsX);
            float sizeZ = worldSizeZ / Mathf.Max(1, sectorsZ);

            return new Vector3(
                (sectorId.x + 0.5f) * sizeX,
                0f,
                (sectorId.z + 0.5f) * sizeZ);
        }
    }
}