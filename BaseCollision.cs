// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseCollision
using System.Collections.Generic;
using UnityEngine;

public class BaseCollision : MonoBehaviour
{
	public BaseEntity Owner;

	public Model model;

	public virtual void Initialize()
	{
	}

	public virtual void TraceTest(HitTest test, List<GameTrace.TraceInfo> hits)
	{
	}

	public void CustomTraceTest(HitTest test, List<GameTrace.TraceInfo> hits)
	{
		TraceTest(test, hits);
	}
}
