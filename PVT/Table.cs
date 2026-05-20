// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.Table
using System;
using System.Collections.Generic;
using UnityEngine;

namespace PVT
{
	[Serializable]
	public class Table
	{
		private struct MipLevel
		{
			public int size;

			public float rcpSize;

			public ushort[] addr;
		}

		private int size;

		private int mipCount;

		private int maxLevel;

		private List<MipLevel> levels;

		public RenderTexture gpuRTex;

		public RenderTexture gpuRTexClone;

		private Texture2D dummyTex;

		private Material fillMat;

		private Material blitMat;

		public void Initialize(PVT_Runtime runtime)
		{
			size = runtime.param.tableSize;
			mipCount = runtime.param.mipCount;
			maxLevel = mipCount - 1;
			levels = new List<MipLevel>(mipCount);
			for (int i = 0; i < mipCount; i++)
			{
				MipLevel item = default(MipLevel);
				item.size = size >> i;
				item.rcpSize = 1f / (float)size;
				if (i > 0)
				{
					item.addr = new ushort[item.size * item.size];
					for (int j = 0; j < item.addr.Length; j++)
					{
						item.addr[j] = PhysAddr.Pack(0, 0, maxLevel);
					}
				}
				levels.Add(item);
			}
			bool flag = SystemInfo.graphicsDeviceVendor.StartsWith("Intel");
			bool flag2 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB565) && !flag;
			RenderTextureFormat format = flag2 ? RenderTextureFormat.RGB565 : RenderTextureFormat.ARGB32;
			TextureFormat format2 = (!flag2) ? TextureFormat.ARGB32 : TextureFormat.RGB565;
			gpuRTex = new RenderTexture(size, size, 0, format, RenderTextureReadWrite.Linear);
			gpuRTex.name = "PVT-Table";
			gpuRTex.isPowerOfTwo = true;
			gpuRTex.useMipMap = true;
			gpuRTex.autoGenerateMips = false;
			gpuRTex.anisoLevel = 0;
			gpuRTex.hideFlags = HideFlags.DontSave;
			gpuRTex.filterMode = FilterMode.Point;
			gpuRTex.wrapMode = TextureWrapMode.Clamp;
			gpuRTex.Create();
			gpuRTexClone = new RenderTexture(size, size, 0, format, RenderTextureReadWrite.Linear);
			gpuRTexClone.name = "PVT-Table-Clone";
			gpuRTexClone.isPowerOfTwo = true;
			gpuRTexClone.useMipMap = true;
			gpuRTexClone.autoGenerateMips = false;
			gpuRTexClone.anisoLevel = 0;
			gpuRTexClone.hideFlags = HideFlags.DontSave;
			gpuRTexClone.filterMode = FilterMode.Point;
			gpuRTexClone.wrapMode = TextureWrapMode.Clamp;
			gpuRTexClone.Create();
			dummyTex = new Texture2D(1, 1, format2, mipChain: false, linear: true)
			{
				hideFlags = HideFlags.DontSave
			};
			dummyTex.name = "PVT-Table-Dummy";
			dummyTex.wrapMode = TextureWrapMode.Clamp;
			dummyTex.filterMode = FilterMode.Point;
			dummyTex.SetPixel(0, 0, new Color(0f, 0f, 1f, 0f));
			dummyTex.Apply();
			fillMat = Common.CreateMAT("Hidden/PVT/FillTable");
			blitMat = Common.CreateMAT("Hidden/PVT/BlitRect");
			Clear();
		}

		public void Destroy()
		{
			Common.DestroyRT(ref gpuRTex);
			Common.DestroyRT(ref gpuRTexClone);
			Common.DestroyTEX(ref dummyTex);
			Common.DestroyMAT(ref fillMat);
			Common.DestroyMAT(ref blitMat);
		}

