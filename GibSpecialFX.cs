// DecompilerFi decompiler from Assembly-CSharp.dll class: GibSpecialFX
using UnityEngine;

public class GibSpecialFX : MonoBehaviour
{
	public GameObject impactEffect;

	public void Setup(PhysicMaterial physicsMaterial)
	{
		if (impactEffect == null)
		{
			impactEffect = (GameObject)Resources.Load(GetGibEffect(physicsMaterial), typeof(GameObject));
		}
		SpawnEffect(base.transform.position, UnityEngine.Random.rotation);
	}

	private string GetGibEffect(PhysicMaterial mat)
	{
		switch (mat.name)
		{
		case "Wood":
			return "Prefabs/fx/building/wood_gib";
		case "Concrete":
			return "Prefabs/fx/building/stone_gib";
		case "Metal":
			return "Prefabs/fx/building/metal_sheet_gib";
		case "Rock":
			return "Prefabs/fx/building/stone_gib";
		case "Flesh":
			return "Prefabs/fx/building/wood_gib";
		default:
			return "Prefabs/fx/building/wood_gib";
		}
	}

	private void SpawnEffect(Vector3 position, Quaternion angle)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(impactEffect, position, angle);
		gameObject.transform.parent = base.transform;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.contacts != null && collision.contacts.Length != 0)
		{
			Rigidbody rigidbody = collision.rigidbody;
			if (!(rigidbody == null) && !(rigidbody.velocity.magnitude < 2f))
			{
				Quaternion angle = Quaternion.LookRotation(collision.contacts[0].normal);
				SpawnEffect(base.transform.position, angle);
			}
		}
	}
}
