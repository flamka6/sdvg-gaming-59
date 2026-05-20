// DecompilerFi decompiler from Assembly-CSharp.dll class: PaintableImageGrid
using UnityEngine;
using UnityEngine.EventSystems;

public class PaintableImageGrid : UIBehaviour
{
	public UIPaintableImage templateImage;

	public int cols = 4;

	public int rows = 4;

	internal UIPaintableImage[,] images;

	protected override void Start()
	{
		base.Start();
		images = new UIPaintableImage[cols, rows];
		int num = 0;
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				GameObject gameObject = Object.Instantiate(templateImage.gameObject);
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				gameObject.name = i + ", " + j;
				images[i, j] = gameObject.GetComponent<UIPaintableImage>();
				images[i, j].imageNumber = num++;
			}
		}
		templateImage.gameObject.SetActive(value: false);
		OnTransformParentChanged();
	}

	public void Clear()
	{
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				images[i, j].Clear();
			}
		}
	}

	protected override void OnTransformParentChanged()
	{
		base.OnTransformParentChanged();
		if (images == null)
		{
			return;
		}
		Rect rect = (base.transform.parent as RectTransform).rect;
		float num = rect.width / (float)cols;
		float num2 = rect.height / (float)rows;
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				images[i, j].rectTransform.sizeDelta = new Vector2(num, num2);
				images[i, j].rectTransform.anchoredPosition = new Vector2((float)i * num, (float)j * num2 * -1f);
			}
		}
	}

	public void DrawTexture(Vector2 pos, Vector2 size, Texture2D texture, Color textureColor, UIPaintableImage.DrawMode mode)
	{
		if (images == null)
		{
			return;
		}
		Rect rect = (base.transform.parent as RectTransform).rect;
		float num = rect.width / (float)cols;
		float num2 = rect.height / (float)rows;
		pos.y = rect.height - pos.y;
		for (int i = 0; i < cols; i++)
		{
			for (int j = 0; j < rows; j++)
			{
				images[i, j].DrawTexture(new Vector2(pos.x - (float)i * num, pos.y - (float)j * num2), size, texture, textureColor, mode);
			}
		}
	}
}
