// DecompilerFi decompiler from Assembly-CSharp.dll class: HideUntilMobile
using UnityEngine;

public class HideUntilMobile : EntityComponent<BaseEntity>
{
	public GameObject[] visuals;

	private Vector3 startPos;

	public override void Awake()
	{
		base.Awake();
		if (!base.baseEntity.isServer)
		{
			startPos = base.baseEntity.transform.position;
			SetVis(isVisible: false);
		}
	}

	private void Update()
	{
		if (!base.baseEntity.isServer && Vector3.Distance(base.baseEntity.transform.position, startPos) > 0.01f)
		{
			SetVis(isVisible: true);
			UnityEngine.Object.Destroy(this);
		}
	}

	public void SetVis(bool isVisible)
	{
		GameObject[] array = visuals;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(isVisible);
		}
	}
}
