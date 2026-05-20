// DecompilerFi decompiler from Assembly-CSharp.dll class: UIPrefab
using UnityEngine;

public class UIPrefab : MonoBehaviour
{
	public GameObject prefabSource;

	internal GameObject createdGameObject;

	private void Awake()
	{
		if (!(prefabSource == null) && !(createdGameObject != null))
		{
			createdGameObject = UnityEngine.Object.Instantiate(prefabSource);
			createdGameObject.transform.SetParent(base.transform, worldPositionStays: false);
			createdGameObject.Identity();
		}
	}

	public void SetVisible(bool visible)
	{
		if (!(createdGameObject == null) && createdGameObject.activeSelf != visible)
		{
			createdGameObject.SetActive(visible);
		}
	}
}
