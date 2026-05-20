// DecompilerFi decompiler from Assembly-CSharp.dll class: RockMaterial
using UnityEngine;

public class RockMaterial : MonoBehaviour, INeedsToStartDisabled, IClientComponent
{
	public RockConfig config;

	protected void Awake()
	{
		SetMaterialPropertyBlock(config.GetMaterialPropertyBlock(base.transform.position));
		UnityEngine.Object.Destroy(this);
	}

	private void SetMaterialPropertyBlock(MaterialPropertyBlock properties)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			Vector2 mainTextureScale = renderer.sharedMaterial.mainTextureScale;
			Vector2 mainTextureOffset = renderer.sharedMaterial.mainTextureOffset;
			Vector2 a = mainTextureScale;
			Vector3 lossyScale = renderer.transform.lossyScale;
			mainTextureScale = a * lossyScale.y;
			properties.SetVector("_MainTex_ST", new Vector4(mainTextureScale.x, mainTextureScale.y, mainTextureOffset.x, mainTextureOffset.y));
			renderer.SetPropertyBlock(properties);
		}
	}
}
