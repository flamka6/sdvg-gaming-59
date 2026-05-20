// DecompilerFi decompiler from Assembly-CSharp.dll class: ParticleEmitFromParentObject
using UnityEngine;

[ExecuteInEditMode]
public class ParticleEmitFromParentObject : MonoBehaviour
{
	private Bounds bounds;

	private void OnDrawGizmos()
	{
		if (base.transform.parent != null)
		{
			Bounds bounds = base.transform.parent.WorkoutRenderBounds();
			Gizmos.DrawWireCube(bounds.center, bounds.size);
		}
		UpdateRenderBounds();
	}

	private void OnEnable()
	{
		InvokeRepeating("UpdateRenderBounds", 0f, 0.5f);
	}

	private void UpdateRenderBounds()
	{
		if (!(base.transform.parent == null))
		{
			bounds = base.transform.parent.WorkoutRenderBounds();
		}
	}

	private void Update()
	{
		Transform parent = base.transform.parent;
		if (!(parent == null))
		{
			base.transform.localPosition = bounds.center - parent.position;
			base.transform.rotation = Quaternion.identity;
			base.transform.localScale = bounds.size;
		}
	}
}
