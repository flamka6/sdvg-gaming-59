// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseViewModel
using UnityEngine;

public class BaseViewModel : MonoBehaviour
{
	public static bool HideViewmodel;

	public static BaseViewModel ActiveModel;

	protected Animator animator;

	public AnimationEvents animationEvent;

	public IronSights ironSights;

	public ViewmodelSway sway;

	public ViewmodelLower lower;

	public ViewmodelBob bob;

	public static BaseViewModel Create(string strName)
	{
		GameObject gameObject = GameManager.client.CreatePrefab(strName);
		if (!gameObject)
		{
			return null;
		}
		return gameObject.GetComponent<BaseViewModel>();
	}

	public bool IsOK()
	{
		if (!animator)
		{
			return false;
		}
		return true;
	}

	private void OnEnable()
	{
		ActiveModel = this;
	}

	private void OnDisable()
	{
		if (ActiveModel == this)
		{
			ActiveModel = null;
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
		animationEvent = GetComponent<AnimationEvents>();
		ironSights = GetComponent<IronSights>();
		sway = GetComponent<ViewmodelSway>();
		bob = GetComponent<ViewmodelBob>();
		if (!animationEvent)
		{
			animationEvent = GetComponentInChildren<AnimationEvents>();
		}
		if (!animator)
		{
			animator = GetComponentInChildren<Animator>();
		}
		if ((bool)Camera.main)
		{
			base.transform.localPosition = Camera.main.transform.position;
			base.transform.localRotation = Camera.main.transform.rotation;
		}
		if ((bool)BasePlayer.LocalPlayer && (bool)BasePlayer.LocalPlayer.playerModel)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetColor("_SkinColor", new Color(BasePlayer.LocalPlayer.playerModel.skinColor, 0f, 0f, 0f));
			SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				skinnedMeshRenderer.SetPropertyBlock(materialPropertyBlock);
			}
		}
	}

	public void OnCameraPositionChanged(Camera cam)
	{
		if (HideViewmodel)
		{
			base.transform.localPosition = cam.transform.position * 1000f;
			base.transform.localRotation = Quaternion.identity;
			return;
		}
		base.transform.localPosition = cam.transform.position;
		base.transform.localRotation = cam.transform.rotation;
		if ((bool)BasePlayer.LocalPlayer)
		{
			base.transform.localRotation = BasePlayer.LocalPlayer.eyes.rotation;
		}
		if ((bool)ironSights)
		{
			base.transform.localRotation *= ironSights.GetEyeRotation();
			base.transform.localPosition += base.transform.localRotation * ironSights.GetEyeOffset();
			Camera.main.fieldOfView = ironSights.GetFOVOffset(Camera.main.fieldOfView);
		}
		if ((bool)sway)
		{
			sway.Apply(base.transform, (bool)ironSights && ironSights.Enabled);
		}
		if ((bool)lower)
		{
			lower.Apply(base.transform);
		}
		if ((bool)bob)
		{
			bob.Apply(this, cam.fieldOfView);
		}
	}

	public void TriggerAttack()
	{
		Play("attack");
	}

	public void TriggerAttack2()
	{
		Play("attack2");
	}

	public void TriggerReady()
	{
		Play("ready");
	}

	public void TriggerCancel()
	{
		Play("cancel");
	}

	public void TriggerDeploy()
	{
		Play("deploy");
	}

	public void TriggerHolster()
	{
		Play("holster");
	}

	public void TriggerEmpty()
	{
		Play("empty");
	}

	public void SetBool(string name, bool bState)
	{
		if (IsOK())
		{
			animator.SetBool(name, bState);
		}
	}

	public void SetLayerWeight(string name, float bState)
	{
		if (IsOK())
		{
			animator.SetLayersWeight(name, bState);
		}
	}

	public void Play(string anim)
	{
		if (IsOK())
		{
			if (!animator.HasState(0, Animator.StringToHash(anim)))
			{
				UnityEngine.Debug.LogError(animator.name + ": Missing state '" + anim + "'");
			}
			else
			{
				animator.Play(anim, 0, 0f);
			}
		}
	}

	public void CrossFade(string anim, float fade)
	{
		if (IsOK())
		{
			if (!animator.HasState(0, Animator.StringToHash(anim)))
			{
				UnityEngine.Debug.LogError(animator.name + ": Missing state '" + anim + "'");
			}
			else
			{
				animator.CrossFade(anim, fade, 0, 0f);
			}
		}
	}
}
