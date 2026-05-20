// DecompilerFi decompiler from Assembly-CSharp.dll class: DevImpactEffectTest
using Rust;
using UnityEngine;

public class DevImpactEffectTest : MonoBehaviour
{
	private float timeNextFire;

	private int attackType;

	private void Start()
	{
	}

	private void OnGUI()
	{
		string[] texts = new string[3]
		{
			"Bullet",
			"Blunt",
			"Slash"
		};
		attackType = GUI.SelectionGrid(new Rect(10f, 10f, 200f, 100f), attackType, texts, 1);
	}

	private void Update()
	{
		Vector3 mousePosition = UnityEngine.Input.mousePosition;
		float x = mousePosition.x;
		Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
		Vector3 position = new Vector3(x, mousePosition2.y, 1024f);
		Ray ray = Camera.main.ScreenPointToRay(position);
		if (Physics.Raycast(ray, out RaycastHit hitInfo, 1024f, CollisionSettings.MeleeAttack()))
		{
			if (Input.GetButtonDown("FIRE_PRIMARY"))
			{
				DoAction(hitInfo);
			}
			if (Input.GetButton("FIRE_SECONDARY") && timeNextFire < Time.time)
			{
				DoAction(hitInfo);
				timeNextFire = Time.time + 0.1f;
			}
		}
	}

	private void DoAction(RaycastHit hitInfo)
	{
		PhysicMaterial materialAt = hitInfo.collider.GetMaterialAt(hitInfo.point);
		if (materialAt == null)
		{
			DDraw.Text("No Phys Material", hitInfo.point, Color.red, 2f);
			return;
		}
		DamageType type = DamageType.Bullet;
		if (attackType == 1)
		{
			type = DamageType.Blunt;
		}
		if (attackType == 2)
		{
			type = DamageType.Slash;
		}
		string impact = ParticleDictionary.GetImpact(type, materialAt.name);
		if (impact == string.Empty)
		{
			DDraw.Text("Missing: " + materialAt.name, hitInfo.point, Color.green, 2f);
		}
		else
		{
			Effect.client.Run(impact, hitInfo.point, hitInfo.normal);
		}
	}
}
