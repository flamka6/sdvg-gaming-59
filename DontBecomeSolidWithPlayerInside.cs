// DecompilerFi decompiler from Assembly-CSharp.dll class: DontBecomeSolidWithPlayerInside
using UnityEngine;

public class DontBecomeSolidWithPlayerInside : MonoBehaviour, IClientComponent
{
	internal Collider[] colliders = new Collider[2];

	private void Start()
	{
		colliders[0] = GetPlayerCollider();
		if (colliders[0] == null || !colliders[0].enabled)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		float num = Vector3.Distance(colliders[0].transform.position, base.transform.position);
		if (num > 10f)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		colliders[1] = GetComponent<Collider>();
		if (colliders[1] == null || !colliders[1].enabled || colliders[1].isTrigger)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			Physics.IgnoreCollision(colliders[0], colliders[1], ignore: true);
		}
	}

	private void Update()
	{
		if (ShouldStopIgnoring())
		{
			if ((bool)colliders[0] && colliders[0].enabled && colliders[0].gameObject.activeInHierarchy && (bool)colliders[1] && colliders[1].enabled && colliders[1].gameObject.activeInHierarchy)
			{
				Physics.IgnoreCollision(colliders[0], colliders[1], ignore: false);
			}
			UnityEngine.Object.Destroy(this);
		}
	}

	private bool ShouldStopIgnoring()
	{
		if (colliders[0] == null)
		{
			return true;
		}
		if (colliders[1] == null)
		{
			return true;
		}
		if (colliders[0].bounds.Intersects(colliders[1].bounds))
		{
			return false;
		}
		return true;
	}

	private static Collider GetPlayerCollider()
	{
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (!localPlayer.IsValid())
		{
			return null;
		}
		if (localPlayer.IsDead())
		{
			return null;
		}
		if (!localPlayer.CanMove())
		{
			return null;
		}
		if (localPlayer.movement == null)
		{
			return null;
		}
		return localPlayer.movement.GetCollider();
	}

	public static void Register(GameObject obj)
	{
		Collider playerCollider = GetPlayerCollider();
		if (playerCollider == null)
		{
			return;
		}
		float num = Vector3.Distance(playerCollider.transform.position, obj.transform.position);
		if (num > 10f)
		{
			return;
		}
		Collider[] componentsInChildren = obj.GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			if (!collider.isTrigger && collider.bounds.Intersects(playerCollider.bounds))
			{
				collider.gameObject.AddComponent<DontBecomeSolidWithPlayerInside>();
			}
		}
	}
}
