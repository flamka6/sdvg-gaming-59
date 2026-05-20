// DecompilerFi decompiler from Assembly-CSharp.dll class: UnparentOnDestroy
using UnityEngine;

public class UnparentOnDestroy : MonoBehaviour
{
	public float destroyAfterSeconds;

	private void OnParentDestroying()
	{
		base.transform.parent = null;
		if (destroyAfterSeconds > 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject, destroyAfterSeconds);
		}
	}
}
