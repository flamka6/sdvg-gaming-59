// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModProjectile
using Rust;
using UnityEngine;

public class ItemModProjectile : MonoBehaviour
{
	public GameObjectRef projectileObject = new GameObjectRef();

	public AmmoTypes ammoType;

	public bool IsAmmo(AmmoTypes ammo)
	{
		return (ammoType & ammo) != (AmmoTypes)0;
	}
}
