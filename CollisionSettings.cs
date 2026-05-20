// DecompilerFi decompiler from Assembly-CSharp.dll class: CollisionSettings
using UnityEngine;

public class CollisionSettings : SingletonComponent<CollisionSettings>
{
	internal static CollisionSettings singleton;

	public LayerMask meleeAttack;

	public LayerMask bulletAttack;

	public LayerMask serverProjectile;

	public LayerMask buildAttack;

	public LayerMask playerMovement;

	public LayerMask playerUse;

	public LayerMask playerDeploy;

	public LayerMask playerBuildBlockers;

	public LayerMask playerBuildings;

	public static LayerMask MeleeAttack()
	{
		return SingletonComponent<CollisionSettings>.Instance.meleeAttack;
	}

	public static LayerMask BulletAttack()
	{
		return SingletonComponent<CollisionSettings>.Instance.bulletAttack;
	}

	public static LayerMask ServerProjectile()
	{
		return SingletonComponent<CollisionSettings>.Instance.serverProjectile;
	}

	public static LayerMask BuildAttack()
	{
		return SingletonComponent<CollisionSettings>.Instance.buildAttack;
	}

	public static LayerMask PlayerMovement()
	{
		return SingletonComponent<CollisionSettings>.Instance.playerMovement;
	}

	public static LayerMask PlayerUse()
	{
		return SingletonComponent<CollisionSettings>.Instance.playerUse;
	}

	public static LayerMask PlayerDeploy()
	{
		return SingletonComponent<CollisionSettings>.Instance.playerDeploy;
	}

	public static LayerMask PlayerBuildBlockers()
	{
		return SingletonComponent<CollisionSettings>.Instance.playerBuildBlockers;
	}

	public static LayerMask PlayerBuildings()
	{
		return SingletonComponent<CollisionSettings>.Instance.playerBuildings;
	}
}
