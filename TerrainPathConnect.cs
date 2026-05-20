// DecompilerFi decompiler from Assembly-CSharp.dll class: TerrainPathConnect
using UnityEngine;

public class TerrainPathConnect : MonoBehaviour
{
	protected void Awake()
	{
		if ((bool)TerrainMeta.Path)
		{
			TerrainMeta.Path.RoadNodes.Add(base.transform.position);
		}
		UnityEngine.Object.Destroy(this);
	}
}
