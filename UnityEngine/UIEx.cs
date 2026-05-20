// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.UIEx
using UnityEngine.UI;

namespace UnityEngine
{
	public static class UIEx
	{
		public static Vector2 Unpivot(this RectTransform rect, Vector2 localPos)
		{
			float x = localPos.x;
			Vector2 pivot = rect.pivot;
			localPos.x = x + pivot.x * rect.rect.width;
			float y = localPos.y;
			Vector2 pivot2 = rect.pivot;
			localPos.y = y + pivot2.y * rect.rect.height;
			return localPos;
		}

		public static void CenterOnPosition(this ScrollRect scrollrect, Vector2 pos)
		{
			RectTransform rectTransform = scrollrect.transform as RectTransform;
			Vector3 localScale = scrollrect.content.localScale;
			float x = localScale.x;
			Vector3 localScale2 = scrollrect.content.localScale;
			Vector2 vector = new Vector2(x, localScale2.y);
			pos.x *= vector.x;
			pos.y *= vector.y;
			Vector2 vector2 = new Vector2(scrollrect.content.rect.width * vector.x - rectTransform.rect.width, scrollrect.content.rect.height * vector.y - rectTransform.rect.height);
			float num = pos.x / vector2.x;
			Vector2 pivot = scrollrect.content.pivot;
			pos.x = num + pivot.x;
			float num2 = pos.y / vector2.y;
			Vector2 pivot2 = scrollrect.content.pivot;
			pos.y = num2 + pivot2.y;
			if (scrollrect.movementType != 0)
			{
				pos.x = Mathf.Clamp(pos.x, 0f, 1f);
				pos.y = Mathf.Clamp(pos.y, 0f, 1f);
			}
			scrollrect.normalizedPosition = pos;
		}
	}
}
