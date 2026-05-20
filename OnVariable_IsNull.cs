// DecompilerFi decompiler from Assembly-CSharp.dll class: OnVariable_IsNull
using UnityEngine;
using UnityEngine.Events;

[ExecuteInEditMode]
public class OnVariable_IsNull : MonoBehaviour, IClientComponent
{
	public VariableReference value;

	public UnityEvent onTrue;

	public UnityEvent onFalse;

	public bool firstRun;

	public bool lastResult;

	public virtual void RefreshValue()
	{
		if (value == null)
		{
			OnTrue();
			return;
		}
		object obj = value.GetValue();
		if (obj == null)
		{
			OnTrue();
		}
		else
		{
			OnFalse();
		}
	}

	private void OnTrue()
	{
		if (!lastResult || firstRun)
		{
			lastResult = true;
			onTrue.Invoke();
		}
	}

	private void OnFalse()
	{
		if (lastResult || firstRun)
		{
			lastResult = false;
			onFalse.Invoke();
		}
	}
}
