// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.Cache
using System;
using UnityEngine;

namespace PVT
{
	[Serializable]
	public class Cache
	{
		public PVT_Runtime runtime;

		private int width;

		private int height;

		private int cacheWidth;

		private int cacheHeight;

		private float rcpCacheWidth;

		private float rcpCacheHeight;

		private int pageWidth;

		private int pageHeight;

		private float rcpPageWidth;

		private float rcpPageHeight;

		public RenderTexture cache;

		public RenderTexture diffusePage;

		public RenderTexture normalPage;

		public int numPagesPerWidth;

		public int numPagesPerHeight;

		public int numAvailablePages;

		public int numAllocatedPages;

		private Material renderPageMat;

		private Material copyPageMat;

		private Texture2D dummyTex;

		private MruDictionary<Page, PhysAddr> mru;

		public void Initialize(PVT_Runtime runtime)
		{
			this.runtime = runtime;
			width = runtime.param.cacheWidth;
			height = runtime.param.cacheHeight;
			numPagesPerWidth = Mathf.FloorToInt((float)width / (float)runtime.param.pageSize);
			numPagesPerHeight = Mathf.FloorToInt((float)height / (float)runtime.param.pageSize);
			numAvailablePages = numPagesPerWidth * numPagesPerHeight;
			mru = new MruDictionary<Page, PhysAddr>(numAvailablePages);
			numAllocatedPages = 0;
			cacheWidth = width * 2;
			cacheHeight = height * 2;
			rcpCacheWidth = 1f / (float)cacheWidth;
			rcpCacheHeight = 1f / (float)cacheHeight;
			cache = Common.CreateCacheRT("PVT-Cache", cacheWidth, cacheHeight);
			pageWidth = runtime.param.pageSize * 2;
			pageHeight = runtime.param.pageSize;
			rcpPageWidth = 1f / (float)pageWidth;
			rcpPageHeight = 1f / (float)pageHeight;
			diffusePage = Common.CreatePageRT("PVT-DiffusePage", pageWidth, pageHeight);
			normalPage = Common.CreatePageRT("PVT-NormalPage", pageWidth, pageHeight);
			dummyTex = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false, linear: true)
			{
				hideFlags = HideFlags.DontSave
			};
			dummyTex.name = "PVT-Cache-Dummy";
			dummyTex.wrapMode = TextureWrapMode.Clamp;
			dummyTex.filterMode = FilterMode.Point;
			dummyTex.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
			dummyTex.Apply();
			renderPageMat = Common.CreateMAT("Hidden/PVT/RenderPage");
			copyPageMat = Common.CreateMAT("Hidden/PVT/CopyPage");
			ClearRenderTextures();
		}

		public void Destroy()
		{
			Common.DestroyRT(ref cache);
			Common.DestroyRT(ref diffusePage);
			Common.DestroyRT(ref normalPage);
			Common.DestroyTEX(ref dummyTex);
			Common.DestroyMAT(ref renderPageMat);
			Common.DestroyMAT(ref copyPageMat);
		}

		private void ClearRenderTextures()
		{
			Graphics.SetRenderTarget(cache);
			GL.Clear(clearDepth: false, clearColor: true, Color.gray);
		}

		public void Clear()
		{
			mru.Clear();
			numAllocatedPages = 0;
			ClearRenderTextures();
		}

		public bool LostData()
		{
			return (diffusePage != null && !diffusePage.IsCreated()) || (normalPage != null && !normalPage.IsCreated()) || (cache != null && !cache.IsCreated());
		}

		public void UpdateProperties()
		{
			Shader.SetGlobalTexture("PVT_Cache", cache);
		}

		public bool Touch(Page page)
		{
			PhysAddr value;
			return mru.TryGetValue(page, sort: true, out value);
		}

