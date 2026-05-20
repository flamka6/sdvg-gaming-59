// DecompilerFi decompiler from Assembly-CSharp.dll class: LevelManager
using UnityEngine;

public class LevelManager : MonoBehaviour
{
	public static bool isLoaded
	{
		get
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == string.Empty)
			{
				return false;
			}
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "UIScene")
			{
				return false;
			}
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Empty")
			{
				return false;
			}
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MenuBackground")
			{
				return false;
			}
			return true;
		}
	}

	public static bool IsValid(string strName)
	{
		return Application.CanStreamedLevelBeLoaded(strName);
	}

	public static void LoadLevel(string strName)
	{
		LoadingScreen.Show();
		UnityEngine.SceneManagement.SceneManager.LoadScene(strName);
	}

	public static void UnloadLevel()
	{
		LoadingScreen.Show();
		UnityEngine.SceneManagement.SceneManager.LoadScene("MenuBackground");
		LoadingScreen.Hide();
		MainMenuSystem.Show();
	}
}
