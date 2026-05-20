// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerWalkMovement
using UnityEngine;

public class PlayerWalkMovement : BaseMovement
{
	public PhysicMaterial zeroFrictionMaterial;

	public PhysicMaterial highFrictionMaterial;

	public float capsuleHeight;

	public float capsuleCenter;

	public float capsuleHeightDucked;

	public float capsuleCenterDucked;

	public float gravityMultiplier = 2.5f;

	public float gravityMultiplierSwimming = 0.1f;

	public float speedMultiplierSliding = 0.5f;

	public float maxAngleWalking = 46f;

	public float maxAngleSliding = 80f;

	public float jumpCooldownWalking = 1f;

	public float jumpCooldownSliding = 2f;

	private Rigidbody body;

	private CapsuleCollider capsule;

	private Vector3 targetMovement;

	private float groundAngle;

	private float groundTime;

	private float jumpTime;

	private Vector3 averageVelocity;

	private float nextSprintTime = float.NegativeInfinity;

	private float lastSprintTime = float.NegativeInfinity;

	private bool sprintForced;

	private BaseEntity.MovementModify modify;

	private bool grounded
	{
		get;
		set;
	}

	private bool sliding
	{
		get;
		set;
	}

	private bool swimming
	{
		get;
		set;
	}

	private bool jumping
	{
		get
		{
			Vector3 velocity = body.velocity;
			return velocity.y > 5f && !swimming && !grounded && !sliding;
		}
	}

	private bool falling => Time.time - groundTime > 0.25f && !swimming && !jumping;

	protected void Awake()
	{
		body = GetComponent<Rigidbody>();
		capsule = GetComponent<CapsuleCollider>();
	}

	public override Collider GetCollider()
	{
		return capsule;
	}

	protected void OnDisable()
	{
		if (TerrainMeta.Collision != null)
		{
			TerrainMeta.Collision.Reset(capsule);
		}
	}

	public override void Init(BasePlayer player)
	{
		base.Init(player);
		base.transform.position = Owner.transform.position;
		base.transform.rotation = Quaternion.identity;
	}

	protected void OnCollisionEnter(Collision collision)
	{
		GroundCheck(collision);
	}

	protected void OnCollisionStay(Collision collision)
	{
		GroundCheck(collision);
	}

	private void GroundCheck(Collision collision)
	{
		if (swimming || jumping || grounded)
		{
			return;
		}
		ContactPoint[] contacts = collision.contacts;
		int num = 0;
		while (true)
		{
			if (num >= contacts.Length)
			{
				return;
			}
			ContactPoint contactPoint = contacts[num];
			Vector3 normal = contactPoint.normal;
			float num2 = groundAngle = Vector3.Angle(normal, Vector3.up);
			groundTime = Time.time;
			if (!(num2 > maxAngleSliding))
			{
				sliding = true;
				if (!(num2 > maxAngleWalking))
				{
					break;
				}
			}
			num++;
		}
		sliding = false;
		grounded = true;
	}

	public override void ClientInput(InputState input, ModelState modelState, float fTickRate)
	{
		modify = Owner.GetMovementModify();
		modelState.jumped = false;
		if (adminCheat)
		{
			Movement_Noclip(input, modelState, fTickRate);
			return;
		}
		if (modelState.waterLevel > 0.6f)
		{
			Movement_Water(input, modelState, fTickRate);
		}
		else
		{
			Movement_Walking(input, modelState, fTickRate);
		}
		modelState.sprinting = base.IsRunning;
	}

