// DecompilerFi decompiler from Assembly-CSharp.dll class: Translate
using JSON;
using System;
using System.Collections.Generic;
using UnityEngine;

public static class Translate
{
	[Serializable]
	public class Phrase
	{
		public string token;

		[TextArea]
		public string english;

		public string translated => Get(token);
	}

	private static Dictionary<string, string> translations;

	public static void Init()
	{
		translations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		TextAsset[] array = Resources.LoadAll<TextAsset>("language/en/");
		TextAsset[] array2 = array;
		foreach (TextAsset textAsset in array2)
		{
			AddLanguageFile(textAsset.text);
		}
	}

	private static void AddLanguageFile(string fielContents)
	{
		JSON.Object @object = JSON.Object.Parse(fielContents);
		foreach (KeyValuePair<string, Value> item in @object)
		{
			if (!translations.ContainsKey(item.Key))
			{
				string value = item.Value.Str.Replace("\\n", "\n").Trim();
				translations.Add(item.Key, value);
			}
		}
	}

	public static string Get(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return "#missing_token";
		}
		if (translations == null)
		{
			Init();
		}
		if (translations.TryGetValue(key, out string value))
		{
			return value;
		}
		return '#' + key;
	}
}
