// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerModel
using System.Linq;
using UnityEngine;

public class PlayerModel : MonoBehaviour
{
	protected Animator animator;

	public SkinnedMultiMesh multiMesh;

	protected Vector3 positionLast;

	protected float previousRotationYaw;

	protected static int speed = Animator.StringToHash("speed");

	protected static int rotationYaw = Animator.StringToHash("rotationYaw");

	protected static int forward = Animator.StringToHash("forward");

	protected static int right = Animator.StringToHash("right");

	protected static int wake_up = Animator.StringToHash("wake_up");

	protected static int ducked = Animator.StringToHash("ducked");

	protected static int grounded = Animator.StringToHash("grounded");

	protected static int waterlevel = Animator.StringToHash("waterlevel");

	protected static int attack = Animator.StringToHash("attack");

	protected static int sleeping = Animator.StringToHash("sleeping");

	protected static int deploy = Animator.StringToHash("deploy");

	protected static int reload = Animator.StringToHash("reload");

	protected static int holster = Animator.StringToHash("holster");

	protected static int flinch = Animator.StringToHash("flinch");

	protected static int flinch_location = Animator.StringToHash("flinch_location");

	protected static int aiming = Animator.StringToHash("aiming");

	protected static int incapacitated = Animator.StringToHash("incapacitated");

	public GameObject censorshipCube;

	public bool visible = true;

	public Vector3 speedOverride = default(Vector3);

	public Vector3 position = default(Vector3);

	public Quaternion rotation = default(Quaternion);

	public Vector3 aimAt = default(Vector3);

	public bool isIncapacitated;

	protected string holdType = string.Empty;

	protected string worldModel = string.Empty;

	protected ModelState modelState;

	public bool drawShadowOnly;

	public GameObject jawBone;

	[Range(0f, 1f)]
	public float voiceVolume;

	[Range(0f, 1f)]
	public float skinColor = 1f;

	[Range(0f, 1f)]
	public float skinNumber = 1f;

	[Range(0f, 1f)]
	public float meshNumber;

	private bool censoredNudity;

	public uint flinchLocation;

	internal HoldType lastHoldType = HoldType.count;

	private void OnEnable()
	{
		position = base.transform.position;
		rotation = base.transform.rotation;
		Vector3 eulerAngles = rotation.eulerAngles;
		previousRotationYaw = eulerAngles.y;
		aimAt = position + base.transform.forward * 1000f;
		multiMesh = GetComponent<SkinnedMultiMesh>();
		animator = GetComponent<Animator>();
		Effect.Strip(base.gameObject);
	}

	private void OnDisable()
	{
		Effect.Strip(base.gameObject);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(position, aimAt);
	}

	public void Rebuild()
	{
		if (multiMesh.sharedBlockProperty == null)
		{
			multiMesh.sharedBlockProperty = new MaterialPropertyBlock();
		}
		multiMesh.sharedBlockProperty.SetColor("_SkinColor", new Color(skinColor, 0f, 0f, 0f));
		multiMesh.skinNumber = skinNumber;
		multiMesh.meshNumber = meshNumber;
		multiMesh.shadowOnly = drawShadowOnly;
		multiMesh.RebuildModel();
		censoredNudity = ConsoleGlobal.censornudity;
		Wearable[] componentsInChildren = GetComponentsInChildren<Wearable>();
		bool flag = componentsInChildren.Any((Wearable x) => x.showCensorshipCube);
		if (censorshipCube != null)
		{
			censorshipCube.SetActive(!drawShadowOnly && flag && ConsoleGlobal.censornudity);
		}
	}

	public void UpdateModelState(ModelState ms)
	{
		modelState = ms;
	}

	public void Attack()
	{
		animator.Play(attack, -1, 0f);
	}

	public void Deploy()
	{
		animator.SetTrigger(deploy);
	}

	public void Reload()
	{
		animator.SetTrigger(reload);
	}

	public void Holster()
	{
		animator.SetTrigger(holster);
	}

