// DecompilerFi decompiler from Assembly-CSharp.dll class: DamageIndicator
using UnityEngine;

public class DamageIndicator : MonoBehaviour
{
	public static DamageIndicator Singleton;

	public GameObject Indicator;

	public Vector3 LastDamageDir = new Vector3(0f, 1f, 0f);

	public float FinishTime;

	private Vector3 Rotation;

	private void Start()
	{
		Singleton = this;
		Rotation = Indicator.transform.localEulerAngles;
		Indicator.SetActive(value: false);
	}

	private void Update()
	{
		if (Camera.main == null)
		{
			return;
		}
		if (FinishTime < Time.time)
		{
			if (Indicator.activeSelf)
			{
				Indicator.SetActive(value: false);
			}
			return;
		}
		if (!Indicator.activeSelf)
		{
			Indicator.SetActive(value: true);
		}
		Vector3 vector = base.transform.position - LastDamageDir;
		vector.y = 0f;
		vector.Normalize();
		float num = Mathf.Atan2(vector.z, vector.x) * 57.29578f;
		ref Vector3 rotation = ref Rotation;
		Vector3 eulerAngles = Camera.main.transform.eulerAngles;
		rotation.z = eulerAngles.y + num + 90f;
		Indicator.transform.localEulerAngles = Rotation;
	}

	public static void Add(float amount, Vector3 direction)
	{
		if (!(Camera.main == null))
		{
			if (!Singleton)
			{
				GameObject gameObject = GameManager.client.CreatePrefab("player/ui_damageindicator");
				gameObject.transform.parent = Camera.main.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				Singleton = gameObject.GetComponent<DamageIndicator>();
			}
			Singleton.LastDamageDir = Singleton.transform.position + direction;
			Singleton.FinishTime = Time.time + 1f;
		}
	}
}
