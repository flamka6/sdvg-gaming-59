// DecompilerFi decompiler from Assembly-CSharp.dll class: UIUnderlay
using UnityEngine;

public class UIUnderlay : SingletonComponent<UIUnderlay>
{
	public GameObject damageDirectional;

	public void DirectionalDamage(Vector3 pos)
	{
		if (!(SingletonComponent<MainCamera>.Instance == null))
		{
			GameObject gameObject = Object.Instantiate(damageDirectional);
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			Vector3 vector = SingletonComponent<MainCamera>.Instance.transform.worldToLocalMatrix.MultiplyPoint(pos);
			vector.y = 0f;
			vector.Normalize();
			RectTransform rectTransform = base.transform as RectTransform;
			RectTransform rectTransform2 = gameObject.transform as RectTransform;
			rectTransform2.anchoredPosition = RectProjectEdge(rectTransform.rect, new Vector2(vector.x, vector.z));
			float z = Mathf.Atan2(vector.x * -1f, vector.z) * 57.29578f;
			rectTransform2.localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}

	private Vector2 RectProjectEdge(Rect r, Vector2 v)
	{
		v = v.normalized * r.size.magnitude * 2f;
		v += r.center;
		v.x = Mathf.Clamp(v.x, r.xMin, r.xMax);
		v.y = Mathf.Clamp(v.y, r.yMin, r.yMax);
		return v;
	}
}
