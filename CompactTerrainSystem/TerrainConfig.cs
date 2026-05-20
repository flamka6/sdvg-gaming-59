using System;
using UnityEngine;

namespace CompactTerrainSystem
{
    [CreateAssetMenu(fileName = "TerrainConfig", menuName = "Terrain/Terrain Config")]
    public class TerrainConfig : ScriptableObject
    {
        [Header("Terrain Settings")]
        public int terrainSize = 1000;
        public int terrainHeight = 500;
        public float heightmapResolution = 0.25f;
        public float splatmapResolution = 0.25f;
        public float basemapResolution = 0.01f;
        
        [Header("Generation Parameters")]
        public uint seed = 12345;
        public bool castShadows = true;
        
        [Header("Height Layers")]
        [Range(0f, 1f)] public float waterLevel = 0.3f;
        [Range(0f, 1f)] public float beachLevel = 0.35f;
        [Range(0f, 1f)] public float plainsLevel = 0.45f;
        [Range(0f, 1f)] public float forestLevel = 0.6f;
        [Range(0f, 1f)] public float mountainLevel = 0.8f;
        
        [Header("Noise Settings")]
        public float heightFrequency = 0.001f;
        public float heightAmplitude = 1f;
        public int heightOctaves = 6;
        public float heightPersistence = 0.5f;
        public float heightLacunarity = 2f;
        
        [Header("Detail Noise")]
        public float detailFrequency = 0.01f;
        public float detailAmplitude = 0.1f;
        public int detailOctaves = 4;
        
        [Header("Materials")]
        public Material terrainMaterial;
        public PhysicMaterial groundPhysicsMaterial;
        
        [Header("Textures")]
        public Texture2D[] splatTextures;
        public Vector2[] splatTextureSiling = new Vector2[4] { new Vector2(5, 5), new Vector2(5, 5), new Vector2(5, 5), new Vector2(5, 5) };
        public Texture2D[] normalMaps;
        
        [Serializable]
        public class BiomeSettings
        {
            public string name;
            public Color color = Color.white;
            public float minHeight;
            public float maxHeight;
            public float steepnessThreshold = 45f;
        }
        
        public BiomeSettings[] biomes = new BiomeSettings[4]
        {
            new BiomeSettings { name = "Water", color = Color.blue, minHeight = 0f, maxHeight = 0.3f },
            new BiomeSettings { name = "Sand", color = Color.yellow, minHeight = 0.3f, maxHeight = 0.4f },
            new BiomeSettings { name = "Grass", color = Color.green, minHeight = 0.4f, maxHeight = 0.7f },
            new BiomeSettings { name = "Rock", color = Color.gray, minHeight = 0.7f, maxHeight = 1f }
        };
    }
}
