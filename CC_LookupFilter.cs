// DecompilerFi decompiler from Assembly-CSharp.dll class: CC_LookupFilter
using UnityEngine;

[AddComponentMenu("Colorful/Lookup Filter (Color Grading)")]
[ExecuteInEditMode]
public class CC_LookupFilter : CC_Base
{
	public Texture lookupTexture;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (lookupTexture == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetTexture("_LookupTex", lookupTexture);
		Graphics.Blit(source, destination, base.material);
	}
}
