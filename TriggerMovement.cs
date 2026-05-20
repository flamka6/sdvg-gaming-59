// DecompilerFi decompiler from Assembly-CSharp.dll class: TriggerMovement
using UnityEngine;

public class TriggerMovement : TriggerBase, IClientComponent
{
	public BaseEntity.MovementModify movementModify;

	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		BaseEntity baseEntity = obj.ToBaseEntity();
		if (baseEntity == null)
		{
			return null;
		}
		if (!baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}
}
