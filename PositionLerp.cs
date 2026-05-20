// DecompilerFi decompiler from Assembly-CSharp.dll class: PositionLerp
using Network;
using System;
using UnityEngine;

public class PositionLerp : MonoBehaviour
{
	private TransformInterpolator interpolator = new TransformInterpolator();

	[NonSerialized]
	public BaseEntity srcEntity;

	[NonSerialized]
	public float lastUpdate;

	[NonSerialized]
	public float smoothedSpacing;

	public void Initialize(BaseEntity ent)
	{
		srcEntity = ent;
		smoothedSpacing = 0.1f;
	}

	public void Snapshot(float time, Vector3 position, Quaternion rotation)
	{
		lastUpdate = Time.realtimeSinceStartup;
		interpolator.Add(new TransformInterpolator.Entry
		{
			time = time,
			pos = position,
			rot = rotation
		});
		interpolator.Cull(Time.realtimeSinceStartup - 5f);
	}

	private void Update()
	{
		if (Net.cl == null || !Net.cl.IsConnected() || srcEntity == null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (client.lerp)
		{
			float num = interpolator.AverageTimeSpace();
			if (num > 0f)
			{
				smoothedSpacing = Mathf.Lerp(smoothedSpacing, num, Time.smoothDeltaTime * 2f);
			}
			TransformInterpolator.Entry entry = interpolator.Query(realtimeSinceStartup - smoothedSpacing - lerp.lerpDelay);
			srcEntity.UpdatePositionFromNetwork(entry.pos);
			srcEntity.UpdateRotationFromNetwork(entry.rot);
		}
		else
		{
			srcEntity.UpdatePositionFromNetwork(interpolator.lastEntry.pos);
			srcEntity.UpdateRotationFromNetwork(interpolator.lastEntry.rot);
		}
		if (Time.realtimeSinceStartup - lastUpdate > 5f)
		{
			base.enabled = false;
		}
	}
}
