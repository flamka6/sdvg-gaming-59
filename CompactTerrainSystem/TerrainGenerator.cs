using UnityEngine;

namespace CompactTerrainSystem
{
    public class TerrainGenerator : MonoBehaviour
    {
        [Header("Configuration")]
        public TerrainConfig config;
        
        [Header("Debug")]
        public bool generateOnStart = true;
        public bool showDebugInfo = true;
        
        private TerrainData terrainData;
        public Terrain terrain;
        
        void Start()
        {
            if (generateOnStart)
            {
                GenerateTerrain();
            }
        }
        
        [ContextMenu("Generate Terrain")]
        public void GenerateTerrain()
        {
            if (config == null)
            {
                Debug.LogError("TerrainConfig is not assigned!");
                return;
            }
            
            Debug.Log($"Generating terrain {config.terrainSize}x{config.terrainSize} with seed {config.seed}");
            
            // Create terrain data
            CreateTerrainData();
            
            // Generate heightmap
            GenerateHeightmap();
            
            // Generate splatmap
            GenerateSplatmap();
            
            // Create terrain object
            CreateTerrainObject();
            
            if (showDebugInfo)
            {
                Debug.Log("Terrain generation completed!");
            }
        }
        
        private void CreateTerrainData()
        {
            terrainData = new TerrainData();
            
            // Set resolutions
            int heightmapRes = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(config.terrainSize * config.heightmapResolution)) + 1;
            int splatmapRes = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(config.terrainSize * config.splatmapResolution));
            int basemapRes = Mathf.ClosestPowerOfTwo(Mathf.RoundToInt(config.terrainSize * config.basemapResolution));
            
