// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityItem_RotateWhenOn
using System;
using System.Collections;
using UnityEngine;

public class EntityItem_RotateWhenOn : EntityComponent<BaseEntity>
{
	[Serializable]
	public class State
	{
		public Vector3 rotation = default(Vector3);

		public float timeToTake = 2f;

		public AnimationCurve animationCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

		public string effectOnStart = string.Empty;

		public string effectOnFinish = string.Empty;
	}

	public State on;

	public State off;

	internal bool currentlyOn;

	internal bool stateInitialized;

	private void OnEnable()
	{
		if (!(base.baseEntity == null))
		{
			DoInitialize(base.baseEntity);
		}
	}

	private void DoInitialize(BaseEntity entity)
	{
		if (entity.IsOpen())
		{
			base.transform.localRotation = Quaternion.Euler(on.rotation);
		}
		else
		{
			base.transform.localRotation = Quaternion.Euler(off.rotation);
		}
		stateInitialized = true;
	}

	public void OnPostNetworkUpdate(BaseEntity entity)
	{
		if (!stateInitialized)
		{
			DoInitialize(entity);
		}
		else if (entity.IsOpen())
		{
			if (ConsoleGlobal.developer > 0)
			{
				DDraw.Text("DoOpen", base.transform.position, Color.white, 2f);
			}
			DoOpen();
		}
		else
		{
			if (ConsoleGlobal.developer > 0)
			{
				DDraw.Text("DoClose", base.transform.position, Color.white, 2f);
			}
			DoClose();
		}
	}

	public void DoOpen()
	{
		if (!currentlyOn)
		{
			currentlyOn = true;
			StopAllCoroutines();
			StartCoroutine(RotateTo(on));
		}
	}

	public void DoClose()
	{
		if (currentlyOn)
		{
			currentlyOn = false;
			StopAllCoroutines();
			StartCoroutine(RotateTo(off));
		}
	}

	private IEnumerator RotateTo(State state)
	{
		if (state.effectOnStart != string.Empty)
		{
			Effect.client.Run("fx/" + state.effectOnStart, base.transform.position, base.transform.forward);
		}
		Quaternion start = base.transform.localRotation;
		Quaternion target = Quaternion.Euler(state.rotation);
		float TimeTaken = 0f;
		while (TimeTaken < state.timeToTake)
		{
			float delta2 = Mathf.InverseLerp(0f, state.timeToTake, TimeTaken);
			delta2 = state.animationCurve.Evaluate(delta2);
			base.transform.localRotation = Quaternion.Slerp(start, target, delta2);
			TimeTaken += Time.deltaTime;
			yield return null;
		}
		base.transform.localRotation = target;
		if (state.effectOnFinish != string.Empty)
		{
			Effect.client.Run("fx/" + state.effectOnFinish, base.transform.position, base.transform.forward);
		}
	}
}
