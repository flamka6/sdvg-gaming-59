// DecompilerFi decompiler from Assembly-CSharp.dll class: PieceRemover
using UnityEngine;

[RequireComponent(typeof(ShatterTool))]
public class PieceRemover : MonoBehaviour
{
	public int startAtGeneration = 3;

	public float timeDelay = 5f;

	public bool whenOutOfViewOnly = true;

	private ShatterTool shatterTool;

	private float timeSinceInstantiated;

	public void Start()
	{
		shatterTool = GetComponent<ShatterTool>();
	}

	public void Update()
	{
		if (shatterTool.Generation >= startAtGeneration)
		{
			timeSinceInstantiated += Time.deltaTime;
			if (timeSinceInstantiated >= timeDelay && (!whenOutOfViewOnly || !GetComponent<Renderer>().isVisible))
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
