// DecompilerFi decompiler from Assembly-CSharp.dll class: DecalPlace
using UnityEngine;

public class DecalPlace : MonoBehaviour, INeedsToStartDisabled, IClientComponent
{
	public Material[] decalMaterial;

	[MinMax(0f, 10f)]
	public MinMax decalSizeRange;

	public Decals.Target decalTarget;

	[MinMax(0f, 360f)]
	public MinMax decalRotation;

	private void OnEnable()
	{
		Decals.Add(base.transform.position, base.transform.forward, decalMaterial[Random.Range(0, decalMaterial.Length)], decalSizeRange.Random(), decalRotation.Random(), decalTarget);
	}
}
