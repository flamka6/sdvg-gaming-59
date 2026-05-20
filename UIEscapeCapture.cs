// DecompilerFi decompiler from Assembly-CSharp.dll class: UIEscapeCapture
using System.Collections.Generic;
using UnityEngine.Events;

public class UIEscapeCapture : ListComponent<UIEscapeCapture>
{
	public UnityEvent onEscape;

	public static bool EscapePressed()
	{
		using (List<UIEscapeCapture>.Enumerator enumerator = ListComponent<UIEscapeCapture>.InstanceList.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				UIEscapeCapture current = enumerator.Current;
				current.onEscape.Invoke();
				return true;
			}
		}
		return false;
	}
}
