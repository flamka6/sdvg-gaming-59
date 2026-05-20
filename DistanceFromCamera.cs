// DecompilerFi decompiler from Assembly-CSharp.dll class: DistanceFromCamera
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class DistanceFromCamera
{
	public float viewAngleInfluence;

	public float distance = 4096f;

	public float lookDot;

	public float distanceViewAngle = 4096f;

	internal Vector3 position;

	internal Transform transform;

	internal static List<DistanceFromCamera> list = new List<DistanceFromCamera>();

	internal static List<DistanceFromCamera> transformList = new List<DistanceFromCamera>();

	internal static IAsyncResult threadresult = null;

	public DistanceFromCamera(Vector3 position, float viewAngleInfluence = 10f)
	{
		this.viewAngleInfluence = viewAngleInfluence;
		this.position = position;
		lock (list)
		{
			list.Add(this);
		}
	}

	public DistanceFromCamera(Transform tx, float viewAngleInfluence = 10f)
	{
		this.viewAngleInfluence = viewAngleInfluence;
		transform = tx;
		lock (list)
		{
			list.Add(this);
			transformList.Add(this);
		}
	}

	public void Remove()
	{
		lock (list)
		{
			list.Remove(this);
			transformList.Remove(this);
		}
	}

	internal void Update(Vector3 pos, Vector3 forward)
	{
		lock (this)
		{
			Vector3 vector = pos - position;
			distance = vector.magnitude;
			lookDot = Vector3.Dot(vector.normalized, forward) + 1f;
			distanceViewAngle = Mathf.Pow(lookDot, 0.5f) * viewAngleInfluence + distance;
		}
	}

	public int CompareDistanceViewAngle(DistanceFromCamera other)
	{
		return distanceViewAngle.CompareTo(other.distanceViewAngle);
	}

	public static void Cycle()
	{
		Camera mainCamera = MainCamera.mainCamera;
		if (mainCamera == null || (threadresult != null && !threadresult.IsCompleted))
		{
			return;
		}
		for (int i = 0; i < transformList.Count; i++)
		{
			if (transformList[i].transform == null)
			{
				return;
			}
			transformList[i].position = transformList[i].transform.position;
		}
		if (list.Count != 0)
		{
			Vector3 pos = mainCamera.transform.position;
			Vector3 forward = mainCamera.transform.forward;
			Action action = delegate
			{
				lock (list)
				{
					for (int j = 0; j < list.Count; j++)
					{
						list[j].Update(pos, forward);
					}
					Thread.Sleep(2);
				}
			};
			threadresult = action.BeginInvoke(null, null);
		}
	}
}
