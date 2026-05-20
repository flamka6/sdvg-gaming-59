// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_CloudParameters
using System;
using UnityEngine;

[Serializable]
public class TOD_CloudParameters
{
	[TOD_Min(1f)]
	[Tooltip("Size of the clouds.")]
	public float Size = 2f;

	[TOD_Range(0f, 1f)]
	[Tooltip("Opacity of the clouds.")]
	public float Opacity = 1f;

	[Tooltip("Coverage of the clouds.")]
	[TOD_Range(0f, 1f)]
	public float Coverage = 0.5f;

	[TOD_Range(0f, 1f)]
	[Tooltip("Sharpness of the clouds.")]
	public float Sharpness = 0.5f;

	[TOD_Range(0f, 1f)]
	[Tooltip("Attenuation of the clouds.")]
	public float Attenuation = 0.5f;

	[TOD_Range(0f, 1f)]
	[Tooltip("Saturation of the clouds.")]
	public float Saturation = 0.5f;

	[Tooltip("Scattering of the clouds.")]
	[TOD_Min(0f)]
	public float Scattering = 1f;

	[Tooltip("Brightness of the clouds.")]
	[TOD_Min(0f)]
	public float Brightness = 1f;
}
