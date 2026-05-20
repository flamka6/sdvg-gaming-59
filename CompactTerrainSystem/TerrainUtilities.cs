using UnityEngine;

namespace CompactTerrainSystem
{
    public static class TerrainUtilities
    {
        /// <summary>
        /// Gets terrain height at world position
        /// </summary>
        public static float GetTerrainHeight(Terrain terrain, Vector3 worldPosition)
        {
            if (terrain == null) return 0f;
            
            Vector3 localPos = worldPosition - terrain.transform.position;
            Vector3 normalizedPos = new Vector3(
                localPos.x / terrain.terrainData.size.x,
                localPos.y / terrain.terrainData.size.y,
                localPos.z / terrain.terrainData.size.z
            );
            
            return terrain.terrainData.GetInterpolatedHeight(normalizedPos.x, normalizedPos.z);
        }
        
        /// <summary>
        /// Gets terrain normal at world position
        /// </summary>
        public static Vector3 GetTerrainNormal(Terrain terrain, Vector3 worldPosition)
        {
            if (terrain == null) return Vector3.up;
            
            Vector3 localPos = worldPosition - terrain.transform.position;
            Vector3 normalizedPos = new Vector3(
                localPos.x / terrain.terrainData.size.x,
                localPos.y / terrain.terrainData.size.y,
                localPos.z / terrain.terrainData.size.z
            );
            
            int x = Mathf.FloorToInt(normalizedPos.x * terrain.terrainData.heightmapResolution);
            int y = Mathf.FloorToInt(normalizedPos.z * terrain.terrainData.heightmapResolution);
            
            return terrain.terrainData.GetInterpolatedNormal(x, y);
        }
        
        /// <summary>
        /// Gets steepness at world position in degrees
        /// </summary>
        public static float GetTerrainSteepness(Terrain terrain, Vector3 worldPosition)
        {
            if (terrain == null) return 0f;
            
            Vector3 localPos = worldPosition - terrain.transform.position;
            Vector3 normalizedPos = new Vector3(
                localPos.x / terrain.terrainData.size.x,
                localPos.y / terrain.terrainData.size.y,
                localPos.z / terrain.terrainData.size.z
            );
            
            int x = Mathf.FloorToInt(normalizedPos.x * terrain.terrainData.heightmapResolution);
            int y = Mathf.FloorToInt(normalizedPos.z * terrain.terrainData.heightmapResolution);
            
            return terrain.terrainData.GetSteepness(x, y);
        }
        
        /// <summary>
        /// Gets splatmap weights at world position
        /// </summary>
        public static float[] GetSplatWeights(Terrain terrain, Vector3 worldPosition)
        {
            if (terrain == null) return new float[0];
            
            Vector3 localPos = worldPosition - terrain.transform.position;
            Vector3 normalizedPos = new Vector3(
                localPos.x / terrain.terrainData.size.x,
                localPos.y / terrain.terrainData.size.y,
                localPos.z / terrain.terrainData.size.z
            );
            
            int x = Mathf.FloorToInt(normalizedPos.x * terrain.terrainData.alphamapResolution);
            int y = Mathf.FloorToInt(normalizedPos.z * terrain.terrainData.alphamapResolution);
            
            int numLayers = terrain.terrainData.alphamapLayers;
            float[,,] splatmapData = terrain.terrainData.GetAlphamaps(x, y, 1, 1);
            
            float[] weights = new float[numLayers];
            for (int i = 0; i < numLayers; i++)
            {
                weights[i] = splatmapData[0, 0, i];
            }
            
            return weights;
        }
        
        /// <summary>
        /// Raycasts against terrain
        /// </summary>
        public static bool TerrainRaycast(Terrain terrain, Ray ray, out RaycastHit hit, float maxDistance = Mathf.Infinity)
        {
            if (terrain == null)
            {
                hit = new RaycastHit();
                return false;
            }
            
            return terrain.GetComponent<Collider>().Raycast(ray, out hit, maxDistance);
        }
        
        /// <summary>
        /// Flattens terrain area
        /// </summary>
        public static void FlattenTerrain(Terrain terrain, Vector3 worldPosition, float radius, float targetHeight)
        {
            if (terrain == null) return;
            
            TerrainData data = terrain.terrainData;
            Vector3 terrainPos = terrain.transform.position;
            
            int heightmapWidth = data.heightmapResolution;
            int heightmapHeight = data.heightmapResolution;
            
            float[,] heights = data.GetHeights(0, 0, heightmapWidth, heightmapHeight);
            
            for (int x = 0; x < heightmapWidth; x++)
            {
                for (int y = 0; y < heightmapHeight; y++)
                {
                    Vector3 worldPos = new Vector3(
                        terrainPos.x + (float)x / (heightmapWidth - 1) * data.size.x,
                        0f,
                        terrainPos.z + (float)y / (heightmapHeight - 1) * data.size.z
                    );
                    
                    float distance = Vector3.Distance(worldPos, worldPosition);
                    if (distance <= radius)
                    {
                        float falloff = 1f - (distance / radius);
                        heights[y, x] = Mathf.Lerp(heights[y, x], targetHeight, falloff);
                    }
                }
            }
            
            data.SetHeights(0, 0, heights);
        }
        
        /// <summary>
        /// Paints terrain splatmap
        /// </summary>
        public static void PaintTerrain(Terrain terrain, Vector3 worldPosition, float radius, int textureIndex, float strength = 1f)
        {
            if (terrain == null || textureIndex >= terrain.terrainData.alphamapLayers) return;
            
            TerrainData data = terrain.terrainData;
            Vector3 terrainPos = terrain.transform.position;
            
            int splatmapWidth = data.alphamapResolution;
            int splatmapHeight = data.alphamapResolution;
            
            float[,,] splatmapData = data.GetAlphamaps(0, 0, splatmapWidth, splatmapHeight);
            
            for (int x = 0; x < splatmapWidth; x++)
            {
                for (int y = 0; y < splatmapHeight; y++)
                {
                    Vector3 worldPos = new Vector3(
                        terrainPos.x + (float)x / (splatmapWidth - 1) * data.size.x,
                        0f,
                        terrainPos.z + (float)y / (splatmapHeight - 1) * data.size.z
                    );
                    
                    float distance = Vector3.Distance(worldPos, worldPosition);
                    if (distance <= radius)
                    {
                        float falloff = 1f - (distance / radius);
                        
                        // Clear other layers and set target layer
                        for (int layer = 0; layer < data.alphamapLayers; layer++)
                        {
                            if (layer == textureIndex)
                            {
                                splatmapData[y, x, layer] = Mathf.Lerp(splatmapData[y, x, layer], 1f, falloff * strength);
                            }
                            else
                            {
                                splatmapData[y, x, layer] = Mathf.Lerp(splatmapData[y, x, layer], 0f, falloff * strength);
                            }
                        }
                    }
                }
            }
            
            data.SetAlphamaps(0, 0, splatmapData);
        }
    }
}
