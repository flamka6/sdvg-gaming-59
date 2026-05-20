// DecompilerFi decompiler from Assembly-CSharp.dll class: NewsButton
using Steamworks;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class NewsButton : MonoBehaviour
{
	public int storyNumber;

	public NewsSource.Story story;

	public CanvasGroup canvasGroup;

	public Text text;

	public Text author;

	public RawImage image;

	private void Awake()
	{
		canvasGroup.alpha = 0f;
	}

	private void UpdateStory(NewsSource.Story[] stories)
	{
		story = stories[storyNumber];
		text.text = story.name;
		author.text = story.author;
		canvasGroup.alpha = 1f;
		Match match = Regex.Match(story.text, "http:\\/\\/([\\w\\-_]+(?:(?:\\.[\\w\\-_]+)+))([\\w\\-\\.,@?^=%&amp;:/~\\+#]*[\\w\\-\\@?^=%&amp;/~\\+#])(.png|.jpg)");
		if (match != null)
		{
			StartCoroutine(LoadHeaderImage(match.Value));
		}
		image.SetNativeSize();
	}

	public void OpenURL()
	{
		SteamFriends.ActivateGameOverlayToWebPage(story.url);
	}

	private IEnumerator LoadHeaderImage(string url)
	{
		WWW www = new WWW(url);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			UnityEngine.Debug.LogWarning("Couldn't load header image: " + www.error);
			yield break;
		}
		image.texture = www.texture;
		image.texture.name = url;
		image.SetNativeSize();
		RectTransform rt = base.transform as RectTransform;
		float difference = rt.rect.width / (float)image.texture.width;
		image.rectTransform.sizeDelta = new Vector2(rt.rect.width + 16f, (float)image.texture.height * difference + 16f);
	}
}
