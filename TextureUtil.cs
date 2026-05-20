// DecompilerFi decompiler from Assembly-CSharp.dll class: TextureUtil
using UnityEngine;

public static class TextureUtil
{
	public static Color[] GetPixelsCompressed(this Texture2D tex, bool linear)
	{
		int width = tex.width;
		int height = tex.height;
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.ARGB32, mipChain: false, linear);
		RenderTextureReadWrite readWrite = linear ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB;
		RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, readWrite);
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.filterMode = FilterMode.Point;
		Graphics.Blit(tex, renderTexture);
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		Color[] pixels = texture2D.GetPixels();
		UnityEngine.Object.DestroyImmediate(texture2D);
		UnityEngine.Object.DestroyImmediate(renderTexture);
		return pixels;
	}

	public static void Clear(this Texture2D tex, Color color)
	{
		Color32[] array = new Color32[tex.width];
		for (int i = 0; i < tex.width; i++)
		{
			array[i] = color;
		}
		for (int j = 0; j < tex.height; j++)
		{
			tex.SetPixels32(0, j, tex.width, 1, array);
		}
		tex.Apply();
	}
}
