// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.ObjectEffectsEx
namespace UnityEngine
{
	public static class ObjectEffectsEx
	{
		public static void SingleGib(this GameObject obj, GameObject model, GameObject physics)
		{
			if (Gib.gibCount <= effects.maxgibs)
			{
				GameObject gameObject = Object.Instantiate(model);
				GameObject gameObject2 = Object.Instantiate(physics);
				gameObject2.transform.position = obj.transform.position;
				gameObject2.transform.rotation = obj.transform.rotation;
				gameObject2.layer = LayerMask.NameToLayer("Debris");
				gameObject.transform.SetParent(gameObject2.transform, worldPositionStays: false);
				MeshCollider component = gameObject2.GetComponent<MeshCollider>();
				if (component != null)
				{
					component.convex = true;
				}
				Rigidbody rigidbody = gameObject2.GetComponent<Rigidbody>();
				if (rigidbody == null)
				{
					rigidbody = gameObject2.AddComponent<Rigidbody>();
				}
				rigidbody.useGravity = true;
				rigidbody.mass = 50f;
				rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
				rigidbody.WakeUp();
				rigidbody.angularVelocity = Vector3Ex.Range(-10f, 10f).normalized * 1f;
				gameObject2.AddComponent<Gib>();
			}
		}

		public static void CustomGib(this GameObject obj, GameObject model, GameObject physics)
		{
			Gibbable[] componentsInChildren = obj.GetComponentsInChildren<Gibbable>(includeInactive: true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				UnityEngine.Debug.LogWarning("No Gibs for: " + obj.name);
				return;
			}
			Gibbable[] array = componentsInChildren;
			foreach (Gibbable gibbable in array)
			{
				gibbable.CreateGibs();
			}
		}
	}
}
