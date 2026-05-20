// DecompilerFi decompiler from Assembly-CSharp.dll class: ApplyDecorComponents
using UnityEngine;

public class ApplyDecorComponents : MonoBehaviour, INeedsToStartDisabled
{
	protected void Awake()
	{
		BaseEntity component = GetComponent<BaseEntity>();
		DecorComponent[] components = null;
		if (component.isClient)
		{
			components = PrefabAttribute.client.FindAll<DecorComponent>(component.prefabID);
		}
		base.transform.ApplyDecorComponents(components);
		UnityEngine.Object.Destroy(this);
	}
}
