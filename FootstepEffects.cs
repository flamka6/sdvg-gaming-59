// DecompilerFi decompiler from Assembly-CSharp.dll class: FootstepEffects
using UnityEngine;

public class FootstepEffects : MonoBehaviour
{
	public Transform leftFoot;

	public Transform rightFoot;

	private bool lastWasLeft;

	public LayerMask validImpactLayers = -1;

	private float lastFootstepAt;

	private float minTimeBetweenSteps = 0.05f;

	private BasePlayer player;

	private bool isOnGround;

	private void Start()
	{
		player = (base.gameObject.ToBaseEntity() as BasePlayer);
		if (player != null)
		{
			isOnGround = player.IsOnGround();
		}
	}

	private void Update()
	{
		if (player != null)
		{
			if (!isOnGround && player.IsOnGround())
			{
				DoLandingEffect();
			}
			isOnGround = player.IsOnGround();
		}
	}

	private void LeftFoot(float fVolume)
	{
		if (!lastWasLeft)
		{
			lastWasLeft = true;
			Footstep(leftFoot.position, left: true);
		}
	}

	private void RightFoot(float fVolume)
	{
		if (lastWasLeft)
		{
			lastWasLeft = false;
			Footstep(rightFoot.position, left: false);
		}
	}

	private void Footstep(Vector3 vFootPos, bool left)
	{
		if (!(Time.time < lastFootstepAt + minTimeBetweenSteps))
		{
			GameObject footEffect = GetFootEffect("footstep", vFootPos);
			if (player != null && footEffect != null)
			{
				SetupPlayerFootstep(player, footEffect);
				lastFootstepAt = Time.time;
			}
		}
	}

	private void DoLandingEffect()
	{
		GameObject footEffect = GetFootEffect("jump-land", base.gameObject.transform.position);
		if (footEffect != null && player != null && player.IsLocalPlayer())
		{
			SoundPlayer component = footEffect.GetComponent<SoundPlayer>();
			component.MakeFirstPerson();
		}
	}

	private void DoJumpStartEffect()
	{
		GameObject footEffect = GetFootEffect("jump-start", base.gameObject.transform.position);
		if (footEffect != null && player != null && player.IsLocalPlayer())
		{
			SoundPlayer component = footEffect.GetComponent<SoundPlayer>();
			component.MakeFirstPerson();
		}
	}

	private GameObject GetFootEffect(string effectType, Vector3 effectPos)
	{
		if (MainCamera.Distance(effectPos) > 100f)
		{
			return null;
		}
		if (!DoMaterialRaycast(effectPos, out string materialName, out RaycastHit _, out Vector3 position, out Vector3 normal))
		{
			return null;
		}
		return CreateEffectInstance(effectType, materialName, position, Quaternion.LookRotation(normal));
	}

	private void SetupPlayerFootstep(BasePlayer player, GameObject effect)
	{
		if (effects.footsteps)
		{
			FootstepSound.Hardness hardness = FootstepSound.Hardness.Medium;
			FootstepSound component = effect.GetComponent<FootstepSound>();
			if (player.IsDucked())
			{
				hardness = FootstepSound.Hardness.Light;
			}
			if (player.IsRunning())
			{
				hardness = FootstepSound.Hardness.Hard;
			}
			component.PlayFootstep(hardness, player.IsLocalPlayer(), player.gameObject);
		}
	}

	private GameObject CreateEffectInstance(string effectType, string materialName, Vector3 location, Quaternion rotation)
	{
		string impact = ParticleDictionary.GetImpact(effectType, materialName);
		if (string.IsNullOrEmpty(impact))
		{
			return null;
		}
		return EffectLibrary.CreateEffect(impact, location, rotation);
	}

	private bool DoMaterialRaycast(Vector3 startPosition, out string materialName, out RaycastHit info, out Vector3 position, out Vector3 normal)
	{
		materialName = "concrete";
		info = default(RaycastHit);
		position = startPosition;
		normal = Vector3.up;
		if (!TransformUtil.GetGroundInfo(startPosition + Vector3.up * 0.75f, out info, 1.5f, validImpactLayers, null))
		{
			return false;
		}
		position = info.point;
		normal = info.normal;
		PhysicMaterial materialAt = info.collider.GetMaterialAt(info.point);
		if (materialAt != null)
		{
			materialName = materialAt.name;
		}
		return true;
	}
}
