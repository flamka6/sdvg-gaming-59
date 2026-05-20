// DecompilerFi decompiler from Assembly-CSharp.dll class: ConvarWater
using UnityEngine;

public class ConvarWater : MonoBehaviour
{
	public Material material;

	internal ConsoleSystem.Command water_quality;

	private void OnEnable()
	{
		water_quality = ConsoleSystem.Index.Find("water.quality");
		if (water_quality != null)
		{
			water_quality.OnValueChanged += OnConvarChanged;
			OnConvarChanged(water_quality);
		}
	}

	private void OnDisable()
	{
		if (water_quality != null)
		{
			water_quality.OnValueChanged -= OnConvarChanged;
		}
	}

	private void OnConvarChanged(ConsoleSystem.Command cmd)
	{
		DoChange(cmd.GetBool());
	}

	private void DoChange(bool shouldReflect)
	{
		switch (water.quality)
		{
		case 0:
			material.EnableKeyword("_REFLECTION_LOW");
			material.DisableKeyword("_REFLECTION_MEDIUM");
			material.DisableKeyword("_REFLECTION_HIGH");
			break;
		case 1:
			material.DisableKeyword("_REFLECTION_LOW");
			material.EnableKeyword("_REFLECTION_MEDIUM");
			material.DisableKeyword("_REFLECTION_HIGH");
			break;
		default:
			material.DisableKeyword("_REFLECTION_LOW");
			material.DisableKeyword("_REFLECTION_MEDIUM");
			material.EnableKeyword("_REFLECTION_HIGH");
			break;
		}
		material.SetFloat("_Reflection", water.quality);
	}
}
