// DecompilerFi decompiler from Assembly-CSharp.dll class: Decals
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Decals
{
	public enum Target
	{
		World,
		Player
	}

	public static readonly int maskWorld = LayerMask.GetMask("World", "Terrain", "Construction Skin", "Deployed", "Resource");

	public static readonly int maskPlayer = LayerMask.GetMask("World", "Terrain", "Construction Skin", "Deployed", "Resource");

	public static List<Decal> DecalQueue = new List<Decal>();

	public static Decal[] activeDecals = null;

	internal static Decal[] closestDecals = null;

	internal static object closedtDecalsLock = new object();

	internal static IAsyncResult threadresult = null;

	public static int GetMask(Target t)
	{
		switch (t)
		{
		case Target.World:
			return maskWorld;
		case Target.Player:
			return maskPlayer;
		default:
			return 0;
		}
	}

	public static void Add(Vector3 pos, Vector3 normal, Material decalMaterial, float size, float rotation, Target target, Transform parent = null, float timeOut = -1f)
	{
		GameObject gameObject = new GameObject("Decal");
		gameObject.transform.parent = parent;
		gameObject.transform.position = pos;
		gameObject.transform.rotation = Quaternion.LookRotation(normal * -1f) * Quaternion.Euler(0f, 0f, rotation);
		Decal decal = gameObject.AddComponent<Decal>();
		decal.Init(decalMaterial, size, target, timeOut);
	}

	public static void OnDecalCreated(Decal decal)
	{
		lock (closedtDecalsLock)
		{
			DecalQueue.Add(decal);
		}
		decal.Hide();
	}

	public static void OnDecalDestroyed(Decal decal)
	{
		lock (closedtDecalsLock)
		{
			DecalQueue.Remove(decal);
		}
	}

	private static void UpdateOrder()
	{
		if ((threadresult == null || threadresult.IsCompleted) && DecalQueue.Count != 0)
		{
			Action action = delegate
			{
				lock (closedtDecalsLock)
				{
					closestDecals = (from x in DecalQueue
						where x.distanceFromCamera.distanceViewAngle < effects.decaldistance
						select x).ToArray();
				}
			};
			threadresult = action.BeginInvoke(null, null);
		}
	}

	public static void Cycle()
	{
		UpdateOrder();
		lock (closedtDecalsLock)
		{
			if (closestDecals != null)
			{
				Decal[] array = closestDecals;
				foreach (Decal decal in array)
				{
					if (!(decal == null))
					{
						decal.Show();
					}
				}
				if (activeDecals != null)
				{
					Decal[] array2 = activeDecals;
					foreach (Decal decal2 in array2)
					{
						if (!closestDecals.Contains(decal2) && !(decal2 == null))
						{
							decal2.Hide();
						}
					}
				}
				activeDecals = closestDecals;
				closestDecals = null;
				if (DecalQueue.Count > effects.decalsmax)
				{
					DecalQueue[DecalQueue.Count - 1].Retire();
				}
			}
		}
	}
}
