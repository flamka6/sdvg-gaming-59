// DecompilerFi decompiler from Assembly-CSharp.dll class: TweakUIToggle
using UnityEngine;
using UnityEngine.UI;

public class TweakUIToggle : MonoBehaviour
{
	public Toggle toggleControl;

	public string convarName = "effects.motionblur";

	public bool inverse;

	internal ConsoleSystem.Command conVar;

	private void Start()
	{
		conVar = ConsoleSystem.Index.Find(convarName);
		if (conVar != null)
		{
			bool flag = conVar.GetBool();
			if (inverse)
			{
				flag = !flag;
			}
			toggleControl.isOn = flag;
		}
	}

	public void OnToggleChanged()
	{
		if (conVar != null)
		{
			bool flag = toggleControl.isOn;
			if (inverse)
			{
				flag = !flag;
			}
			if (conVar.GetBool() != flag)
			{
				conVar.SetBool(flag);
			}
		}
	}
}
