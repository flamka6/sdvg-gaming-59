// DecompilerFi decompiler from Assembly-CSharp.dll class: MainMenuSystem
using UnityEngine;
using UnityEngine.Events;

public class MainMenuSystem : SingletonComponent<MainMenuSystem>
{
	public static bool isOpen = true;

	public CanvasRenderer menuPanel;

	public UnityEvent onShow = new UnityEvent();

	public UnityEvent onHide = new UnityEvent();

	protected override void Awake()
	{
		base.Awake();
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
		{
			OnEscape();
		}
	}

	private void OnEscape()
	{
		if (!UIEscapeCapture.EscapePressed() && LevelManager.isLoaded)
		{
			if (UIInventory.isOpen)
			{
				UIInventory.Close();
			}
			else if (TweakUI.isOpen && (bool)SingletonComponent<TweakUI>.Instance)
			{
				SingletonComponent<TweakUI>.Instance.SetVisible(b: false);
			}
			else if (DeveloperTools.isOpen)
			{
				DeveloperTools.Close();
			}
			else if (isOpen)
			{
				Hide();
			}
			else
			{
				Show();
			}
		}
	}

	public static void Hide()
	{
		if (isOpen)
		{
			isOpen = false;
			if (!(SingletonComponent<MainMenuSystem>.Instance == null))
			{
				SingletonComponent<MainMenuSystem>.Instance.onHide.Invoke();
			}
		}
	}

	public static void Show()
	{
		if (!isOpen)
		{
			isOpen = true;
			if (!(SingletonComponent<MainMenuSystem>.Instance == null))
			{
				SingletonComponent<MainMenuSystem>.Instance.onShow.Invoke();
			}
		}
	}
}
