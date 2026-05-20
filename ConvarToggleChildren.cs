// DecompilerFi decompiler from Assembly-CSharp.dll class: ConvarToggleChildren
using UnityEngine;

public class ConvarToggleChildren : MonoBehaviour
{
	public string ConvarName;

	public string ConvarEnabled = "True";

	private bool state;

	protected void Awake()
	{
		SetState(ConVar.GetString(ConvarName, string.Empty) == ConvarEnabled);
	}

	protected void Update()
	{
		bool flag = ConVar.GetString(ConvarName, string.Empty) == ConvarEnabled;
		if (state != flag)
		{
			SetState(flag);
		}
	}

	private void SetState(bool newState)
	{
		foreach (Transform item in base.transform)
		{
			item.gameObject.SetActive(newState);
		}
		state = newState;
	}
}
