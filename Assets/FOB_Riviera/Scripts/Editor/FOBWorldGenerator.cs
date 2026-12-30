#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using FOBRiviera;

namespace FOBRiviera.EditorTools
{
    /// <summary>
    /// Builds a deterministic fictional 150 x 150 km starter landscape.
    /// This is a procedural blockout, not a geographically accurate Côte d'Azur map.
    /// </summary>
    public static class FOBWorldGenerator
    {
        private const string Root = "Assets/FOB_Riviera";
        private const string TerrainFolder = Root + "/Terrain/Generated";
        private const string SceneFolder = Root + "/Scenes";

        [MenuItem("FOB RIVIERA/World/1 - Generate 150 km world (16 terrain tiles)")]
        public static void GenerateWorld()
        {
            if (!EditorUtility.DisplayDialog(
                "Generate FOB RIVIERA world",
                "This creates or replaces the generated terrain blockout: 16 tiles covering 150 x 150 km. Continue?",
                "Generate", "Cancel"))
                return;

            EnsureFolder("Assets/FOB_Riviera", "Terrain");
            EnsureFolder(Root + "/Terrain", "Generated");
            EnsureFolder(Root, "Scenes");

            DeleteGeneratedTerrainAssets();
            GameObject oldRoot = GameObject.Find("FOB_RIVIERA_WORLD_GENERATED");
            if (oldRoot != null)
                Object.DestroyImmediate(oldRoot);

            FOBWorldConfig config = FindOrCreateConfig();
            int countX = Mathf.Max(1, config.sectorsX);
            int countZ = Mathf.Max(1, config.sectorsZ);
            float tileX = config.worldSizeX / countX;
            float tileZ = config.worldSizeZ / countZ;
            const int resolution = 257;
            const float terrainBase = -150f;
            const float terrainHeight = 2450f;

            GameObject worldRoot = new GameObject("FOB_RIVIERA_WORLD_GENERATED");
            Terrain[,] terrains = new Terrain[countX, countZ];

            try
            {
                for (int z = 0; z < countZ; z++)
                {
                    for (int x = 0; x < countX; x++)
                    {
                        if (EditorUtility.DisplayCancelableProgressBar(
                            "Generating FOB RIVIERA",
                            $"Terrain tile {x + 1 + z * countX}/{countX * countZ}",
                            (float)(x + z * countX + 1) / (countX * countZ)))
                            throw new System.OperationCanceledException();

                        TerrainData data = new TerrainData
                        {
                            heightmapResolution = resolution,
                            size = new Vector3(tileX, terrainHeight, tileZ),
                            name = $"FOB_Terrain_{x}_{z}"
                        };

                        float[,] heights = new float[resolution, resolution];
                        for (int hz = 0; hz < resolution; hz++)
                        {
                            for (int hx = 0; hx < resolution; hx++)
                            {
                                double gx = (x * tileX) + ((double)hx / (resolution - 1)) * tileX;
                                double gz = (z * tileZ) + ((double)hz / (resolution - 1)) * tileZ;
                                float elevation = EvaluateElevation((float)gx, (float)gz, config.worldSizeX, config.worldSizeZ);
                                heights[hz, hx] = Mathf.Clamp01((elevation - terrainBase) / terrainHeight);
                            }
                        }

                        data.SetHeights(0, 0, heights);
                        string assetPath = $"{TerrainFolder}/FOB_Terrain_{x}_{z}.asset";
                        AssetDatabase.CreateAsset(data, assetPath);

                        GameObject tileObject = Terrain.CreateTerrainGameObject(data);
                        tileObject.name = $"FOB_Terrain_{x}_{z}";
                        tileObject.transform.SetParent(worldRoot.transform, false);
                        tileObject.transform.position = new Vector3(x * tileX, terrainBase, z * tileZ);
                        Terrain terrain = tileObject.GetComponent<Terrain>();
                        terrain.heightmapPixelError = 25f;
                        terrain.basemapDistance = 2000f;
                        terrain.drawInstanced = true;
                        terrains[x, z] = terrain;
                    }
                }

                for (int z = 0; z < countZ; z++)
                for (int x = 0; x < countX; x++)
                {
                    Terrain left = x > 0 ? terrains[x - 1, z] : null;
                    Terrain top = z < countZ - 1 ? terrains[x, z + 1] : null;
                    Terrain right = x < countX - 1 ? terrains[x + 1, z] : null;
                    Terrain bottom = z > 0 ? terrains[x, z - 1] : null;
                    terrains[x, z].SetNeighbors(left, top, right, bottom);
                }

                CreateWater(worldRoot, config.worldSizeX, config.worldSizeZ);
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = worldRoot;
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                Debug.Log("FOB RIVIERA: generated 16 procedural terrain tiles. This is a visual blockout; inspect and profile it before expanding.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("FOB RIVIERA/World/2 - Create starter scene")]
        public static void CreateStarterScene()
        {
            if (!Directory.Exists(SceneFolder))
                Directory.CreateDirectory(SceneFolder);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject cameraObject = GameObject.Find("Main Camera");
            if (cameraObject != null)
            {
                cameraObject.transform.position = new Vector3(75000f, 9000f, -25000f);
                cameraObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.farClipPlane = 200000f;
            }

            GameObject lightObject = GameObject.Find("Directional Light");
            if (lightObject != null)
            {
                lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
                Light light = lightObject.GetComponent<Light>();
                if (light != null) light.intensity = 1.2f;
            }

            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            marker.name = "FOB_Player_Start_Marker";
            marker.transform.position = new Vector3(75000f, 80f, 75000f);
            marker.transform.localScale = new Vector3(1f, 2f, 1f);

            string path = SceneFolder + "/FOB_RIVIERA_Starter.unity";
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.SaveAssets();
            Debug.Log("FOB RIVIERA: starter scene created. Generate the world from the FOB RIVIERA menu, then save the scene.");
        }

        private static FOBWorldConfig FindOrCreateConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:FOBWorldConfig");
            if (guids.Length > 0)
                return AssetDatabase.LoadAssetAtPath<FOBWorldConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));

            FOBWorldConfig config = ScriptableObject.CreateInstance<FOBWorldConfig>();
            AssetDatabase.CreateAsset(config, Root + "/FOB_WorldConfig.asset");
            AssetDatabase.SaveAssets();
            return config;
        }

