// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.PrePass
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace PVT
{
	[Serializable]
	public class PrePass
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct PageEntry
		{
			public ushort pageX;

			public ushort pageY;

			public byte pageMip;

			public PageEntry(ushort pageX, ushort pageY, byte pageMip)
			{
				this.pageX = pageX;
				this.pageY = pageY;
				this.pageMip = pageMip;
			}
		}

		private const int MaxWidth = 256;

		private const int MaxHeight = 256;

		[NonSerialized]
		private PVT_Runtime runtime;

		[NonSerialized]
		private Camera referenceCamera;

		[NonSerialized]
		private GameObject gameObj;

		[NonSerialized]
		private Camera camera;

		[NonSerialized]
		private PrePassRender render;

		public int referenceWidth;

		public int referenceHeight;

		public int width = 32;

		public int height = 32;

		public int pixelCount;

		public int maxPageRefs;

		public float fieldOfView = 60f;

		public float autoFovScale = 1f;

		public bool autoFov = true;

		private Page[] requests;

		private Page[] requestsTemp;

		private uint[] sortValues;

		private uint[] sortRemap;

		private uint[] sortRemapTemp;

		private RadixSorter radix;

		private Texture2D debugTex;

		public Camera ReferenceCamera => referenceCamera;

		public Camera PrePassCamera => camera;

		public PVT_Runtime Runtime => runtime;

		public PrePassRender Render => render;

		internal Page[] Requests => requests;

		public Texture2D DebugTex => debugTex;

		public bool Initialize(PVT_Runtime runtime)
		{
			this.runtime = runtime;
			referenceCamera = runtime.GetComponent<Camera>();
			if (autoFov)
			{
				fieldOfView = referenceCamera.fieldOfView * autoFovScale;
			}
			referenceWidth = referenceCamera.pixelWidth;
			referenceHeight = referenceCamera.pixelHeight;
			width = referenceWidth / 15;
			height = referenceHeight / 15;
			if ((width & 1) != 0 || (height & 1) != 0)
			{
				width += (((width & 1) != 0) ? 1 : 0);
				height += (((height & 1) != 0) ? 1 : 0);
			}
			width = Mathf.Min(width, 256);
			height = Mathf.Min(height, 256);
			pixelCount = width * height;
			maxPageRefs = (ushort)Mathf.NextPowerOfTwo((int)((float)pixelCount * 1.33333337f + 1f));
			string name = referenceCamera.name + " [PVT-PrePass]";
			gameObj = GameObject.Find(name);
			if (gameObj != null)
			{
				UnityEngine.Object.Destroy(gameObj);
			}
			gameObj = new GameObject(name, typeof(Camera));
			gameObj.hideFlags = HideFlags.HideAndDontSave;
			camera = gameObj.GetComponent<Camera>();
			camera.CopyFrom(referenceCamera);
			camera.transform.parent = referenceCamera.transform;
			camera.renderingPath = RenderingPath.Forward;
			camera.backgroundColor = new Color(0f, 0f, 1f, 0f);
			camera.clearFlags = CameraClearFlags.Color;
			camera.cullingMask = 1 << SingletonComponent<PVT_Control>.Instance.terrain.gameObject.layer;
			camera.depth = referenceCamera.depth - 1f;
			camera.fieldOfView = referenceCamera.fieldOfView;
			camera.farClipPlane = referenceCamera.farClipPlane;
			camera.aspect = referenceCamera.pixelRect.width / referenceCamera.pixelRect.height;
			camera.depthTextureMode = DepthTextureMode.None;
			camera.allowHDR = false;
			camera.enabled = false;
			if (render != null)
			{
				render.Destroy();
			}
			render = new PrePassRender();
			if (!render.Initialize(this))
			{
				return false;
			}
			requests = new Page[maxPageRefs];
			requestsTemp = new Page[maxPageRefs];
			sortValues = new uint[maxPageRefs];
			sortRemap = new uint[maxPageRefs];
			sortRemapTemp = new uint[maxPageRefs];
			radix = new RadixSorter();
			return true;
		}

		public void Destroy()
		{
			if (render != null)
			{
				render.Destroy();
				render = null;
			}
			if (gameObj != null)
			{
				UnityEngine.Object.Destroy(gameObj);
				gameObj = null;
			}
			if (debugTex != null)
			{
				UnityEngine.Object.Destroy(debugTex);
				debugTex = null;
			}
		}

		public void UpdateProperties()
		{
			if (referenceWidth != referenceCamera.pixelWidth || referenceHeight != referenceCamera.pixelHeight)
			{
				Destroy();
				Initialize(runtime);
				UnityEngine.Debug.Log("[PVT] Pre-pass resized to " + width + " x " + height);
			}
			camera.transform.position = referenceCamera.transform.position;
			camera.transform.rotation = referenceCamera.transform.rotation;
			camera.aspect = referenceCamera.aspect;
			camera.nearClipPlane = referenceCamera.nearClipPlane;
			camera.farClipPlane = referenceCamera.farClipPlane;
			camera.orthographic = referenceCamera.orthographic;
			camera.orthographicSize = referenceCamera.orthographicSize;
			if (autoFov)
			{
				camera.fieldOfView = referenceCamera.fieldOfView * autoFovScale;
			}
		}

		internal int GenerateRequests(bool preload)
		{
			int num = 0;
			if (referenceCamera == null || render.HashEntries == null)
			{
				return num;
			}
			if (preload)
			{
				render.RenderFrame();
			}
			render.FetchResults();
			render.TriggerAsyncRenderFrame();
			int num2 = 0;
			int num3 = 0;
			Page page = default(Page);
			for (int i = 0; i < render.PageRefCount; i++)
			{
				ushort num4 = render.PageRefs[i];
				page.virtualAddress = render.HashEntries[num4].key;
				page.requestCount = render.HashEntries[num4].count;
				num3 = Mathf.Max(num3, page.mip);
				if (runtime.cache.Touch(page))
				{
					num2++;
				}
				else
				{
					requests[num++] = page;
				}
			}
			bool flag = false;
			if (render.PageRefCount >= runtime.cache.numAvailablePages)
			{
				if (runtime.lodBias < (float)num3)
				{
					runtime.lodBias += 0.025f;
					num = 0;
				}
				else if (num2 < runtime.cache.numAvailablePages)
				{
					int num6 = render.PageRefCount - runtime.cache.numAvailablePages;
					if (num > 0)
					{
						SortPageRequests(num);
					}
					num = num - num6 - 1;
				}
				else
				{
					num = 0;
				}
				flag = true;
			}
			else if (render.PageRefCount < runtime.cache.numAvailablePages / 2 && runtime.lodBias > 0f)
			{
				runtime.lodBias -= 0.025f;
				num = 0;
				flag = true;
			}
			if (!flag && num > 0)
			{
				SortPageRequests(num);
			}
			return num;
		}

		private void SortPageRequests(int num)
		{
			for (int i = 0; i < num; i++)
			{
				sortValues[i] = requests[i].requestCount;
			}
			radix.SortU24(sortValues, sortRemap, sortRemapTemp, (uint)num);
			Array.Copy(requests, requestsTemp, num);
			int num2 = 0;
			int num3 = num - 1;
			while (num2 < num)
			{
				requests[num2] = requestsTemp[sortRemap[num3]];
				num2++;
				num3--;
			}
		}

		public void DebugRender(float targetSize)
		{
			if (debugTex == null)
			{
				debugTex = new Texture2D(width, height, TextureFormat.ARGB32, mipChain: false, linear: true)
				{
					hideFlags = HideFlags.DontSave
				};
				debugTex.name = "PVT-PrePass-DebugTex";
				debugTex.filterMode = FilterMode.Point;
				debugTex.anisoLevel = 0;
			}
			float num = (float)height / (float)width;
			float num2 = targetSize * num;
			debugTex.SetPixels32(render.PixelColors, 0);
			debugTex.Apply(updateMipmaps: false);
			GUI.DrawTexture(new Rect(0f, (float)Screen.height - num2, targetSize, num2), debugTex, ScaleMode.StretchToFill, alphaBlend: false);
		}
	}
}
