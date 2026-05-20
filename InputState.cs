// DecompilerFi decompiler from Assembly-CSharp.dll class: InputState
using UnityEngine;

public class InputState
{
	public InputMessage current;

	public InputMessage previous;

	private int SwallowedButtons;

	public bool IsDown(BUTTON btn)
	{
		if (current == null)
		{
			return false;
		}
		if ((SwallowedButtons & (int)btn) == (int)btn)
		{
			return false;
		}
		return (current.buttons & (int)btn) == (int)btn;
	}

	public bool WasDown(BUTTON btn)
	{
		if (previous == null)
		{
			return false;
		}
		return (previous.buttons & (int)btn) == (int)btn;
	}

	public bool WasJustPressed(BUTTON btn)
	{
		return IsDown(btn) && !WasDown(btn);
	}

	public bool WasJustReleased(BUTTON btn)
	{
		return !IsDown(btn) && WasDown(btn);
	}

	public void SwallowButton(BUTTON btn)
	{
		if (current != null)
		{
			SwallowedButtons |= (int)btn;
		}
	}

	private Quaternion AimAngle()
	{
		if (current == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler(current.aimAngles);
	}

	public void Flip(InputMessage newcurrent)
	{
		SwallowedButtons = 0;
		previous = current;
		current = newcurrent;
	}

	public void Clear()
	{
		current = null;
		previous = null;
		SwallowedButtons = 0;
	}
}
