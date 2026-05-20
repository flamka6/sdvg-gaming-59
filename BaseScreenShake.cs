// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseScreenShake
using System.Collections.Generic;
using UnityEngine;

public class BaseScreenShake : MonoBehaviour
{
	public static List<BaseScreenShake> list = new List<BaseScreenShake>();

	public float length = 2f;

	internal float timeTaken;

	public static void Apply(Camera cam, BaseViewModel viewmodel)
	{
		foreach (BaseScreenShake item in list)
		{
			item.Run(cam, viewmodel);
		}
	}

	private void OnEnable()
	{
		list.Add(this);
	}

	private void OnDisable()
	{
		list.Remove(this);
	}

	public virtual void Run(Camera cam, BaseViewModel viewmodel)
	{
		if (!(timeTaken > length))
		{
			timeTaken += Time.deltaTime;
			float delta = Mathf.InverseLerp(0f, length, timeTaken);
			Run(delta, cam, viewmodel);
		}
	}

	public virtual void Run(float delta, Camera cam, BaseViewModel viewmodel)
	{
	}
}
