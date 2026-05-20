// DecompilerFi decompiler from Assembly-CSharp.dll class: Steamworks.CallbackDispatcher
using System;
using UnityEngine;

namespace Steamworks
{
	public static class CallbackDispatcher
	{
		public static void ExceptionHandler(Exception e)
		{
			UnityEngine.Debug.LogException(e);
		}
	}
}