		private void CopyPageToCache(int x, int y)
		{
			GL.sRGBWrite = false;
			Vector4 vector = default(Vector4);
			vector.x = (float)pageWidth * rcpCacheWidth;
			vector.y = (float)(-pageHeight) * rcpCacheHeight;
			vector.z = (float)x * rcpCacheWidth;
			vector.w = (float)(cacheHeight - y * 2) * rcpCacheHeight;
			Vector4 vector2 = default(Vector4);
			vector2.x = -0.5f * rcpCacheWidth;
			vector2.y = 0.5f * rcpCacheHeight;
			vector2.z = (float)pageWidth * rcpCacheWidth;
			vector2.w = (float)pageHeight * rcpCacheHeight;
			Graphics.SetRenderTarget(cache);
			copyPageMat.SetVector("_offsets", vector2);
			copyPageMat.SetVector("_viewport", vector);
			Graphics.Blit(diffusePage, copyPageMat);
			copyPageMat.SetVector("_viewport", new Vector4(vector.x, vector.y, vector.z, vector.w - (float)pageHeight * rcpCacheHeight));
			Graphics.Blit(normalPage, copyPageMat);
		}

		private void RenderPage(Page page, int x, int y)
		{
			GL.sRGBWrite = false;
			renderPageMat.SetVector("_offsets", new Vector2(-0.5f * rcpPageWidth, 0.5f * rcpPageHeight));
			renderPageMat.SetVector("_page", new Vector4((int)page.x, (int)page.y, (int)page.mip, 0f));
			RenderBuffer[] colorBuffers = new RenderBuffer[2]
			{
				diffusePage.colorBuffer,
				normalPage.colorBuffer
			};
			Graphics.SetRenderTarget(colorBuffers, diffusePage.depthBuffer);
			renderPageMat.SetVector("_viewport", new Vector4(0.5f, -1f, 0f, 1f));
			Graphics.Blit(null, renderPageMat, 0);
			renderPageMat.SetVector("_viewport", new Vector4(0.5f, -1f, 0.5f, 1f));
			Graphics.Blit(null, renderPageMat, 1);
			CopyPageToCache(x, y);
		}

		public void ProcessRequests(Page[] requests, int requestCount)
		{
			RenderTexture.active = null;
			for (int i = 0; i < requestCount; i++)
			{
				Page page = requests[i];
				PhysAddr value;
				if (page.mip > runtime.param.mipCount - 1)
				{
					UnityEngine.Debug.LogWarning("[PVT] Skipping invalid page " + page);
				}
				else if (!mru.TryGetValue(page, sort: false, out value))
				{
					if (numAllocatedPages == numAvailablePages)
					{
						Page key = mru.GetLast().Key;
						page.physicalAddress = key.physicalAddress;
						mru.RemoveLast();
						try
						{
							runtime.table.RemovePage(key);
						}
						catch (Exception)
						{
							UnityEngine.Debug.LogWarning("[PVT] Failed removing page from table: " + key);
							continue;
							IL_00d6:;
						}
					}
					else
					{
						int x = numAllocatedPages % numPagesPerWidth;
						int y = numAllocatedPages / numPagesPerWidth;
						page.physicalAddress.Set(x, y, page.mip);
						numAllocatedPages++;
					}
					mru.Add(page, page.physicalAddress);
					try
					{
						runtime.table.AddPage(page);
					}
					catch (Exception)
					{
						UnityEngine.Debug.LogWarning("[PVT] Failed adding page to table: " + page);
						continue;
						IL_0167:;
					}
					int x2 = page.physicalAddress.x * pageWidth;
					int y2 = page.physicalAddress.y * pageHeight;
					RenderPage(page, x2, y2);
				}
			}
		}

		public void DebugRender(float targetSize)
		{
			if (!(cache == null))
			{
				float num = targetSize * 0.5f;
				float num2 = (float)cache.height / (float)cache.width;
				float num3 = targetSize * num2;
				Texture diffuseBasePyramid = SingletonComponent<PVT_Control>.Instance.TerrainTexturing.DiffuseBasePyramid;
				Texture normalBasePyramid = SingletonComponent<PVT_Control>.Instance.TerrainTexturing.NormalBasePyramid;
				GUI.DrawTexture(new Rect((float)Screen.width - targetSize, 0f, num, num), diffuseBasePyramid, ScaleMode.StretchToFill, alphaBlend: false);
				GUI.DrawTexture(new Rect((float)Screen.width - targetSize * 0.5f, 0f, num, num), normalBasePyramid, ScaleMode.StretchToFill, alphaBlend: false);
				GUI.DrawTexture(new Rect(0f, 0f, targetSize, num3), cache, ScaleMode.StretchToFill, alphaBlend: false);
			}
		}
	}
}
