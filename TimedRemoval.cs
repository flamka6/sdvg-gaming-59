// DecompilerFi decompiler from Assembly-CSharp.dll class: TimedRemoval
using UnityEngine;

public class TimedRemoval : MonoBehaviour, INeedsToStartDisabled
{
	public UnityEngine.Object objectToDestroy;

	public float removeDelay = 1f;

	private void OnEnable()
	{
		UnityEngine.Object.Destroy(objectToDestroy, removeDelay);
	}
}
