// DecompilerFi decompiler from Assembly-CSharp.dll class: UIVoiceIcon
using UnityEngine;
using UnityEngine.UI;

public class UIVoiceIcon : MonoBehaviour
{
	public Text nameText;

	public RawImage avatar;

	public void Setup(ulong steamid, string name)
	{
		nameText.text = name;
		if (SingletonComponent<SteamSystem>.Instance != null)
		{
			avatar.texture = SingletonComponent<SteamSystem>.Instance.GetAvatarTexture(steamid);
		}
	}

	public void UpdateVolume(float volume)
	{
		Color color = avatar.color;
		color.a = Mathf.Lerp(0.1f, 0.7f, volume);
		avatar.rectTransform.sizeDelta = new Vector2(Mathf.Lerp(50f, 40f, volume), Mathf.Lerp(50f, 60f, volume));
		avatar.color = color;
	}
}
