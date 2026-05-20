// DecompilerFi decompiler from Assembly-CSharp.dll class: Wearable
using System;
using UnityEngine;

public class Wearable : MonoBehaviour
{
	[Flags]
	public enum RemoveSkin
	{
		Torso = 0x1,
		Feet = 0x2,
		Hands = 0x4,
		Legs = 0x8,
		Head = 0x10
	}

	[Flags]
	public enum OccupationSlots
	{
		HeadTop = 0x1,
		Face = 0x2,
		HeadBack = 0x4,
		TorsoFront = 0x8,
		TorsoBack = 0x10,
		LeftShoulder = 0x20,
		RightShoulder = 0x40,
		LeftArm = 0x80,
		RightArm = 0x100,
		LeftHand = 0x200,
		RightHand = 0x400,
		Groin = 0x800,
		Bum = 0x1000,
		LeftKnee = 0x2000,
		RightKnee = 0x4000,
		LeftLeg = 0x8000,
		RightLeg = 0x10000,
		LeftFoot = 0x20000,
		RightFoot = 0x40000
	}

	[InspectorFlags]
	public RemoveSkin removeSkin;

	public bool showCensorshipCube;

	[InspectorFlags]
	public OccupationSlots occupationUnder;

	[InspectorFlags]
	public OccupationSlots occupationOver;
}
