// DecompilerFi decompiler from Assembly-CSharp.dll class: FilledImageVariable
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class FilledImageVariable : MonoBehaviour, IClientComponent
{
	public VariableReference value;

	public bool autoUpdate;

	internal Image image;

	internal float lastValue;

	private void OnEnable()
	{
		image = GetComponent<Image>();
		lastValue = 0f;
		RefreshValue();
	}

	public void Update()
	{
		if (autoUpdate)
		{
			RefreshValue();
		}
	}

	public void RefreshValue()
	{
		if (value == null)
		{
			return;
		}
		float num = value.GetValue<float>();
		if (num != lastValue)
		{
			lastValue = num;
			if (image.fillAmount != lastValue)
			{
				image.fillAmount = lastValue;
			}
		}
	}
}
