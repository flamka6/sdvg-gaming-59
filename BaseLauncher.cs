// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseLauncher
using UnityEngine;

public class BaseLauncher : BaseProjectile
{
	public override void LaunchProjectile()
	{
		Vector3 vector = base.ownerPlayer.eyes.Forward();
		if (aimCone > 0f)
		{
			Quaternion rotation = base.ownerPlayer.eyes.rotation;
			rotation = Quaternion.Euler(Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f), Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f), Random.Range((0f - aimCone) * 0.5f, aimCone * 0.5f)) * rotation;
			vector = rotation * Vector3.forward;
		}
		ServerRPC("SV_Launch", base.ownerPlayer.eyes.position, vector);
	}
}