            terrainData.heightmapResolution = heightmapRes;
            terrainData.alphamapResolution = splatmapRes;
            terrainData.baseMapResolution = basemapRes;
            terrainData.size = new Vector3(config.terrainSize, config.terrainHeight, config.terrainSize);
        }
        
        private void GenerateHeightmap()
        {
            int width = terrainData.heightmapResolution;
            int height = terrainData.heightmapResolution;
            
            float[,] heights = new float[width, height];
            
            // Generate noise-based heightmap
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float nx = (float)x / width;
                    float ny = (float)y / height;
                    
                    // Multi-octave noise
                    float heightValue = 0f;
                    float amplitude = config.heightAmplitude;
                    float frequency = config.heightFrequency;
                    
                    for (int i = 0; i < config.heightOctaves; i++)
                    {
                        float sampleX = nx * frequency + config.seed;
                        float sampleY = ny * frequency + config.seed;
                        
                        heightValue += Mathf.PerlinNoise(sampleX, sampleY) * amplitude;
                        amplitude *= config.heightPersistence;
                        frequency *= config.heightLacunarity;
                    }
                    
                    // Add detail noise
                    float detailX = nx * config.detailFrequency + config.seed * 2;
                    float detailY = ny * config.detailFrequency + config.seed * 2;
                    float detail = 0f;
                    float detailAmp = config.detailAmplitude;
                    
                    for (int i = 0; i < config.detailOctaves; i++)
                    {
                        detail += Mathf.PerlinNoise(detailX, detailY) * detailAmp;
                        detailAmp *= 0.5f;
                        detailX *= 2f;
                        detailY *= 2f;
                    }
                    
                    heightValue += detail;
                    
                    // Apply falloff at edges
                    float edgeDistance = Mathf.Min(nx, ny, 1f - nx, 1f - ny);
                    float falloff = Mathf.SmoothStep(0f, 0.3f, edgeDistance);
                    heightValue *= falloff;
                    
                    heights[x, y] = Mathf.Clamp01(heightValue);
                }
            }
            
            terrainData.SetHeights(0, 0, heights);
        }
        
        private void GenerateSplatmap()
        {
            int width = terrainData.alphamapResolution;
            int height = terrainData.alphamapResolution;
            int numLayers = config.splatTextures.Length;
            
            float[,,] splatmapData = new float[height, width, numLayers];
            
            // Get heightmap for slope calculation
            float[,] heights = terrainData.GetHeights(0, 0, terrainData.heightmapResolution, terrainData.heightmapResolution);
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Get normalized coordinates
                    float nx = (float)x / width;
                    float ny = (float)y / height;
                    
                    // Get height at this position
                    float heightValue = GetInterpolatedHeight(heights, nx, ny);
                    
                    // Calculate slope
                    float slope = CalculateSlope(heights, nx, ny);
                    
                    // Determine texture weights based on height and slope
                    for (int layer = 0; layer < numLayers; layer++)
                    {
                        float weight = 0f;
                        
                        if (layer < config.biomes.Length)
                        {
                            var biome = config.biomes[layer];
                            
                            if (heightValue >= biome.minHeight && heightValue <= biome.maxHeight)
                            {
                                weight = 1f;
                                
                                // Reduce weight on steep slopes for grass/sand
                                if (slope > biome.steepnessThreshold && (biome.name.Contains("Grass") || biome.name.Contains("Sand")))
                                {
                                    weight *= Mathf.InverseLerp(biome.steepnessThreshold, biome.steepnessThreshold + 20f, slope);
                                }
                                
                                // Blend with adjacent biomes
                                if (layer > 0)
                                {
                                    float prevBlend = Mathf.InverseLerp(config.biomes[layer - 1].maxHeight, biome.minHeight, heightValue);
                                    weight *= prevBlend;
                                }
                                if (layer < numLayers - 1)
                                {
                                    float nextBlend = Mathf.InverseLerp(biome.maxHeight, config.biomes[layer + 1].minHeight, heightValue);
                                    weight *= (1f - nextBlend);
                                }
                            }
                        }
                        
                        splatmapData[y, x, layer] = weight;
                    }
                    
                    // Normalize weights
                    float totalWeight = 0f;
                    for (int layer = 0; layer < numLayers; layer++)
                    {
                        totalWeight += splatmapData[y, x, layer];
                    }
                    
                    if (totalWeight > 0f)
                    {
                        for (int layer = 0; layer < numLayers; layer++)
                        {
                            splatmapData[y, x, layer] /= totalWeight;
                        }
                    }
                    else
                    {
                        // Default to first layer if no weights
                        splatmapData[y, x, 0] = 1f;
                    }
                }
            }
            
            terrainData.SetAlphamaps(0, 0, splatmapData);
        }
        
        private float GetInterpolatedHeight(float[,] heights, float nx, float ny)
        {
            int width = heights.GetLength(0);
            int height = heights.GetLength(1);
            
            float x = nx * (width - 1);
            float y = ny * (height - 1);
            
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            int x1 = Mathf.Min(x0 + 1, width - 1);
            int y1 = Mathf.Min(y0 + 1, height - 1);
            
            float fx = x - x0;
            float fy = y - y0;
            
            float h00 = heights[y0, x0];
            float h10 = heights[y0, x1];
            float h01 = heights[y1, x0];
            float h11 = heights[y1, x1];
            
            float h0 = Mathf.Lerp(h00, h10, fx);
            float h1 = Mathf.Lerp(h01, h11, fx);
            
            return Mathf.Lerp(h0, h1, fy);
        }
        
        private float CalculateSlope(float[,] heights, float nx, float ny)
        {
            float delta = 0.01f;
            
            float h = GetInterpolatedHeight(heights, nx, ny);
            float hx = GetInterpolatedHeight(heights, nx + delta, ny);
            float hy = GetInterpolatedHeight(heights, nx, ny + delta);
            
            float dx = (hx - h) / (delta * config.terrainSize);
            float dy = (hy - h) / (delta * config.terrainSize);
            
            return Mathf.Atan(Mathf.Sqrt(dx * dx + dy * dy)) * Mathf.Rad2Deg;
        }
        
        private void CreateTerrainObject()
        {
            // Remove existing terrain if any
            if (terrain != null)
            {
                DestroyImmediate(terrain.gameObject);
            }
            
            // Create terrain
            terrain = Terrain.CreateTerrainGameObject(terrainData).GetComponent<Terrain>();
            
            // Position terrain
            terrain.transform.position = new Vector3(-config.terrainSize * 0.5f, 0f, -config.terrainSize * 0.5f);
            
            // Configure terrain
            terrain.castShadows = config.castShadows;
            terrain.materialType = Terrain.MaterialType.Custom;
            terrain.materialTemplate = config.terrainMaterial;
            
            // Set up splat prototypes
            if (config.splatTextures != null && config.splatTextures.Length > 0)
            {
                SplatPrototype[] splatPrototypes = new SplatPrototype[config.splatTextures.Length];
                
                for (int i = 0; i < config.splatTextures.Length; i++)
                {
                    splatPrototypes[i] = new SplatPrototype
                    {
                        texture = config.splatTextures[i],
                        normalMap = (config.normalMaps != null && i < config.normalMaps.Length) ? config.normalMaps[i] : null,
                        tileSize = config.splatTextureSiling[Mathf.Min(i, config.splatTextureSiling.Length - 1)],
                        metallic = 0f,
                        smoothness = 0.5f
                    };
                }
                
                terrainData.splatPrototypes = splatPrototypes;
            }
            
            // Set physics material
            TerrainCollider collider = terrain.GetComponent<TerrainCollider>();
            if (collider != null && config.groundPhysicsMaterial != null)
            {
                collider.sharedMaterial = config.groundPhysicsMaterial;
            }
        }
        
        [ContextMenu("Clear Terrain")]
        public void ClearTerrain()
        {
            if (terrain != null)
            {
                DestroyImmediate(terrain.gameObject);
                terrain = null;
                terrainData = null;
            }
        }
        
        void OnDrawGizmos()
        {
            if (showDebugInfo && config != null)
            {
                // Draw terrain bounds
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(transform.position, new Vector3(config.terrainSize, config.terrainHeight, config.terrainSize));
            }
        }
    }
}
