// DecompilerFi decompiler from Assembly-CSharp.dll class: Rust.Application
using UnityEngine;

namespace Rust
{
	public static class Application
	{
		public static bool isQuitting;

		public static string installPath => UnityEngine.Application.dataPath + "/..";

		public static string dataPath => UnityEngine.Application.dataPath;

		public static void Quit()
		{
			isQuitting = true;
			UnityEngine.Application.Quit();
		}
	}
}
