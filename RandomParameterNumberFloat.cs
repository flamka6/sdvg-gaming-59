// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomParameterNumberFloat
using UnityEngine;

public class RandomParameterNumberFloat : StateMachineBehaviour
{
	public string parameterName;

	public int min;

	public int max;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.SetFloat(parameterName, Mathf.Floor(Random.Range(min, max)));
	}
}
