// DecompilerFi decompiler from Assembly-CSharp.dll class: NetworkInfoGeneralText
using Network;
using UnityEngine;
using UnityEngine.UI;

public class NetworkInfoGeneralText : MonoBehaviour
{
	public Text text;

	private void Update()
	{
		UpdateText();
	}

	private void UpdateText()
	{
		string str = string.Empty;
		if (Net.cl != null)
		{
			str += "Client\n";
			str += Net.cl.GetDebug(null);
			str += "\n";
		}
		text.text = str;
	}

	private static string ChannelStat(int window, int left)
	{
		return $"{left}/{window}";
	}
}
