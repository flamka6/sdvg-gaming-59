// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PVT_PrePassReadback
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace PVT
{
	[RequireComponent(typeof(Camera))]
	public class PVT_PrePassReadback : MonoBehaviour
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct PrePassReadbackParams
		{
			public int width;

			public int height;

			public int tableSize;

			public int mipCount;

			public int maxPageRefs;
		}

		private Camera camera;

		public RenderTexture renderTex;

		private int pixelCount;

		private Color32[] pixelColors;

		private PrePassHashEntry[] hashEntries;

		private ushort[] pageRefs;

		private ushort pageRefCount;

		public PrePassHashEntry[] HashEntries => hashEntries;

		public ushort[] PageRefs => pageRefs;

		public ushort PageRefCount => pageRefCount;

		[DllImport("RustNative", EntryPoint = "PVT_PrePassReadback_Initialize")]
		private static extern int NativeInitialize(ref PrePassReadbackParams config);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassReadback_IssueReadback")]
		private static extern void NativeIssueReadback(IntPtr prePassRTex);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassReadback_GetPixels")]
		private static extern void NativeGetPixels(ref Color32 data);

		[DllImport("RustNative", EntryPoint = "PVT_PrePassReadback_GetHistogram")]
		private static extern int NativeGetHistogram(ref PrePassHashEntry hashEntries, ref ushort pageRefs);

		public bool Initialize(PrePass prePass)
		{
			camera = GetComponent<Camera>();
			renderTex = new RenderTexture(prePass.width, prePass.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			renderTex.hideFlags = HideFlags.DontSave;
			renderTex.filterMode = FilterMode.Point;
			renderTex.name = "PVT-PrePass-Render";
			renderTex.Create();
			camera.targetTexture = renderTex;
			pixelCount = prePass.width * prePass.height;
			pageRefs = new ushort[prePass.maxPageRefs];
			hashEntries = new PrePassHashEntry[prePass.maxPageRefs];
			try
			{
				PrePassReadbackParams config = default(PrePassReadbackParams);
				config.width = prePass.width;
				config.height = prePass.height;
				config.tableSize = prePass.Runtime.param.tableSize;
				config.mipCount = prePass.Runtime.param.mipCount;
				config.maxPageRefs = prePass.maxPageRefs;
				if (NativeInitialize(ref config) != 0)
				{
					throw new Exception();
				}
			}
			catch (Exception)
			{
				UnityEngine.Debug.LogWarning("[PVT] Failed initializing native PVT Pre-Pass readback. Disabled PVT and reverted to fallback.");
				return false;
				IL_0128:;
			}
			return true;
		}

		public void Destroy()
		{
			camera.targetTexture = null;
			if (renderTex != null)
			{
				UnityEngine.Object.Destroy(renderTex);
				renderTex = null;
			}
		}

		public Color32[] GetPixelColors()
		{
			if (pixelColors == null)
			{
				pixelColors = new Color32[pixelCount];
			}
			NativeGetPixels(ref pixelColors[0]);
			return pixelColors;
		}

		private void OnPostRender()
		{
			if (renderTex != null && renderTex.IsCreated())
			{
				NativeIssueReadback(renderTex.GetNativeTexturePtr());
				pageRefCount = (ushort)NativeGetHistogram(ref hashEntries[0], ref pageRefs[0]);
			}
		}
	}
}
