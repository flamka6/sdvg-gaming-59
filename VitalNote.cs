// DecompilerFi decompiler from Assembly-CSharp.dll class: VitalNote
using UnityEngine;
using UnityEngine.UI;

public class VitalNote : MonoBehaviour
{
	public enum Type
	{
		RawValues,
		Percentage,
		Temperature
	}

	public VariableReference metabolismVariable;

	public Type type;

	public bool inverted;

	public float overrideLow;

	public float overrideHigh;

	public FloatConditions showIf;

	internal Text valueText;

	internal Animator animator;

	internal bool isHidden;

	private void Awake()
	{
		valueText = base.transform.FindChildComponent<Text>("value");
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		if (!metabolismVariable.isValid)
		{
			Hide();
			return;
		}
		MetabolismAttribute value = metabolismVariable.GetValue<MetabolismAttribute>();
		if (type == Type.Percentage)
		{
			if (inverted)
			{
				float num = (1f - value.Fraction()) * 100f;
				if ((bool)valueText)
				{
					valueText.text = $"{num:0}%";
				}
				UpdateShow(num);
			}
			else
			{
				float num2 = value.Fraction() * 100f;
				if ((bool)valueText)
				{
					valueText.text = $"{num2:0}%";
				}
				UpdateShow(num2);
			}
		}
		else if (type == Type.Temperature)
		{
			if ((bool)valueText)
			{
				valueText.text = $"{value.value:0}°c";
			}
			UpdateShow(value.value);
		}
		else if (inverted)
		{
			if ((bool)valueText)
			{
				valueText.text = $"{value.max - value.value:N0}";
			}
			UpdateShow(value.max - value.value);
		}
		else
		{
			if ((bool)valueText)
			{
				valueText.text = $"{value.value:N0}";
			}
			UpdateShow(value.value);
		}
	}

	private void UpdateShow(float value)
	{
		if (showIf.AllTrue(value))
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
