// DecompilerFi decompiler from Assembly-CSharp.dll class: GameConfig
using JSON;
using System;
using System.Collections;
using UnityEngine;

public class GameConfig : MonoBehaviour
{
	public string jsonURL;

	public string storeKey;

	public float updateMinutes;

	public Action<JSON.Object> onUpdated;

	[NonSerialized]
	public bool isLoaded;

	[NonSerialized]
	public JSON.Object json;

	private void Start()
	{
		if (PlayerPrefs.HasKey(storeKey))
		{
			LoadFrom(PlayerPrefs.GetString(storeKey));
		}
		StartCoroutine(LoadFromURL());
	}

	private IEnumerator LoadFromURL()
	{
		while (true)
		{
			WWW www = new WWW(jsonURL);
			yield return www;
			if (string.IsNullOrEmpty(www.error))
			{
				LoadFrom(www.text);
				yield return new WaitForSeconds(updateMinutes * 60f);
			}
			else
			{
				UnityEngine.Debug.LogWarning("GameConfig: " + www.error);
				yield return new WaitForSeconds(30f);
			}
		}
	}

	private void LoadFrom(string strData)
	{
		JSON.Object @object = null;
		try
		{
			@object = JSON.Object.Parse(strData);
		}
		catch (Exception)
		{
			return;
			IL_0014:;
		}
		if (@object != null)
		{
			try
			{
				PlayerPrefs.SetString(storeKey, strData);
			}
			catch (Exception)
			{
			}
			json = @object;
			isLoaded = true;
			if (onUpdated != null)
			{
				onUpdated(json);
			}
		}
	}
}
