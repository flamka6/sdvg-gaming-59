// DecompilerFi decompiler from Assembly-CSharp.dll class: DevEnableDisable
using UnityEngine;

public class DevEnableDisable : MonoBehaviour
{
	public GameObject[] Objects;

	public string CookieName = "Cookie";

	private void Start()
	{
		Invoke("ApplyLastSettings", 0.5f);
	}

	private void ApplyLastSettings()
	{
		GameObject[] objects = Objects;
		foreach (GameObject gameObject in objects)
		{
			int @int = PlayerPrefs.GetInt("DevEnable_" + CookieName + "_" + gameObject.name);
			if (@int > 0)
			{
				gameObject.SetActive(@int == 1);
			}
		}
	}

	private void OnGUI()
	{
		float num = 20f;
		GameObject[] objects = Objects;
		foreach (GameObject gameObject in objects)
		{
			bool activeSelf = gameObject.activeSelf;
			bool flag = GUI.Toggle(new Rect(20f, num += 25f, 200f, 20f), activeSelf, gameObject.name);
			if (activeSelf != flag)
			{
				gameObject.SetActive(flag);
				PlayerPrefs.SetInt("DevEnable_" + CookieName + "_" + gameObject.name, flag ? 1 : 2);
			}
		}
	}
}