	private void Movement_Water(InputState input, ModelState modelState, float fTickRate)
	{
		bool swimming = this.swimming;
		this.swimming = true;
		if (!swimming)
		{
			Vector3 velocity = body.velocity;
			if (velocity.y < 0f)
			{
				Rigidbody rigidbody = body;
				Vector3 velocity2 = rigidbody.velocity;
				Vector3 up = Vector3.up;
				Vector3 velocity3 = body.velocity;
				rigidbody.velocity = velocity2 + up * velocity3.y * -1f;
			}
		}
		targetMovement = Vector3.zero;
		if (input.IsDown(BUTTON.FORWARD))
		{
			targetMovement += Owner.eyes.Forward();
		}
		if (input.IsDown(BUTTON.BACKWARD))
		{
			targetMovement -= Owner.eyes.Forward();
		}
		if (input.IsDown(BUTTON.LEFT))
		{
			targetMovement -= Owner.eyes.Right();
		}
		if (input.IsDown(BUTTON.RIGHT))
		{
			targetMovement += Owner.eyes.Right();
		}
		if (input.IsDown(BUTTON.JUMP))
		{
			targetMovement += Owner.eyes.Up();
		}
		base.IsGrounded = (modelState.onground = false);
		HandleDucking(modelState, wantsDuck: false);
		base.IsRunning = (input.IsDown(BUTTON.SPRINT) && CanSprint());
		float num = Owner.GetSpeed(bRunning: false, bDucking: true);
		if (!base.IsRunning)
		{
			num *= 0.5f;
		}
		if (adminCheat)
		{
			num = 100f;
		}
		if (targetMovement.magnitude > 0f)
		{
			targetMovement.Normalize();
			targetMovement *= num;
		}
		if (!input.IsDown(BUTTON.JUMP) || Time.time - jumpTime < 0.25f)
		{
			return;
		}
		Vector3 eulerAngles = Owner.eyes.rotation.eulerAngles;
		Vector3 vector = Quaternion.Euler(0f, eulerAngles.y, 0f) * Vector3.forward;
		Vector3 vector2 = Owner.eyes.position + new Vector3(0f, 0.25f, 0f);
		if (!WaterLevel.Test(vector2) && !Physics.Raycast(vector2, vector, out RaycastHit _, capsule.radius * 1.01f, CollisionSettings.PlayerMovement()))
		{
			Vector3 origin = Owner.eyes.position + new Vector3(0f, 0.25f, 0f) + vector * capsule.radius * 1.01f;
			if (Physics.Raycast(origin, Vector3.down, out RaycastHit _, 0.5f, CollisionSettings.PlayerMovement()))
			{
				body.velocity += Vector3.Lerp(Vector3.up * 11f, Vector3.zero, modify.drag);
				jumpTime = Time.time;
			}
		}
	}

	private void Movement_Noclip(InputState input, ModelState modelState, float fTickRate)
	{
		targetMovement = Vector3.zero;
		if (input.IsDown(BUTTON.FORWARD))
		{
			targetMovement += Owner.eyes.Forward();
		}
		if (input.IsDown(BUTTON.BACKWARD))
		{
			targetMovement -= Owner.eyes.Forward();
		}
		if (input.IsDown(BUTTON.LEFT))
		{
			targetMovement -= Owner.eyes.Right();
		}
		if (input.IsDown(BUTTON.RIGHT))
		{
			targetMovement += Owner.eyes.Right();
		}
		if (input.IsDown(BUTTON.JUMP))
		{
			targetMovement += Vector3.up;
		}
		targetMovement.Normalize();
		float num = 10f;
		if (input.IsDown(BUTTON.DUCK))
		{
			num = 2f;
		}
		if (input.IsDown(BUTTON.SPRINT))
		{
			num = 50f;
		}
		targetMovement *= num;
		modelState.onground = false;
	}

