// DecompilerFi decompiler from Assembly-CSharp.dll class: CC_Wiggle
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Wiggle")]
public class CC_Wiggle : CC_Base
{
	public float timer;

	public float speed = 1f;

	public float scale = 12f;

	private void Update()
	{
		timer += speed * Time.deltaTime;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat("_timer", timer);
		base.material.SetFloat("_scale", scale);
		Graphics.Blit(source, destination, base.material);
	}
}
