// DecompilerFi decompiler from Assembly-CSharp.dll class: BuildingGrade
using System.Collections.Generic;
using UnityEngine;

public class BuildingGrade : ScriptableObject
{
	public enum Enum
	{
		Twigs,
		Wood,
		Stone,
		Metal,
		TopTier,
		Count
	}

	public Enum type;

	public float baseHealth;

	public List<ItemAmount> baseCost;

	public PhysicMaterial physicMaterial;

	public ProtectionProperties damageProtecton;

	public BaseEntity.Menu.Option upgradeMenu;
}
