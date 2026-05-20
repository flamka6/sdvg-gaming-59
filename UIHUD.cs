// DecompilerFi decompiler from Assembly-CSharp.dll class: UIHUD
using UnityEngine;

public class UIHUD : MonoBehaviour
{
	public CanvasGroup canvasGroup;

	public UIChat chatPanel;

	private void Update()
	{
		canvasGroup.alpha = ((!graphics.hud) ? 0f : 1f);
		if (graphics.chat != chatPanel.gameObject.activeSelf)
		{
			chatPanel.gameObject.SetActive(graphics.chat);
		}
	}
}
