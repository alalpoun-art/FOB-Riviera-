using UnityEngine;

namespace FOBRiviera
{
    /// <summary>
    /// Central design-time configuration for the FOB RIVIERA world.
    /// Create an asset via Assets > Create > FOB RIVIERA > World Config.
    /// </summary>
    [CreateAssetMenu(fileName = "FOB_WorldConfig", menuName = "FOB RIVIERA/World Config", order = 0)]
    public sealed class FOBWorldConfig : ScriptableObject
    {
        [Header("World dimensions (metres)")]
        [Min(1f)] public float worldSizeX = 150000f;
        [Min(1f)] public float worldSizeZ = 150000f;

        [Header("World partition")]
        [Min(1)] public int sectorsX = 4;
        [Min(1)] public int sectorsZ = 4;

        [Header("Design targets")]
        [Min(0f)] public float targetMinElevationMetres = 0f;
        [Min(0f)] public float targetMaxElevationMetres = 2000f;

        public float SectorSizeX => worldSizeX / Mathf.Max(1, sectorsX);
        public float SectorSizeZ => worldSizeZ / Mathf.Max(1, sectorsZ);

        private void OnValidate()
        {
            worldSizeX = Mathf.Max(1f, worldSizeX);
            worldSizeZ = Mathf.Max(1f, worldSizeZ);
            sectorsX = Mathf.Max(1, sectorsX);
            sectorsZ = Mathf.Max(1, sectorsZ);
            targetMinElevationMetres = Mathf.Max(0f, targetMinElevationMetres);
            targetMaxElevationMetres = Mathf.Max(targetMinElevationMetres, targetMaxElevationMetres);
        }
    }
}
