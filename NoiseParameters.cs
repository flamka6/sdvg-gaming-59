// DecompilerFi decompiler from Assembly-CSharp.dll class: NoiseParameters
using System;

[Serializable]
public struct NoiseParameters
{
	public int Octaves;

	public float Frequency;

	public float Amplitude;

	public float Cutoff;

	public NoiseParameters(int octaves, float frequency, float amplitude, float cutoff)
	{
		Octaves = octaves;
		Frequency = frequency;
		Amplitude = amplitude;
		Cutoff = cutoff;
	}
}
