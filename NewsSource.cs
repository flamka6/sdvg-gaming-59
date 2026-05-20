// DecompilerFi decompiler from Assembly-CSharp.dll class: NewsSource
using JSON;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class NewsSource : MonoBehaviour
{
	public struct Story
	{
		public string name;

		public string url;

		public int date;

		public string text;

		public string author;
	}

	public Story[] story;

	private void Start()
	{
		StartCoroutine(UpdateNews());
	}

	private IEnumerator UpdateNews()
	{
		WWW www = new WWW("http://api.steampowered.com/ISteamNews/GetNewsForApp/v0002/?appid=252490&count=10&maxlength=256&format=json");
		yield return www;
		JSON.Object json = JSON.Object.Parse(www.text);
		if (json != null)
		{
			Array items = json.GetObject("appnews").GetArray("newsitems");
			List<Story> storyList = new List<Story>();
			foreach (Value item in items)
			{
				string title = item.Obj.GetString("title", "Missing Title");
				if (title.Contains("devblog", CompareOptions.IgnoreCase))
				{
					storyList.Add(new Story
					{
						name = item.Obj.GetString("title", "Missing Title"),
						url = item.Obj.GetString("url", "Missing URL"),
						date = item.Obj.GetInt("date"),
						text = item.Obj.GetString("contents", "Missing URL"),
						author = item.Obj.GetString("author", "Missing Author")
					});
				}
			}
			story = storyList.ToArray();
			BroadcastMessage("UpdateStory", story);
		}
	}
}
