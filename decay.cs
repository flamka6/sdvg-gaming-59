// DecompilerFi decompiler from Assembly-CSharp.dll class: decay
using UnityEngine;

[Factory("decay")]
public class decay : ConsoleSystem
{
}
public class Decay : BasePrefab, IServerComponent
{
	public BaseCombatEntity target;

	private static int layerMask = LayerMask.GetMask("Construction");
}
