// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PrePassRender
using System;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace PVT
{
	public class PrePassRender
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct PrePassRenderParams
		{
			public int virtualSize;

			public int tableSize;

			public int width;

			public int height;

			public int mipCount;

			public int maxPageRefs;

			public float anisoLog2;

			public int screenWidth;

			public int screenHeight;

			public int terrainHeightMapSize;

			public Vector3 terrainPosition;

			public Vector3 terrainSize;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 2)]
		private struct PackedNormal
		{
			public byte x;

			public byte y;

			public byte z;
		}

		private PrePass prePass;

		private Color32[] pixelColors;

		private PrePassHashEntry[] hashEntries;

		private ushort[] pageRefs;

		private ushort pageRefCount;

		private Matrix4x4 invViewProjMatrix;

		private float farClipPlane;

		private float lodBias;

		private IntPtr nativeInst = IntPtr.Zero;

		private Exception criticalError;

		private ManualResetEvent asyncRenderFrameEndSignal;

		private AutoResetEvent asyncRenderFrameLoopSignal;

		private Thread asyncRenderFrameThread;

		public Color32[] PixelColors => pixelColors;

		public PrePassHashEntry[] HashEntries => hashEntries;

		public ushort[] PageRefs => pageRefs;

		public ushort PageRefCount => pageRefCount;

		public Exception CriticalError => criticalError;

		[DllImport("RustNative", EntryPoint = "PVT_PrePassRender_Create")]
		private static extern IntPtr NativeCreate(ref PrePassRenderParams config, ref ushort terrainHeightMap, ref PackedNormal terrainNormalMap);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassRender_Destroy")]
		private static extern void NativeDestroy(IntPtr inst);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassRender_RenderFrame")]
		private static extern int NativeRenderFrame(IntPtr inst, ref Matrix4x4 invViewProjMatrix, float farClipPlane, float lodBias);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassRender_TriggerAsyncRenderFrame")]
		private static extern int NativeTriggerAsyncRenderFrame(IntPtr inst, ref Matrix4x4 invViewProjMatrix, float farClipPlane, float lodBias);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassRender_FetchResults")]
		private static extern int NativeFetchResults(IntPtr inst, ref PrePassHashEntry hashEntries, ref ushort pageRefs, ref Color32 resultValues);

		public bool Initialize(PrePass prePass)
		{
			this.prePass = prePass;
			nativeInst = IntPtr.Zero;
			criticalError = null;
			try
			{
				if (TerrainMeta.HeightMap == null)
				{
					throw new Exception("TerrainMeta not yet initialized.");
				}
				Terrain terrain = SingletonComponent<PVT_Control>.Instance.TerrainTexturing.terrain;
				TerrainData terrainData = terrain.terrainData;
				pixelColors = new Color32[prePass.pixelCount];
				pageRefs = new ushort[prePass.maxPageRefs];
				hashEntries = new PrePassHashEntry[prePass.maxPageRefs];
				for (int i = 0; i < prePass.pixelCount; i++)
				{
					pixelColors[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				}
				int heightMapSize = TerrainMeta.HeightMap.res;
				ushort[] packedHeightMap = new ushort[heightMapSize * heightMapSize];
				PackedNormal[] packedNormalMap = new PackedNormal[heightMapSize * heightMapSize];
				Parallel.For(0, heightMapSize, Environment.ProcessorCount * 2, delegate(int z)
				{
					int num = z * heightMapSize;
					int num2 = 0;
					while (num2 < heightMapSize)
					{
						float height = TerrainMeta.HeightMap.GetHeight01(num2, z);
						packedHeightMap[num] = (ushort)(height * 65535f);
						Vector3 normal = TerrainMeta.HeightMap.GetNormal(num2, z);
						packedNormalMap[num].x = (byte)((normal.x * 0.5f + 0.5f) * 255f);
						packedNormalMap[num].y = (byte)((normal.y * 0.5f + 0.5f) * 255f);
						packedNormalMap[num].z = (byte)((normal.z * 0.5f + 0.5f) * 255f);
						num2++;
						num++;
					}
				});
				PrePassRenderParams config = default(PrePassRenderParams);
				config.virtualSize = prePass.Runtime.param.virtualSize;
				config.tableSize = prePass.Runtime.param.tableSize;
				config.width = prePass.width;
				config.height = prePass.height;
				config.maxPageRefs = (ushort)Mathf.NextPowerOfTwo((int)((float)prePass.pixelCount * 1.33333337f + 1f));
				config.mipCount = prePass.Runtime.param.mipCount;
				config.anisoLog2 = SingletonComponent<PVT_Control>.Instance.Param.anisoLog2;
				config.screenWidth = prePass.ReferenceCamera.pixelWidth;
				config.screenHeight = prePass.ReferenceCamera.pixelHeight;
				config.terrainHeightMapSize = ((!(TerrainMeta.HeightMap != null)) ? terrainData.heightmapResolution : TerrainMeta.HeightMap.res);
				config.terrainPosition = terrain.GetPosition();
				config.terrainSize = terrainData.size;
				nativeInst = NativeCreate(ref config, ref packedHeightMap[0], ref packedNormalMap[0]);
				if (nativeInst == IntPtr.Zero)
				{
					throw new Exception();
				}
				packedHeightMap = null;
				packedNormalMap = null;
				asyncRenderFrameEndSignal = new ManualResetEvent(initialState: false);
				asyncRenderFrameLoopSignal = new AutoResetEvent(initialState: false);
				asyncRenderFrameThread = new Thread(RenderFrameThread);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[PVT] Failed initializing native PVT Pre-Pass render. Disabled PVT and reverted to fallback.\n" + ex.Message);
				return false;
				IL_02dc:;
			}
			return true;
		}

		public void Destroy()
		{
			if (asyncRenderFrameThread != null && asyncRenderFrameThread.ThreadState == ThreadState.Running)
			{
				asyncRenderFrameEndSignal.Set();
				asyncRenderFrameLoopSignal.Set();
				asyncRenderFrameThread.Join();
			}
			if (nativeInst != IntPtr.Zero)
			{
				try
				{
					NativeDestroy(nativeInst);
				}
				catch (Exception)
				{
				}
				nativeInst = IntPtr.Zero;
			}
		}

		private void UpdateCameraParams()
		{
			invViewProjMatrix = (prePass.PrePassCamera.projectionMatrix * prePass.PrePassCamera.worldToCameraMatrix).inverse;
			farClipPlane = prePass.PrePassCamera.farClipPlane;
			lodBias = prePass.Runtime.lodBias;
		}

		private void NativeRenderFrame()
		{
			try
			{
				NativeRenderFrame(nativeInst, ref invViewProjMatrix, farClipPlane, lodBias);
			}
			catch (Exception ex)
			{
				Exception ex2 = criticalError = ex;
			}
		}

		public void RenderFrame()
		{
			UpdateCameraParams();
			NativeRenderFrame();
		}

		public void TriggerAsyncRenderFrame()
		{
			UpdateCameraParams();
			if (asyncRenderFrameThread.ThreadState == ThreadState.Unstarted)
			{
				asyncRenderFrameThread.Start(this);
			}
			asyncRenderFrameLoopSignal.Set();
		}

		private static void RenderFrameThread(object obj)
		{
			PrePassRender prePassRender = obj as PrePassRender;
			while (prePassRender.CriticalError == null)
			{
				prePassRender.asyncRenderFrameLoopSignal.WaitOne();
				if (prePassRender.asyncRenderFrameEndSignal.WaitOne(0))
				{
					break;
				}
				prePassRender.NativeRenderFrame();
			}
		}

		public void FetchResults()
		{
			try
			{
				pageRefCount = (ushort)NativeFetchResults(nativeInst, ref hashEntries[0], ref pageRefs[0], ref pixelColors[0]);
			}
			catch (Exception ex)
			{
				Exception ex2 = criticalError = ex;
			}
		}
	}
}
