// DecompilerFi decompiler from Assembly-CSharp.dll class: UIPaintableImage
using System;
using UnityEngine;
using UnityEngine.UI;

public class UIPaintableImage : MonoBehaviour
{
	public enum DrawMode
	{
		AlphaBlended,
		Additive,
		Lighten,
		Erase
	}

	public RawImage image;

	public int texSize = 64;

	public Color clearColor = Color.clear;

	public FilterMode filterMode = FilterMode.Bilinear;

	[NonSerialized]
	public int imageNumber;

	[NonSerialized]
	public uint imageHash;

	[NonSerialized]
	public bool isLocked = true;

	[NonSerialized]
	public bool isLoading;

	[NonSerialized]
	public bool isBlank = true;

	[NonSerialized]
	public bool needsApply;

	internal Texture2D texture;

	public RectTransform rectTransform => base.transform as RectTransform;

	private void Start()
	{
		SetupTexture();
		imageHash = 0u;
	}

	private void Update()
	{
		if (needsApply && texture != null)
		{
			texture.Apply();
			needsApply = false;
		}
	}

	public void SetupTexture()
	{
		if (!(texture != null))
		{
			texture = new Texture2D(texSize, texSize, TextureFormat.ARGB32, mipChain: true);
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.filterMode = filterMode;
			texture.name = base.transform.GetRecursiveName(string.Empty) + "/UIPaintableImage";
			texture.Clear(clearColor);
			image.texture = texture;
		}
	}

	public void Clear()
	{
		imageHash = 0u;
		isLocked = true;
		isLoading = false;
	}

	private void OnDestroy()
	{
		if ((bool)texture)
		{
			UnityEngine.Object.Destroy(texture);
			texture = null;
		}
	}

	public void ClearTexture()
	{
		SetupTexture();
		texture.Clear(clearColor);
	}

	public void FromData(byte[] data)
	{
		SetupTexture();
		texture.LoadImage(data);
		isBlank = false;
	}

	public byte[] ToPng()
	{
		SetupTexture();
		byte[] array = texture.EncodeToPNG();
		imageHash = FileStorage.client.Store(array, FileStorage.Type.png);
		return array;
	}

	public byte[] ToJpg(int quality)
	{
		SetupTexture();
		byte[] array = texture.EncodeToJPG(quality);
		imageHash = FileStorage.client.Store(array, FileStorage.Type.jpg);
		return array;
	}

	public void DrawTexture(Vector2 pos, Vector2 size, Texture2D brush, Color textureColor, DrawMode mode)
	{
		if (isLocked)
		{
			return;
		}
		SetupTexture();
		Rect rect = image.rectTransform.rect;
		pos.x *= (float)texture.width / rect.width;
		pos.y *= (float)texture.height / rect.height;
		size.x *= (float)texture.width / rect.width;
		size.y *= (float)texture.height / rect.height;
		if (pos.x + size.x * 0.5f < -1f || pos.x - size.x * 0.5f >= (float)(texture.width + 1) || pos.y + size.y * 0.5f < -1f || pos.y - size.y * 0.5f >= (float)(texture.height + 1))
		{
			return;
		}
		bool flag = false;
		Color color = Color.white;
		int width = texture.width;
		int height = texture.height;
		int num = brush ? brush.width : 0;
		int num2 = brush ? brush.height : 0;
		for (float num3 = 0f; num3 < size.x; num3 += 1f)
		{
			for (float num4 = 0f; num4 < size.y; num4 += 1f)
			{
				if ((bool)brush)
				{
					color = brush.GetPixel((int)Mathf.Lerp(0f, num, num3 / size.x), (int)Mathf.Lerp(0f, num2, num4 / size.y));
				}
				float num5 = textureColor.a * color.a;
				if ((double)num5 <= 0.001 && mode != DrawMode.Erase)
				{
					continue;
				}
				float num6 = num3 - size.x * 0.5f;
				float num7 = num4 - size.y * 0.5f;
				float num8 = pos.x + num6;
				float num9 = (float)texture.height - (pos.y + num7);
				if (!(num8 < 0f) && !(num8 >= (float)width) && !(num9 < 0f) && !(num9 >= (float)height))
				{
					Color color2 = color;
					Color pixel = texture.GetPixel(Mathf.FloorToInt(num8), Mathf.FloorToInt(num9));
					switch (mode)
					{
					case DrawMode.Erase:
						color2 = Color.Lerp(pixel, textureColor, color.a);
						break;
					case DrawMode.AlphaBlended:
					{
						color2 *= textureColor;
						Color color3 = Color.Lerp(pixel, color2, (1f - pixel.a) * (1f - num5));
						color2.r = Mathf.Lerp(color3.r, color2.r, num5);
						color2.g = Mathf.Lerp(color3.g, color2.g, num5);
						color2.b = Mathf.Lerp(color3.b, color2.b, num5);
						color2.a = pixel.a + color2.a;
						break;
					}
					case DrawMode.Additive:
						color2.r = pixel.r + color.r * num5;
						color2.g = pixel.g + color.g * num5;
						color2.b = pixel.b + color.b * num5;
						break;
					case DrawMode.Lighten:
						color2.r = Mathf.Max(pixel.r, color.r);
						color2.g = Mathf.Max(pixel.g, color.g);
						color2.b = Mathf.Max(pixel.b, color.b);
						break;
					}
					if (!(pixel == color2))
					{
						texture.SetPixel(Mathf.FloorToInt(num8), Mathf.FloorToInt(num9), color2);
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			needsApply = true;
			imageHash = 0u;
			isBlank = false;
		}
	}
}
