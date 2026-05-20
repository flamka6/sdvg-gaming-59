// DecompilerFi decompiler from Assembly-CSharp.dll class: PerformanceEnd
using UnityEngine;

public class PerformanceEnd : MonoBehaviour
{
	private void FixedUpdate()
	{
		Performance.profiler_Physics.Start();
	}

	private void Update()
	{
		Performance.profiler_Update.Stop();
		Performance.profiler_Animator.Start();
	}

	private void LateUpdate()
	{
		Performance.profiler_LateUpdate.Stop();
		Performance.profiler_Skinning.Start();
	}
}
