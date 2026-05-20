#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace CompactTerrainSystem
{
    [CustomEditor(typeof(TerrainGenerator))]
    public class TerrainEditor : Editor
    {
        private TerrainGenerator generator;
        private bool showAdvancedSettings = false;
        private bool showNoiseSettings = false;
        private bool showBiomeSettings = false;
        
        private void OnEnable()
        {
            generator = (TerrainGenerator)target;
        }
        
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Quick Terrain Generation", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Generate Terrain", GUILayout.Height(30)))
            {
                generator.GenerateTerrain();
            }
            if (GUILayout.Button("Clear Terrain", GUILayout.Height(30)))
            {
                generator.ClearTerrain();
            }
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.Space();
            
            // Quick config creation
            if (generator.config == null)
            {
                EditorGUILayout.HelpBox("No TerrainConfig assigned. Create one below:", MessageType.Info);
                
                if (GUILayout.Button("Create Default Config"))
                {
                    CreateDefaultConfig();
                }
            }
            
            // Advanced settings
            showAdvancedSettings = EditorGUILayout.Foldout(showAdvancedSettings, "Advanced Settings");
            if (showAdvancedSettings)
            {
                EditorGUI.indentLevel++;
                DrawAdvancedSettings();
                EditorGUI.indentLevel--;
            }
            
            // Noise settings
            showNoiseSettings = EditorGUILayout.Foldout(showNoiseSettings, "Noise Settings");
            if (showNoiseSettings)
            {
                EditorGUI.indentLevel++;
                DrawNoiseSettings();
                EditorGUI.indentLevel--;
            }
            
            // Biome settings
            showBiomeSettings = EditorGUILayout.Foldout(showBiomeSettings, "Biome Settings");
            if (showBiomeSettings)
            {
                EditorGUI.indentLevel++;
                DrawBiomeSettings();
                EditorGUI.indentLevel--;
            }
        }
        
        private void DrawAdvancedSettings()
        {
            if (generator.config != null)
            {
                EditorGUILayout.LabelField("Terrain Size", generator.config.terrainSize.ToString());
                EditorGUILayout.LabelField("Terrain Height", generator.config.terrainHeight.ToString());
                EditorGUILayout.LabelField("Seed", generator.config.seed.ToString());
                
                EditorGUILayout.Space();
                
                EditorGUILayout.LabelField("Resolution Settings", EditorStyles.boldLabel);
                generator.config.heightmapResolution = EditorGUILayout.Slider("Heightmap Resolution", generator.config.heightmapResolution, 0.1f, 1f);
                generator.config.splatmapResolution = EditorGUILayout.Slider("Splatmap Resolution", generator.config.splatmapResolution, 0.1f, 1f);
                generator.config.basemapResolution = EditorGUILayout.Slider("Basemap Resolution", generator.config.basemapResolution, 0.001f, 0.1f);
                
                EditorGUILayout.Space();
                
                if (GUILayout.Button("Randomize Seed"))
                {
                    generator.config.seed = (uint)Random.Range(1, 1000000);
                    EditorUtility.SetDirty(generator.config);
                }
            }
        }
        
        private void DrawNoiseSettings()
        {
            if (generator.config != null)
            {
                EditorGUILayout.LabelField("Primary Noise", EditorStyles.boldLabel);
                generator.config.heightFrequency = EditorGUILayout.Slider("Frequency", generator.config.heightFrequency, 0.0001f, 0.01f);
                generator.config.heightAmplitude = EditorGUILayout.Slider("Amplitude", generator.config.heightAmplitude, 0.1f, 2f);
                generator.config.heightOctaves = EditorGUILayout.IntSlider("Octaves", generator.config.heightOctaves, 1, 12);
                generator.config.heightPersistence = EditorGUILayout.Slider("Persistence", generator.config.heightPersistence, 0.1f, 1f);
                generator.config.heightLacunarity = EditorGUILayout.Slider("Lacunarity", generator.config.heightLacunarity, 1f, 4f);
                
                EditorGUILayout.Space();
                
                EditorGUILayout.LabelField("Detail Noise", EditorStyles.boldLabel);
                generator.config.detailFrequency = EditorGUILayout.Slider("Detail Frequency", generator.config.detailFrequency, 0.001f, 0.1f);
                generator.config.detailAmplitude = EditorGUILayout.Slider("Detail Amplitude", generator.config.detailAmplitude, 0.01f, 0.5f);
                generator.config.detailOctaves = EditorGUILayout.IntSlider("Detail Octaves", generator.config.detailOctaves, 1, 8);
            }
        }
        
        private void DrawBiomeSettings()
        {
            if (generator.config != null)
            {
                EditorGUILayout.LabelField("Height Levels", EditorStyles.boldLabel);
                generator.config.waterLevel = EditorGUILayout.Slider("Water Level", generator.config.waterLevel, 0f, 1f);
                generator.config.beachLevel = EditorGUILayout.Slider("Beach Level", generator.config.beachLevel, 0f, 1f);
                generator.config.plainsLevel = EditorGUILayout.Slider("Plains Level", generator.config.plainsLevel, 0f, 1f);
                generator.config.forestLevel = EditorGUILayout.Slider("Forest Level", generator.config.forestLevel, 0f, 1f);
                generator.config.mountainLevel = EditorGUILayout.Slider("Mountain Level", generator.config.mountainLevel, 0f, 1f);
                
                EditorGUILayout.Space();
                
                EditorGUILayout.LabelField("Biome Configuration", EditorStyles.boldLabel);
                
                for (int i = 0; i < generator.config.biomes.Length; i++)
                {
                    var biome = generator.config.biomes[i];
                    
                    EditorGUILayout.BeginVertical("box");
                    EditorGUILayout.LabelField($"Biome {i}: {biome.name}", EditorStyles.boldLabel);
                    
                    biome.name = EditorGUILayout.TextField("Name", biome.name);
                    biome.color = EditorGUILayout.ColorField("Color", biome.color);
                    biome.minHeight = EditorGUILayout.Slider("Min Height", biome.minHeight, 0f, 1f);
                    biome.maxHeight = EditorGUILayout.Slider("Max Height", biome.maxHeight, 0f, 1f);
                    biome.steepnessThreshold = EditorGUILayout.Slider("Steepness Threshold", biome.steepnessThreshold, 0f, 90f);
                    
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space();
                }
                
                if (GUILayout.Button("Reset Biomes"))
                {
                    ResetBiomes();
                }
            }
        }
        
        private void CreateDefaultConfig()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Create Terrain Config",
                "DefaultTerrainConfig",
                "asset",
                "Choose where to save the terrain config"
            );
            
            if (!string.IsNullOrEmpty(path))
            {
                TerrainConfig config = ScriptableObject.CreateInstance<TerrainConfig>();
                
                // Set default values
                config.terrainSize = 1000;
                config.terrainHeight = 500;
                config.heightmapResolution = 0.25f;
                config.splatmapResolution = 0.25f;
                config.basemapResolution = 0.01f;
                config.seed = 12345;
                config.castShadows = true;
                
                // Default biome settings
                config.biomes = new TerrainConfig.BiomeSettings[4]
                {
                    new TerrainConfig.BiomeSettings { name = "Water", color = Color.blue, minHeight = 0f, maxHeight = 0.3f, steepnessThreshold = 45f },
                    new TerrainConfig.BiomeSettings { name = "Sand", color = Color.yellow, minHeight = 0.3f, maxHeight = 0.4f, steepnessThreshold = 45f },
                    new TerrainConfig.BiomeSettings { name = "Grass", color = Color.green, minHeight = 0.4f, maxHeight = 0.7f, steepnessThreshold = 45f },
                    new TerrainConfig.BiomeSettings { name = "Rock", color = Color.gray, minHeight = 0.7f, maxHeight = 1f, steepnessThreshold = 45f }
                };
                
                AssetDatabase.CreateAsset(config, path);
                AssetDatabase.SaveAssets();
                
                generator.config = config;
                EditorUtility.SetDirty(generator);
                
                EditorUtility.DisplayDialog("Config Created", $"Terrain config created at:\n{path}", "OK");
            }
        }
        
        private void ResetBiomes()
        {
            generator.config.biomes = new TerrainConfig.BiomeSettings[4]
            {
                new TerrainConfig.BiomeSettings { name = "Water", color = Color.blue, minHeight = 0f, maxHeight = 0.3f, steepnessThreshold = 45f },
                new TerrainConfig.BiomeSettings { name = "Sand", color = Color.yellow, minHeight = 0.3f, maxHeight = 0.4f, steepnessThreshold = 45f },
                new TerrainConfig.BiomeSettings { name = "Grass", color = Color.green, minHeight = 0.4f, maxHeight = 0.7f, steepnessThreshold = 45f },
                new TerrainConfig.BiomeSettings { name = "Rock", color = Color.gray, minHeight = 0.7f, maxHeight = 1f, steepnessThreshold = 45f }
            };
            
            EditorUtility.SetDirty(generator.config);
        }
        
        // Add context menu items
        [MenuItem("Terrain/Create Terrain Generator")]
        public static void CreateTerrainGenerator()
        {
            GameObject go = new GameObject("Terrain Generator");
            go.AddComponent<TerrainGenerator>();
            
            Selection.activeGameObject = go;
            EditorGUIUtility.PingObject(go);
        }
        
        [MenuItem("Terrain/Create Terrain Config")]
        public static void CreateTerrainConfig()
        {
            string path = EditorUtility.SaveFilePanelInProject(
                "Create Terrain Config",
                "NewTerrainConfig",
                "asset",
                "Choose where to save the terrain config"
            );
            
            if (!string.IsNullOrEmpty(path))
            {
                TerrainConfig config = ScriptableObject.CreateInstance<TerrainConfig>();
                AssetDatabase.CreateAsset(config, path);
                AssetDatabase.SaveAssets();
                
                EditorGUIUtility.PingObject(config);
            }
        }
    }
}
#endif
