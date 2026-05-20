// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityHUDRender
using UnityEngine;

public class EntityHUDRender : MonoBehaviour
{
	internal BaseEntity cachedEntity;

	private void OnWillRenderObject()
	{
		if (Camera.current != Camera.main)
		{
			return;
		}
		if (cachedEntity == null)
		{
			cachedEntity = base.gameObject.ToBaseEntity();
			if (cachedEntity == null)
			{
				return;
			}
		}
		cachedEntity.OnRendered();
	}
}
