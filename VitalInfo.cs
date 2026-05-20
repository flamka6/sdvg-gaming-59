// DecompilerFi decompiler from Assembly-CSharp.dll class: VitalInfo
using UnityEngine;

public class VitalInfo : MonoBehaviour
{
	public VariableReference boolVariable;

	public bool invert;

	internal Animator animator;

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		if (!boolVariable.isValid)
		{
			Hide();
			return;
		}
		bool flag = boolVariable.GetValue<bool>();
		if (invert)
		{
			flag = !flag;
		}
		if (flag)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	private void Hide()
	{
		animator.SetBool("show", value: false);
	}

	private void Show()
	{
		animator.SetBool("show", value: true);
	}
}