	private void Movement_Walking(InputState input, ModelState modelState, float fTickRate)
	{
		bool swimming = this.swimming;
		this.swimming = false;
		bool flag = input.IsDown(BUTTON.FORWARD) && !input.IsDown(BUTTON.LEFT) && !input.IsDown(BUTTON.BACKWARD) && !input.IsDown(BUTTON.RIGHT);
		if (flag)
		{
			if (input.IsDown(BUTTON.SPRINT))
			{
				if (!input.WasDown(BUTTON.SPRINT))
				{
					lastSprintTime = Time.time;
					if (sprintForced)
					{
						sprintForced = false;
					}
				}
				if (Time.time - lastSprintTime > 2f)
				{
					sprintForced = true;
				}
			}
		}
		else
		{
			sprintForced = false;
			lastSprintTime = Time.time;
		}
		base.IsRunning = ((input.IsDown(BUTTON.SPRINT) || sprintForced) && flag && CanSprint());
		targetMovement = Vector3.zero;
		if (input.IsDown(BUTTON.FORWARD))
		{
			targetMovement += Owner.transform.forward;
		}
		if (input.IsDown(BUTTON.BACKWARD))
		{
			targetMovement -= Owner.transform.forward;
		}
		if (input.IsDown(BUTTON.LEFT))
		{
			targetMovement -= Owner.transform.right;
		}
		if (input.IsDown(BUTTON.RIGHT))
		{
			targetMovement += Owner.transform.right;
		}
		if (this.swimming || jumping || falling)
		{
			if (modelState.onground)
			{
				modelState.onground = false;
			}
		}
		else if ((grounded || sliding) && !modelState.onground)
		{
			modelState.onground = true;
			if (!swimming)
			{
				Owner.OnLand(averageVelocity.y);
			}
		}
		base.IsGrounded = modelState.onground;
		HandleDucking(modelState, input.IsDown(BUTTON.DUCK));
		float speed = Owner.GetSpeed(base.IsRunning, base.IsDucked);
		speed *= Mathf.Lerp(1f, speedMultiplierSliding, Mathf.Clamp01(groundAngle / maxAngleWalking));
		if (targetMovement.magnitude > 0f)
		{
			targetMovement.Normalize();
			targetMovement *= speed;
		}
		targetMovement = Vector3.Lerp(targetMovement, Vector3.zero, modify.drag);
		if (targetMovement.magnitude < 0.1f)
		{
			base.IsRunning = false;
		}
		HandleJumping(modelState, input.WasJustPressed(BUTTON.JUMP));
	}

	private void HandleDucking(ModelState state, bool wantsDuck)
	{
		if (base.IsDucked != wantsDuck || state.ducked != wantsDuck)
		{
			bool flag = CanUnduck();
			if (wantsDuck || !flag)
			{
				Duck(state);
			}
			else if (flag)
			{
				Unduck(state);
			}
		}
	}

	private void Duck(ModelState state)
	{
		capsule.height = capsuleHeightDucked;
		capsule.center = new Vector3(0f, capsuleCenterDucked, 0f);
		bool ducked = base.IsDucked = true;
		state.ducked = ducked;
	}

	private void Unduck(ModelState state)
	{
		capsule.height = capsuleHeight;
		capsule.center = new Vector3(0f, capsuleCenter, 0f);
		bool ducked = base.IsDucked = false;
		state.ducked = ducked;
	}

	private bool CanUnduck()
	{
		float radius = capsule.radius * 0.9f;
		float maxDistance = capsule.height * 0.5f;
		Ray ray = new Ray(body.transform.position + capsule.center, base.transform.up);
		return !Physics.SphereCast(ray, radius, maxDistance, CollisionSettings.PlayerMovement());
	}

	private void HandleJumping(ModelState state, bool wantsJump)
	{
		if (wantsJump && CanJump())
		{
			if (base.IsDucked)
			{
				Unduck(state);
			}
			Jump(state);
		}
	}

	private bool CanJump()
	{
		if (base.IsDucked && !CanUnduck())
		{
			return false;
		}
		if (!grounded && !sliding)
		{
			return false;
		}
		if (Time.time - groundTime > 0.1f)
		{
			return false;
		}
		if (grounded && Time.time - jumpTime < jumpCooldownWalking)
		{
			return false;
		}
		if (sliding && Time.time - jumpTime < jumpCooldownSliding)
		{
			return false;
		}
		return true;
	}

