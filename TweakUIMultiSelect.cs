// DecompilerFi decompiler from Assembly-CSharp.dll class: TweakUIMultiSelect
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TweakUIMultiSelect : MonoBehaviour
{
	public ToggleGroup toggleGroup;

	public string convarName = "effects.motionblur";

	internal ConsoleSystem.Command conVar;

	private void Start()
	{
		conVar = ConsoleSystem.Index.Find(convarName);
		if (conVar != null)
		{
			string convarValue = conVar.GetString();
			toggleGroup.SetAllTogglesOff();
			foreach (Toggle item in toggleGroup.ActiveToggles())
			{
				UnityEngine.Debug.Log(item.name);
			}
			foreach (Toggle item2 in from x in toggleGroup.GetComponentsInChildren<Toggle>()
				where x.name == convarValue
				select x)
			{
				item2.isOn = true;
			}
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
			Toggle toggle = (from x in toggleGroup.GetComponentsInChildren<Toggle>()
				where x.isOn
				select x).FirstOrDefault();
			if (!(toggle == null) && !(conVar.GetString() == toggle.name))
			{
				conVar.SetString(toggle.name);
			}
		}
	}
}
