// DecompilerFi decompiler from Assembly-CSharp.dll class: EAC
using EasyAntiCheat.Client;
using Network;
using System.Collections;
using UnityEngine;

public static class EAC
{
	public static bool isLoading;

	public static string lastError = string.Empty;

	public static bool EACInitialized;

	public static IEnumerator DoStartup()
	{
		isLoading = true;
		Runtime.Initialize(12, EAC_OnLaunchCompleted, EAC_OnLaunchProgress, EAC_OnStateChanged);
		while (isLoading)
		{
			yield return new WaitForEndOfFrame();
		}
		if (lastError.Length > 0)
		{
			yield return new WaitForSeconds(5f);
			Application.Quit();
		}
		yield return new WaitForEndOfFrame();
	}

	public static void DoShutdown()
	{
		EACInitialized = false;
		lastError = "Shut Down";
		Runtime.Release();
	}

	private static void EAC_OnLaunchProgress(object sender, LoadProgressEventArgs eventArgs)
	{
		SingletonComponent<Bootstrap>.Instance.messageString = $"Loading EasyAntiCheat {eventArgs.Progress}%";
	}

	private static void EAC_OnLaunchCompleted(object sender, LoadCompletedEventArgs eventArgs)
	{
		isLoading = false;
		if (eventArgs.Status == LoadExitCode.Success)
		{
			SingletonComponent<Bootstrap>.Instance.messageString = "EasyAntiCheat Loaded";
			UnityEngine.Debug.LogWarning(SingletonComponent<Bootstrap>.Instance.messageString);
		}
		else
		{
			SingletonComponent<Bootstrap>.Instance.messageString = $"EasyAntiCheat Error : {eventArgs.Message}";
			UnityEngine.Debug.LogError(SingletonComponent<Bootstrap>.Instance.messageString);
			lastError = eventArgs.Message;
		}
	}

	private static void EAC_OnStateChanged(object sender, StateChangedEventArgs eventArgs)
	{
		switch (eventArgs.Type)
		{
		case StateChangeType.Connection:
		{
			ConnectionStatus status = Runtime.Connection.Status;
			if (status == ConnectionStatus.DomainResolveError || status == ConnectionStatus.NetworkError)
			{
				UnityEngine.Debug.LogError("[EAC] Network Error: " + Runtime.Connection.Status + "/" + Runtime.Connection.StatusMessage);
			}
			break;
		}
		case StateChangeType.Integrity:
			if (Net.cl != null && Net.cl.IsConnected())
			{
				Net.cl.Disconnect("Integrity Error");
			}
			UnityEngine.Debug.LogWarning("[EAC] Game Client Violation: " + eventArgs.Message);
			break;
		default:
			UnityEngine.Debug.LogWarning("[EAC] Unhandled game callback:" + eventArgs.Type + " - " + eventArgs.Message);
			break;
		}
	}
}
