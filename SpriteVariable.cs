// DecompilerFi decompiler from Assembly-CSharp.dll class: SpriteVariable
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class SpriteVariable : MonoBehaviour, IClientComponent
{
	public VariableReference value;

	internal Image image;

	internal Sprite lastValue;

	private void OnEnable()
	{
		image = GetComponent<Image>();
		lastValue = null;
		RefreshValue();
	}

	public void RefreshValue()
	{
		if (value == null)
		{
			return;
		}
		Sprite sprite = value.GetValue() as Sprite;
		if (!(sprite == null) && !object.Equals(sprite, lastValue))
		{
			lastValue = sprite;
			if (image.sprite != lastValue)
			{
				image.sprite = lastValue;
			}
		}
	}
}