	public override void BlockSprint(float duration)
	{
		if (duration > 0f)
		{
			nextSprintTime = Time.time + duration;
			base.IsRunning = false;
			sprintForced = false;
		}
	}

	private bool CanSprint()
	{
		return Time.time > nextSprintTime;
	}

	private void Jump(ModelState state)
	{
		sliding = false;
		grounded = false;
		state.jumped = true;
		body.velocity += Vector3.Lerp(Vector3.up * 9f, Vector3.zero, modify.drag);
		jumpTime = Time.time;
		Effect.client.Run("fx/screen_jump");
	}

	public override void DoFixedUpdate(ModelState modelState)
	{
		UpdateVelocity();
		UpdateFriction();
		UpdateGravity();
		grounded = false;
		sliding = false;
	}

	private void UpdateVelocity()
	{
		Vector3 velocity = body.velocity;
		if (adminCheat)
		{
			velocity += (targetMovement - velocity) * Mathf.Clamp01(5f * Time.fixedDeltaTime);
		}
		else if (grounded)
		{
			velocity = targetMovement + FallVelocity();
		}
		else if (sliding)
		{
			velocity += (targetMovement - velocity.XZ3D()) * Mathf.Clamp01(3f * Time.fixedDeltaTime);
			velocity = Vector3.Lerp(velocity, (velocity - velocity.XZ3D()) * 0.2f, modify.drag);
		}
		else if (swimming)
		{
			velocity += (targetMovement - velocity) * Mathf.Clamp01(5f * Time.fixedDeltaTime);
			velocity = Vector3.Lerp(velocity, (velocity - velocity.XZ3D()) * 0.2f, modify.drag);
		}
		else
		{
			velocity += (targetMovement - velocity.XZ3D()) * Mathf.Clamp01(3f * Time.fixedDeltaTime);
			velocity = Vector3.Lerp(velocity, (velocity - velocity.XZ3D()) * 0.2f, modify.drag);
		}
		body.velocity = velocity;
		averageVelocity = Vector3.Lerp(averageVelocity, velocity, 0.25f);
	}

	private void UpdateFriction()
	{
		if (targetMovement.magnitude > 0f || !grounded)
		{
			capsule.material = zeroFrictionMaterial;
		}
		else
		{
			capsule.material = highFrictionMaterial;
		}
	}

	private void UpdateGravity()
	{
		if (!adminCheat)
		{
			if (swimming)
			{
				body.AddForce(Physics.gravity * gravityMultiplierSwimming);
			}
			else if (!grounded)
			{
				body.AddForce(Physics.gravity * gravityMultiplier);
			}
		}
	}

	public override void FrameUpdate(BasePlayer player, ModelState state)
	{
		base.transform.rotation = Quaternion.identity;
		capsule.isTrigger = adminCheat;
		if (!player.CanMove())
		{
			base.transform.position = player.transform.position;
			return;
		}
		Vector3 position = base.transform.position;
		position = Vector3.Lerp(player.transform.position, position, Time.smoothDeltaTime * 15f);
		if (position != player.transform.position)
		{
			bool hasChanged = player.transform.hasChanged;
			player.transform.position = position;
			player.transform.hasChanged = hasChanged;
		}
	}

	private Vector3 FallVelocity()
	{
		Vector3 velocity = body.velocity;
		return new Vector3(0f, Mathf.Min(0f, velocity.y), 0f);
	}

	private Vector3 JumpVelocity()
	{
		Vector3 velocity = body.velocity;
		return new Vector3(0f, Mathf.Max(0f, velocity.y), 0f);
	}

	private Vector3 VerticalVelocity()
	{
		Vector3 velocity = body.velocity;
		return new Vector3(0f, velocity.y, 0f);
	}
}
