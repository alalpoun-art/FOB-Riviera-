using UnityEngine;

namespace FOBRiviera
{
    /// <summary>
    /// Minimal scene bootstrap and project sanity checks.
    /// Add to a GameObject in the first playable scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FOBGameBootstrap : MonoBehaviour
    {
        [SerializeField] private FOBWorldConfig worldConfig;
        [SerializeField] private bool logStartupSummary = true;

        private void Start()
        {
            if (worldConfig == null)
            {
                Debug.LogError("FOB RIVIERA: World Config asset is not assigned.", this);
                return;
            }

            if (worldConfig.worldSizeX <= 0f || worldConfig.worldSizeZ <= 0f)
            {
                Debug.LogError("FOB RIVIERA: World dimensions must be greater than zero.", this);
                return;
            }

            if (logStartupSummary)
            {
                Debug.Log(
                    $"FOB RIVIERA started. Target world: " +
                    $"{worldConfig.worldSizeX / 1000f:0.#} × " +
                    $"{worldConfig.worldSizeZ / 1000f:0.#} km. " +
                    $"Partition: {worldConfig.sectorsX} × {worldConfig.sectorsZ}.",
                    this);
            }
        }
    }
}