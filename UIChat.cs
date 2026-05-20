// DecompilerFi decompiler from Assembly-CSharp.dll class: UIChat
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIChat : SingletonComponent<UIChat>
{
	public GameObject inputArea;

	public GameObject chatArea;

	public InputField inputField;

	public ScrollRect scrollRect;

	public GraphicRaycaster rayCaster;

	public CanvasGroup canvasGroup;

	public GameObject chatItemPlayer;

	public static bool isOpen;

	public static void Open()
	{
		SingletonComponent<UIChat>.Instance.inputArea.SetActive(value: true);
		SingletonComponent<UIChat>.Instance.inputField.text = string.Empty;
		SingletonComponent<UIChat>.Instance.rayCaster.enabled = true;
		EventSystem.current.SetSelectedGameObject(SingletonComponent<UIChat>.Instance.inputField.gameObject, null);
		SingletonComponent<UIChat>.Instance.inputField.ActivateInputField();
		isOpen = true;
	}

	public void OnEnable()
	{
		Cancel();
	}

	private IEnumerator TestRoutine()
	{
		yield return new WaitForSeconds(5f);
		while (true)
		{
			yield return new WaitForSeconds(2f);
			Add((ulong)(76561190000000000L + Random.Range(0, int.MaxValue)), "HELLO this is Text <color=red>with coloured</color> sections in it. It's <color=red>long</color> on purpose for testing.", 1f);
		}
	}

	public void SubmitText()
	{
		if (Input.GetButtonDown("Submit"))
		{
			PlayerInput.IgnoreCurrentKeys();
			if (inputField.text.Length > 0)
			{
				ConsoleSystem.Run.Client.Quiet("chat.say", inputField.text);
			}
			Invoke("Cancel", 0.1f);
		}
		if (Input.GetButtonDown("Cancel"))
		{
			PlayerInput.IgnoreCurrentKeys();
			Invoke("Cancel", 0.1f);
		}
	}

	public void Cancel()
	{
		SingletonComponent<UIChat>.Instance.inputField.text = string.Empty;
		if (inputField.isFocused && (bool)EventSystem.current)
		{
			EventSystem.current.SetSelectedGameObject(null, null);
		}
		inputArea.SetActive(value: false);
		SingletonComponent<UIChat>.Instance.rayCaster.enabled = false;
		isOpen = false;
		scrollRect.verticalNormalizedPosition = 0f;
	}

	public static void Add(ulong steamid, string text, float volume)
	{
		if (!(SingletonComponent<UIChat>.Instance == null))
		{
			GameObject gameObject = Object.Instantiate(SingletonComponent<UIChat>.Instance.chatItemPlayer);
			gameObject.transform.SetParent(SingletonComponent<UIChat>.Instance.chatArea.transform, worldPositionStays: false);
			gameObject.transform.SetAsLastSibling();
			gameObject.GetComponent<ChatEntry>().Setup(steamid, text, volume);
			if (SingletonComponent<UIChat>.Instance.chatArea.transform.childCount > 32)
			{
				UnityEngine.Object.Destroy(SingletonComponent<UIChat>.Instance.chatArea.transform.GetChild(0).gameObject);
			}
		}
	}
}
