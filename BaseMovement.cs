// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseMovement
using System;
using UnityEngine;

public class BaseMovement : MonoBehaviour
{
	[NonSerialized]
	public bool adminCheat;

	protected BasePlayer Owner;

	public bool IsRunning
	{
		get;
		protected set;
	}

	public bool IsDucked
	{
		get;
		protected set;
	}

	public bool IsGrounded
	{
		get;
		protected set;
	}

	public virtual Collider GetCollider()
	{
		return null;
	}

	public virtual void Init(BasePlayer player)
	{
		Owner = player;
	}

	public virtual void BlockSprint(float duration)
	{
	}

	public virtual void ClientInput(InputState state, ModelState modelState, float fTickRate)
	{
	}

	public virtual void DoFixedUpdate(ModelState modelState)
	{
	}

	public virtual void FrameUpdate(BasePlayer player, ModelState modelState)
	{
		if (player.CanMove())
		{
			player.transform.position = base.transform.position;
		}
		else
		{
			base.transform.position = player.transform.position;
		}
	}

	public virtual void TeleportTo(Vector3 position, BasePlayer player)
	{
		base.transform.position = position;
		player.transform.position = position;
	}

	public virtual void Push(Vector3 velocity)
	{
	}
}
