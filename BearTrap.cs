// DecompilerFi decompiler from Assembly-CSharp.dll class: BearTrap
using UnityEngine;

[EntityMenuHost]
public class BearTrap : BaseCombatEntity
{
	protected Animator animator;

	private bool initialized;

	private GameObject hurtTarget;

	public bool Armed()
	{
		return HasFlag(Flags.On);
	}

	public override void Awake()
	{
		base.Awake();
		animator = GetComponent<Animator>();
	}

	[Menu.ShowIf("Menu_Arm_ShowIf")]
	[Menu("arm_beartrap", "Arm", "")]
	[Menu.Description("arm_beartrap_desc", "Arm the trap")]
	[Menu.Icon("rotate")]
	public void Arm_Beartrap(BasePlayer player)
	{
		ServerRPC("RPC_Arm");
	}

	public bool Menu_Arm_ShowIf(BasePlayer player)
	{
		return !Armed();
	}

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (!base.isServer)
		{
			if (!initialized)
			{
				animator.Play((!Armed()) ? "fired" : "armed");
				initialized = true;
			}
			animator.SetBool("armed", Armed());
		}
	}
}
