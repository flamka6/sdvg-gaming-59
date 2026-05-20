// DecompilerFi decompiler from Assembly-CSharp.dll class: MeshPaintable
using UnityEngine;

public class MeshPaintable : MonoBehaviour, IClientComponent
{
	public string replacementTextureName = "_MainTex";

	public int textureWidth = 256;

	public int textureHeight = 256;

	public Color clearColor = Color.clear;

	public Texture2D targetTexture;

	public bool hasChanges;

	private void OnDisable()
	{
		Shutdown();
	}

	private void Shutdown()
	{
		if ((bool)targetTexture)
		{
			UnityEngine.Object.Destroy(targetTexture);
			targetTexture = null;
		}
	}

	public void Init()
	{
		if (!targetTexture)
		{
			Renderer component = GetComponent<Renderer>();
			if (!(component == null))
			{
				targetTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, mipChain: true);
				targetTexture.name = "MeshPaintable_" + base.gameObject.name;
				Clear(clearColor);
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				materialPropertyBlock.SetTexture(replacementTextureName, targetTexture);
				component.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}

	public void Clear(Color color)
	{
		if (!(targetTexture == null))
		{
			targetTexture.Clear(color);
		}
	}

	public void Apply()
	{
		targetTexture.Apply(updateMipmaps: true, makeNoLongerReadable: false);
		hasChanges = true;
	}

	public void DrawTexture(Vector2 uv, float width, float height, Texture2D texture, Color textureColor)
	{
		Init();
		for (float num = 0f; num < width; num += 1f)
		{
			for (float num2 = 0f; num2 < height; num2 += 1f)
			{
				Color color = texture.GetPixel((int)Mathf.Lerp(0f, texture.width, num / width), (int)Mathf.Lerp(0f, texture.height, num2 / height));
				float num3 = textureColor.a * color.a;
				color *= textureColor;
				color.a = 1f;
				int num4 = (int)(num - width / 2f);
				int num5 = (int)(num2 - height / 2f);
				int num6 = (int)(uv.x * (float)targetTexture.width) + num4;
				int num7 = (int)(uv.y * (float)targetTexture.height) + num5;
				Color color2 = color;
				if (num3 < 1f)
				{
					Color a = targetTexture.GetPixel(num6, num7);
					float a2 = a.a;
					if ((double)a2 < 0.01)
					{
						a = Color.Lerp(a, color2, num3 + (1f - a2));
						a.a = a2;
					}
					color2 = Color.Lerp(a, color2, num3);
				}
				if (num6 >= 0 && num6 < targetTexture.width && num7 >= 0 && num7 < targetTexture.height)
				{
					targetTexture.SetPixel(num6, num7, color2);
				}
			}
		}
	}

	public bool ShouldHit(RaycastHit info)
	{
		return true;
	}
}
