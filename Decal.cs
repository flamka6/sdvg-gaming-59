// DecompilerFi decompiler from Assembly-CSharp.dll class: Decal
using UnityEngine;

public class Decal : MonoBehaviour, IClientComponent
{
	internal Projector projector;

	internal DistanceFromCamera distanceFromCamera;

	public void Init(Material decalMaterial, float size, Decals.Target target, float timeOut)
	{
		if (projector == null)
		{
			projector = base.gameObject.AddComponent<Projector>();
		}
		projector.orthographic = true;
		projector.orthographicSize = size;
		projector.material = decalMaterial;
		size = Mathf.Max(size, 0.2f);
		projector.nearClipPlane = size * -1f;
		projector.farClipPlane = size * 1f;
		projector.ignoreLayers = ~Decals.GetMask(target);
		distanceFromCamera = new DistanceFromCamera(base.transform.position);
		Decals.OnDecalCreated(this);
		if (timeOut < 0f)
		{
			timeOut = 120f;
		}
		Invoke("Retire", timeOut);
	}

	public void Retire()
	{
		Decals.OnDecalDestroyed(this);
		distanceFromCamera.Remove();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Show()
	{
		if (!(projector == null) && !projector.enabled)
		{
			projector.enabled = true;
		}
	}

	public void Hide()
	{
		if (!(projector == null) && projector.enabled)
		{
			projector.enabled = false;
		}
	}
}
