// DecompilerFi decompiler from Assembly-CSharp.dll class: LoadingScreen
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : SingletonComponent<LoadingScreen>
{
	public static string Text;

	public CanvasRenderer panel;

	public Text subtitle;

	public AudioSource music;

	public static bool isOpen => (bool)SingletonComponent<LoadingScreen>.Instance && (bool)SingletonComponent<LoadingScreen>.Instance.panel && SingletonComponent<LoadingScreen>.Instance.panel.gameObject.activeSelf;

	protected override void Awake()
	{
		base.Awake();
		Hide();
	}

	public static void Show()
	{
		if (!SingletonComponent<LoadingScreen>.Instance)
		{
			UnityEngine.Debug.LogWarning("Wanted to show loading screen but not ready");
		}
		else if (!SingletonComponent<LoadingScreen>.Instance.panel.gameObject.activeSelf)
		{
			SingletonComponent<LoadingScreen>.Instance.panel.gameObject.SetActive(value: true);
			SingletonComponent<LoadingScreen>.Instance.music.Play();
		}
	}

	public static void Hide()
	{
		if ((bool)SingletonComponent<LoadingScreen>.Instance && (bool)SingletonComponent<LoadingScreen>.Instance.panel && (bool)SingletonComponent<LoadingScreen>.Instance.panel.gameObject && SingletonComponent<LoadingScreen>.Instance.panel.gameObject.activeSelf)
		{
			SingletonComponent<LoadingScreen>.Instance.panel.gameObject.SetActive(value: false);
			SingletonComponent<LoadingScreen>.Instance.music.Stop();
		}
	}

	public static void Update(string strType)
	{
		if (!(Text == strType))
		{
			Text = strType;
			if ((bool)SingletonComponent<LoadingScreen>.Instance)
			{
				SingletonComponent<LoadingScreen>.Instance.subtitle.text = strType.ToUpper();
				SingletonComponent<LoadingScreen>.Instance.music.volume = 0.5f * audioCon.music;
			}
		}
	}
}
