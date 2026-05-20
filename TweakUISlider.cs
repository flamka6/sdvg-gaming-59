// DecompilerFi decompiler from Assembly-CSharp.dll class: TweakUISlider
using UnityEngine;
using UnityEngine.UI;

public class TweakUISlider : MonoBehaviour
{
	public Slider sliderControl;

	public Text textControl;

	public string convarName = "effects.motionblur";

	internal ConsoleSystem.Command conVar;

	private void Start()
	{
		conVar = ConsoleSystem.Index.Find(convarName);
		if (conVar != null)
		{
			float @float = conVar.GetFloat();
			sliderControl.value = @float;
			UpdateTextValue();
		}
		else
		{
			UnityEngine.Debug.LogWarning("Tweak Slider Convar Missing: " + convarName);
		}
	}

	public void OnChanged()
	{
		if (conVar != null)
		{
			float value = sliderControl.value;
			if (conVar.GetFloat() != value)
			{
				conVar.SetFloat(value);
				UpdateTextValue();
			}
		}
	}

	private void UpdateTextValue()
	{
		if (sliderControl.wholeNumbers)
		{
			textControl.text = sliderControl.value.ToString("N0");
		}
		else
		{
			textControl.text = sliderControl.value.ToString("0.00");
		}
	}
}