        private static void DeleteGeneratedTerrainAssets()
        {
            if (!AssetDatabase.IsValidFolder(TerrainFolder))
                return;
            string[] guids = AssetDatabase.FindAssets("t:TerrainData", new[] { TerrainFolder });
            foreach (string guid in guids)
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static float EvaluateElevation(float x, float z, float worldX, float worldZ)
        {
            float nx = x / worldX;
            float nz = z / worldZ;

            // Fictional coastline: sea on the south, broad bays and headlands.
            float coastLine = 0.16f + 0.035f * Mathf.Sin(nx * 11f) + 0.018f * Mathf.Sin(nx * 27f + 1.4f);
            float inland = Mathf.InverseLerp(coastLine - 0.025f, coastLine + 0.12f, nz);

            float hills = FractalNoise(x, z, 0.000075f, 5, 2.03f, 0.48f);
            float detail = FractalNoise(x + 17000f, z - 9000f, 0.00042f, 4, 2.1f, 0.5f);

            // Higher relief toward the northern inland edge, with a mountainous spine.
            float mountainSpine = Mathf.Exp(-Mathf.Pow((nz - (0.72f + 0.08f * Mathf.Sin(nx * 8f))) / 0.19f, 2f));
            float mountainNoise = FractalNoise(x - 43000f, z + 21000f, 0.00016f, 5, 2.0f, 0.52f);

            float elevation = -45f
                + inland * (90f + hills * 250f + detail * 55f)
                + mountainSpine * (250f + mountainNoise * 1050f);

            // A few inland valleys and lower coastal plains.
            float valleyA = Mathf.Exp(-Mathf.Pow((nx - 0.34f) / 0.055f, 2f)) * Mathf.Exp(-Mathf.Pow((nz - 0.57f) / 0.34f, 2f));
            float valleyB = Mathf.Exp(-Mathf.Pow((nx - 0.73f) / 0.07f, 2f)) * Mathf.Exp(-Mathf.Pow((nz - 0.61f) / 0.3f, 2f));
            elevation -= (valleyA + valleyB) * 170f;

            // Low-amplitude coast irregularity, with sea floor kept below sea level.
            elevation += (detail - 0.5f) * 24f;
            if (nz < coastLine)
                elevation = Mathf.Lerp(-85f, Mathf.Min(12f, elevation), Mathf.InverseLerp(coastLine - 0.045f, coastLine + 0.015f, nz));

            return Mathf.Clamp(elevation, -120f, 2100f);
        }

        private static float FractalNoise(float x, float z, float scale, int octaves, float lacunarity, float persistence)
        {
            float sum = 0f;
            float amplitude = 1f;
            float frequency = scale;
            float max = 0f;

            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise(x * frequency + 137.2f, z * frequency + 91.7f) * amplitude;
                max += amplitude;
                amplitude *= persistence;
                frequency *= lacunarity;
            }

            return max > 0f ? sum / max : 0.5f;
        }

        private static void CreateWater(GameObject parent, float sizeX, float sizeZ)
        {
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "FOB_Sea_Level_0m";
            water.transform.SetParent(parent.transform, false);
            water.transform.position = new Vector3(sizeX * 0.5f, 0f, sizeZ * 0.5f);
            water.transform.localScale = new Vector3(sizeX / 10f, 1f, sizeZ / 10f);

            Collider collider = water.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.name = "FOB_Sea_Blue_Blockout";
                material.color = new Color(0.035f, 0.22f, 0.32f, 1f);
                string materialPath = TerrainFolder + "/FOB_Sea_Blockout.mat";
                AssetDatabase.CreateAsset(material, materialPath);
                water.GetComponent<Renderer>().sharedMaterial = material;
            }
        }
    }
}
#endif