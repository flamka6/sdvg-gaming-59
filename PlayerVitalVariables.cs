// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerVitalVariables
using UnityEngine;

public class PlayerVitalVariables : MonoBehaviour
{
	public float health
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.health;
		}
	}

	public float healthFraction
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.healthFraction;
		}
	}

	public float hydration
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.metabolism.hydration.value;
		}
	}

	public float hydrationFraction
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.metabolism.hydration.Fraction();
		}
	}

	public float comfort
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.metabolism.comfort.value;
		}
	}

	public float calories
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.metabolism.calories.value;
		}
	}

	public float caloriesFraction
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return 0f;
			}
			return BasePlayer.LocalPlayer.metabolism.calories.Fraction();
		}
	}

	public PlayerMetabolism metabolism
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return null;
			}
			return BasePlayer.LocalPlayer.metabolism;
		}
	}

	public bool isBuildingBlocked
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return false;
			}
			return !BasePlayer.LocalPlayer.HasPlayerFlag(BasePlayer.PlayerFlags.HasBuildingPrivilege) && BasePlayer.LocalPlayer.HasPlayerFlag(BasePlayer.PlayerFlags.InBuildingPrivilege);
		}
	}

	public bool inBuildPrivlidge
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return false;
			}
			return BasePlayer.LocalPlayer.HasPlayerFlag(BasePlayer.PlayerFlags.HasBuildingPrivilege) && BasePlayer.LocalPlayer.HasPlayerFlag(BasePlayer.PlayerFlags.InBuildingPrivilege);
		}
	}
}
