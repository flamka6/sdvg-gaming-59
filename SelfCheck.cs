// DecompilerFi decompiler from Assembly-CSharp.dll class: SelfCheck
using Rust;
using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class SelfCheck
{
	public static bool Run()
	{
		GameManifest x = Resources.Load<GameManifest>("manifest");
		if (x == null)
		{
			return Failed("Couldn't load game manifest - verify your game content!");
		}
		if (!SteamSystem.SelfTest())
		{
			return false;
		}
		if (!TestRustNative())
		{
			return false;
		}
		return true;
	}

	private static bool Failed(string Message)
	{
		if ((bool)SingletonComponent<Bootstrap>.Instance)
		{
			SingletonComponent<Bootstrap>.Instance.messageString = Message;
		}
		UnityEngine.Debug.LogError("SelfCheck Failed: " + Message);
		Rust.Application.Quit();
		return false;
	}

	private static bool TestRustNative()
	{
		try
		{
			if (!RustNative_VersionCheck(4))
			{
				return Failed("RustNative is wrong version!");
			}
		}
		catch (DllNotFoundException ex)
		{
			return Failed("RustNative library couldn't load! " + ex.Message);
			IL_003c:;
		}
		return true;
	}

	[DllImport("RustNative")]
	private static extern bool RustNative_VersionCheck(int version);
}
