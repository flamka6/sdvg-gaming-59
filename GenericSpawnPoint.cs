// DecompilerFi decompiler from Assembly-CSharp.dll class: GenericSpawnPoint
using UnityEngine;

public class GenericSpawnPoint : MonoBehaviour
{
	public bool dropToGround = true;

	public bool randomRot;

	public virtual bool ShouldDropToGround()
	{
		return dropToGround;
	}
}
