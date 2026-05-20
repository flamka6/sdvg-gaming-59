// DecompilerFi decompiler from Assembly-CSharp.dll class: EffectParentToWeaponBone
using UnityEngine;

public class EffectParentToWeaponBone : MonoBehaviour, IEffect
{
	public string boneName;

	public virtual void SetupEffect(Effect effect)
	{
		if (base.transform.parent == null)
		{
			UnityEngine.Object.Destroy(null);
		}
		else if (!ApplyToViewModel())
		{
			PositionOnObject(base.transform.parent.gameObject);
		}
	}

	private bool ApplyToViewModel()
	{
		if (BaseViewModel.ActiveModel == null)
		{
			return false;
		}
		BaseEntity baseEntity = base.transform.parent.gameObject.ToBaseEntity();
		if (baseEntity == null)
		{
			return false;
		}
		BaseEntity parentEntity = baseEntity.GetParentEntity();
		if (parentEntity == null)
		{
			return false;
		}
		BasePlayer basePlayer = parentEntity.ToPlayer();
		if (basePlayer == null)
		{
			return false;
		}
		if (!basePlayer.IsLocalPlayer())
		{
			return false;
		}
		if (!basePlayer.InFirstPersonMode())
		{
			return false;
		}
		PositionOnObject(BaseViewModel.ActiveModel.gameObject);
		return true;
	}

	private void PositionOnObject(GameObject wm)
	{
		Transform transform = wm.transform.FindChildRecursive(boneName);
		if (transform == null)
		{
			transform = wm.transform;
		}
		base.transform.parent = transform;
		base.gameObject.Identity();
	}
}
