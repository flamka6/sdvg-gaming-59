// DecompilerFi decompiler from Assembly-CSharp.dll class: Deployer
using UnityEngine;

public class Deployer : HeldEntity
{
	internal string placementError = string.Empty;

	public ItemModDeployable GetModDeployable()
	{
		return GetOwnerItemDefinition().GetComponent<ItemModDeployable>();
	}

	public Deployable GetDeployable()
	{
		ItemModDeployable modDeployable = GetModDeployable();
		if (modDeployable == null)
		{
			return null;
		}
		return modDeployable.entityPrefab.targetObject.GetComponent<Deployable>();
	}

	public override void OnDeploy()
	{
		base.OnDeploy();
		Deployable deployable = GetDeployable();
		DeployGuide.Start(deployable);
		UpdateGuide();
	}

	private void UpdateGuide()
	{
		if (DeployGuide.Update())
		{
			return;
		}
		Deployable deployable = GetDeployable();
		if (!(deployable == null))
		{
			if (deployable.toSlot)
			{
				UpdateGuide_Slot(base.ownerPlayer, deployable);
			}
			else
			{
				UpdateGuide_Regular(base.ownerPlayer, deployable);
			}
		}
	}

	private void UpdateGuide_Slot(BasePlayer player, Deployable deployable)
	{
		BaseEntity lookingAtEntity = player.lookingAtEntity;
		if (!lookingAtEntity.IsValid() || !lookingAtEntity.HasSlot(deployable.slot) || lookingAtEntity.GetSlot(deployable.slot) != null)
		{
			DeployGuide.SetValid(valid: false);
			return;
		}
		Transform transform = lookingAtEntity.FindBone("lock");
		DeployGuide.Place(transform.position, transform.rotation);
		DeployGuide.SetValid(valid: true);
	}

	private void UpdateGuide_Regular(BasePlayer player, Deployable deployable)
	{
		if (!UpdateGuidePlacement(player.eyes.Ray(), 0.5f, 8f) || !CheckPlacement(player.eyes.Ray(), 8f))
		{
			DeployGuide.SetValid(valid: false);
		}
		else
		{
			DeployGuide.SetValid(valid: true);
		}
	}

	private bool UpdateGuidePlacement(Ray ray, float radius, float fDistance)
	{
		if (!Physics.Raycast(ray, out RaycastHit hitInfo, fDistance, CollisionSettings.PlayerDeploy()))
		{
			DeployGuide.Place(ray.origin + ray.direction * fDistance);
			return false;
		}
		Quaternion rot = Quaternion.LookRotation(hitInfo.normal, ray.direction) * Quaternion.Euler(90f, 0f, 0f);
		DeployGuide.Place(hitInfo.point, rot);
		return true;
	}

	public override void OnHolstered()
	{
		base.OnHolstered();
		DeployGuide.End();
	}

	public override void Frame()
	{
		base.Frame();
		UpdateGuide();
	}

	public override void OnTick(float delta)
	{
		base.OnTick(delta);
		BasePlayer ownerPlayer = base.ownerPlayer;
		if (ownerPlayer == null)
		{
			return;
		}
		UpdateGuide();
		if (!ownerPlayer.input.state.WasJustPressed(BUTTON.FIRE_PRIMARY))
		{
			return;
		}
		Ray ray = ownerPlayer.eyes.Ray();
		if (!ownerPlayer.CanBuild())
		{
			ownerPlayer.ChatMessage("Building is blocked!");
			return;
		}
		Deployable deployable = GetDeployable();
		if (deployable == null)
		{
			return;
		}
		if (deployable.toSlot)
		{
			BaseEntity lookingAtEntity = ownerPlayer.lookingAtEntity;
			if (lookingAtEntity.IsValid())
			{
				ServerRPC("DoDeploy", ray, lookingAtEntity.net.ID);
				DeployGuide.HideFor(0.5f);
			}
		}
		else if (!CheckPlacement(ray, 8f))
		{
			UnityEngine.Debug.Log("Player couldn't place item because of: " + placementError);
		}
		else
		{
			ServerRPC("DoDeploy", ray, 0);
			DeployGuide.HideFor(0.5f);
		}
	}

	public Quaternion GetDeployedRotation(Vector3 normal, Vector3 placeDir)
	{
		return Quaternion.LookRotation(normal, placeDir) * Quaternion.Euler(90f, 0f, 0f);
	}

	public bool IsPlacementAngleAcceptable(Vector3 pos, Quaternion rot)
	{
		Vector3 lhs = rot * Vector3.up;
		float f = Vector3.Dot(lhs, Vector3.up);
		float num = Mathf.Acos(f);
		if (num <= 0.610865235f)
		{
			return true;
		}
		return false;
	}

	public bool CheckPlacement(Ray ray, float fDistance)
	{
		if (!Physics.Raycast(ray, out RaycastHit hitInfo, fDistance, CollisionSettings.PlayerDeploy()))
		{
			placementError = "No Hit";
			return false;
		}
		Vector3 vector = hitInfo.point + hitInfo.normal * 0.51f;
		Vector3 vector2 = vector - ray.origin;
		Ray ray2 = new Ray(ray.origin, vector2.normalized);
		if (Physics.SphereCast(ray2, 0.5f, out RaycastHit hitInfo2, vector2.magnitude, CollisionSettings.PlayerDeploy()))
		{
			if (UnityEngine.Input.GetKey(KeyCode.KeypadDivide))
			{
				DDraw.Sphere(vector, 0.5f, Color.green, 0.1f);
				DDraw.Sphere(ray2.origin + ray2.direction * hitInfo2.distance, 0.5f, Color.red, 0.1f);
			}
			placementError = "blocked";
			return false;
		}
		Vector3 vector3 = hitInfo.point + hitInfo.normal * 0.51f;
		if (Physics.CheckSphere(vector3, 0.5f, CollisionSettings.PlayerBuildBlockers()))
		{
			if (UnityEngine.Input.GetKey(KeyCode.KeypadDivide))
			{
				DDraw.Sphere(vector3, 0.5f, Color.red, 0.1f);
			}
			placementError = "blocked";
			return false;
		}
		Quaternion deployedRotation = GetDeployedRotation(hitInfo.normal, ray.direction);
		if (!IsPlacementAngleAcceptable(hitInfo.point, deployedRotation))
		{
			placementError = "angle";
			return false;
		}
		return true;
	}
}
