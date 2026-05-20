// DecompilerFi decompiler from Assembly-CSharp.dll class: Bootstrap
using Facepunch;
using Network;
using Network.Implementation.Raknet;
using Rust;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Bootstrap : SingletonComponent<Bootstrap>
{
	internal static bool bootstrapInitRun;

	public string messageString = "Loading...";

	public ShaderVariantCollection prewarmShaders;

	public static bool isPresent
	{
		get
		{
			if (bootstrapInitRun)
			{
				return true;
			}
			if (Object.FindObjectsOfType<GameSetup>().Count() > 0)
			{
				return true;
			}
			return false;
		}
	}

	public static void Initialization()
	{
		if (!bootstrapInitRun)
		{
			bootstrapInitRun = true;
			GameSetup.RunOnce = true;
			Output.Install();
			GameManager.Warmup();
			NetworkInit();
			ConsoleSystem.Run.Client.Normal("readcfg");
			ConsoleSystem.UpdateValuesFromCommandLine();
			SkinnedMeshCollider.InitializeParts();
			Noise.ConnectToNativeBackend();
			SteamSystem.Init();
			Translate.Init();
			Engine.UpdateMode(bClient: true, bServer: false);
		}
	}

	public static void NetworkInit()
	{
		Net.cl = new Network.Implementation.Raknet.Client();
		IEnumerable<GameObject> enumerable = from o in Object.FindObjectsOfType<GameObject>()
			where o.transform.root == o.transform
			select o;
		foreach (GameObject item in enumerable)
		{
			item.BroadcastMessage("OnNetworkInitialized", SendMessageOptions.DontRequireReceiver);
		}
	}

	private IEnumerator Start()
	{
		ErrorLogger.Install();
		UnityEngine.Debug.Log("Rust " + Protocol.printable);
		messageString = "Running Self Check..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (!SelfCheck.Run())
		{
			Rust.Application.Quit();
			yield return new WaitForSeconds(5f);
			yield break;
		}
		messageString = "Bootstrapping..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		Initialization();
		yield return StartCoroutine(CrashReporter.ReportCrashes());
		StartCoroutine(ClientStartup());
	}

	private IEnumerator ClientStartup()
	{
		messageString = "Loading Default Settings..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		UnityEngine.Application.targetFrameRate = 200;
		messageString = "Warming Shaders..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		prewarmShaders.WarmUp();
		messageString = "Creating System Prefabs..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (!Object.FindObjectOfType<CollisionSettings>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/collision_setup"));
		}
		Object.DontDestroyOnLoad(base.gameObject);
		Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/manager_cursor"));
		StartupShared();
		Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/client"));
		if (!Object.FindObjectOfType<Performance>())
		{
			Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/performance"));
		}
		messageString = "Starting EasyAntiCheat..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		yield return StartCoroutine(EAC.DoStartup());
		messageString = "Loading Menu..";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		UnityEngine.SceneManagement.SceneManager.LoadScene("UIScene");
		messageString = string.Empty;
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		LevelManager.UnloadLevel();
		LoadingScreen.Hide();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void StartupShared()
	{
		Object.DontDestroyOnLoad(GameManager.client.CreatePrefab("system/manager_item"));
	}
}
