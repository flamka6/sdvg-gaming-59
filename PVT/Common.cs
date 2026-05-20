// DecompilerFi decompiler from Assembly-CSharp.dll class: PVT.Common
using UnityEngine;

namespace PVT
{
	public class Common
	{
		public static Material CreateMAT(string name)
		{
			Material material = new Material(Shader.Find(name));
			material.hideFlags = HideFlags.DontSave;
			return material;
		}

		public static void DestroyMAT(ref Material mat)
		{
			if (mat != null)
			{
				UnityEngine.Object.DestroyImmediate(mat);
				mat = null;
			}
		}

		public static RenderTexture CreateCacheRT(string name, int width, int height)
		{
			RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			renderTexture.hideFlags = HideFlags.DontSave;
			renderTexture.name = name;
			renderTexture.anisoLevel = SingletonComponent<PVT_Control>.Instance.Param.anisoLevel;
			renderTexture.filterMode = FilterMode.Bilinear;
			renderTexture.wrapMode = TextureWrapMode.Clamp;
			renderTexture.isPowerOfTwo = true;
			renderTexture.isCubemap = false;
			renderTexture.useMipMap = false;
			renderTexture.autoGenerateMips = false;
			renderTexture.Create();
			return renderTexture;
		}

		public static RenderTexture CreatePageRT(string name, int width, int height)
		{
			RenderTexture renderTexture = CreateCacheRT(name, width, height);
			renderTexture.anisoLevel = 0;
			return renderTexture;
		}

		public static void DestroyRT(ref RenderTexture rtex)
		{
			if (rtex != null)
			{
				RenderTexture.active = null;
				UnityEngine.Object.DestroyImmediate(rtex);
				rtex = null;
			}
		}

		public static Texture2D CreateTEX(string name, int width, int height, TextureFormat format, bool mips, bool linear)
		{
			Texture2D texture2D = new Texture2D(width, height, format, mips, linear);
			texture2D.hideFlags = HideFlags.DontSave;
			texture2D.name = name;
			texture2D.anisoLevel = 1;
			texture2D.filterMode = FilterMode.Trilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			return texture2D;
		}

		public static Texture2D CreateCacheTEX(string name, int width, int height)
		{
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.DXT5, mipChain: false, linear: true);
			texture2D.hideFlags = HideFlags.DontSave;
			texture2D.name = name;
			texture2D.anisoLevel = SingletonComponent<PVT_Control>.Instance.Param.anisoLevel;
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			return texture2D;
		}

		public static Texture2D CreateBasePyramidTEX(string name, int size, bool linear)
		{
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: true, linear);
			texture2D.hideFlags = HideFlags.DontSave;
			texture2D.name = name;
			texture2D.anisoLevel = 4;
			texture2D.filterMode = FilterMode.Trilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			return texture2D;
		}

		public static RenderTexture CreateBasePyramidRT(string name, int size, bool linear)
		{
			RenderTextureReadWrite readWrite = linear ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB;
			RenderTexture renderTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGB32, readWrite);
			renderTexture.hideFlags = HideFlags.DontSave;
			renderTexture.name = name;
			renderTexture.anisoLevel = 4;
			renderTexture.filterMode = FilterMode.Trilinear;
			renderTexture.wrapMode = TextureWrapMode.Clamp;
			renderTexture.isPowerOfTwo = true;
			renderTexture.isCubemap = false;
			renderTexture.useMipMap = true;
			renderTexture.autoGenerateMips = true;
			renderTexture.Create();
			return renderTexture;
		}

		public static void DestroyTEX(ref Texture2D tex)
		{
			if (tex != null)
			{
				UnityEngine.Object.DestroyImmediate(tex);
				tex = null;
			}
		}
	}
}
