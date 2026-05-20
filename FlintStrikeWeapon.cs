// DecompilerFi decompiler from Assembly-CSharp.dll class: FlintStrikeWeapon
using UnityEngine;

public class FlintStrikeWeapon : BaseProjectile
{
	private bool _didSparkThisFrame;

	private bool _isStriking;

	public float successFraction = 0.5f;

	public RecoilProperties strikeRecoil;

	private int strikes;

	public override void DoAttack()
	{
		if (timeSinceLastAttack < repeatDelay)
		{
			return;
		}
		BasePlayer ownerPlayer = base.ownerPlayer;
		if (ownerPlayer == null)
		{
			return;
		}
		if (primaryMagazine.contents <= 0 && ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY))
		{
			DryFire();
		}
		else if (!ownerPlayer.input.state.IsDown(BUTTON.FIRE_PRIMARY))
		{
			if (_isStriking)
			{
				_isStriking = false;
				timeSinceLastAttack = repeatDelay - 0.5f;
				if ((bool)viewModel && (bool)viewModel.instance)
				{
					viewModel.instance.CrossFade("Idle", 0.1f);
				}
			}
		}
		else if (_isStriking)
		{
			if (_didSparkThisFrame)
			{
				base.DoAttack();
				strikes = 0;
				_isStriking = false;
				_didSparkThisFrame = false;
			}
		}
		else
		{
			_isStriking = true;
			if ((bool)viewModel && (bool)viewModel.instance)
			{
				viewModel.instance.CrossFade("attack2", 0.1f);
			}
		}
	}

	public override void OnViewmodelEvent(string name)
	{
		base.OnViewmodelEvent(name);
		if (name == "SparkStrike" && _isStriking)
		{
			Effect.client.Run("fx/weapons/vm_eoka_pistol/flint_spark", base.gameObject);
			AddPunch(new Vector3(Random.Range(strikeRecoil.recoilPitchMin, strikeRecoil.recoilPitchMax), Random.Range(strikeRecoil.recoilYawMin, strikeRecoil.recoilYawMax), 0f), Random.Range(strikeRecoil.timeToTakeMin, strikeRecoil.timeToTakeMax));
			if (Random.Range(0f, 1f) <= successFraction + (float)strikes * 0.05f)
			{
				_didSparkThisFrame = true;
			}
			else
			{
				strikes++;
			}
		}
	}
}
