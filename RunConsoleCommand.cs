// DecompilerFi decompiler from Assembly-CSharp.dll class: RunConsoleCommand
using UnityEngine;

public class RunConsoleCommand : MonoBehaviour
{
	public void ClientRun(string command)
	{
		ConsoleSystem.Run.Client.Normal(command);
	}
}
