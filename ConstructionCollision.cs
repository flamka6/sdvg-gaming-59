// DecompilerFi decompiler from Assembly-CSharp.dll class: ConstructionCollision
using UnityEngine;

public class ConstructionCollision : MonoBehaviour, IPrefabPreProcess
{
	public bool DontBlockOnOpen;

	internal Collider _collider;

	public Bounds bounds => _collider.bounds;

	public void Awake()
	{
		_collider = GetComponent<Collider>();
	}

	public void UpdateLayer(bool isOpen)
	{
		if (DontBlockOnOpen && isOpen)
		{
			base.gameObject.layer = LayerMask.NameToLayer("Construction Trigger");
			return;
		}
		int num = LayerMask.NameToLayer("Construction");
		if (base.gameObject.layer != num)
		{
			DontBecomeSolidWithPlayerInside.Register(base.gameObject);
			base.gameObject.layer = num;
		}
	}

	public void SetGrade(ConstructionGrade grade)
	{
		if (!(grade.gradeBase.physicMaterial == null) && !(_collider == null))
		{
			_collider.sharedMaterial = grade.gradeBase.physicMaterial;
			if ((bool)grade.collisionMeshOverride)
			{
				MeshCollider meshCollider = _collider as MeshCollider;
				meshCollider.sharedMesh = grade.collisionMeshOverride;
			}
		}
	}

	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		UnityEngine.Object.DestroyImmediate(GetComponent<MeshRenderer>(), allowDestroyingAssets: true);
		UnityEngine.Object.DestroyImmediate(GetComponent<MeshFilter>(), allowDestroyingAssets: true);
	}
}
