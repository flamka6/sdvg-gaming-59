// DecompilerFi decompiler from Assembly-CSharp.dll class: AnimalAnimation
using System;
using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
	private const int maxSnapshots = 5;

	[NonSerialized]
	private float[] speedSnapshots;

	[NonSerialized]
	private int currentSnapshotIndex;

	public float debugMoveSpeed = -1f;

	private Animator animator;

	private Transform tx;

	private Vector3 lastPosition;

	private Quaternion lastRotation;

	private int id_Speed = Animator.StringToHash("speed");

	private float debugDistanceTraveled;

	private bool InRangeOfCamera(float dist)
	{
		if (!MainCamera.isValid)
		{
			return false;
		}
		return (base.transform.position - MainCamera.position).sqrMagnitude < dist * dist;
	}

	private void OnEnable()
	{
		speedSnapshots = new float[5];
		for (int i = 0; i < 5; i++)
		{
			speedSnapshots[i] = 0f;
		}
		animator = GetComponent<Animator>();
		tx = base.transform;
		lastPosition = tx.position;
		lastRotation = tx.rotation;
	}

	private void Update()
	{
		if (InRangeOfCamera(aianimation.qualitydistance))
		{
			if (aianimation.speedscale)
			{
				Vector3 position = tx.position;
				float f = Vector3.Distance(lastPosition, position) * 10f;
				AddSpeedSnapshot(f);
				float averageSpeed = GetAverageSpeed();
				animator.SetFloat(id_Speed, averageSpeed, 0.5f, Time.smoothDeltaTime);
				lastPosition = position;
			}
			DebugMoveForward();
			lastRotation = tx.rotation;
			if (aianimation.groundorient && base.transform.GetGroundInfoTerrainOnly(out Vector3 _, out Vector3 normal))
			{
				Vector3 direction = base.transform.InverseTransformDirection(normal).YZ3D();
				direction = base.transform.TransformDirection(direction);
				Quaternion to = TransformUtil.LookRotationForcedUp(base.transform.forward, direction);
				base.transform.rotation = Quaternion.Lerp(base.transform.rotation, to, 0.5f);
			}
		}
	}

	private void AddSpeedSnapshot(float f)
	{
		speedSnapshots[currentSnapshotIndex] = f;
		currentSnapshotIndex = (currentSnapshotIndex + 1) % 5;
	}

	private float GetAverageSpeed()
	{
		float num = 0f;
		float[] array = speedSnapshots;
		foreach (float num2 in array)
		{
			num += num2;
		}
		return num / 5f;
	}

	private void DebugMoveForward()
	{
		if (!(debugMoveSpeed < 0f))
		{
			Vector3 vector = tx.position + tx.forward * debugMoveSpeed * Time.deltaTime;
			debugDistanceTraveled += (vector - tx.position).magnitude;
			if (debugDistanceTraveled > 18f)
			{
				debugDistanceTraveled = 0f;
				tx.RotateAround(tx.position, Vector3.up, 180f);
			}
			tx.position = vector;
		}
	}
}
