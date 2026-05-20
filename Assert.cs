// DecompilerFi decompiler from Assembly-CSharp.dll class: Assert
using UnityEngine;

public static class Assert
{
	public static void Test(bool bCondition, string strMessage)
	{
		if (!bCondition)
		{
			UnityEngine.Debug.LogError("Assertion failed: " + strMessage);
		}
	}
}