	public void Flinch()
	{
		animator.SetTrigger(flinch);
	}

	public void SetHoldType(HoldType holdType)
	{
		if (holdType != lastHoldType)
		{
			lastHoldType = holdType;
			string text = holdType.ToString();
			animator.SetLayersWeight("hold_", 0f);
			animator.SetLayersWeight("overlay_", 0f);
			if (text != "none")
			{
				animator.SetLayersWeight("Overlay", 0f);
				animator.SetLayersWeight("hold_" + text, 1f);
				animator.SetLayersWeight("overlay_" + text, 1f);
			}
			else
			{
				animator.SetLayersWeight("Overlay", 1f);
			}
		}
	}

	internal void UpdateRotation()
	{
		float dampTime = 0.1f;
		Vector3 eulerAngles = rotation.eulerAngles;
		Quaternion quaternion = Quaternion.Euler(new Vector3(0f, eulerAngles.y, 0f));
		float num = Quaternion.Angle(base.transform.rotation, quaternion);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.smoothDeltaTime * (num / 45f) * 10f);
		Vector3 eulerAngles2 = rotation.eulerAngles;
		float num2 = eulerAngles2.y - previousRotationYaw;
		if (num2 > 180f)
		{
			num2 = (360f - num2) * -1f;
		}
		else if (num2 < -180f)
		{
			num2 = 360f + num2;
		}
		Vector3 eulerAngles3 = rotation.eulerAngles;
		previousRotationYaw = eulerAngles3.y;
		animator.SetFloat(rotationYaw, num2, dampTime, Time.smoothDeltaTime);
	}

	public void UpdatePosition()
	{
		float dampTime = 0.5f;
		Vector3 direction = positionLast - position;
		Vector3 vector = Vector3.zero;
		if (direction.magnitude > float.Epsilon)
		{
			base.transform.position = position;
			positionLast = position;
			vector = ((!(positionLast == Vector3.zero)) ? (base.transform.InverseTransformDirection(direction) / Time.smoothDeltaTime) : Vector3.zero);
		}
		if (speedOverride.magnitude != 0f)
		{
			vector = speedOverride;
		}
		if (!float.IsNaN(vector.x) && !float.IsNaN(vector.y) && !float.IsNaN(vector.z) && !float.IsInfinity(vector.x) && !float.IsInfinity(vector.y) && !float.IsInfinity(vector.z))
		{
			animator.SetFloat(speed, vector.magnitude, dampTime, Time.smoothDeltaTime);
			animator.SetFloat(forward, vector.z, dampTime, Time.smoothDeltaTime);
			animator.SetFloat(right, vector.x, dampTime, Time.smoothDeltaTime);
		}
	}

	private void FrameUpdate_Sleeping()
	{
		Transform transform = base.transform;
		Vector3 eulerAngles = rotation.eulerAngles;
		transform.rotation = Quaternion.Euler(0f, eulerAngles.y, 0f);
		base.transform.position = position;
		animator.SetBool(sleeping, value: true);
		animator.SetFloat(speed, 0f);
		animator.SetFloat(forward, 0f);
		animator.SetFloat(right, 0f);
		SetHoldType(HoldType.none);
		animator.SetBool(ducked, value: false);
		animator.SetBool(grounded, value: true);
		animator.SetBool(incapacitated, value: false);
		animator.SetFloat(waterlevel, 0f);
	}

	private void FrameUpdate_Incapacitated()
	{
		Transform transform = base.transform;
		Vector3 eulerAngles = rotation.eulerAngles;
		transform.rotation = Quaternion.Euler(0f, eulerAngles.y, 0f);
		base.transform.position = position;
		animator.SetFloat(speed, 0f);
		animator.SetFloat(forward, 0f);
		animator.SetFloat(right, 0f);
		animator.SetBool(ducked, value: false);
		animator.SetBool(grounded, value: true);
		animator.SetFloat(waterlevel, 0f);
		animator.SetBool(sleeping, value: false);
		animator.SetBool(incapacitated, value: true);
		SetHoldType(HoldType.none);
	}

	public void FrameUpdate()
	{
		if (!base.gameObject.activeSelf || animator == null)
		{
			return;
		}
		multiMesh.SetVisible(visible);
		if (!visible)
		{
			return;
		}
		if (modelState != null && modelState.sleeping)
		{
			FrameUpdate_Sleeping();
			return;
		}
		if (isIncapacitated)
		{
			FrameUpdate_Incapacitated();
			return;
		}
		UpdatePosition();
		UpdateRotation();
		animator.SetBool(incapacitated, value: false);
		animator.SetBool(sleeping, value: false);
		if (modelState != null)
		{
			animator.SetBool(ducked, modelState.ducked);
			animator.SetBool(grounded, modelState.onground);
			animator.SetFloat(waterlevel, modelState.waterLevel);
			animator.SetBool(sleeping, modelState.sleeping);
			animator.SetInteger(flinch_location, (int)flinchLocation);
			animator.SetFloat(aiming, modelState.aiming);
			SetHoldType(modelState.holdType);
		}
	}

	private void OnAnimatorIK(int layer)
	{
		if (visible && !(animator == null))
		{
			animator.SetLookAtPosition(aimAt);
			float @float = animator.GetFloat("ikWeight");
			if (isIncapacitated)
			{
				animator.SetLookAtWeight(@float, 0f, 0.05f, 0.05f, 0.05f);
			}
			else if (string.IsNullOrEmpty(holdType))
			{
				animator.SetLookAtWeight(@float, 0.3f, 0.6f, 1f, 0.3f);
			}
			else
			{
				animator.SetLookAtWeight(@float, 1f, 1f, 1f, 0.5f);
			}
		}
	}

	public void LateUpdate()
	{
		if (jawBone != null && voiceVolume > 0f)
		{
			Vector3 localPosition = jawBone.transform.localPosition;
			localPosition.x = Mathf.Lerp(-0.033f, 0f, voiceVolume);
			localPosition.y += Mathf.Sin(Time.time * 1f) * voiceVolume * 0.001f;
			localPosition.z += Mathf.Cos(Time.time * 1f) * voiceVolume * 0.001f;
			jawBone.transform.localPosition = localPosition;
			Transform parent = jawBone.transform.parent;
			Quaternion localRotation = parent.localRotation;
			localRotation.z += -0.03f * voiceVolume;
			parent.localRotation = localRotation;
		}
		if (censoredNudity != ConsoleGlobal.censornudity)
		{
			Rebuild();
		}
	}

	public void AlwaysAnimate(bool b)
	{
		if (b)
		{
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}
		else
		{
			animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
		}
	}

	public Transform FindBone(string strName)
	{
		return multiMesh.FindBone(strName);
	}

	public void Clear()
	{
		multiMesh.Clear();
		multiMesh.parts.Clear();
		AddPart("head/skin_head");
		AddPart("feet/skin_feet");
		AddPart("legs/skin_legs");
		AddPart("torso/skin_torso");
		AddPart("hands/skin_hands");
		if (censorshipCube != null)
		{
			censorshipCube.SetActive(value: true);
		}
	}

	public void AddPart(string strName)
	{
		GameObject gameObject = GameManager.client.FindPrefab("clothing/" + strName);
		if (!gameObject)
		{
			UnityEngine.Debug.LogWarning("Couldn't find clothes part " + strName);
		}
		else
		{
			AddPart(gameObject);
		}
	}

	public void AddPart(GameObject go)
	{
		multiMesh.parts.Add(go);
	}

	public void RemovePart(string strName)
	{
		multiMesh.parts.RemoveAll((GameObject x) => x.name == strName);
	}

	public void UpdateFrom(PlayerModel mdl)
	{
		skinColor = mdl.skinColor;
		skinNumber = mdl.skinNumber;
		meshNumber = mdl.meshNumber;
		multiMesh.parts = mdl.multiMesh.parts;
		Rebuild();
	}
}
