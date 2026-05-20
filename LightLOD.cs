// DecompilerFi decompiler from Assembly-CSharp.dll class: LightLOD
using System.Collections.Generic;
using UnityEngine;

public class LightLOD : MonoBehaviour
{
	private static List<LightLOD> shadowLights = new List<LightLOD>();

	private Light lightComponent;

	private float cameraSqrDist;

	private float fadeSign;

	public static int MaxShadowCount => QualitySettings.pixelLightCount;

	private bool shadowsEnabled => base.gameObject.activeInHierarchy && lightComponent.enabled && lightComponent.shadows != LightShadows.None;

	private void EnableShadows()
	{
		fadeSign = 1f;
	}

	private void DisableShadows()
	{
		fadeSign = -1f;
	}

	protected void OnEnable()
	{
		lightComponent = GetComponent<Light>();
		DisableShadows();
	}

	protected void OnDisable()
	{
		if (shadowLights.Contains(this))
		{
			shadowLights.Remove(this);
		}
		DisableShadows();
	}

	protected void Update()
	{
		if (!(Camera.main == null))
		{
			lightComponent.shadowStrength = Mathf.Clamp01(lightComponent.shadowStrength + fadeSign * Time.deltaTime);
			lightComponent.shadows = ((lightComponent.shadowStrength != 0f) ? LightShadows.Soft : LightShadows.None);
			cameraSqrDist = (base.transform.position - Camera.main.transform.position).sqrMagnitude;
			while (shadowLights.Count > MaxShadowCount)
			{
				shadowLights[shadowLights.Count - 1].DisableShadows();
				shadowLights.RemoveAt(shadowLights.Count - 1);
			}
		}
	}

	protected void LateUpdate()
	{
		try
		{
			if (!shadowsEnabled)
			{
				if (shadowLights.Count < MaxShadowCount)
				{
					EnableShadows();
					shadowLights.Add(this);
				}
				else
				{
					int num = 0;
					LightLOD lightLOD;
					while (true)
					{
						if (num >= shadowLights.Count)
						{
							return;
						}
						lightLOD = shadowLights[num];
						if (cameraSqrDist < lightLOD.cameraSqrDist)
						{
							break;
						}
						num++;
					}
					lightLOD.DisableShadows();
					EnableShadows();
					shadowLights[num] = this;
				}
			}
		}
		finally
		{
		}
	}
}
