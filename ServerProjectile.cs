// DecompilerFi decompiler from Assembly-CSharp.dll class: ServerProjectile
using UnityEngine;

public class ServerProjectile : EntityComponent<BaseEntity>, IServerComponent
{
	public Vector3 initialVelocity;

	public float drag;

	public float gravityModifier = 1f;

	public float speed = 15f;

	private Vector3 _currentVelocity = Vector3.zero;
}
