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

            // Remove scene objects before deleting the TerrainData assets they reference.
            GameObject oldRoot = GameObject.Find("FOB_RIVIERA_WORLD_GENERATED");
            if (oldRoot != null)
                Object.DestroyImmediate(oldRoot);
            DeleteGeneratedTerrainAssets();

            FOBWorldConfig config = FindOrCreateConfig();
            int countX = Mathf.Max(1, config.sectorsX);
            int countZ = Mathf.Max(1, config.sectorsZ);
            float tileX = config.worldSizeX / countX;
            float tileZ = config.worldSizeZ / countZ;
            const int resolution = 513;
            const float terrainBase = -150f;
            const float terrainHeight = 2450f;

            // Create the terrain surface layers once; each TerrainData asset is saved
            // before layers and alphamaps are assigned to avoid Unity alpha-map import warnings.
            TerrainLayer grassLayer = CreateSurfaceLayer("FOB_Grass_Mediterranean", new Color(0.25f, 0.31f, 0.16f), new Color(0.43f, 0.39f, 0.24f), 900f);
            TerrainLayer rockLayer = CreateSurfaceLayer("FOB_Rock_Limestone", new Color(0.34f, 0.33f, 0.30f), new Color(0.58f, 0.55f, 0.48f), 650f);
            TerrainLayer sandLayer = CreateSurfaceLayer("FOB_Sand_Coastal", new Color(0.58f, 0.48f, 0.32f), new Color(0.76f, 0.66f, 0.48f), 500f);
            TerrainLayer[] surfaceLayers = { grassLayer, rockLayer, sandLayer };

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

                        // Save TerrainData as an asset before assigning TerrainLayers.
                        // Unity stores alphamap textures as sub-assets of the TerrainData asset.
                        string assetPath = $"{TerrainFolder}/FOB_Terrain_{x}_{z}.asset";
                        AssetDatabase.CreateAsset(data, assetPath);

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
                        ApplySurfaceLayers(data, heights, surfaceLayers, x * tileX, z * tileZ, tileX, tileZ);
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

                AssetDatabase.SaveAssets();

                // Persist all TerrainData and generated alpha textures before
                // SetNeighbors causes Unity to reload adjacent terrain assets.
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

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
                CreateRegionAnchors(worldRoot, config.worldSizeX, config.worldSizeZ);
                CreateBelleRive(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateCoastalSettlements(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateSettlementAccessRoads(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateSettlementPeripheralLandmarks(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateRuralAndActivityZones(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateRegionalAgriculturalBelts(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
                CreateRegionalRoadNetwork(worldRoot.transform, config.worldSizeX, config.worldSizeZ);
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
                cameraObject.transform.rotation = Quaternion.Euler(5.1f, 0f, 0f);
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

            // Remove every generated asset in this dedicated folder, including
            // stale TerrainLayer/material assets from earlier generator versions.
            string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { TerrainFolder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.DeleteAsset(path);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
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

            // Coastal foothills rise gradually inland; the two mountain belts
            // are narrower so they read as ranges rather than rolling waves.
            // A varied Mediterranean shoreline: broad bays and headlands plus
            // smaller irregular coves. The noise is deterministic, so all tiles
            // share the exact same coastline at their borders.
            float coastLine = EvaluateCoastLine(x, z, worldX, worldZ);
            float inland = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(coastLine - 0.014f, coastLine + 0.105f, nz));

            float broad = FractalNoise(x + 12000f, z - 8000f, 0.000035f, 5, 2.0f, 0.52f);
            float hills = FractalNoise(x, z, 0.00011f, 5, 2.05f, 0.5f);
            float detail = FractalNoise(x - 27000f, z + 19000f, 0.00055f, 4, 2.1f, 0.48f);

            float ridgeCenterA = 0.64f + 0.055f * Mathf.Sin(nx * 7.5f) + 0.025f * Mathf.Sin(nx * 19f);
            float ridgeCenterB = 0.84f + 0.025f * Mathf.Sin(nx * 11f + 0.7f);
            float beltA = Mathf.Exp(-Mathf.Pow((nz - ridgeCenterA) / 0.090f, 2f));
            float beltB = Mathf.Exp(-Mathf.Pow((nz - ridgeCenterB) / 0.075f, 2f));

            float mountainNoise = FractalNoise(x + 51000f, z - 33000f, 0.000095f, 5, 2.0f, 0.53f);
            float ridgeNoise = Mathf.Abs(mountainNoise - 0.5f) * 2f;
            float ridgeLines = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(
                FractalNoise(x - 18000f, z + 44000f, 0.00019f, 4, 2.05f, 0.52f) - 0.5f) * 2f), 1.7f);

            float mountainMass = Mathf.Clamp01(
                beltA * (0.72f + ridgeNoise * 0.48f) +
                beltB * (0.48f + ridgeNoise * 0.42f));

            float foothills = inland * (35f + broad * 95f + hills * 185f);
            float mountainBody = mountainMass * (700f + ridgeNoise * 760f);
            float sharpPeaks = Mathf.Pow(mountainMass, 2.7f) * (220f + broad * 190f + ridgeLines * 470f);

            // Distinct regional landforms: a western massif, a central plateau,
            // an eastern alpine shoulder and lower agricultural basins.
            float westMassif = Mathf.Exp(-(
                Mathf.Pow((nx - 0.17f) / 0.13f, 2f) +
                Mathf.Pow((nz - 0.69f) / 0.19f, 2f)));
            float centralPlateau = Mathf.Exp(-(
                Mathf.Pow((nx - 0.49f) / 0.19f, 2f) +
                Mathf.Pow((nz - 0.48f) / 0.12f, 2f)));
            float eastMassif = Mathf.Exp(-(
                Mathf.Pow((nx - 0.84f) / 0.12f, 2f) +
                Mathf.Pow((nz - 0.78f) / 0.18f, 2f)));
            float westernBasin = Mathf.Exp(-(
                Mathf.Pow((nx - 0.34f) / 0.10f, 2f) +
                Mathf.Pow((nz - 0.39f) / 0.10f, 2f)));
            float easternBasin = Mathf.Exp(-(
                Mathf.Pow((nx - 0.70f) / 0.09f, 2f) +
                Mathf.Pow((nz - 0.55f) / 0.11f, 2f)));

            float regionalRelief = westMassif * 360f + centralPlateau * 190f + eastMassif * 520f
                - westernBasin * 115f - easternBasin * 145f;
            float elevation = -65f + foothills + mountainBody + sharpPeaks + regionalRelief + detail * 38f;

            // Carve broad winding valleys and lower passes between the massifs.
            float valleyA = Mathf.Exp(-Mathf.Pow((nx - (0.31f + 0.035f * Mathf.Sin(nz * 8f))) / 0.045f, 2f));
            float valleyB = Mathf.Exp(-Mathf.Pow((nx - (0.69f + 0.03f * Mathf.Sin(nz * 10f))) / 0.052f, 2f));
            float crossValley = Mathf.Exp(-Mathf.Pow((nz - (0.48f + 0.035f * Mathf.Sin(nx * 12f))) / 0.045f, 2f));
            float valleyCut = (valleyA + valleyB) * inland * (145f + mountainMass * 330f)
                + crossValley * inland * 95f;
            float ruggedCuts = detail * mountainMass * 88f;
            elevation -= valleyCut - ruggedCuts;

            if (nz < coastLine + 0.018f)
            {
                // A narrower, steeper coastal shelf gives the shoreline a more
                // pronounced rocky-cliff profile instead of a very broad ramp.
                float shore = Mathf.InverseLerp(coastLine - 0.012f, coastLine + 0.006f, nz);
                float cliffVariation = FractalNoise(x + 4100f, z - 7300f, 0.00032f, 3, 2.0f, 0.5f);
                float cliffTop = Mathf.Max(18f, elevation * 0.48f + cliffVariation * 28f);
                elevation = Mathf.Lerp(-105f, cliffTop, shore);
            }

            return Mathf.Clamp(elevation, -120f, 2200f);
        }

        private static float EvaluateCoastLine(float x, float z, float worldX, float worldZ)
        {
            float nx = x / worldX;
            float coastBroad = FractalNoise(x + 8300f, z - 12600f, 0.000045f, 4, 2.0f, 0.52f) - 0.5f;
            float coastDetail = FractalNoise(x - 21400f, z + 9700f, 0.00016f, 3, 2.1f, 0.5f) - 0.5f;
            float naturalCoast = 0.145f
                + 0.030f * Mathf.Sin(nx * 9.0f)
                + 0.018f * Mathf.Sin(nx * 22f + 1.1f)
                + coastBroad * 0.085f
                + coastDetail * 0.022f;

            // Broad land extension around Belle-Rive: shift the shoreline
            // seaward locally so the full urban footprint has continuous land.
            float belleRiveExtension = Mathf.Exp(-Mathf.Pow((nx - 0.24f) / 0.052f, 2f));
            // Small additional shoulder on Belle-Rive's western side to fill
            // the remaining inlet that still clips the leftmost urban blocks.
            float westBelleRiveShoulder = Mathf.Exp(-Mathf.Pow((nx - 0.195f) / 0.022f, 2f));
            // The sea occupies the lower-Z side; lowering this threshold
            // expands land locally without changing the rest of the coastline.
            return naturalCoast - 0.135f * belleRiveExtension - 0.065f * westBelleRiveShoulder;
        }

        private static TerrainLayer CreateSurfaceLayer(string layerName, Color darkColor, Color lightColor, float tileSize)
        {
            string safeName = layerName.Replace(" ", "_");
            string texturePath = TerrainFolder + "/" + safeName + "_Albedo.asset";
            string layerPath = TerrainFolder + "/" + safeName + ".terrainlayer";

            Texture2D texture = new Texture2D(128, 128, TextureFormat.RGBA32, false, false);
            texture.name = safeName + "_Albedo";
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[128 * 128];

            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float largeNoise = Mathf.PerlinNoise(x * 0.045f + 13.1f, y * 0.045f + 7.7f);
                float fineNoise = Mathf.PerlinNoise(x * 0.19f + 3.4f, y * 0.19f + 21.8f);
                float variation = Mathf.Clamp01(largeNoise * 0.72f + fineNoise * 0.28f);
                pixels[y * 128 + x] = Color.Lerp(darkColor, lightColor, variation);
            }

            texture.SetPixels(pixels);
            texture.Apply();
            AssetDatabase.CreateAsset(texture, texturePath);

            TerrainLayer layer = new TerrainLayer
            {
                name = layerName,
                diffuseTexture = texture,
                tileSize = new Vector2(tileSize, tileSize)
            };
            AssetDatabase.CreateAsset(layer, layerPath);
            return layer;
        }

        private static void ApplySurfaceLayers(TerrainData data, float[,] heights, TerrainLayer[] layers,
            float tileOriginX, float tileOriginZ, float tileSizeX, float tileSizeZ)
        {
            const int alphaResolution = 256;
            data.alphamapResolution = alphaResolution;
            data.terrainLayers = layers;

            float[,,] alpha = new float[alphaResolution, alphaResolution, layers.Length];
            for (int z = 0; z < alphaResolution; z++)
            {
                for (int x = 0; x < alphaResolution; x++)
                {
                    float u = (float)x / (alphaResolution - 1);
                    float v = (float)z / (alphaResolution - 1);
                    int hx = Mathf.Clamp(Mathf.RoundToInt(u * (heights.GetLength(1) - 1)), 0, heights.GetLength(1) - 1);
                    int hz = Mathf.Clamp(Mathf.RoundToInt(v * (heights.GetLength(0) - 1)), 0, heights.GetLength(0) - 1);

                    float elevation = -150f + heights[hz, hx] * 2450f;
                    float worldZ = tileOriginZ + v * tileSizeZ;
                    float slope = data.GetSteepness(u, v);

                    // Sand is concentrated on low, gently sloping ground close to sea level,
                    // rather than being painted as a broad strip across the whole southern edge.
                    float worldX = tileOriginX + u * tileSizeX;
                    float nx = worldX / 150000f;
                    float nz = worldZ / 150000f;
                    float estimatedShoreline = EvaluateCoastLine(worldX, worldZ, 150000f, 150000f);
                    float shoreBand = Mathf.Clamp01(1f - Mathf.Abs(nz - estimatedShoreline) / 0.012f);
                    float coastalSand = shoreBand
                        * Mathf.Clamp01(1f - Mathf.Abs(elevation - 12f) / 30f)
                        * (1f - Mathf.Clamp01(slope / 18f));
                    float exposedRock = Mathf.Clamp01((slope - 17f) / 28f) * 0.82f;
                    exposedRock = Mathf.Max(exposedRock, Mathf.Clamp01((elevation - 850f) / 900f) * 0.72f);
                    float grass = Mathf.Max(0.02f, 1f - coastalSand - exposedRock);

                    float total = grass + exposedRock + coastalSand;
                    alpha[z, x, 0] = grass / total;
                    alpha[z, x, 1] = exposedRock / total;
                    alpha[z, x, 2] = coastalSand / total;
                }
            }

            data.SetAlphamaps(0, 0, alpha);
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

        private static void CreateRegionAnchors(GameObject parent, float sizeX, float sizeZ)
        {
            // Fictional regional layout. Coordinates are normalized to the 150 x 150 km world.
            // These are named planning anchors, not finished cities or modeled islands.
            GameObject regions = new GameObject("FOB_REGIONS_AND_PLANNING_ANCHORS");
            regions.transform.SetParent(parent.transform, false);

            CreateRegionAnchor(regions.transform, "REGION_Belle-Rive_Capital", 0.24f, GetBelleRiveCenterZ(sizeX, sizeZ) / sizeZ, sizeX, sizeZ, false);
            CreateRegionAnchor(regions.transform, "REGION_Port-Azur_Marina", 0.76f, 0.245f, sizeX, sizeZ, false);
            CreateRegionAnchor(regions.transform, "REGION_Valcedre_Agricultural_Valley", 0.48f, 0.43f, sizeX, sizeZ, false);
            CreateRegionAnchor(regions.transform, "REGION_Mont-Roc_Alpine_Massif", 0.82f, 0.79f, sizeX, sizeZ, false);
            CreateRegionAnchor(regions.transform, "REGION_Iles-dOrbe_Archipelago", 0.38f, 0.075f, sizeX, sizeZ, true);
        }

        private static void CreateRegionAnchor(Transform parent, string anchorName, float nx, float nz,
            float sizeX, float sizeZ, bool offshore)
        {
            float x = nx * sizeX;
            float z = nz * sizeZ;
            float y = offshore ? 8f : EvaluateElevation(x, z, sizeX, sizeZ) + 35f;

            GameObject anchor = new GameObject(anchorName);
            anchor.transform.SetParent(parent, false);
            anchor.transform.position = new Vector3(x, y, z);
        }


        private static float GetBelleRiveCenterZ(float worldSizeX, float worldSizeZ)
        {
            // Sample the actual generated elevation profile across the full city width.
            // Use the most landward shoreline point so no part of the 4.8 km footprint
            // is placed offshore, then leave a short 300 m buffer behind the promenade.
            float centerX = worldSizeX * 0.24f;
            const float cityWidth = 6000f;
            const float cityDepth = 10000f;
            const float inlandBuffer = 450f;
            float maxShoreZ = 0f;
            const int samplesAcross = 25;
            const int samplesAlong = 600;

            for (int i = 0; i < samplesAcross; i++)
            {
                float x = centerX - cityWidth * 0.5f + i * (cityWidth / (samplesAcross - 1));
                bool foundLand = false;
                for (int step = 0; step <= samplesAlong; step++)
                {
                    float z = step * (worldSizeZ / samplesAlong);
                    if (EvaluateElevation(x, z, worldSizeX, worldSizeZ) >= 2f)
                    {
                        maxShoreZ = Mathf.Max(maxShoreZ, z);
                        foundLand = true;
                        break;
                    }
                }
                if (!foundLand) maxShoreZ = Mathf.Max(maxShoreZ, worldSizeZ * 0.18f);
            }

            return Mathf.Clamp(maxShoreZ + inlandBuffer + cityDepth * 0.5f,
                cityDepth * 0.5f, worldSizeZ - cityDepth * 0.5f);
        }

        private static void CreateBelleRive(Transform worldParent, float worldSizeX, float worldSizeZ)
        {
            // First visible city blockout around the Belle-Rive planning anchor.
            float centerX = worldSizeX * 0.24f;
            float centerZ = GetBelleRiveCenterZ(worldSizeX, worldSizeZ);
            const float cityWidth = 6000f;
            const float cityDepth = 4800f;

            GameObject city = new GameObject("CITY_Belle-Rive_Blockout");
            city.transform.SetParent(worldParent, false);
            // Keep the city root at the actual centre of its generated footprint.
            // Geometry below is placed with explicit world coordinates.
            city.transform.position = new Vector3(centerX,
                EvaluateElevation(centerX, centerZ, worldSizeX, worldSizeZ), centerZ);

            Material roadMat = CreateBlockoutMaterial("FOB_BelleRive_Road", new Color(0.105f, 0.11f, 0.12f));
            Material plazaMat = CreateBlockoutMaterial("FOB_BelleRive_Plaza", new Color(0.58f, 0.54f, 0.44f));
            Material[] buildingMats =
            {
                CreateBlockoutMaterial("FOB_BelleRive_Building_Light", new Color(0.72f, 0.66f, 0.53f)),
                CreateBlockoutMaterial("FOB_BelleRive_Building_White", new Color(0.78f, 0.77f, 0.70f)),
                CreateBlockoutMaterial("FOB_BelleRive_Building_Ochre", new Color(0.62f, 0.42f, 0.28f))
            };

            GameObject streets = new GameObject("Road_Network");
            streets.transform.SetParent(city.transform, false);
            for (int i = 0; i < 9; i++)
            {
                float x = centerX - cityWidth * 0.5f + i * (cityWidth / 8f);
                CreateCityRoad(streets.transform, "Avenue_" + (i + 1),
                    new Vector3(x, 0f, centerZ), new Vector3(18f, 1.2f, cityDepth),
                    roadMat, worldSizeX, worldSizeZ);
            }
            for (int i = 0; i < 8; i++)
            {
                float z = centerZ - cityDepth * 0.5f + i * (cityDepth / 7f);
                CreateCityRoad(streets.transform, "Boulevard_" + (i + 1),
                    new Vector3(centerX, 0f, z), new Vector3(cityWidth, 1.2f, 18f),
                    roadMat, worldSizeX, worldSizeZ);
            }

            GameObject districts = new GameObject("Districts");
            districts.transform.SetParent(city.transform, false);
            string[] districtNames = { "Centre_Historique", "Quartier_Commercial", "Quartier_Residentiel", "Quartier_Peripherique" };
            Transform[] districtRoots = new Transform[districtNames.Length];
            for (int d = 0; d < districtNames.Length; d++)
            {
                GameObject district = new GameObject(districtNames[d]);
                district.transform.SetParent(districts.transform, false);
                districtRoots[d] = district.transform;
            }

            Material roofMat = CreateBlockoutMaterial("FOB_BelleRive_Roof_Terracotta", new Color(0.48f, 0.19f, 0.12f));
            Material windowMat = CreateBlockoutMaterial("FOB_BelleRive_Window_Glass", new Color(0.12f, 0.25f, 0.30f));
            Material balconyMat = CreateBlockoutMaterial("FOB_BelleRive_Balcony", new Color(0.22f, 0.21f, 0.19f));

            int buildingIndex = 0;
            const int rows = 20;
            const int columns = 16;
            for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
            {
                float cellX = cityWidth / columns;
                float cellZ = cityDepth / rows;
                float jitterX = Mathf.Sin((row + 1) * (col + 2) * 1.7f) * 35f;
                float jitterZ = Mathf.Cos((row + 3) * (col + 1) * 1.3f) * 32f;
                float x = centerX - cityWidth * 0.5f + (col + 0.5f) * cellX + jitterX;
                float z = centerZ - cityDepth * 0.5f + (row + 0.5f) * cellZ + jitterZ;
                int districtIndex = row <= 2 ? 0 : (row <= 4 ? 1 : (row <= 9 ? 2 : 3));
                float width = Mathf.Min(cellX * 0.48f, 42f + ((row * 17 + col * 29) % 5) * 9f);
                float depth = Mathf.Min(cellZ * 0.46f, 35f + ((row * 11 + col * 13) % 5) * 8f);
                float height = 10f + ((row * 31 + col * 19) % 6) * 4.5f;
                if (districtIndex == 0) height *= 1.18f;
                if (districtIndex == 3) height *= 0.78f;

                GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = "Building_" + (++buildingIndex).ToString("000");
                building.transform.SetParent(districtRoots[districtIndex], false);
                float ground = GetTerrainSurfaceY(worldParent, x, z, EvaluateElevation(x, z, worldSizeX, worldSizeZ));
                building.transform.position = new Vector3(x, ground + height * 0.5f + 3f, z);
                building.transform.localScale = new Vector3(width, height, depth);
                building.GetComponent<Renderer>().sharedMaterial = buildingMats[(row + col) % buildingMats.Length];

                // Simple roof cap and restrained facade details for the first architectural pass.
                GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                roof.name = "Terracotta_Roof";
                roof.transform.SetParent(building.transform, false);
                roof.transform.localPosition = new Vector3(0f, 0.53f, 0f);
                roof.transform.localScale = new Vector3(1.04f, 0.08f, 1.04f);
                roof.GetComponent<Renderer>().sharedMaterial = roofMat;
                Collider roofCollider = roof.GetComponent<Collider>();
                if (roofCollider != null) Object.DestroyImmediate(roofCollider);

                for (int w = 0; w < 2; w++)
                {
                    GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    window.name = "Facade_Window_" + (w + 1);
                    window.transform.SetParent(building.transform, false);
                    window.transform.localPosition = new Vector3((w == 0 ? -0.22f : 0.22f), 0.05f, -0.505f);
                    window.transform.localScale = new Vector3(0.13f, 0.20f, 0.012f);
                    window.GetComponent<Renderer>().sharedMaterial = windowMat;
                    Collider windowCollider = window.GetComponent<Collider>();
                    if (windowCollider != null) Object.DestroyImmediate(windowCollider);
                }

                GameObject balcony = GameObject.CreatePrimitive(PrimitiveType.Cube);
                balcony.name = "Front_Balcony";
                balcony.transform.SetParent(building.transform, false);
                balcony.transform.localPosition = new Vector3(0f, -0.10f, -0.54f);
                balcony.transform.localScale = new Vector3(0.48f, 0.035f, 0.12f);
                balcony.GetComponent<Renderer>().sharedMaterial = balconyMat;
                Collider balconyCollider = balcony.GetComponent<Collider>();
                if (balconyCollider != null) Object.DestroyImmediate(balconyCollider);

                Collider buildingCollider = building.GetComponent<Collider>();
                if (buildingCollider != null) Object.DestroyImmediate(buildingCollider);
            }

            // Narrow secondary streets make the historic quarter denser than the outer districts.
            GameObject lanes = new GameObject("Rues_Secondaires");
            lanes.transform.SetParent(districtRoots[0], false);
            for (int i = 0; i < 5; i++)
            {
                float x = centerX - 1750f + i * 720f;
                CreateCityRoad(lanes.transform, "Rue_Historique_" + (i + 1),
                    new Vector3(x, 0f, centerZ - 1650f), new Vector3(9f, 0.8f, 1450f),
                    roadMat, worldSizeX, worldSizeZ);
            }

            GameObject centralSquare = GameObject.CreatePrimitive(PrimitiveType.Cube);
            centralSquare.name = "Place_Centrale_Blockout";
            centralSquare.transform.SetParent(city.transform, false);
            float squareGround = GetTerrainSurfaceY(worldParent, centerX, centerZ, EvaluateElevation(centerX, centerZ, worldSizeX, worldSizeZ));
            centralSquare.transform.position = new Vector3(centerX, squareGround + 1f, centerZ);
            centralSquare.transform.localScale = new Vector3(260f, 1f, 220f);
            centralSquare.GetComponent<Renderer>().sharedMaterial = plazaMat;
            Collider squareCollider = centralSquare.GetComponent<Collider>();
            if (squareCollider != null) Object.DestroyImmediate(squareCollider);

            CreateBelleRivePublicRealm(city.transform, centerX, centerZ, cityWidth, cityDepth, worldSizeX, worldSizeZ, roadMat);
            CreateBelleRiveWaterfront(city.transform, centerX, cityWidth, worldSizeX, worldSizeZ);
            Debug.Log("FOB RIVIERA: Belle-Rive blockout created with 192 buildings, sidewalks, pedestrian crossings and Mediterranean tree planting.");
        }

        private static void CreateCoastalSettlements(Transform worldParent, float worldSizeX, float worldSizeZ)
        {
            // Regional city plan for the 150 x 150 km world.
            // X fixes each settlement's corridor; Z is calculated from the real generated coastline
            // and then shifted inland until the complete footprint is on land.
            CreateSettlement(worldParent, "VILLE_Cap-Roselin", 0.075f, 5200f, 7500f, 5500f, 12, 10,
                new[] { "Vieux_Port", "Centre_Historique", "Front_de_Mer", "Quartier_Commercial", "Residences_du_Littoral", "Quartier_des_Pins", "Zone_Artisanale", "Hauteurs_de_Cap-Roselin" }, worldSizeX, worldSizeZ);
            CreateSettlement(worldParent, "VILLE_Baie-des-Pins", 0.425f, 5600f, 8500f, 6500f, 13, 10,
                new[] { "Centre_Ville", "Promenade_des_Pins", "Plages_et_Hotels", "Marina", "Quartier_Residentiel", "Commerces_et_Restaurants", "Parc_Littoral", "Zone_Artisanale", "Hameaux_des_Pins" }, worldSizeX, worldSizeZ);
            CreateSettlement(worldParent, "VILLE_Port-Azur", 0.755f, 1800f, 10000f, 7500f, 15, 12,
                new[] { "Vieux_Port", "Marina", "Centre_Ville", "Quartier_Administratif", "Zone_Commerciale", "Front_de_Mer", "Quartier_Residentiel_Nord", "Quartier_Residentiel_Sud", "Zone_Portuaire", "Zone_Logistique", "Colline_des_Villas", "Gare_et_Transports" }, worldSizeX, worldSizeZ);
            CreateSettlement(worldParent, "VILLE_Saint-Lys-des-Mers", 0.915f, 2600f, 8000f, 6000f, 13, 10,
                new[] { "Centre_Historique", "Place_du_Marche", "Quartier_Marin", "Plages", "Hotels_et_Tourisme", "Quartier_Residentiel", "Parc_des_Mers", "Zone_Artisanale", "Gare_et_Entree_de_Ville" }, worldSizeX, worldSizeZ);

            CreateSettlement(worldParent, "VILLAGE_Valcedre", 0.485f, 28000f, 5200f, 4400f, 10, 9,
                new[] { "Village_Ancien", "Place_de_la_Mairie", "Quartier_Agricole", "Maisons_de_Campagne", "Marche_et_Commerces", "Domaine_Oliviers" }, worldSizeX, worldSizeZ);
            CreateValcedreCivicCore(worldParent, worldSizeX, worldSizeZ);
            CreateSettlement(worldParent, "VILLAGE_Vieux-Cedre", 0.615f, 19000f, 3800f, 3200f, 9, 7,
                new[] { "Vieux_Bourg", "Place_de_l_Eglise", "Quartier_Residentiel", "Vergers_et_Olivettes", "Ateliers_Artisans" }, worldSizeX, worldSizeZ);
            CreateSettlement(worldParent, "VILLAGE_Mont-Roc", 0.825f, 85000f, 4200f, 3600f, 9, 8,
                new[] { "Bourg_de_Montagne", "Place_du_Village", "Hameau_des_Chalets", "Quartier_des_Gites", "Zone_Artisanale", "Route_des_Alpages" }, worldSizeX, worldSizeZ);


            CreateSettlementCivicCore(worldParent, "VILLE_Cap-Roselin", worldSizeX, worldSizeZ, "Cap-Roselin");
            CreateSettlementCivicCore(worldParent, "VILLE_Baie-des-Pins", worldSizeX, worldSizeZ, "Baie-des-Pins");
            CreateSettlementCivicCore(worldParent, "VILLE_Port-Azur", worldSizeX, worldSizeZ, "Port-Azur");
            CreateSettlementCivicCore(worldParent, "VILLE_Saint-Lys-des-Mers", worldSizeX, worldSizeZ, "Saint-Lys-des-Mers");
            CreateSettlementCivicCore(worldParent, "VILLAGE_Vieux-Cedre", worldSizeX, worldSizeZ, "Vieux-Cèdre");
            CreateSettlementCivicCore(worldParent, "VILLAGE_Mont-Roc", worldSizeX, worldSizeZ, "Mont-Roc");
            Debug.Log("FOB RIVIERA: regional city plan generated: 4 coastal towns and 3 inland villages, each with named districts.");
        }

        private static void CreateSettlement(Transform worldParent, string settlementName, float normalizedX,
            float inlandOffset, float width, float depth, int columns, int rows, string[] districtNames,
            float worldSizeX, float worldSizeZ)
        {
            float centerX = normalizedX * worldSizeX;
            float centerZ = FindSettlementSite(centerX, inlandOffset, width, depth, worldSizeX, worldSizeZ);

            GameObject settlement = new GameObject(settlementName + "_Blockout");
            settlement.transform.SetParent(worldParent, false);
            settlement.transform.position = new Vector3(centerX,
                EvaluateElevation(centerX, centerZ, worldSizeX, worldSizeZ), centerZ);

            Material roadMat = CreateBlockoutMaterial("FOB_Secondary_Town_Road", new Color(0.13f, 0.14f, 0.15f));
            Material[] buildingMats =
            {
                CreateBlockoutMaterial("FOB_Secondary_Building_Cream", new Color(0.76f, 0.69f, 0.56f)),
                CreateBlockoutMaterial("FOB_Secondary_Building_White", new Color(0.82f, 0.80f, 0.72f)),
                CreateBlockoutMaterial("FOB_Secondary_Building_Ochre", new Color(0.62f, 0.43f, 0.30f))
            };
            Material roofMat = CreateBlockoutMaterial("FOB_Secondary_Roof_Terracotta", new Color(0.48f, 0.19f, 0.12f));

            GameObject districtRoot = new GameObject("Quartiers");
            districtRoot.transform.SetParent(settlement.transform, false);
            Transform[] districts = new Transform[districtNames.Length];
            for (int d = 0; d < districtNames.Length; d++)
            {
                GameObject district = new GameObject(districtNames[d]);
                district.transform.SetParent(districtRoot.transform, false);
                districts[d] = district.transform;
            }

            GameObject streets = new GameObject("Voirie_et_Boulevards");
            streets.transform.SetParent(settlement.transform, false);
            for (int i = 0; i <= columns; i++)
            {
                float x = centerX - width * 0.5f + i * width / columns;
                CreateCityRoad(streets.transform, "Avenue_" + (i + 1),
                    new Vector3(x, 0f, centerZ), new Vector3(15f, 0.9f, depth),
                    roadMat, worldSizeX, worldSizeZ);
            }
            for (int i = 0; i <= rows; i++)
            {
                float z = centerZ - depth * 0.5f + i * depth / rows;
                CreateCityRoad(streets.transform, "Boulevard_" + (i + 1),
                    new Vector3(centerX, 0f, z), new Vector3(width, 0.9f, 15f),
                    roadMat, worldSizeX, worldSizeZ);
            }

            int index = 0;
            for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
            {
                float cellX = width / columns;
                float cellZ = depth / rows;
                float x = centerX - width * 0.5f + (col + 0.5f) * cellX;
                float z = centerZ - depth * 0.5f + (row + 0.5f) * cellZ;
                int districtIndex = Mathf.Clamp((row * districtNames.Length) / rows, 0, districtNames.Length - 1);
                float buildingWidth = cellX * 0.52f;
                float buildingDepth = cellZ * 0.52f;
                float height = 9f + ((row * 7 + col * 11) % 5) * 3f;
                if (settlementName.Contains("Port-Azur") && (districtIndex == 8 || districtIndex == 9))
                    height = 12f + ((row + col) % 4) * 4f;
                if (settlementName.Contains("Mont-Roc"))
                    height = 7f + ((row + col) % 3) * 2f;

                GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = "Batiment_" + (++index).ToString("000");
                building.transform.SetParent(districts[districtIndex], false);
                float ground = GetTerrainSurfaceY(worldParent, x, z, EvaluateElevation(x, z, worldSizeX, worldSizeZ));
                building.transform.position = new Vector3(x, ground + height * 0.5f, z);
                building.transform.localScale = new Vector3(buildingWidth, height, buildingDepth);
                building.GetComponent<Renderer>().sharedMaterial = buildingMats[index % buildingMats.Length];

                GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                roof.name = "Toiture_Tuiles";
                roof.transform.SetParent(building.transform, false);
                roof.transform.localPosition = new Vector3(0f, 0.53f, 0f);
                roof.transform.localScale = new Vector3(1.04f, 0.08f, 1.04f);
                roof.GetComponent<Renderer>().sharedMaterial = roofMat;
                Collider roofCollider = roof.GetComponent<Collider>();
                if (roofCollider != null) Object.DestroyImmediate(roofCollider);
                Collider buildingCollider = building.GetComponent<Collider>();
                if (buildingCollider != null) Object.DestroyImmediate(buildingCollider);
            }

            // Give each named district a clear planning centre for future services,
            // shops, housing lots, events and purchasable land.
            for (int d = 0; d < districts.Length; d++)
            {
                float districtZ = centerZ - depth * 0.5f + ((d + 0.5f) / districts.Length) * depth;
                GameObject anchor = new GameObject("Centre_de_quartier");
                anchor.transform.SetParent(districts[d], false);
                float anchorY = GetTerrainSurfaceY(worldParent, centerX, districtZ,
                    EvaluateElevation(centerX, districtZ, worldSizeX, worldSizeZ));
                anchor.transform.position = new Vector3(centerX, anchorY, districtZ);
            }

            Debug.Log("FOB RIVIERA: " + settlementName + " generated with " + districtNames.Length +
                " named districts, " + (columns * rows) + " building blockouts and a road grid.");
        }

        private static float FindSettlementSite(float centerX, float inlandOffset, float width, float depth,
            float worldSizeX, float worldSizeZ)
        {
            // Start from the local shoreline, then move inland until the whole
            // settlement footprint is above sea level. This avoids half-built towns
            // hanging over bays or being generated in the water.
            float shoreZ = FindFirstCoastalLandZ(centerX, worldSizeX, worldSizeZ);
            float startZ = shoreZ + inlandOffset;
            float minZ = depth * 0.5f + 150f;
            float maxZ = worldSizeZ - depth * 0.5f - 150f;
            float bestZ = Mathf.Clamp(startZ, minZ, maxZ);

            for (float candidateZ = bestZ; candidateZ <= maxZ; candidateZ += 350f)
            {
                bool footprintOnLand = true;
                for (int sx = -2; sx <= 2 && footprintOnLand; sx++)
                for (int sz = -2; sz <= 2; sz++)
                {
                    float sampleX = centerX + sx * (width * 0.5f / 2f);
                    float sampleZ = candidateZ + sz * (depth * 0.5f / 2f);
                    if (sampleX < 100f || sampleX > worldSizeX - 100f ||
                        EvaluateElevation(sampleX, sampleZ, worldSizeX, worldSizeZ) < 18f)
                    {
                        footprintOnLand = false;
                        break;
                    }
                }

                if (footprintOnLand)
                    return candidateZ;
            }

            // Fallback still moves inland from the sampled shore and stays in bounds.
            return Mathf.Clamp(bestZ + 4500f, minZ, maxZ);
        }

        private static float FindFirstCoastalLandZ(float x, float worldSizeX, float worldSizeZ)
        {
            const int samples = 1200;
            for (int i = 0; i <= samples; i++)
            {
                float z = i * (worldSizeZ / samples);
                if (EvaluateElevation(x, z, worldSizeX, worldSizeZ) > 8f)
                    return z;
            }
            return worldSizeZ * 0.20f;
        }

        private static void CreateCityRoad(Transform parent, string roadName, Vector3 center,
            Vector3 scale, Material material, float worldSizeX, float worldSizeZ)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = roadName;
            road.transform.SetParent(parent, false);
            float ground = GetTerrainSurfaceY(parent.root, center.x, center.z, EvaluateElevation(center.x, center.z, worldSizeX, worldSizeZ));
            road.transform.position = new Vector3(center.x, ground + 1.5f, center.z);
            road.transform.localScale = scale;
            road.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = road.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }




        private static void CreateBelleRiveWaterfront(Transform city, float centerX, float cityWidth,
            float worldSizeX, float worldSizeZ)
        {
            // Locate the first land point along the southern coast for each sample.
            // This keeps the promenade aligned with the generated coastline rather than
            // assuming that the city anchor itself sits directly on the beach.
            Material promenadeMat = CreateBlockoutMaterial("FOB_BelleRive_Waterfront_Promenade", new Color(0.48f, 0.45f, 0.39f));
            Material terraceMat = CreateBlockoutMaterial("FOB_BelleRive_Waterfront_Terrace", new Color(0.78f, 0.70f, 0.56f));
            Material restaurantMat = CreateBlockoutMaterial("FOB_BelleRive_Waterfront_Restaurant", new Color(0.82f, 0.74f, 0.61f));
            Material canopyMat = CreateBlockoutMaterial("FOB_BelleRive_Waterfront_Canopy", new Color(0.78f, 0.22f, 0.15f));

            GameObject waterfront = new GameObject("Front_de_Mer_and_Promenade");
            waterfront.transform.SetParent(city, false);
            const int segments = 16;
            float[] shoreZ = new float[segments + 1];

            for (int i = 0; i <= segments; i++)
            {
                float x = centerX - cityWidth * 0.5f + i * (cityWidth / segments);
                float foundZ = 0f;
                bool foundLand = false;
                for (int step = 0; step <= 300; step++)
                {
                    float z = step * (worldSizeZ / 300f);
                    if (EvaluateElevation(x, z, worldSizeX, worldSizeZ) >= 2f)
                    {
                        foundZ = z;
                        foundLand = true;
                        break;
                    }
                }
                shoreZ[i] = foundLand ? foundZ : worldSizeZ * 0.145f;
            }

            GameObject promenade = new GameObject("Promenade_Littorale");
            promenade.transform.SetParent(waterfront.transform, false);
            for (int i = 0; i < segments; i++)
            {
                float x0 = centerX - cityWidth * 0.5f + i * (cityWidth / segments);
                float x1 = x0 + cityWidth / segments;
                float z0 = shoreZ[i] + 24f;
                float z1 = shoreZ[i + 1] + 24f;
                float midX = (x0 + x1) * 0.5f;
                float midZ = (z0 + z1) * 0.5f;
                float length = Vector2.Distance(new Vector2(x0, z0), new Vector2(x1, z1));
                float angle = Mathf.Atan2(z1 - z0, x1 - x0) * Mathf.Rad2Deg;
                float ground = GetTerrainSurfaceY(city.root, midX, midZ,
                    EvaluateElevation(midX, midZ, worldSizeX, worldSizeZ));

                GameObject path = GameObject.CreatePrimitive(PrimitiveType.Cube);
                path.name = "Promenade_Segment_" + (i + 1).ToString("00");
                path.transform.SetParent(promenade.transform, false);
                path.transform.position = new Vector3(midX, ground + 1.4f, midZ);
                path.transform.rotation = Quaternion.Euler(0f, -angle, 0f);
                path.transform.localScale = new Vector3(length, 0.45f, 18f);
                path.GetComponent<Renderer>().sharedMaterial = promenadeMat;
                Collider pathCollider = path.GetComponent<Collider>();
                if (pathCollider != null) Object.DestroyImmediate(pathCollider);
            }

            GameObject terraces = new GameObject("Terrasses_et_Restaurants");
            terraces.transform.SetParent(waterfront.transform, false);
            for (int i = 0; i < 6; i++)
            {
                int sample = Mathf.Clamp(Mathf.RoundToInt((i + 0.5f) * segments / 6f), 0, segments);
                float x = centerX - cityWidth * 0.5f + (i + 0.5f) * (cityWidth / 6f);
                float z = shoreZ[sample] + 95f;
                float ground = GetTerrainSurfaceY(city.root, x, z,
                    EvaluateElevation(x, z, worldSizeX, worldSizeZ));

                GameObject terrace = GameObject.CreatePrimitive(PrimitiveType.Cube);
                terrace.name = "Terrasse_Restaurant_" + (i + 1);
                terrace.transform.SetParent(terraces.transform, false);
                terrace.transform.position = new Vector3(x, ground + 0.8f, z);
                terrace.transform.localScale = new Vector3(250f, 1.4f, 115f);
                terrace.GetComponent<Renderer>().sharedMaterial = terraceMat;
                Collider terraceCollider = terrace.GetComponent<Collider>();
                if (terraceCollider != null) Object.DestroyImmediate(terraceCollider);

                GameObject restaurant = GameObject.CreatePrimitive(PrimitiveType.Cube);
                restaurant.name = "Restaurant_Front_de_Mer_" + (i + 1);
                restaurant.transform.SetParent(terraces.transform, false);
                restaurant.transform.position = new Vector3(x, ground + 9f, z + 115f);
                restaurant.transform.localScale = new Vector3(115f, 16f, 90f);
                restaurant.GetComponent<Renderer>().sharedMaterial = restaurantMat;
                Collider restaurantCollider = restaurant.GetComponent<Collider>();
                if (restaurantCollider != null) Object.DestroyImmediate(restaurantCollider);

                GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
                canopy.name = "Auvent_Terrasse_" + (i + 1);
                canopy.transform.SetParent(terraces.transform, false);
                canopy.transform.position = new Vector3(x, ground + 17.5f, z - 10f);
                canopy.transform.localScale = new Vector3(150f, 1.2f, 105f);
                canopy.GetComponent<Renderer>().sharedMaterial = canopyMat;
                Collider canopyCollider = canopy.GetComponent<Collider>();
                if (canopyCollider != null) Object.DestroyImmediate(canopyCollider);
            }

            Debug.Log("FOB RIVIERA: Belle-Rive waterfront blockout added with a coastline-following promenade, six restaurant terraces and red awnings. Check shoreline alignment in Scene view.");
        }

        private static void CreateBelleRivePublicRealm(Transform city, float centerX, float centerZ,
            float cityWidth, float cityDepth, float worldSizeX, float worldSizeZ, Material roadMat)
        {
            Material sidewalkMat = CreateBlockoutMaterial("FOB_BelleRive_Sidewalk", new Color(0.58f, 0.55f, 0.48f));
            Material crossingMat = CreateBlockoutMaterial("FOB_BelleRive_Crossing_Paint", new Color(0.88f, 0.86f, 0.77f));
            Material trunkMat = CreateBlockoutMaterial("FOB_BelleRive_Tree_Trunk", new Color(0.30f, 0.20f, 0.12f));
            Material leafMat = CreateBlockoutMaterial("FOB_BelleRive_Tree_Leaves", new Color(0.18f, 0.34f, 0.18f));

            GameObject sidewalks = new GameObject("Trottoirs_and_Promenades");
            sidewalks.transform.SetParent(city, false);

            // Sidewalk strips alongside each main avenue and boulevard.
            for (int i = 0; i < 9; i++)
            {
                float x = centerX - cityWidth * 0.5f + i * (cityWidth / 8f);
                for (int side = -1; side <= 1; side += 2)
                    CreateCityRoad(sidewalks.transform, "Trottoir_Avenue_" + (i + 1) + "_" + side,
                        new Vector3(x + side * 14f, 0f, centerZ),
                        new Vector3(5f, 0.7f, cityDepth), sidewalkMat, worldSizeX, worldSizeZ);
            }
            for (int i = 0; i < 8; i++)
            {
                float z = centerZ - cityDepth * 0.5f + i * (cityDepth / 7f);
                for (int side = -1; side <= 1; side += 2)
                    CreateCityRoad(sidewalks.transform, "Trottoir_Boulevard_" + (i + 1) + "_" + side,
                        new Vector3(centerX, 0f, z + side * 14f),
                        new Vector3(cityWidth, 0.7f, 5f), sidewalkMat, worldSizeX, worldSizeZ);
            }

            // Compact zebra crossing bars at selected boulevard/avenue intersections.
            GameObject crossings = new GameObject("Passages_Pietons");
            crossings.transform.SetParent(city, false);
            int crossingIndex = 0;
            for (int a = 1; a < 8; a += 2)
            for (int b = 1; b < 9; b += 2)
            {
                float x = centerX - cityWidth * 0.5f + b * (cityWidth / 8f);
                float z = centerZ - cityDepth * 0.5f + a * (cityDepth / 7f);
                for (int stripe = 0; stripe < 5; stripe++)
                    CreateCityRoad(crossings.transform, "Zebra_" + (++crossingIndex).ToString("000"),
                        new Vector3(x - 10f + stripe * 5f, 0f, z),
                        new Vector3(2.2f, 0.18f, 12f), crossingMat, worldSizeX, worldSizeZ);
            }

            // Small Mediterranean street trees, placed along selected sidewalks.
            GameObject trees = new GameObject("Arbres_Mediterraneens");
            trees.transform.SetParent(city, false);
            int treeIndex = 0;
            for (int avenue = 1; avenue < 8; avenue += 2)
            for (int row = 0; row < 6; row++)
            {
                float x = centerX - cityWidth * 0.5f + avenue * (cityWidth / 8f) + 22f;
                float z = centerZ - cityDepth * 0.5f + 380f + row * 780f;
                CreateBlockoutTree(trees.transform, "Arbre_" + (++treeIndex).ToString("000"),
                    x, z, worldSizeX, worldSizeZ, trunkMat, leafMat);
            }
            for (int boulevard = 1; boulevard < 7; boulevard += 2)
            for (int col = 0; col < 5; col++)
            {
                float x = centerX - cityWidth * 0.5f + 420f + col * 1150f;
                float z = centerZ - cityDepth * 0.5f + boulevard * (cityDepth / 7f) + 22f;
                CreateBlockoutTree(trees.transform, "Arbre_" + (++treeIndex).ToString("000"),
                    x, z, worldSizeX, worldSizeZ, trunkMat, leafMat);
            }
        }

        private static void CreateBlockoutTree(Transform parent, string treeName, float x, float z,
            float worldSizeX, float worldSizeZ, Material trunkMat, Material leafMat)
        {
            float ground = GetTerrainSurfaceY(parent.root, x, z, EvaluateElevation(x, z, worldSizeX, worldSizeZ));
            GameObject tree = new GameObject(treeName);
            tree.transform.SetParent(parent, false);
            tree.transform.position = new Vector3(x, ground, z);

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tronc";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 3f, 0f);
            trunk.transform.localScale = new Vector3(0.55f, 3f, 0.55f);
            trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;
            Collider trunkCollider = trunk.GetComponent<Collider>();
            if (trunkCollider != null) Object.DestroyImmediate(trunkCollider);

            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            canopy.name = "Feuillage";
            canopy.transform.SetParent(tree.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 7f, 0f);
            canopy.transform.localScale = new Vector3(5f, 4.5f, 5f);
            canopy.GetComponent<Renderer>().sharedMaterial = leafMat;
            Collider canopyCollider = canopy.GetComponent<Collider>();
            if (canopyCollider != null) Object.DestroyImmediate(canopyCollider);
        }

        private static float GetTerrainSurfaceY(Transform worldRoot, float x, float z, float fallbackElevation)
        {
            // Sample the actual generated TerrainData instead of relying only on the
            // procedural elevation function; this prevents buildings being buried by
            // heightmap interpolation or terrain tile boundary differences.
            Terrain[] terrains = worldRoot.GetComponentsInChildren<Terrain>();
            Vector3 sample = new Vector3(x, 0f, z);
            foreach (Terrain terrain in terrains)
            {
                if (terrain == null || terrain.terrainData == null) continue;
                Bounds bounds = terrain.terrainData.bounds;
                Vector3 origin = terrain.transform.position;
                float minX = origin.x;
                float maxX = origin.x + terrain.terrainData.size.x;
                float minZ = origin.z;
                float maxZ = origin.z + terrain.terrainData.size.z;
                if (x < minX || x > maxX || z < minZ || z > maxZ) continue;
                return terrain.SampleHeight(sample) + origin.y;
            }
            return fallbackElevation;
        }

        private static Material CreateBlockoutMaterial(string materialName, Color color)
        {
            string path = TerrainFolder + "/" + materialName + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader);
                material.name = materialName;
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            return material;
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
                string materialPath = TerrainFolder + "/FOB_Sea_Blockout.mat";
                Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                {
                    material = new Material(shader);
                    material.name = "FOB_Sea_Blue_Blockout";
                    AssetDatabase.CreateAsset(material, materialPath);
                }

                material.color = new Color(0.035f, 0.22f, 0.32f, 1f);
                water.GetComponent<Renderer>().sharedMaterial = material;
            }
        }

        private static void CreateValcedreCivicCore(Transform worldParent, float worldSizeX, float worldSizeZ)
        {
            // A first authored civic centre layered over the procedural village grid.
            float centerX = 0.485f * worldSizeX;
            float centerZ = FindSettlementSite(centerX, 28000f, 4500f, 3800f, worldSizeX, worldSizeZ);
            Transform village = worldParent.Find("VILLAGE_Valcedre_Blockout");
            if (village == null) return;

            Material stone = CreateBlockoutMaterial("FOB_Valcedre_Stone", new Color(0.72f, 0.66f, 0.54f));
            Material plaster = CreateBlockoutMaterial("FOB_Valcedre_Warm_Plaster", new Color(0.83f, 0.76f, 0.63f));
            Material roof = CreateBlockoutMaterial("FOB_Valcedre_Terracotta", new Color(0.43f, 0.17f, 0.11f));
            Material paving = CreateBlockoutMaterial("FOB_Valcedre_Square_Paving", new Color(0.48f, 0.44f, 0.37f));
            Material green = CreateBlockoutMaterial("FOB_Valcedre_Garden", new Color(0.20f, 0.34f, 0.17f));

            GameObject core = new GameObject("Centre_Civique_et_Place_du_Village");
            core.transform.SetParent(village, false);
            float ground = GetTerrainSurfaceY(worldParent, centerX, centerZ, EvaluateElevation(centerX, centerZ, worldSizeX, worldSizeZ));

            CreateValcedreBox(core.transform, "Place_Publique", new Vector3(centerX, ground + 0.7f, centerZ),
                new Vector3(520f, 1.4f, 420f), paving);

            CreateValcedreBox(core.transform, "Mairie", new Vector3(centerX - 185f, ground + 18f, centerZ + 280f),
                new Vector3(150f, 36f, 115f), plaster);
            CreateValcedreBox(core.transform, "Toit_Mairie", new Vector3(centerX - 185f, ground + 37f, centerZ + 280f),
                new Vector3(165f, 5f, 130f), roof);
            CreateValcedreBox(core.transform, "Eglise_du_Village", new Vector3(centerX + 185f, ground + 23f, centerZ + 285f),
                new Vector3(145f, 46f, 125f), stone);
            CreateValcedreBox(core.transform, "Toit_Eglise", new Vector3(centerX + 185f, ground + 48f, centerZ + 285f),
                new Vector3(160f, 5f, 140f), roof);
            CreateValcedreBox(core.transform, "Clocher", new Vector3(centerX + 185f, ground + 78f, centerZ + 285f),
                new Vector3(38f, 60f, 38f), plaster);

            GameObject market = new GameObject("Marche_Couvert_et_Etals");
            market.transform.SetParent(core.transform, false);
            for (int i = 0; i < 5; i++)
            {
                float x = centerX - 300f + i * 145f;
                CreateValcedreBox(market.transform, "Etal_" + (i + 1),
                    new Vector3(x, ground + 7f, centerZ - 255f), new Vector3(95f, 14f, 65f), plaster);
                CreateValcedreBox(market.transform, "Auvent_" + (i + 1),
                    new Vector3(x, ground + 15f, centerZ - 255f), new Vector3(105f, 2f, 75f), roof);
            }

            GameObject garden = new GameObject("Jardin_Arbore");
            garden.transform.SetParent(core.transform, false);
            CreateValcedreBox(garden.transform, "Pelouse_Centrale",
                new Vector3(centerX + 430f, ground + 0.5f, centerZ), new Vector3(260f, 1f, 300f), green);
            Debug.Log("FOB RIVIERA: Valcedre civic core added: village square, town hall, church, bell tower, market stalls and garden.");
        }

        private static void CreateValcedreBox(Transform parent, string objectName, Vector3 position,
            Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = objectName;
            item.transform.SetParent(parent, false);
            item.transform.position = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = item.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }


        private static void CreateSettlementCivicCore(Transform worldParent, string objectPrefix,
            float worldSizeX, float worldSizeZ, string displayName)
        {
            Transform settlement = worldParent.Find(objectPrefix + "_Blockout");
            if (settlement == null) return;
            float centerX = settlement.position.x;
            float centerZ = settlement.position.z;
            float ground = GetTerrainSurfaceY(worldParent, centerX, centerZ,
                EvaluateElevation(centerX, centerZ, worldSizeX, worldSizeZ));

            Material plaster = CreateBlockoutMaterial("FOB_Civic_Warm_Plaster", new Color(0.82f, 0.75f, 0.63f));
            Material stone = CreateBlockoutMaterial("FOB_Civic_Stone", new Color(0.62f, 0.59f, 0.52f));
            Material roof = CreateBlockoutMaterial("FOB_Civic_Terracotta", new Color(0.42f, 0.16f, 0.10f));
            Material paving = CreateBlockoutMaterial("FOB_Civic_Paving", new Color(0.47f, 0.43f, 0.36f));
            Material green = CreateBlockoutMaterial("FOB_Civic_Green", new Color(0.20f, 0.34f, 0.17f));

            GameObject core = new GameObject("Equipements_Centre_et_Espaces_Publics");
            core.transform.SetParent(settlement, false);
            float scale = objectPrefix.StartsWith("VILLE_") ? 1.0f : 0.72f;
            CreateValcedreBox(core.transform, "Place_Centrale",
                new Vector3(centerX, ground + 0.7f, centerZ),
                new Vector3(430f * scale, 1.4f, 350f * scale), paving);
            CreateValcedreBox(core.transform, "Mairie_ou_Maison_Communale",
                new Vector3(centerX - 185f * scale, ground + 16f * scale, centerZ + 245f * scale),
                new Vector3(145f * scale, 32f * scale, 105f * scale), plaster);
            CreateValcedreBox(core.transform, "Toiture_Mairie",
                new Vector3(centerX - 185f * scale, ground + 33f * scale, centerZ + 245f * scale),
                new Vector3(158f * scale, 4f * scale, 118f * scale), roof);
            CreateValcedreBox(core.transform, "Eglise_ou_Batiment_Patrimonial",
                new Vector3(centerX + 185f * scale, ground + 19f * scale, centerZ + 245f * scale),
                new Vector3(135f * scale, 38f * scale, 112f * scale), stone);
            CreateValcedreBox(core.transform, "Clocher",
                new Vector3(centerX + 185f * scale, ground + 57f * scale, centerZ + 245f * scale),
                new Vector3(32f * scale, 42f * scale, 32f * scale), plaster);

            GameObject market = new GameObject("Marche_et_Commerces_de_Proximite");
            market.transform.SetParent(core.transform, false);
            for (int i = 0; i < 6; i++)
            {
                float x = centerX - 310f * scale + i * 124f * scale;
                CreateValcedreBox(market.transform, "Etal_ou_Boutique_" + (i + 1),
                    new Vector3(x, ground + 6f * scale, centerZ - 235f * scale),
                    new Vector3(86f * scale, 12f * scale, 62f * scale), plaster);
                CreateValcedreBox(market.transform, "Auvent_" + (i + 1),
                    new Vector3(x, ground + 13f * scale, centerZ - 235f * scale),
                    new Vector3(96f * scale, 2f * scale, 72f * scale), roof);
            }

            CreateValcedreBox(core.transform, "Square_Arbore",
                new Vector3(centerX + 410f * scale, ground + 0.5f, centerZ),
                new Vector3(240f * scale, 1f, 280f * scale), green);
            CreateValcedreBox(core.transform, "Maison_des_Associations",
                new Vector3(centerX - 410f * scale, ground + 11f * scale, centerZ - 5f * scale),
                new Vector3(120f * scale, 22f * scale, 90f * scale), plaster);
            Debug.Log("FOB RIVIERA: civic centre and public facilities added for " + displayName + ".");
        }


        private static void CreateSettlementAccessRoads(Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            // Add curved local access roads around each settlement so the regional plan
            // has more than the rectangular internal blockout grid.
            string[] names = {
                "VILLE_Cap-Roselin", "VILLE_Baie-des-Pins", "VILLE_Port-Azur",
                "VILLE_Saint-Lys-des-Mers", "VILLAGE_Valcedre",
                "VILLAGE_Vieux-Cedre", "VILLAGE_Mont-Roc"
            };
            Material road = CreateBlockoutMaterial("FOB_Regional_Access_Road", new Color(0.16f, 0.17f, 0.17f));
            GameObject network = new GameObject("Routes_Secondaires_et_Acces_Communaux");
            network.transform.SetParent(worldRoot, false);

            foreach (string name in names)
            {
                Transform settlement = worldRoot.Find(name + "_Blockout");
                if (settlement == null) continue;
                float cx = settlement.position.x;
                float cz = settlement.position.z;
                float width = name.StartsWith("VILLE_") ? 5200f : 2600f;
                float depth = name.Contains("Valcedre") ? 4400f :
                    name.Contains("Mont-Roc") ? 3600f : name.Contains("Vieux-Cedre") ? 3200f : 5200f;

                CreateCurvedAccessRoad(network.transform, name + "_Route_Ouest",
                    new Vector2(cx - width * 0.58f, cz - depth * 0.62f),
                    new Vector2(cx - width * 0.78f, cz),
                    new Vector2(cx - width * 0.50f, cz + depth * 0.68f),
                    11f, road, worldRoot, worldSizeX, worldSizeZ);
                CreateCurvedAccessRoad(network.transform, name + "_Route_Est",
                    new Vector2(cx + width * 0.58f, cz - depth * 0.62f),
                    new Vector2(cx + width * 0.82f, cz + depth * 0.05f),
                    new Vector2(cx + width * 0.52f, cz + depth * 0.68f),
                    11f, road, worldRoot, worldSizeX, worldSizeZ);
            }
            Debug.Log("FOB RIVIERA: curved secondary access roads generated around all towns and villages.");
        }

        private static void CreateCurvedAccessRoad(Transform parent, string roadName,
            Vector2 start, Vector2 control, Vector2 end, float roadWidth, Material material,
            Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            const int segments = 18;
            Vector2 previous = start;
            for (int i = 1; i <= segments; i++)
            {
                float t = (float)i / segments;
                float oneMinus = 1f - t;
                Vector2 next = oneMinus * oneMinus * start + 2f * oneMinus * t * control + t * t * end;
                Vector2 delta = next - previous;
                float length = delta.magnitude;
                Vector2 mid = (previous + next) * 0.5f;
                float ground = GetTerrainSurfaceY(worldRoot, mid.x, mid.y,
                    EvaluateElevation(mid.x, mid.y, worldSizeX, worldSizeZ));

                GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                segment.name = roadName + "_Segment_" + i.ToString("00");
                segment.transform.SetParent(parent, false);
                segment.transform.position = new Vector3(mid.x, ground + 1.1f, mid.y);
                segment.transform.rotation = Quaternion.Euler(0f, -Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, 0f);
                segment.transform.localScale = new Vector3(length + 2f, 0.7f, roadWidth);
                segment.GetComponent<Renderer>().sharedMaterial = material;
                Collider collider = segment.GetComponent<Collider>();
                if (collider != null) Object.DestroyImmediate(collider);
                previous = next;
            }
        }


        private static void CreateSettlementPeripheralLandmarks(Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            string[] names = {
                "VILLE_Cap-Roselin", "VILLE_Baie-des-Pins", "VILLE_Port-Azur",
                "VILLE_Saint-Lys-des-Mers", "VILLAGE_Valcedre",
                "VILLAGE_Vieux-Cedre", "VILLAGE_Mont-Roc"
            };
            Material trunk = CreateBlockoutMaterial("FOB_Periphery_Tree_Trunk", new Color(0.25f, 0.16f, 0.09f));
            Material foliage = CreateBlockoutMaterial("FOB_Periphery_Mediterranean_Foliage", new Color(0.19f, 0.31f, 0.15f));
            Material park = CreateBlockoutMaterial("FOB_Periphery_Park_Ground", new Color(0.24f, 0.35f, 0.18f));
            Material gravel = CreateBlockoutMaterial("FOB_Periphery_Gravel", new Color(0.43f, 0.39f, 0.31f));

            GameObject root = new GameObject("Espaces_Naturels_Parkings_et_Hameaux_Peripheriques");
            root.transform.SetParent(worldRoot, false);

            foreach (string name in names)
            {
                Transform settlement = worldRoot.Find(name + "_Blockout");
                if (settlement == null) continue;
                float cx = settlement.position.x;
                float cz = settlement.position.z;
                float radiusX = name.StartsWith("VILLE_") ? 5200f : 3000f;
                float radiusZ = name.Contains("Valcedre") ? 4400f :
                    name.Contains("Mont-Roc") ? 3600f : name.Contains("Vieux-Cedre") ? 3200f : 5200f;

                GameObject district = new GameObject(name + "_Ceinture_Verte_et_Equipements");
                district.transform.SetParent(root.transform, false);

                // Three landscaped green pockets on the landward sides of each settlement.
                Vector2[] parkCenters = {
                    new Vector2(cx - radiusX * 0.72f, cz + radiusZ * 0.62f),
                    new Vector2(cx + radiusX * 0.72f, cz + radiusZ * 0.58f),
                    new Vector2(cx, cz - radiusZ * 0.78f)
                };
                for (int p = 0; p < parkCenters.Length; p++)
                {
                    Vector2 point = parkCenters[p];
                    if (EvaluateElevation(point.x, point.y, worldSizeX, worldSizeZ) < 8f) continue;
                    float ground = GetTerrainSurfaceY(worldRoot, point.x, point.y,
                        EvaluateElevation(point.x, point.y, worldSizeX, worldSizeZ));
                    CreateValcedreBox(district.transform, "Espace_Vert_" + (p + 1),
                        new Vector3(point.x, ground + 0.35f, point.y),
                        new Vector3(radiusX * 0.22f, 0.7f, radiusZ * 0.18f), park);

                    for (int t = 0; t < 7; t++)
                    {
                        float angle = (t / 7f) * Mathf.PI * 2f;
                        float tx = point.x + Mathf.Cos(angle) * radiusX * 0.13f;
                        float tz = point.y + Mathf.Sin(angle) * radiusZ * 0.12f;
                        if (EvaluateElevation(tx, tz, worldSizeX, worldSizeZ) < 8f) continue;
                        CreateBlockoutTree(district.transform, "Arbre_" + p + "_" + t,
                            tx, tz, worldSizeX, worldSizeZ, trunk, foliage);
                    }
                }

                // Small peripheral parking and service-yard markers, kept outside the central square.
                Vector2 parkingPoint = new Vector2(cx + radiusX * 0.88f, cz - radiusZ * 0.72f);
                if (EvaluateElevation(parkingPoint.x, parkingPoint.y, worldSizeX, worldSizeZ) >= 8f)
                {
                    float ground = GetTerrainSurfaceY(worldRoot, parkingPoint.x, parkingPoint.y,
                        EvaluateElevation(parkingPoint.x, parkingPoint.y, worldSizeX, worldSizeZ));
                    CreateValcedreBox(district.transform, "Parking_Peripherique",
                        new Vector3(parkingPoint.x, ground + 0.45f, parkingPoint.y),
                        new Vector3(radiusX * 0.28f, 0.9f, radiusZ * 0.16f), gravel);
                }
            }

            Debug.Log("FOB RIVIERA: peripheral green spaces, tree groves and parking areas added around all seven settlements.");
        }


        private static void CreateRuralAndActivityZones(Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            string[] names = { "VILLE_Cap-Roselin", "VILLE_Baie-des-Pins", "VILLE_Port-Azur",
                "VILLE_Saint-Lys-des-Mers", "VILLAGE_Valcedre", "VILLAGE_Vieux-Cedre", "VILLAGE_Mont-Roc" };
            Material field = CreateBlockoutMaterial("FOB_Rural_Field", new Color(0.38f, 0.34f, 0.19f));
            Material barn = CreateBlockoutMaterial("FOB_Rural_Barn", new Color(0.57f, 0.39f, 0.25f));
            Material roof = CreateBlockoutMaterial("FOB_Rural_Barn_Roof", new Color(0.36f, 0.19f, 0.13f));
            Material workshop = CreateBlockoutMaterial("FOB_Activity_Workshop", new Color(0.48f, 0.50f, 0.48f));
            Material yard = CreateBlockoutMaterial("FOB_Activity_Yard", new Color(0.34f, 0.32f, 0.28f));
            Material trunk = CreateBlockoutMaterial("FOB_Rural_Tree_Trunk", new Color(0.25f, 0.16f, 0.09f));
            Material leaves = CreateBlockoutMaterial("FOB_Rural_Tree_Leaves", new Color(0.20f, 0.32f, 0.14f));
            GameObject root = new GameObject("Zones_Agricoles_Hameaux_et_Activites");
            root.transform.SetParent(worldRoot, false);

            foreach (string name in names)
            {
                Transform settlement = worldRoot.Find(name + "_Blockout");
                if (settlement == null) continue;
                float cx = settlement.position.x, cz = settlement.position.z;
                bool village = name.StartsWith("VILLAGE_");
                float minRadius = village ? 3500f : 5500f;
                float targetRadius = village ? 6500f : 9500f;
                float parcelWidth = village ? 900f : 1450f;
                float parcelDepth = village ? 720f : 1100f;

                // Corrected agricultural corridors: coastal towns search inland (positive Z),
                // while Mont-Roc searches lower foothills. Every parcel is validated across
                // its footprint, not just at its centre, to prevent fields on cliffs or water.
                Vector2[] directions;
                if (name.Contains("Port-Azur"))
                {
                    minRadius = 9000f;
                    targetRadius = 15500f;
                    parcelWidth = 1250f;
                    parcelDepth = 950f;
                    directions = new[] {
                        new Vector2(-0.58f, 0.82f).normalized,
                        new Vector2(0.58f, 0.82f).normalized,
                        new Vector2(0f, 1f)
                    };
                }
                else if (name.Contains("Saint-Lys"))
                {
                    minRadius = 8000f;
                    targetRadius = 14500f;
                    parcelWidth = 1250f;
                    parcelDepth = 950f;
                    directions = new[] {
                        new Vector2(-0.55f, 0.84f).normalized,
                        new Vector2(0.55f, 0.84f).normalized,
                        new Vector2(0f, 1f)
                    };
                }
                else if (name.Contains("Mont-Roc"))
                {
                    minRadius = 5000f;
                    targetRadius = 9000f;
                    parcelWidth = 950f;
                    parcelDepth = 780f;
                    directions = new[] {
                        new Vector2(-1f, 0.18f).normalized,
                        new Vector2(1f, 0.18f).normalized,
                        new Vector2(0f, -1f)
                    };
                }
                else
                {
                    directions = new[] {
                        new Vector2(-1f, 0.55f).normalized,
                        new Vector2(1f, 0.65f).normalized,
                        new Vector2(0.05f, 1f).normalized
                    };
                }

                GameObject area = new GameObject(name + "_Zones_Peripheriques");
                area.transform.SetParent(root.transform, false);

                System.Collections.Generic.List<Vector2> chosen = new System.Collections.Generic.List<Vector2>();
                int createdForSettlement = 0;
                for (int p = 0; p < directions.Length; p++)
                {
                    float bestScore = float.MaxValue;
                    Vector2 bestPoint = Vector2.zero;
                    Vector2 desired = new Vector2(cx, cz) + directions[p] * targetRadius;

                    // Wider, finer search so the result can move around unsuitable terrain.
                    for (float ox = -10000f; ox <= 10000f; ox += 650f)
                    for (float oz = -10000f; oz <= 10000f; oz += 650f)
                    {
                        Vector2 candidate = desired + new Vector2(ox, oz);
                        if (candidate.x < 2500f || candidate.x > worldSizeX - 2500f ||
                            candidate.y < 2500f || candidate.y > worldSizeZ - 2500f) continue;

                        float coastZ = EvaluateCoastLine(candidate.x, candidate.y, worldSizeX, worldSizeZ) * worldSizeZ;
                        if (!name.Contains("Mont-Roc") && candidate.y < coastZ + 7000f) continue;

                        float centreHeight = EvaluateElevation(candidate.x, candidate.y, worldSizeX, worldSizeZ);
                        float minHeight = name.Contains("Mont-Roc") ? 25f : 20f;
                        float maxHeight = name.Contains("Mont-Roc") ? 420f : 360f;
                        if (centreHeight < minHeight || centreHeight > maxHeight) continue;

                        // Test centre, corners and edge midpoints across the complete parcel.
                        float halfW = parcelWidth * 0.5f;
                        float halfD = parcelDepth * 0.5f;
                        Vector2[] samples = {
                            candidate,
                            candidate + new Vector2(-halfW, -halfD),
                            candidate + new Vector2(-halfW, halfD),
                            candidate + new Vector2(halfW, -halfD),
                            candidate + new Vector2(halfW, halfD),
                            candidate + new Vector2(-halfW, 0f),
                            candidate + new Vector2(halfW, 0f),
                            candidate + new Vector2(0f, -halfD),
                            candidate + new Vector2(0f, halfD)
                        };
                        float lowest = float.MaxValue;
                        float highest = float.MinValue;
                        bool allLand = true;
                        foreach (Vector2 sample in samples)
                        {
                            if (sample.x < 1200f || sample.x > worldSizeX - 1200f ||
                                sample.y < 1200f || sample.y > worldSizeZ - 1200f)
                            { allLand = false; break; }
                            float sampleCoast = EvaluateCoastLine(sample.x, sample.y, worldSizeX, worldSizeZ) * worldSizeZ;
                            float h = EvaluateElevation(sample.x, sample.y, worldSizeX, worldSizeZ);
                            if (h < 12f || (!name.Contains("Mont-Roc") && sample.y < sampleCoast + 4500f))
                            { allLand = false; break; }
                            lowest = Mathf.Min(lowest, h);
                            highest = Mathf.Max(highest, h);
                        }
                        if (!allLand) continue;

                        float reliefAcrossParcel = highest - lowest;
                        float maxRelief = name.Contains("Mont-Roc") ? 32f : 24f;
                        if (reliefAcrossParcel > maxRelief) continue;

                        bool tooClose = false;
                        foreach (Vector2 previous in chosen)
                            if (Vector2.Distance(candidate, previous) < minRadius) { tooClose = true; break; }
                        if (tooClose) continue;

                        float score = Vector2.Distance(candidate, desired)
                            + reliefAcrossParcel * 95f
                            + Mathf.Abs(centreHeight - (name.Contains("Mont-Roc") ? 160f : 75f)) * 5f;
                        if (score < bestScore)
                        {
                            bestScore = score;
                            bestPoint = candidate;
                        }
                    }

                    if (bestScore == float.MaxValue)
                    {
                        Debug.LogWarning("FOB RIVIERA: no suitable flat agricultural parcel found for " + name + " (parcel " + (p + 1) + "). No bad fallback placement was created.");
                        continue;
                    }

                    chosen.Add(bestPoint);
                    createdForSettlement++;
                    float ground = GetTerrainSurfaceY(worldRoot, bestPoint.x, bestPoint.y,
                        EvaluateElevation(bestPoint.x, bestPoint.y, worldSizeX, worldSizeZ));
                    CreateValcedreBox(area.transform, "Parcelle_Agricole_" + (p + 1),
                        new Vector3(bestPoint.x, ground + 0.25f, bestPoint.y),
                        new Vector3(parcelWidth, 0.5f, parcelDepth), field);
                    Vector2 farm = bestPoint + new Vector2(parcelWidth * 0.22f, parcelDepth * 0.18f);
                    float farmGround = GetTerrainSurfaceY(worldRoot, farm.x, farm.y,
                        EvaluateElevation(farm.x, farm.y, worldSizeX, worldSizeZ));
                    CreateValcedreBox(area.transform, name.Contains("Mont-Roc") ? "Bergerie_" + (p + 1) : "Ferme_Bastide_" + (p + 1),
                        new Vector3(farm.x, farmGround + 13f, farm.y), new Vector3(170f, 26f, 125f), barn);
                    if (!name.Contains("Mont-Roc"))
                        CreateValcedreBox(area.transform, "Toit_Ferme_" + (p + 1),
                            new Vector3(farm.x, farmGround + 27f, farm.y), new Vector3(185f, 3f, 140f), roof);
                    for (int t = 0; t < 5; t++)
                    {
                        float tx = bestPoint.x - 260f + t * 125f, tz = bestPoint.y + parcelDepth * 0.38f;
                        if (EvaluateElevation(tx, tz, worldSizeX, worldSizeZ) < 8f) continue;
                        CreateBlockoutTree(area.transform, "Arbre_Verger_" + p + "_" + t,
                            tx, tz, worldSizeX, worldSizeZ, trunk, leaves);
                    }
                }
                Debug.Log("FOB RIVIERA: " + name + " agricultural belt placed with " + createdForSettlement +
                    " terrain-validated flat parcels.");
                
                // Artisan activity is placed on a separate searched inland site.
                Vector2 activityDesired = new Vector2(cx, cz) + new Vector2(1f, -0.35f).normalized * (targetRadius + 2500f);
                bool activityCreated = false;
                for (int ring = 0; ring < 6 && !activityCreated; ring++)
                for (int angle = 0; angle < 12 && !activityCreated; angle++)
                {
                    float radians = angle * Mathf.PI / 6f;
                    Vector2 point = activityDesired + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * (ring * 900f);
                    if (point.x < 500f || point.x > worldSizeX - 500f || point.y < 500f || point.y > worldSizeZ - 500f) continue;
                    float h = EvaluateElevation(point.x, point.y, worldSizeX, worldSizeZ);
                    float coastZ = EvaluateCoastLine(point.x, point.y, worldSizeX, worldSizeZ) * worldSizeZ;
                    if (h < 18f || h > 500f || point.y < coastZ + 2500f) continue;
                    float ground = GetTerrainSurfaceY(worldRoot, point.x, point.y, h);
                    CreateValcedreBox(area.transform, "Zone_Artisanale_Ateliers",
                        new Vector3(point.x, ground + 0.4f, point.y),
                        new Vector3(village ? 520f : 1000f, 0.8f, village ? 400f : 720f), yard);
                    CreateValcedreBox(area.transform, "Atelier_Entrepot",
                        new Vector3(point.x, ground + 12f, point.y),
                        new Vector3(village ? 95f : 180f, 24f, village ? 75f : 140f), workshop);
                    activityCreated = true;
                }
            }
            Debug.Log("FOB RIVIERA: agricultural parcels repositioned by terrain search around all seven settlements; fields are spread across separate inland flat sites.");
        }


        private static void CreateRegionalRoadNetwork(Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            string[] names = {
                "VILLE_Cap-Roselin", "VILLE_Baie-des-Pins", "VILLE_Port-Azur",
                "VILLE_Saint-Lys-des-Mers", "VILLAGE_Valcedre",
                "VILLAGE_Vieux-Cedre", "VILLAGE_Mont-Roc"
            };
            System.Collections.Generic.List<Vector2> points = new System.Collections.Generic.List<Vector2>();
            System.Collections.Generic.List<string> labels = new System.Collections.Generic.List<string>();
            foreach (string name in names)
            {
                Transform settlement = worldRoot.Find(name + "_Blockout");
                if (settlement == null) continue;
                points.Add(new Vector2(settlement.position.x, settlement.position.z));
                labels.Add(name);
            }
            if (points.Count < 2) return;

            Material mainRoad = CreateBlockoutMaterial("FOB_Regional_Main_Road", new Color(0.12f, 0.13f, 0.14f));
            GameObject root = new GameObject("Reseau_Routier_Regional_Principal");
            root.transform.SetParent(worldRoot, false);

            // Build a connected network. For every candidate link, test several
            // Bezier control points, including inland detours, because a single
            // perpendicular curve can cross a bay even when both towns are on land.
            bool[] connected = new bool[points.Count];
            connected[0] = true;
            int links = 0;
            for (int step = 1; step < points.Count; step++)
            {
                float bestScore = float.MaxValue;
                int bestFrom = -1, bestTo = -1;
                Vector2 bestControl = Vector2.zero;
                for (int a = 0; a < points.Count; a++)
                {
                    if (!connected[a]) continue;
                    for (int b = 0; b < points.Count; b++)
                    {
                        if (connected[b]) continue;
                        Vector2 delta = points[b] - points[a];
                        float distance = delta.magnitude;
                        if (distance < 1f || distance > 120000f) continue;
                        Vector2 perpendicular = new Vector2(-delta.y, delta.x).normalized;
                        bool foundForPair = false;
                        float pairScore = float.MaxValue;
                        Vector2 pairControl = Vector2.zero;

                        for (int side = -1; side <= 1; side++)
                        for (int detour = 0; detour <= 5; detour++)
                        {
                            float sideOffset = side * detour * 2500f;
                            float inlandOffset = detour * 5000f;
                            Vector2 control = (points[a] + points[b]) * 0.5f
                                + perpendicular * sideOffset + Vector2.up * inlandOffset;
                            bool land = true;
                            float pathLength = 0f;
                            Vector2 previous = points[a];
                            for (int sample = 1; sample <= 32; sample++)
                            {
                                float t = sample / 32f;
                                float oneMinus = 1f - t;
                                Vector2 p = oneMinus * oneMinus * points[a]
                                    + 2f * oneMinus * t * control + t * t * points[b];
                                if (p.x < 100f || p.x > worldSizeX - 100f ||
                                    p.y < 100f || p.y > worldSizeZ - 100f ||
                                    EvaluateElevation(p.x, p.y, worldSizeX, worldSizeZ) < 5f)
                                {
                                    land = false;
                                    break;
                                }
                                pathLength += Vector2.Distance(previous, p);
                                previous = p;
                            }
                            if (land && pathLength < pairScore)
                            {
                                pairScore = pathLength;
                                pairControl = control;
                                foundForPair = true;
                            }
                        }

                        if (foundForPair && pairScore < bestScore)
                        {
                            bestScore = pairScore;
                            bestFrom = a;
                            bestTo = b;
                            bestControl = pairControl;
                        }
                    }
                }

                if (bestTo < 0)
                {
                    Debug.LogWarning("FOB RIVIERA: no safe land corridor found for the next regional road link. Check settlement positions/coastline.");
                    break;
                }

                CreateCurvedAccessRoad(root.transform,
                    "Route_Regionale_" + labels[bestFrom] + "_vers_" + labels[bestTo],
                    points[bestFrom], bestControl, points[bestTo],
                    24f, mainRoad, worldRoot, worldSizeX, worldSizeZ);
                connected[bestTo] = true;
                links++;
            }

            Debug.Log("FOB RIVIERA: regional road network generated with " + links +
                " land-safe inter-commune links out of " + (points.Count - 1) + " required.");
        }


        private static void CreateRegionalAgriculturalBelts(Transform worldRoot, float worldSizeX, float worldSizeZ)
        {
            Material fieldA = CreateBlockoutMaterial("FOB_Agriculture_Field_Gold", new Color(0.43f, 0.37f, 0.19f));
            Material fieldB = CreateBlockoutMaterial("FOB_Agriculture_Field_Olive", new Color(0.30f, 0.34f, 0.17f));
            Material vineyard = CreateBlockoutMaterial("FOB_Agriculture_Vineyard", new Color(0.24f, 0.31f, 0.15f));
            Material orchard = CreateBlockoutMaterial("FOB_Agriculture_Orchard", new Color(0.20f, 0.29f, 0.13f));
            Material farmStone = CreateBlockoutMaterial("FOB_Agriculture_Farm_Stone", new Color(0.69f, 0.59f, 0.43f));
            Material roof = CreateBlockoutMaterial("FOB_Agriculture_Farm_Roof", new Color(0.43f, 0.17f, 0.11f));
            Material trunk = CreateBlockoutMaterial("FOB_Agriculture_Tree_Trunk", new Color(0.25f, 0.16f, 0.08f));
            Material canopy = CreateBlockoutMaterial("FOB_Agriculture_Tree_Canopy", new Color(0.19f, 0.32f, 0.13f));

            GameObject root = new GameObject("Grandes_Ceintures_Agricoles_Regionales");
            root.transform.SetParent(worldRoot, false);
            // Find agricultural basins from the actual generated relief instead of
            // hard-coded coordinates. Keep them inland, on relatively flat terrain,
            // away from settlement footprints and separated from one another.
            string[] settlementNames = { "VILLE_Cap-Roselin", "VILLE_Baie-des-Pins",
                "VILLE_Port-Azur", "VILLE_Saint-Lys-des-Mers", "VILLAGE_Valcedre",
                "VILLAGE_Vieux-Cedre", "VILLAGE_Mont-Roc" };
            System.Collections.Generic.List<Vector2> settlementPoints = new System.Collections.Generic.List<Vector2>();
            foreach (string settlementName in settlementNames)
            {
                Transform settlement = worldRoot.Find(settlementName + "_Blockout");
                if (settlement != null)
                    settlementPoints.Add(new Vector2(settlement.position.x, settlement.position.z));
            }

            Vector2[] centres = new Vector2[8];
            bool[] assigned = new bool[8];
            for (int region = 0; region < centres.Length; region++)
            {
                float targetX = worldSizeX * (0.10f + region * 0.112f);
                float bestScore = float.MaxValue;
                Vector2 best = Vector2.zero;
                for (float x = worldSizeX * 0.07f; x <= worldSizeX * 0.93f; x += 2500f)
                for (float z = worldSizeZ * 0.24f; z <= worldSizeZ * 0.61f; z += 2500f)
                {
                    float coast = EvaluateCoastLine(x, z, worldSizeX, worldSizeZ) * worldSizeZ;
                    if (z < coast + worldSizeZ * 0.035f) continue;
                    float h = EvaluateElevation(x, z, worldSizeX, worldSizeZ);
                    if (h < 18f || h > 520f) continue;
                    float slope = 0f;
                    slope += Mathf.Abs(EvaluateElevation(x + 900f, z, worldSizeX, worldSizeZ) - h);
                    slope += Mathf.Abs(EvaluateElevation(x - 900f, z, worldSizeX, worldSizeZ) - h);
                    slope += Mathf.Abs(EvaluateElevation(x, z + 900f, worldSizeX, worldSizeZ) - h);
                    slope += Mathf.Abs(EvaluateElevation(x, z - 900f, worldSizeX, worldSizeZ) - h);
                    if (slope > 180f) continue;

                    float settlementDistance = float.MaxValue;
                    foreach (Vector2 city in settlementPoints)
                        settlementDistance = Mathf.Min(settlementDistance, Vector2.Distance(new Vector2(x, z), city));
                    if (settlementDistance < 8500f) continue;

                    float previousDistance = float.MaxValue;
                    for (int p = 0; p < region; p++)
                        if (assigned[p]) previousDistance = Mathf.Min(previousDistance, Vector2.Distance(new Vector2(x, z), centres[p]));
                    if (previousDistance < 10500f) continue;

                    float score = Mathf.Abs(x - targetX) * 0.55f + slope * 22f + Mathf.Abs(h - 90f) * 5f;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = new Vector2(x, z);
                    }
                }
                if (bestScore < float.MaxValue)
                {
                    centres[region] = best;
                    assigned[region] = true;
                }
            }

            string[] labels = { "Plaine_Ouest", "Vallee_des_Vergers", "Plateau_des_Vignes",
                "Bassin_Olivier", "Plaine_Est", "Terres_de_l_Est", "Coteaux_Centraux", "Vallee_Orientale" };

            int created = 0;
            for (int a = 0; a < centres.Length; a++)
            {
                if (!assigned[a]) continue;
                Vector2 c = centres[a];
                float elevation = EvaluateElevation(c.x, c.y, worldSizeX, worldSizeZ);
                if (elevation < 18f || c.x < 1800f || c.x > worldSizeX - 1800f ||
                    c.y < 1800f || c.y > worldSizeZ - 1800f) continue;

                GameObject basin = new GameObject("Zone_Agricole_" + labels[a]);
                basin.transform.SetParent(root.transform, false);
                float rotation = (a % 2 == 0 ? -1f : 1f) * (8f + (a % 3) * 5f);
                for (int row = 0; row < 3; row++)
                for (int col = 0; col < 4; col++)
                {
                    float localX = (col - 1.5f) * 1250f;
                    float localZ = (row - 1f) * 1050f;
                    float radians = rotation * Mathf.Deg2Rad;
                    float x = c.x + localX * Mathf.Cos(radians) - localZ * Mathf.Sin(radians);
                    float z = c.y + localX * Mathf.Sin(radians) + localZ * Mathf.Cos(radians);
                    float h = EvaluateElevation(x, z, worldSizeX, worldSizeZ);
                    if (h < 12f || x < 300f || x > worldSizeX - 300f ||
                        z < 300f || z > worldSizeZ - 300f) continue;

                    float ground = GetTerrainSurfaceY(worldRoot, x, z, h);
                    Material parcelMat = a % 3 == 0 ? fieldA : (a % 3 == 1 ? fieldB : vineyard);
                    CreateValcedreBox(basin.transform, "Grande_Parcelle_" + row + "_" + col,
                        new Vector3(x, ground + 0.35f, z), new Vector3(1120f, 0.7f, 900f), parcelMat);
                    created++;

                    // Rows of trees mark orchards and olive groves on selected parcels.
                    if ((a + row + col) % 3 == 0)
                    {
                        for (int tree = 0; tree < 4; tree++)
                        {
                            float tx = x - 360f + tree * 240f;
                            float tz = z + 350f;
                            if (EvaluateElevation(tx, tz, worldSizeX, worldSizeZ) < 10f) continue;
                            CreateBlockoutTree(basin.transform, "Olivier_" + row + "_" + col + "_" + tree,
                                tx, tz, worldSizeX, worldSizeZ, trunk, canopy);
                        }
                    }
                }

                Vector2 farmPoint = c + new Vector2(300f, -250f);
                float farmElevation = EvaluateElevation(farmPoint.x, farmPoint.y, worldSizeX, worldSizeZ);
                if (farmElevation >= 12f)
                {
                    float farmY = GetTerrainSurfaceY(worldRoot, farmPoint.x, farmPoint.y, farmElevation);
                    CreateValcedreBox(basin.transform, "Bastide_Agricole",
                        new Vector3(farmPoint.x, farmY + 15f, farmPoint.y),
                        new Vector3(190f, 30f, 145f), farmStone);
                    CreateValcedreBox(basin.transform, "Toit_Bastide",
                        new Vector3(farmPoint.x, farmY + 32f, farmPoint.y),
                        new Vector3(205f, 4f, 160f), roof);
                }
            }

            Debug.Log("FOB RIVIERA: " + created +
                " large agricultural parcels generated across regional inland farming belts, with vineyards, olive groves and farmsteads.");
        }

    }
}
#endif