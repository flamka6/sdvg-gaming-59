// DecompilerFi decompiler from Assembly-CSharp.dll class: StaminaAttribute
using System;

[Serializable]
public class StaminaAttribute : MetabolismAttribute
{
	public float gallopDuration = 30f;

	public float recoveryTime = 60f;

	private NPCLocomotion locomotion;

	private float recoveryRate;

	public bool canGallop
	{
		get;
		protected set;
	}

	public void Init(NPCLocomotion locomotion)
	{
		this.locomotion = locomotion;
		min = 0f;
		max = gallopDuration;
		startMin = max;
		startMax = max;
		value = max;
		recoveryRate = max / recoveryTime;
		canGallop = true;
	}

	public void Deplete(float distanceSqr, float time)
	{
		float num = locomotion.trotSpeed * time;
		float num2 = distanceSqr - num * num;
		if (num2 > 0f)
		{
			Add(0f - time - recoveryRate * time);
			if (value <= 0f)
			{
				canGallop = false;
			}
		}
	}

	public void Run(float time)
	{
		Add(recoveryRate * time);
		if (value >= max)
		{
			canGallop = true;
		}
	}
}
