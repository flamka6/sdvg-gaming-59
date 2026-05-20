// DecompilerFi decompiler from Assembly-CSharp.dll class: ConsoleUI
using Facepunch;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConsoleUI : MonoBehaviour
{
	public Text text;

	public InputField inputField;

	public Color errorColor;

	public Color warningColor;

	public Color inputColor;

	private void Start()
	{
		Output.Install();
		Output.OnMessage += OutputHandler_OnMessage;
	}

	private void OnDisable()
	{
		if ((bool)EventSystem.current)
		{
			EventSystem.current.SetSelectedGameObject(null, null);
		}
	}

	private void OnOpenDevTools()
	{
		inputField.text = string.Empty;
		if ((bool)EventSystem.current)
		{
			EventSystem.current.SetSelectedGameObject(null, null);
		}
		Invoke("SetSelected", 0.1f);
	}

	private void OutputHandler_OnMessage(string message, string stack, LogType type = LogType.Error)
	{
		if (type == LogType.Error)
		{
			message = "<color=#" + ((Color32)errorColor).ToHex() + ">" + message + "</color>";
		}
		if (type == LogType.Warning)
		{
			message = "<color=#" + ((Color32)warningColor).ToHex() + ">" + message + "</color>";
		}
		Text obj = text;
		obj.text = obj.text + "\n" + message;
		string[] array = text.text.Split('\n');
		int num = 100;
		if (array.Length > num)
		{
			text.text = string.Join("\n", array, array.Length - num, num);
		}
	}

	[ContextMenu("Connect to Server")]
	public void ConnectToServer()
	{
		SubmitCommand("connect 127.0.0.1:28016");
	}

	public void SubmitCommand(string command)
	{
		if (!string.IsNullOrEmpty(command))
		{
			Text obj = this.text;
			string text = obj.text;
			obj.text = text + "\n> <color=#" + ((Color32)inputColor).ToHex() + ">" + command + "</color>";
			inputField.text = string.Empty;
			Invoke("SetSelected", 0.05f);
			ConsoleSystem.Run.Client.Normal(command);
		}
	}

	private void SetSelected()
	{
		if (!(EventSystem.current == null))
		{
			EventSystem.current.SetSelectedGameObject(null, null);
			EventSystem.current.SetSelectedGameObject(inputField.gameObject, null);
		}
	}
}
