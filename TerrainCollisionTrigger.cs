// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainCollisionTrigger
using UnityEngine;

public class TerrainCollisionTrigger : MonoBehaviour
{
	public Vector3 Size = Vector3.one;

	private BoxCollider trigger;

	protected void OnDrawGizmosSelected()
	{
		GizmosUtil.DrawCube(base.transform.position, Size, base.transform.rotation);
	}

	protected void Awake()
	{
		trigger = base.gameObject.AddComponent<BoxCollider>();
		trigger.isTrigger = true;
		trigger.size = Size;
	}

	protected void OnTriggerEnter(Collider other)
	{
		if ((bool)TerrainMeta.Collision)
		{
			TerrainMeta.Collision.SetIgnore(other, trigger);
		}
	}

	protected void OnTriggerExit(Collider other)
	{
		if ((bool)TerrainMeta.Collision)
		{
			TerrainMeta.Collision.SetIgnore(other, trigger, ignore: false);
		}
	}
}
