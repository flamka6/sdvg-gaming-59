// DecompilerFi decompiler from Assembly-CSharp.dll class: GameSetup
using System.Collections;
using UnityEngine;

public class GameSetup : MonoBehaviour
{
	public static bool RunOnce;

	public bool startServer = true;

	public string clientConnectCommand = "client.connect 127.0.0.1:28015";

	public bool loadMenu = true;

	public string loadMenuScene = "UIScene";

	public bool loadLevel;

	public string loadLevelScene = string.Empty;

	public bool loadSave;

	public string loadSaveFile = string.Empty;

	private void Awake()
	{
		if (RunOnce)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		RunOnce = true;
		Bootstrap.Initialization();
		StartCoroutine(DoGameSetup());
	}

	private IEnumerator DoGameSetup()
	{
		if (!Object.FindObjectOfType<CollisionSettings>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/collision_setup"));
		}
		if (!Object.FindObjectOfType<ItemManager>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/manager_item"));
		}
		if (!Object.FindObjectOfType<CursorManager>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/manager_cursor"));
		}
		if (loadMenu && !string.IsNullOrEmpty(loadMenuScene))
		{
			Application.LoadLevelAdditive(loadMenuScene);
			yield return new WaitForEndOfFrame();
			LoadingScreen.Show();
			LoadingScreen.Update("LOADING GAME");
		}
		ClientJoin();
		yield return null;
	}

	private void ClientJoin()
	{
		if (!Object.FindObjectOfType<Client>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/client"));
		}
		if (clientConnectCommand.Length > 0)
		{
			ConsoleSystem.Run.Client.Normal(clientConnectCommand);
		}
	}
}
