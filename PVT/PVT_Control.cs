// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PVT_Control
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PVT
{
	[RequireComponent(typeof(Camera))]
	public class PVT_Control : SingletonComponent<PVT_Control>
	{
		public Terrain terrain;

		public DebugMode debugMode;

		public CacheReset cacheReset;

		public DebugOverlay debugOverlay;

		[NonSerialized]
		private bool initialized;

		[NonSerialized]
		private Param param;

		[NonSerialized]
		private PVT_Runtime runtime;

		[NonSerialized]
		private TerrainTexturing terrainTexturing;

		[NonSerialized]
		private DebugMode prevDebugMode;

		[NonSerialized]
		private Dictionary<string, float> cacheAwareParams;

		[NonSerialized]
		private float scheduledResetCacheTime;

		[NonSerialized]
		private bool scheduledResetCache;

		private static bool isOpenGL;

		public bool Initialized => initialized;

		public Param Param => param;

		public PVT_Runtime Runtime => runtime;

		public TerrainTexturing TerrainTexturing => terrainTexturing;

		public static bool IsOpenGL => isOpenGL;

		protected override void Awake()
		{
			base.Awake();
			isOpenGL = SystemInfo.graphicsDeviceVersion.Contains("OpenGL");
		}

		private void OnEnable()
		{
			if (SingletonComponent<PVT_Control>.Instance == null)
			{
				SingletonComponent<PVT_Control>.Instance = this;
			}
			if (terrain != null)
			{
				if (runtime == null)
				{
					Initialize();
				}
				else
				{
					runtime.enabled = true;
				}
			}
		}

		private void OnDisable()
		{
			if (runtime != null)
			{
				runtime.enabled = false;
			}
		}

		private void OnDestroy()
		{
			using (new TimeWarning("PVTControl Shutdown"))
			{
				Shutdown();
			}
		}

		public void Initialize(Terrain terrain)
		{
			this.terrain = terrain;
			Initialize();
		}

		public void Initialize()
		{
			if (!global::terrain.pvt)
			{
				return;
			}
			terrainTexturing = terrain.GetComponent<TerrainTexturing>();
			if (!(terrainTexturing == null))
			{
				param = terrainTexturing.ParamPVT;
				UnityEngine.Debug.Log("[PVT] Using " + param.memoryEstimateInMB + " MB of " + SystemInfo.graphicsMemorySize + " MB available VRAM.");
				UnityEngine.Debug.Log("[PVT] Selected virtual size: " + param.virtualSize / 1024 + "K_x_" + param.virtualSize / 1024 + "K, tile: " + param.tileSize + "_x_" + param.tileSize + ", cache: " + param.cacheWidth + "_x_" + param.cacheHeight + ", ppf: " + param.pagesPerFrame);
				runtime = base.gameObject.GetComponent<PVT_Runtime>();
				if (runtime != null)
				{
					UnityEngine.Object.DestroyImmediate(runtime);
				}
				runtime = base.gameObject.AddComponent<PVT_Runtime>();
				initialized = true;
			}
		}

		public void Shutdown()
		{
			if (runtime != null)
			{
				UnityEngine.Object.Destroy(runtime);
				runtime = null;
			}
			initialized = false;
		}

		private void ResetCache()
		{
			runtime.Reset();
		}

		private void CheckTriggerCacheReset()
		{
			Material materialTemplate = terrain.materialTemplate;
			if (cacheAwareParams == null)
			{
				string[] array = new string[4]
				{
					"Smoothness",
					"Specularity",
					"Factor",
					"Falloff"
				};
				List<string> list = new List<string>();
				for (int i = 0; i < 8; i++)
				{
					for (int j = 0; j < array.Length; j++)
					{
						list.Add("_Layer" + i + "_" + array[j]);
					}
				}
				cacheAwareParams = new Dictionary<string, float>();
				foreach (string item in list)
				{
					cacheAwareParams.Add(item, materialTemplate.GetFloat(item));
				}
			}
			foreach (KeyValuePair<string, float> cacheAwareParam in cacheAwareParams)
			{
				float @float = materialTemplate.GetFloat(cacheAwareParam.Key);
				if (cacheAwareParam.Value != @float)
				{
					UnityEngine.Debug.Log("[PVT] Detected terrain PVT material change, scheduling cache reset.");
					cacheAwareParams[cacheAwareParam.Key] = @float;
					scheduledResetCacheTime = Time.realtimeSinceStartup + cacheReset.autoResetInterval;
					scheduledResetCache = true;
					break;
				}
			}
			if (scheduledResetCache && Time.realtimeSinceStartup >= scheduledResetCacheTime)
			{
				UnityEngine.Debug.Log("[PVT] Performing auto cache reset.");
				ResetCache();
				scheduledResetCache = false;
			}
		}

		private void Update()
		{
			if (!terrain)
			{
				return;
			}
			if (!global::terrain.pvt)
			{
				if (runtime != null)
				{
					Shutdown();
				}
				return;
			}
			if (runtime == null)
			{
				Initialize();
			}
			if (runtime.enabled && runtime.LostData())
			{
				runtime.enabled = false;
				runtime.enabled = true;
			}
		}

		private void OnGUI()
		{
			if (!(runtime == null) && runtime.enabled && !(Camera.current == null))
			{
				if (debugOverlay.showPrePass && runtime.prePass != null)
				{
					runtime.prePass.DebugRender(debugOverlay.showPrePassSize);
				}
				if (debugOverlay.showTable && runtime.table != null)
				{
					runtime.table.DebugRender(debugOverlay.showTableSize);
				}
				if (debugOverlay.showCache && runtime.cache != null)
				{
					runtime.cache.DebugRender(debugOverlay.showCacheSize);
				}
			}
		}
	}
}
