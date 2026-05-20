// DecompilerFi decompiler from Assembly-CSharp.dll class: LocalizeText
using UnityEngine;
using UnityEngine.UI;

public class LocalizeText : MonoBehaviour
{
	public enum SpecialMode
	{
		None,
		AllUppercase,
		AllLowercase
	}

	public string token;

	public string english;

	public string append;

	public SpecialMode specialMode;

	private string GetText(bool englishVersion)
	{
		string text = (!englishVersion) ? Translate.Get(token) : english;
		if (specialMode == SpecialMode.AllUppercase)
		{
			return text.ToUpper() + append;
		}
		if (specialMode == SpecialMode.AllLowercase)
		{
			return text.ToLower() + append;
		}
		return text + append;
	}

	private void OnEnable()
	{
		Text component = GetComponent<Text>();
		if ((bool)component)
		{
			component.text = GetText(englishVersion: false);
		}
	}

	private void OnValidate()
	{
		Text component = GetComponent<Text>();
		if ((bool)component)
		{
			component.text = GetText(englishVersion: true);
		}
	}
}
