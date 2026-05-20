// DecompilerFi decompiler from Assembly-CSharp.dll class: TextVariable
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class TextVariable : MonoBehaviour, IClientComponent
{
	public VariableReference value;

	public string formatString = "{0}";

	public bool autoUpdate = true;

	internal Text text;

	internal object lastValue;

	private void OnEnable()
	{
		text = GetComponent<Text>();
		lastValue = null;
		RefreshValue();
	}

	private void Update()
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
		object obj = value.GetValue();
		if (obj != null && !object.Equals(obj, lastValue))
		{
			lastValue = obj;
			string b = string.Format(formatString, obj);
			if (text.text != b)
			{
				text.text = b;
			}
		}
	}
}
