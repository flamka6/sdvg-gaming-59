// DecompilerFi decompiler from Assembly-CSharp.dll class: EACWarning
using EasyAntiCheat.Client;
using UnityEngine;
using UnityEngine.UI;

public class EACWarning : MonoBehaviour
{
	public GameObject panel;

	public Text errorText;

	private void Start()
	{
		panel.SetActive(value: false);
		InvokeRepeating("UpdateInfo", 10f, 5f);
	}

	private void UpdateInfo()
	{
		panel.SetActive(UpdateText());
	}

	private bool UpdateText()
	{
		if (Runtime.IsActive())
		{
			return false;
		}
		errorText.text = "Error: " + EAC.lastError;
		return true;
	}
}
