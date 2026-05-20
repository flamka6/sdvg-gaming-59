// DecompilerFi decompiler from Assembly-CSharp.dll class: MeshPaintController
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeshPaintController : MonoBehaviour, IClientComponent
{
	public Camera pickerCamera;

	public Texture2D brushTexture;

	public Vector2 brushScale = new Vector2(8f, 8f);

	public Color brushColor = Color.white;

	public float brushSpacing = 2f;

	public RawImage brushImage;

	private Vector3 lastPosition;

	internal List<MeshPaintable> dirtyPaintables = new List<MeshPaintable>();

	internal bool drawingBlocked = true;

	private void Awake()
	{
		drawingBlocked = true;
	}

	private void Update()
	{
		if (drawingBlocked)
		{
			if (Input.anyKey)
			{
				return;
			}
			drawingBlocked = false;
		}
		if (Input.GetButton("SPRINT") || !Input.GetButton("FIRE_PRIMARY"))
		{
			return;
		}
		Vector3 mousePosition = UnityEngine.Input.mousePosition;
		if (Input.GetButtonDown("FIRE_PRIMARY"))
		{
			Draw(mousePosition);
			lastPosition = mousePosition;
			ApplyPaintables();
			return;
		}
		float num = Vector3.Distance(lastPosition, mousePosition);
		if (Vector3.Distance(lastPosition, mousePosition) > brushSpacing)
		{
			Vector3 normalized = (mousePosition - lastPosition).normalized;
			for (float num2 = 0f; num2 <= num; num2 += brushSpacing)
			{
				lastPosition += normalized * brushSpacing;
				Draw(lastPosition);
			}
			ApplyPaintables();
		}
	}

	private void Draw(Vector3 pos)
	{
		if (!Physics.Raycast(pickerCamera.ScreenPointToRay(pos), out RaycastHit hitInfo, 512f))
		{
			return;
		}
		MeshPaintable component = hitInfo.collider.GetComponent<MeshPaintable>();
		if ((bool)component && component.ShouldHit(hitInfo))
		{
			component.DrawTexture(hitInfo.textureCoord2, brushScale.x, brushScale.y, brushTexture, brushColor);
			if (!dirtyPaintables.Contains(component))
			{
				dirtyPaintables.Add(component);
			}
		}
	}

	private void ApplyPaintables()
	{
		foreach (MeshPaintable dirtyPaintable in dirtyPaintables)
		{
			dirtyPaintable.Apply();
		}
		dirtyPaintables.Clear();
	}

	public void UpdateBrushSize(float fNewSize)
	{
		brushScale.x = fNewSize;
		brushScale.y = brushScale.x;
		brushSpacing = fNewSize / 4f;
		if (brushSpacing < 1f)
		{
			brushSpacing = 1f;
		}
		brushImage.rectTransform.sizeDelta = Vector2.one * fNewSize * 3f;
	}

	public void UpdateBrushAlpha(float fAlpha)
	{
		brushColor.a = fAlpha;
		brushImage.color = brushColor;
	}

	public void UpdateBrushColor(Color color)
	{
		brushColor.r = color.r;
		brushColor.g = color.g;
		brushColor.b = color.b;
		brushImage.color = brushColor;
	}

	public void UpdateBrushTexture(Texture texture)
	{
		brushTexture = (texture as Texture2D);
		brushImage.texture = brushTexture;
	}

	public void Clear()
	{
		MeshPaintable[] componentsInChildren = GetComponentsInChildren<MeshPaintable>();
		foreach (MeshPaintable meshPaintable in componentsInChildren)
		{
			meshPaintable.Clear(meshPaintable.clearColor);
		}
	}
}
