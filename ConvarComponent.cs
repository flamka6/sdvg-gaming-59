// DecompilerFi decompiler from Assembly-CSharp.dll class: ConvarComponent
using System;
using System.Collections.Generic;
using UnityEngine;

public class ConvarComponent : MonoBehaviour
{
	[Serializable]
	public class ConvarEvent
	{
		public string convar;

		public string on;

		public MonoBehaviour component;

		internal ConsoleSystem.Command cmd;

		public void OnEnable()
		{
			cmd = ConsoleSystem.Index.Find(convar);
			if (cmd != null)
			{
				cmd.OnValueChanged += cmd_OnValueChanged;
				cmd_OnValueChanged(cmd);
			}
		}

		private void cmd_OnValueChanged(ConsoleSystem.Command obj)
		{
			bool flag = obj.GetString() == on;
			if (component.enabled != flag)
			{
				component.enabled = flag;
			}
		}

		public void OnDisable()
		{
			if (cmd != null)
			{
				cmd.OnValueChanged -= cmd_OnValueChanged;
			}
		}
	}

	public bool runOnServer = true;

	public bool runOnClient = true;

	public List<ConvarEvent> list = new List<ConvarEvent>();

	private void OnEnable()
	{
		if (runOnClient)
		{
			foreach (ConvarEvent item in list)
			{
				item.OnEnable();
			}
		}
	}

	private void OnDisable()
	{
		foreach (ConvarEvent item in list)
		{
			item.OnDisable();
		}
	}
}