		public void Clear()
		{
			Color backgroundColor = new Color(0f, 0f, 1f, 0f);
			for (int i = 0; i < mipCount; i++)
			{
				Graphics.SetRenderTarget(gpuRTex, i);
				GL.Clear(clearDepth: false, clearColor: true, backgroundColor);
				Graphics.SetRenderTarget(gpuRTexClone, i);
				GL.Clear(clearDepth: false, clearColor: true, backgroundColor);
			}
		}

		public bool LostData()
		{
			return (gpuRTex != null && !gpuRTex.IsCreated()) || (gpuRTexClone != null && !gpuRTexClone.IsCreated());
		}

		public void FillTable(Rect rect, Vector4 value, int mip, int pass)
		{
			GL.sRGBWrite = false;
			float x = rect.x;
			float y = rect.y;
			float num = size >> mip;
			float num2 = 1f / num;
			Vector4 vector = new Vector4(-0.5f * num2, 0.5f * num2, mip, 0f);
			fillMat.SetTexture("_MainTex", (pass >= 2) ? gpuRTex : gpuRTexClone);
			fillMat.SetVector("_offsets", vector);
			fillMat.SetPass(pass);
			Vector4 vector2 = default(Vector4);
			vector2.x = rect.width * num2;
			vector2.y = (0f - rect.height) * num2;
			vector2.z = x * num2;
			vector2.w = (num - y) * num2;
			if (PVT_Control.IsOpenGL)
			{
				vector2.y = 0f - vector2.y;
				vector2.w = 1f - vector2.w;
			}
			float z = vector2.z;
			float w = vector2.w;
			float x2 = z + vector2.x;
			float y2 = w + vector2.y;
			Graphics.SetRenderTarget(gpuRTex, mip);
			fillMat.SetTexture("_MainTex", gpuRTexClone);
			fillMat.SetVector("_offsets", vector);
			fillMat.SetPass(pass);
			GL.PushMatrix();
			GL.Begin(7);
			GL.TexCoord3(value.x, value.y, value.z);
			GL.Vertex3(z, w, value.w);
			GL.Vertex3(x2, w, value.w);
			GL.Vertex3(x2, y2, value.w);
			GL.Vertex3(z, y2, value.w);
			GL.End();
			GL.PopMatrix();
			Graphics.SetRenderTarget(gpuRTexClone, mip);
			fillMat.SetTexture("_MainTex", gpuRTex);
			fillMat.SetPass(2);
			GL.PushMatrix();
			GL.Begin(7);
			GL.Vertex3(z, w, 0f);
			GL.Vertex3(x2, w, 0f);
			GL.Vertex3(x2, y2, 0f);
			GL.Vertex3(z, y2, 0f);
			GL.End();
			GL.PopMatrix();
		}

		public void AddPage(Page page)
		{
			Rect rect = default(Rect);
			Vector4 value = default(Vector4);
			value.x = page.physicalAddress.x;
			value.y = page.physicalAddress.y;
			value.z = (value.w = (int)page.mip);
			int x = page.x;
			int y = page.y;
			int mip = page.mip;
			ushort num = PhysAddr.Pack(page.physicalAddress.x, page.physicalAddress.y, page.mip);
			for (int num2 = mip; num2 >= 0; num2--)
			{
				int num3 = mip - num2;
				int num4 = 1 << num3;
				int num5 = x << num3;
				int num6 = y << num3;
				rect.x = num5;
				rect.y = num6;
				rect.width = num4;
				rect.height = num4;
				FillTable(rect, value, num2, 0);
				if (num2 > 0)
				{
					int num7 = size >> num2;
					int num8 = num5 + num4;
					int num9 = num6 + num4;
					int num10 = num5 + num6 * num7;
					int num11 = num7 - num8 + num5;
					MipLevel mipLevel = levels[num2];
					ushort[] addr = mipLevel.addr;
					for (int i = num6; i < num9; i++)
					{
						for (int j = num5; j < num8; j++)
						{
							if (mip <= (addr[num10] & 0xF))
							{
								addr[num10] = num;
							}
							num10++;
						}
						num10 += num11;
					}
				}
			}
		}

