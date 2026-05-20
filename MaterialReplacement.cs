// DecompilerFi decompiler from Assembly-CSharp.dll class: MaterialReplacement
using UnityEngine;

public class MaterialReplacement : MonoBehaviour
{
	public Material replacement;

	protected Material[] previous;

	public static void ReplaceRecursive(GameObject go, Material mat)
	{
		Renderer[] componentsInChildren = go.transform.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer is ParticleSystemRenderer))
			{
				MaterialReplacement materialReplacement = renderer.gameObject.AddComponent<MaterialReplacement>();
				materialReplacement.Replace(mat);
			}
		}
	}

	public static void Reset(GameObject go)
	{
		MaterialReplacement[] componentsInChildren = go.GetComponentsInChildren<MaterialReplacement>(includeInactive: true);
		foreach (MaterialReplacement obj in componentsInChildren)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	private void OnEnable()
	{
		if ((bool)replacement)
		{
			Replace(replacement);
		}
	}

	private void Replace(Material mat)
	{
		replacement = mat;
		Renderer component = GetComponent<Renderer>();
		if ((bool)component)
		{
			previous = component.sharedMaterials;
			Material[] array = new Material[previous.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = replacement;
			}
			component.sharedMaterials = array;
		}
	}

	private void OnDisable()
	{
		Renderer component = GetComponent<Renderer>();
		if ((bool)component)
		{
			component.sharedMaterials = previous;
		}
	}
}
