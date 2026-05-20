// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityDisabled
using UnityEngine;

public class EntityDisabled : MonoBehaviour
{
	public void SetStatus(bool disabled)
	{
		if (disabled)
		{
			DoDisable();
		}
		else
		{
			DoEnable();
		}
	}

	private void DoDisable()
	{
		base.gameObject.SetHierarchyGroup("Disabled Entities", groupActive: false);
	}

	private void DoEnable()
	{
		base.gameObject.transform.parent = null;
	}
}
