// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_Billboard
using System;
using UnityEngine;

public class TOD_Billboard : MonoBehaviour
{
	public float Altitude;

	public float Azimuth;

	public float Distance = 1f;

	public float Size = 1f;

	public void EditorUpdate(TOD_Sky sky)
	{
		float theta = (90f - Altitude) * ((float)Math.PI / 180f);
		float phi = Azimuth * ((float)Math.PI / 180f);
		Vector3 localPosition = sky.OrbitalToUnity(Distance, theta, phi);
		base.transform.localPosition = localPosition;
		float num = 2f * Mathf.Tan((float)Math.PI / 90f * Size);
		Vector3 localScale = new Vector3(num, num, num);
		base.transform.localScale = localScale;
		base.transform.LookAt(sky.Components.DomeTransform.position, Vector3.up);
	}
}
