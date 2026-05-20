using UnityEngine;

namespace CompactTerrainSystem
{
    /// <summary>
    /// Пример использования системы генерации террейна
    /// </summary>
    public class ExampleUsage : MonoBehaviour
    {
        [Header("References")]
        public TerrainGenerator terrainGenerator;
        public TerrainConfig terrainConfig;
        
        [Header("Runtime Generation")]
        public bool generateOnStart = true;
        public int terrainSize = 1000;
        public uint randomSeed = 0;
        
        void Start()
        {
            if (generateOnStart)
            {
                GenerateRandomTerrain();
            }
        }
        
        [ContextMenu("Generate Random Terrain")]
        public void GenerateRandomTerrain()
        {
            if (terrainGenerator == null)
            {
                Debug.LogError("TerrainGenerator not assigned!");
                return;
            }
            
            // Создаем конфигурацию программно
            if (terrainConfig == null)
            {
                terrainConfig = ScriptableObject.CreateInstance<TerrainConfig>();
            }
            
            // Настраиваем параметры
            terrainConfig.terrainSize = terrainSize;
            terrainConfig.terrainHeight = 500;
            terrainConfig.seed = (randomSeed == 0) ? (uint)Random.Range(1, 1000000) : randomSeed;
            
            // Настраиваем шум
            terrainConfig.heightFrequency = 0.001f;
            terrainConfig.heightAmplitude = 1f;
            terrainConfig.heightOctaves = 6;
            terrainConfig.heightPersistence = 0.5f;
            terrainConfig.heightLacunarity = 2f;
            
            // Настраиваем биомы
            SetupBiomes();
            
            // Применяем конфигурацию
            terrainGenerator.config = terrainConfig;
            
            // Генерируем террейн
            terrainGenerator.GenerateTerrain();
            
            Debug.Log($"Generated terrain with seed: {terrainConfig.seed}");
        }
        
        private void SetupBiomes()
        {
            terrainConfig.biomes = new TerrainConfig.BiomeSettings[4]
            {
                new TerrainConfig.BiomeSettings { 
                    name = "Water", 
                    color = Color.blue, 
                    minHeight = 0f, 
                    maxHeight = 0.3f,
                    steepnessThreshold = 45f 
                },
                new TerrainConfig.BiomeSettings { 
                    name = "Sand", 
                    color = Color.yellow, 
                    minHeight = 0.3f, 
                    maxHeight = 0.4f,
                    steepnessThreshold = 45f 
                },
                new TerrainConfig.BiomeSettings { 
                    name = "Grass", 
                    color = Color.green, 
                    minHeight = 0.4f, 
                    maxHeight = 0.7f,
                    steepnessThreshold = 45f 
                },
                new TerrainConfig.BiomeSettings { 
                    name = "Rock", 
                    color = Color.gray, 
                    minHeight = 0.7f, 
                    maxHeight = 1f,
                    steepnessThreshold = 45f 
                }
            };
        }
        
        [ContextMenu("Test Terrain Utilities")]
        public void TestTerrainUtilities()
        {
            if (terrainGenerator == null || terrainGenerator.terrain == null)
            {
                Debug.LogError("No terrain generated!");
                return;
            }
            
            Terrain terrain = terrainGenerator.terrain;
            Vector3 testPosition = transform.position;
            
            // Тестируем утилиты
            float height = TerrainUtilities.GetTerrainHeight(terrain, testPosition);
            Vector3 normal = TerrainUtilities.GetTerrainNormal(terrain, testPosition);
            float steepness = TerrainUtilities.GetTerrainSteepness(terrain, testPosition);
            float[] weights = TerrainUtilities.GetSplatWeights(terrain, testPosition);
            
            Debug.Log($"Terrain Info at {testPosition}:");
            Debug.Log($"  Height: {height}");
            Debug.Log($"  Normal: {normal}");
            Debug.Log($"  Steepness: {steepness}°");
            Debug.Log($"  Splat Weights: [{string.Join(", ", weights)}]");
            
            // Тестируем raycast
            Ray ray = new Ray(testPosition + Vector3.up * 100f, Vector3.down);
            if (TerrainUtilities.TerrainRaycast(terrain, ray, out RaycastHit hit))
            {
                Debug.Log($"Raycast hit at: {hit.point}");
            }
        }
        
        [ContextMenu("Flatten Area")]
        public void FlattenArea()
        {
            if (terrainGenerator == null || terrainGenerator.terrain == null)
            {
                Debug.LogError("No terrain generated!");
                return;
            }
            
            Vector3 center = transform.position;
            float radius = 50f;
            float targetHeight = 0.5f;
            
            TerrainUtilities.FlattenTerrain(terrainGenerator.terrain, center, radius, targetHeight);
            Debug.Log($"Flattened terrain at {center} with radius {radius}");
        }
        
        [ContextMenu("Paint Texture")]
        public void PaintTexture()
        {
            if (terrainGenerator == null || terrainGenerator.terrain == null)
            {
                Debug.LogError("No terrain generated!");
                return;
            }
            
            Vector3 center = transform.position;
            float radius = 30f;
            int textureIndex = 2; // Grass texture
            
            TerrainUtilities.PaintTerrain(terrainGenerator.terrain, center, radius, textureIndex, 0.5f);
            Debug.Log($"Painted texture {textureIndex} at {center} with radius {radius}");
        }
        
        void OnDrawGizmos()
        {
            // Рисуем область для тестирования
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, 50f);
            
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 30f);
        }
    }
}
