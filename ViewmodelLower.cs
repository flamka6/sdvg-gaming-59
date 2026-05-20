// DecompilerFi decompiler from Assembly-CSharp.dll class: ViewmodelLower
using UnityEngine;

public class ViewmodelLower : MonoBehaviour
{
	public float downAngle = 20f;

	private float rotateAngle;

	private void Update()
	{
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (!(localPlayer == null))
		{
			bool flag = ShouldLower(localPlayer);
			rotateAngle = Mathf.Lerp(rotateAngle, (!flag) ? 0f : downAngle, Time.deltaTime * 10f);
		}
	}

	private bool ShouldLower(BasePlayer player)
	{
		return !player.CanAttack();
	}

	public void Apply(Transform viewmodelTransform)
	{
		viewmodelTransform.rotation *= Quaternion.Euler(rotateAngle, 0f, 0f);
	}
}
