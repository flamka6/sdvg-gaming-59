// DecompilerFi decompiler from Assembly-CSharp.dll class: DevPlayerModel
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DevPlayerModel : MonoBehaviour
{
	public PlayerModel playerModel;

	internal int editSlot = -1;

	private float yPos;

	internal string[] clothingSlots = new string[5]
	{
		"feet",
		"hands",
		"head",
		"legs",
		"torso"
	};

	private void Start()
	{
		playerModel.AlwaysAnimate(b: true);
		for (int i = 0; i < 10; i++)
		{
			if (playerModel.multiMesh.parts.Count() <= i)
			{
				playerModel.multiMesh.parts.Add(null);
			}
			string @string = PlayerPrefs.GetString("PlayerModelSlot" + i.ToString());
			if (!string.IsNullOrEmpty(@string))
			{
				playerModel.multiMesh.parts[i] = GameManager.client.FindPrefab(@string);
			}
			playerModel.Rebuild();
		}
	}

	private float Slider(string strName, float value, float low, float high, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		float result = GUI.HorizontalSlider(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value, low, high);
		yPos += 20f;
		return result;
	}

	private string TextArea(string strName, string value, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		string result = GUI.TextArea(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value);
		yPos += 20f;
		return result;
	}

	private bool Checkbox(string strName, bool value, float w)
	{
		GUI.Label(new Rect(0f, yPos, w * 0.2f, 20f), strName);
		bool result = GUI.Toggle(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), value, string.Empty);
		yPos += 20f;
		return result;
	}

	private bool Button(string strName, float w)
	{
		bool result = GUI.Button(new Rect(w * 0.25f, yPos + 5f, w - w * 0.25f, 20f), strName);
		yPos += 20f;
		return result;
	}

	private void OnGUI()
	{
		GUIPlayerSlots(20f, (float)Screen.height - 80f - 20f, 600f, 80f);
	}

	private void GUIPlayerSlots(float x, float y, float w, float h)
	{
		GUI.BeginGroup(new Rect(x, y, w, h));
		GUI.Box(new Rect(0f, 0f, w, h), "Clothing Slots");
		h -= 30f;
		w -= 40f;
		GUI.BeginGroup(new Rect(20f, 20f, w, h));
		float num = w / 5f;
		for (int i = 0; i < playerModel.multiMesh.parts.Count; i++)
		{
			GameObject gameObject = playerModel.multiMesh.parts[i];
			if (GUI.Button(new Rect((float)(i % 5) * num, (i >= 5) ? 25f : 0f, num - 5f, 20f), (!gameObject) ? "None" : gameObject.name))
			{
				if (editSlot == i)
				{
					editSlot = -1;
				}
				else
				{
					editSlot = i;
				}
			}
		}
		GUI.EndGroup();
		h += 30f;
		w += 40f;
		GUI.EndGroup();
		if (editSlot < 0)
		{
			return;
		}
		string text = "clothing/" + clothingSlots[editSlot % 5];
		List<string> list = GameManager.client.FindPrefabNames(text).ToList();
		list.Insert(0, "None");
		string[] array = list.ToArray();
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].Replace(text + "/", string.Empty);
		}
		int num2 = Mathf.CeilToInt((float)list.Count() / 5f);
		y -= (float)num2 * 40f + 20f;
		h = (float)num2 * 40f;
		GUI.BeginGroup(new Rect(x, y, w, h));
		int num3 = GUI.SelectionGrid(new Rect(0f, 0f, w, h), -1, array, 5);
		if (num3 >= 0)
		{
			if (num3 == 0)
			{
				playerModel.multiMesh.parts[editSlot] = null;
				PlayerPrefs.SetString("PlayerModelSlot" + editSlot.ToString(), string.Empty);
			}
			else
			{
				playerModel.multiMesh.parts[editSlot] = GameManager.client.FindPrefab(list[num3]);
				PlayerPrefs.SetString("PlayerModelSlot" + editSlot.ToString(), list[num3]);
			}
			playerModel.Rebuild();
			editSlot = -1;
		}
		GUI.EndGroup();
	}
}