		public void RemovePage(Page page)
		{
			Rect rect = default(Rect);
			Vector4 value = default(Vector4);
			int x = page.x;
			int y = page.y;
			int mip = page.mip;
			int num = mip;
			int num2 = x;
			int num3 = y;
			int num6;
			int num7;
			int num8;
			if (mip < maxLevel)
			{
				num++;
				num2 >>= 1;
				num3 >>= 1;
				int num4 = size >> num;
				int num5 = num3 * num4 + num2;
				MipLevel mipLevel = levels[num];
				PhysAddr physAddr = new PhysAddr(mipLevel.addr[num5]);
				num6 = physAddr.x;
				num7 = physAddr.y;
				num8 = physAddr.mip;
			}
			else
			{
				num6 = 0;
				num7 = 0;
				num8 = 255;
			}
			ushort num9 = PhysAddr.Pack(num6, num7, num8);
			value.x = num6;
			value.y = num7;
			value.z = num8;
			value.w = (int)page.mip;
			for (int num10 = page.mip; num10 >= 0; num10--)
			{
				int num11 = page.mip - num10;
				int num12 = 1 << num11;
				int num13 = page.x << num11;
				int num14 = page.y << num11;
				rect.x = num13;
				rect.y = num14;
				rect.width = num12;
				rect.height = num12;
				FillTable(rect, value, num10, 1);
				if (num10 > 0)
				{
					int num15 = size >> num10;
					int num16 = num13 + num12;
					int num17 = num14 + num12;
					int num18 = num13 + num14 * num15;
					int num19 = num15 - num16 + num13;
					MipLevel mipLevel2 = levels[num10];
					ushort[] addr = mipLevel2.addr;
					for (int i = num14; i < num17; i++)
					{
						for (int j = num13; j < num16; j++)
						{
							if (mip == (addr[num18] & 0xF))
							{
								addr[num18] = num9;
							}
							num18++;
						}
						num18 += num19;
					}
				}
			}
		}

		public void Update()
		{
			Shader.SetGlobalTexture("PVT_Table", gpuRTex);
		}

		private void DebugRenderTable(Texture tex, float x, float y, float size, bool diff = false)
		{
			float num = Screen.width;
			float num2 = Screen.height;
			float num3 = 1f / num;
			float num4 = 1f / num2;
			Vector4 vector = new Vector4(1f, -1f, 0f, 1f);
			blitMat.SetVector("_source", vector);
			RenderTexture.active = null;
			GUI.DrawTexture(new Rect(x, y, size * 2f, size), dummyTex);
			for (int i = 0; i < mipCount; i++)
			{
				Vector4 vector2 = new Vector4(size * num3, (0f - size) * num4, x * num3, (num2 - y) * num4);
				Vector4 vector3 = new Vector4(-0.5f * num3, 0.5f * num4, size * num3, size * num4);
				blitMat.SetVector("_viewport", vector2);
				blitMat.SetVector("_offsets", vector3);
				blitMat.SetFloat("_mip", i);
				blitMat.SetTexture("_MainTex", tex);
				blitMat.SetPass(diff ? 1 : 0);
				GL.PushMatrix();
				GL.Begin(7);
				GL.Vertex3(0f, 0f, 0f);
				GL.Vertex3(1f, 0f, 0f);
				GL.Vertex3(1f, 1f, 0f);
				GL.Vertex3(0f, 1f, 0f);
				GL.End();
				GL.PopMatrix();
				x += size;
				y += size / 2f;
				size /= 2f;
			}
		}

		public void DebugRender(float targetSize)
		{
			float num = targetSize / 2f;
			DebugRenderTable(gpuRTex, (float)Screen.width - targetSize, (float)Screen.height - num, num);
		}
	}
}
