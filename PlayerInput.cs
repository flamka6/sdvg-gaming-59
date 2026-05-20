// DecompilerFi decompiler from Assembly-CSharp.dll class: PlayerInput
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : EntityComponent<BasePlayer>
{
	public InputState state = new InputState();

	[NonSerialized]
	public bool hadInputBuffer = true;

	private Dictionary<int, string> buttonNames = new Dictionary<int, string>();

	private Quaternion lookAngle = default(Quaternion);

	private Vector3 lookVars = default(Vector3);

	public Vector2 viewDelta = default(Vector2);

	private int mouseWheelUp;

	private int mouseWheelDn;

	private int ignoredButtons;

	private bool hasKeyFocus;

	private bool hasOnlyPartialKeyInput
	{
		get
		{
			if (LocalPlayer.isSleeping)
			{
				return false;
			}
			if (Cursor.visible)
			{
				return true;
			}
			return false;
		}
	}

	private bool hasNoKeyInput
	{
		get
		{
			if (LocalPlayer.isSleeping)
			{
				return false;
			}
			if (NeedsKeyboard.AnyActive())
			{
				return true;
			}
			if (UIChat.isOpen)
			{
				return true;
			}
			if (DeveloperTools.isOpen)
			{
				return true;
			}
			if (MainMenuSystem.isOpen)
			{
				return true;
			}
			return false;
		}
	}

	private void Start()
	{
		Array values = Enum.GetValues(typeof(BUTTON));
		foreach (object item in values)
		{
			string name = Enum.GetName(typeof(BUTTON), item);
			buttonNames.Add((int)item, name);
		}
	}

	private void OnDisable()
	{
		state.Clear();
		buttonNames = null;
	}

	public void FrameUpdate(ModelState state)
	{
		viewDelta = Vector2.zero;
		if (!Cursor.visible && Cursor.lockState != 0)
		{
			float num = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
			if (NeedsMouseWheel.AnyActive())
			{
				num = 0f;
			}
			if (mouseWheelUp == 0 && num > 0f)
			{
				mouseWheelUp = 1;
			}
			if (mouseWheelDn == 0 && num < 0f)
			{
				mouseWheelDn = 1;
			}
			UpdateViewAngles();
			if (!Input.anyKeyDown)
			{
				hadInputBuffer = true;
			}
		}
	}

	public void ClientTick()
	{
		UpdateKeyFocus(!hasOnlyPartialKeyInput && !hasNoKeyInput);
		InputMessage newcurrent = BuildInputState();
		state.Flip(newcurrent);
	}

	private void AdjustMouseMovement(ref Vector2 mm)
	{
		if (base.baseEntity.IsWounded())
		{
			mm *= 0.01f;
		}
	}

	private void UpdateViewAngles()
	{
		if (!(MainCamera.mainCamera == null))
		{
			float num = 3f;
			float num2 = UnityEngine.Input.GetAxis("Mouse Y");
			if (InputConVar.flipy)
			{
				num2 *= -1f;
			}
			float num3 = num * (MainCamera.mainCamera.fieldOfView / 100f);
			viewDelta = default(Vector2);
			viewDelta.x = UnityEngine.Input.GetAxis("Mouse X") * num3 * InputConVar.sensitivity;
			viewDelta.y = num2 * num3 * InputConVar.sensitivity;
			AdjustMouseMovement(ref viewDelta);
		}
	}

	public void ApplyViewAngles()
	{
		lookVars.y += viewDelta.x;
		lookVars.x = Mathf.Clamp(lookVars.x - viewDelta.y, -89f, 89f);
		lookVars.z = 0f;
		lookAngle = Quaternion.Euler(lookVars);
		viewDelta = Vector2.zero;
	}

	public void SetViewVars(Vector3 newAngles)
	{
		lookVars = newAngles;
		lookAngle = Quaternion.Euler(lookVars);
	}

	public Quaternion ClientAngles()
	{
		return lookAngle;
	}

	public Vector3 ClientLookVars()
	{
		return lookVars;
	}

	private void ModifyInputState(InputMessage state)
	{
		if (hasOnlyPartialKeyInput)
		{
			state.buttons &= -1025;
			state.buttons &= -2049;
			state.buttons &= -257;
		}
		if (hasNoKeyInput)
		{
			state.buttons = 0;
		}
	}

	internal bool IsButtonDownNative(string name)
	{
		if (name == "NEXT" && mouseWheelDn == 1)
		{
			return true;
		}
		if (name == "PREVIOUS" && mouseWheelUp == 1)
		{
			return true;
		}
		return Input.GetButton(name);
	}

	private InputMessage BuildInputState(bool allowModify = true)
	{
		InputMessage inputMessage = new InputMessage();
		inputMessage.aimAngles = lookAngle.eulerAngles;
		inputMessage.buttons = 0;
		if (buttonNames == null)
		{
			return inputMessage;
		}
		foreach (KeyValuePair<int, string> buttonName in buttonNames)
		{
			if (IsButtonDownNative(buttonName.Value))
			{
				if ((ignoredButtons & buttonName.Key) == 0)
				{
					inputMessage.buttons |= buttonName.Key;
				}
			}
			else if ((ignoredButtons & buttonName.Key) != 0)
			{
				ignoredButtons &= ~buttonName.Key;
			}
		}
		if (mouseWheelUp == 2)
		{
			mouseWheelUp = 0;
		}
		if (mouseWheelDn == 2)
		{
			mouseWheelDn = 0;
		}
		if (mouseWheelUp == 1)
		{
			mouseWheelUp++;
		}
		if (mouseWheelDn == 1)
		{
			mouseWheelDn++;
		}
		if (allowModify)
		{
			ModifyInputState(inputMessage);
		}
		return inputMessage;
	}

	public void IgnoreCurrentButtons()
	{
		int num = (state.current != null) ? state.current.buttons : 0;
		InputMessage inputMessage = BuildInputState(allowModify: false);
		ignoredButtons |= (inputMessage.buttons & ~num);
		ClientTick();
	}

	private void UpdateKeyFocus(bool hasFocus)
	{
		if (hasKeyFocus != hasFocus)
		{
			hasKeyFocus = hasFocus;
			if (hasKeyFocus)
			{
				IgnoreCurrentButtons();
			}
		}
	}

	public static void IgnoreCurrentKeys()
	{
		if (!(BasePlayer.LocalPlayer == null) && !(BasePlayer.LocalPlayer.input == null))
		{
			BasePlayer.LocalPlayer.input.IgnoreCurrentButtons();
			BasePlayer.LocalPlayer.input.hadInputBuffer = false;
		}
	}
}
