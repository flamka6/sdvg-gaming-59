// DecompilerFi decompiler from Assembly-CSharp.dll class: Socket_Base
using System;
using UnityEngine;

public class Socket_Base : PrefabAttribute
{
	public bool male = true;

	public bool female;

	[NonSerialized]
	public Vector3 position;

	[NonSerialized]
	public Quaternion rotation;

	public Vector3 selectSize = new Vector3(2f, 0.1f, 2f);

	public Vector3 selectCenter = new Vector3(0f, 0f, 1f);

	public string socketName;

	private SocketMod[] socketMods;

	private void Update()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	protected override Type GetIndexedType()
	{
		return typeof(Socket_Base);
	}

	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside);
		position = base.transform.position;
		rotation = base.transform.rotation;
		socketMods = GetComponentsInChildren<SocketMod>(includeInactive: true);
	}

	public virtual bool TestTarget(Construction.Target target)
	{
		return target.socket != null;
	}

	public virtual Construction.Placement DoPlacement(Construction.Target target)
	{
		Vector3 eulerAngles = rotation.eulerAngles;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		Vector3 direction = target.ray.direction;
		direction.y = 0f;
		direction.Normalize();
		Quaternion quaternion = Quaternion.LookRotation(target.normal, Vector3.up);
		Vector3 a = target.position;
		a -= quaternion * position;
		Construction.Placement placement = new Construction.Placement();
		placement.rotation = quaternion;
		placement.position = a;
		return placement;
	}

	public virtual bool CheckSocketMods(Construction.Placement placement)
	{
		SocketMod[] array = socketMods;
		foreach (SocketMod socketMod in array)
		{
			socketMod.ModifyPlacement(placement);
		}
		SocketMod[] array2 = socketMods;
		foreach (SocketMod socketMod2 in array2)
		{
			if (!socketMod2.DoCheck(placement))
			{
				return false;
			}
		}
		return true;
	}
}
