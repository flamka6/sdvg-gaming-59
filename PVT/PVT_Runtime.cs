// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PVT_Runtime
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PVT
{
	[RequireComponent(typeof(Camera))]
	public class PVT_Runtime : MonoBehaviour
	{
		private struct ResourceTrace
		{
			public string label;

			public long startAlloc;

			public float startTime;

			public ResourceTrace(string label, long startAlloc, float startTime)
			{
				this.label = label;
				this.startAlloc = startAlloc;
				this.startTime = startTime;
			}
		}

		public bool enable = true;

		public Param param;

		public Table table;

		public Cache cache;

		public PrePass prePass;

		public float lodBias;

		public Texture2D mipLookup;

		private bool initialized;

		private bool preload;

		private static Stack<ResourceTrace> resourceTraces = new Stack<ResourceTrace>();

		public static void PushResourceTrace(string label)
		{
			GC.Collect(0);
			resourceTraces.Push(new ResourceTrace(label, GC.GetTotalMemory(forceFullCollection: false), Time.realtimeSinceStartup));
		}

		public static void PopResourceTrace()
		{
			GC.Collect(0);
			long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
			ResourceTrace resourceTrace = resourceTraces.Pop();
			UnityEngine.Debug.Log(resourceTrace.label + " took " + (totalMemory - resourceTrace.startAlloc) / 1024 / 1024 + " MB and " + (Time.realtimeSinceStartup - resourceTrace.startTime) + " ms");
		}

		private void OnEnable()
		{
			PushResourceTrace("[PVT] Initialization");
			param = SingletonComponent<PVT_Control>.Instance.Param;
			lodBias = 0f;
			table = new Table();
			table.Initialize(this);
			cache = new Cache();
			cache.Initialize(this);
			prePass = new PrePass();
			if (!prePass.Initialize(this))
			{
				terrain.pvt = false;
				return;
			}
			CreateMipLookup();
			Shader.SetGlobalTexture("PVT_MipLookup", mipLookup);
			UpdateStaticProperties();
			UpdateDynamicProperties();
			initialized = true;
			preload = true;
			Shader.EnableKeyword("_TERRAIN_PVT");
			PopResourceTrace();
		}

		private void OnDisable()
		{
			Shader.DisableKeyword("_TERRAIN_PVT");
			if (mipLookup != null)
			{
				UnityEngine.Object.DestroyImmediate(mipLookup);
				mipLookup = null;
			}
			if (prePass != null)
			{
				prePass.Destroy();
			}
			if (table != null)
			{
				table.Destroy();
			}
			if (cache != null)
			{
				cache.Destroy();
			}
			initialized = false;
		}

		private void CreateMipLookup()
		{
			mipLookup = new Texture2D(2048, 1, TextureFormat.Alpha8, mipChain: true, linear: true);
			mipLookup.name = "PVT-MipLookup";
			mipLookup.wrapMode = TextureWrapMode.Repeat;
			mipLookup.anisoLevel = 8;
			mipLookup.filterMode = FilterMode.Trilinear;
			byte b = 0;
			int num = 2048;
			while (num >= 1)
			{
				Color32 color = default(Color32);
				color.r = (color.g = (color.b = (color.a = b)));
				Color32[] array = new Color32[num];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = color;
				}
				mipLookup.SetPixels32(array, b);
				num /= 2;
				b = (byte)(b + 1);
			}
			mipLookup.Apply(updateMipmaps: false);
		}

		private void UpdateImmediate()
		{
			if (prePass.Render.CriticalError != null)
			{
				UnityEngine.Debug.LogError("[PVT] Critical error occurred in PrePassRender. Shutting down PVT.\n" + prePass.Render.CriticalError);
				terrain.pvt = false;
				return;
			}
			int pagesPerFrame = param.pagesPerFrame;
			int num = pagesPerFrame;
			int num2 = prePass.GenerateRequests(preload);
			int requestCount = (!preload) ? ((num2 <= num) ? num2 : num) : num2;
			cache.ProcessRequests(prePass.Requests, requestCount);
			table.Update();
			preload = false;
		}

		private void UpdateStaticProperties()
		{
			float num = 1f / (float)param.pageSize;
			float num2 = (float)param.cacheWidth * num;
			float num3 = (float)param.cacheHeight * num;
			float num4 = 1f / (float)param.tileSize;
			float num5 = (float)param.tileSize * num;
			float num6 = (float)param.borderSize * num;
			float z = (float)param.pageSize * num4;
			float num7 = 1f / num2;
			float num8 = 1f / num3;
			float x = num5 * num7;
			float y = num5 * num8;
			int num9 = 2048;
			int num10 = 2048;
			Vector2 vector = new Vector2((float)num9 / (float)param.virtualSize, (float)num10 / (float)param.virtualSize);
			float z2 = (float)prePass.width / (float)prePass.referenceWidth;
			float num11 = (float)prePass.height / (float)prePass.referenceHeight;
			Shader.SetGlobalVector("PVT_PageInfo", new Vector4(num5 * 0.5f, num6 * 0.5f, z, num6));
			Shader.SetGlobalVector("PVT_PackedInfo0", new Vector4(param.tableSize, param.virtualSize, vector.x, vector.y));
			Shader.SetGlobalVector("PVT_PackedInfo1", new Vector4(x, y, num7, num8));
			Shader.SetGlobalVector("PVT_PackedInfo2", new Vector4(0.5f * num7, 0.5f * num8, 0f, 0f));
			Shader.SetGlobalVector("PVT_LodLookup", new Vector4(1f, num10, z2, num11 * (float)num10));
		}

		private void UpdateDynamicProperties()
		{
			Shader.SetGlobalVector("PVT_LodInfo", new Vector4(param.anisoLevel, param.anisoLog2, param.mipCount - 1, lodBias));
			if (!enable && Shader.IsKeywordEnabled("_TERRAIN_PVT"))
			{
				Shader.DisableKeyword("_TERRAIN_PVT");
			}
			else if (enable && !Shader.IsKeywordEnabled("_TERRAIN_PVT"))
			{
				Shader.EnableKeyword("_TERRAIN_PVT");
			}
		}

		public void Reset()
		{
			cache.Clear();
			table.Clear();
		}

		public bool LostData()
		{
			return cache.LostData() || table.LostData();
		}

		private void OnPreRender()
		{
			if (initialized && !(Camera.current == null))
			{
				prePass.UpdateProperties();
				cache.UpdateProperties();
				UpdateDynamicProperties();
				UpdateImmediate();
			}
		}
	}
}
