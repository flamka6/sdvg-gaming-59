// DecompilerFi decompiler from Assembly-CSharp.dll class: PieShape
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class PieShape : Graphic
{
	[Range(0f, 1f)]
	public float outerSize = 1f;

	[Range(0f, 1f)]
	public float innerSize = 0.5f;

	public float startRadius = -45f;

	public float endRadius = 45f;

	public float border;

	public bool debugDrawing;

	protected override void OnFillVBO(List<UIVertex> vbo)
	{
		vbo.Clear();
		UIVertex simpleVert = UIVertex.simpleVert;
		float num = startRadius;
		float num2 = endRadius;
		if (startRadius > endRadius)
		{
			num2 = endRadius + 360f;
		}
		float num3 = Mathf.Floor((num2 - num) / 2f);
		if (num3 <= 1f)
		{
			return;
		}
		float num4 = (num2 - num) / num3;
		float num5 = num + (num2 - num) * 0.5f;
		Color color = base.color;
		float num6 = base.rectTransform.rect.height * 0.5f;
		Vector2 b = new Vector2(Mathf.Sin(num5 * ((float)Math.PI / 180f)), Mathf.Cos(num5 * ((float)Math.PI / 180f))) * border;
		for (float num7 = num; num7 < num2; num7 += num4)
		{
			if (debugDrawing)
			{
				color = ((!(color == Color.red)) ? Color.red : Color.white);
			}
			simpleVert.color = color;
			float num8 = Mathf.Sin(num7 * ((float)Math.PI / 180f));
			float num9 = Mathf.Cos(num7 * ((float)Math.PI / 180f));
			float num10 = num7 + num4;
			if (num10 > num2)
			{
				num10 = num2;
			}
			float num11 = Mathf.Sin(num10 * ((float)Math.PI / 180f));
			float num12 = Mathf.Cos(num10 * ((float)Math.PI / 180f));
			simpleVert.position = new Vector2(num8 * outerSize * num6, num9 * outerSize * num6) + b;
			vbo.Add(simpleVert);
			simpleVert.position = new Vector2(num11 * outerSize * num6, num12 * outerSize * num6) + b;
			vbo.Add(simpleVert);
			simpleVert.position = new Vector2(num11 * innerSize * num6, num12 * innerSize * num6) + b;
			vbo.Add(simpleVert);
			simpleVert.position = new Vector2(num8 * innerSize * num6, num9 * innerSize * num6) + b;
			vbo.Add(simpleVert);
		}
	}
}
