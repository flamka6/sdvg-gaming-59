// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.TransformEx
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine
{
	public static class TransformEx
	{
		public static string GetRecursiveName(this Transform transform, string strEndName = "")
		{
			string text = transform.name;
			if (!string.IsNullOrEmpty(strEndName))
			{
				text = text + "/" + strEndName;
			}
			if (transform.parent != null)
			{
				text = transform.parent.GetRecursiveName(text);
			}
			return text;
		}

		public static Transform FindChildRecursive(this Transform transform, string strName)
		{
			if (transform.name.Equals(strName, StringComparison.InvariantCultureIgnoreCase))
			{
				return transform;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform transform2 = transform.GetChild(i).FindChildRecursive(strName);
				if ((bool)transform2)
				{
					return transform2;
				}
			}
			return null;
		}

		public static T FindChildComponent<T>(this Transform transform, string strName) where T : Component
		{
			Transform transform2 = transform.FindChildRecursive(strName);
			if (transform2 == null)
			{
				return (T)null;
			}
			return transform2.GetComponentInChildren<T>();
		}

		public static void DestroyAllChildren(this Transform transform, bool immediate = false)
		{
			List<GameObject> list = new List<GameObject>(transform.childCount);
			foreach (Transform item in transform)
			{
				list.Add(item.gameObject);
			}
			if (immediate)
			{
				list.ForEach(delegate(GameObject child)
				{
					UnityEngine.Object.DestroyImmediate(child);
				});
			}
			else
			{
				list.ForEach(delegate(GameObject child)
				{
					UnityEngine.Object.Destroy(child);
				});
			}
		}

		public static List<Transform> GetChildren(this Transform transform)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i));
			}
			return list;
		}

		public static List<Transform> GetAllChildren(this Transform transform)
		{
			List<Transform> list = new List<Transform>();
			transform.AddAllChildren(list);
			return list;
		}

		public static void AddAllChildren(this Transform transform, List<Transform> list)
		{
			list.Add(transform);
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).AddAllChildren(list);
			}
		}

		public static Transform[] GetChildrenWithTag(this Transform transform, string strTag)
		{
			List<Transform> allChildren = transform.GetAllChildren();
			return (from x in allChildren
				where x.CompareTag(strTag)
				select x).ToArray();
		}

		public static void Identity(this GameObject go)
		{
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			go.transform.localScale = Vector3.one;
		}

		public static GameObject CreateChild(this GameObject go)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = go.transform;
			gameObject.Identity();
			return gameObject;
		}

		public static GameObject InstantiateChild(this GameObject go, GameObject prefab)
		{
			GameObject gameObject = Object.Instantiate(prefab);
			gameObject.transform.SetParent(go.transform, worldPositionStays: false);
			gameObject.Identity();
			return gameObject;
		}

		public static void SetLayerRecursive(this GameObject go, int Layer)
		{
			if (go.layer != Layer)
			{
				go.layer = Layer;
			}
			for (int i = 0; i < go.transform.childCount; i++)
			{
				go.transform.GetChild(i).gameObject.SetLayerRecursive(Layer);
			}
		}

		public static void SetLayerRecursive(this GameObject go, string layer)
		{
			int num = LayerMask.NameToLayer(layer);
			if (num == 0)
			{
				UnityEngine.Debug.LogWarning("SetLayerRecursive: couldn't find layer: " + layer);
			}
			else
			{
				go.SetLayerRecursive(num);
			}
		}

		public static bool DropToGround(this Transform transform, bool alignToNormal = false, float fRange = 100f)
		{
			if (transform.GetGroundInfo(out Vector3 pos, out Vector3 normal, fRange))
			{
				transform.position = pos;
				if (alignToNormal)
				{
					transform.rotation = Quaternion.LookRotation(transform.forward, normal);
				}
				return true;
			}
			return false;
		}

		public static bool GetGroundInfo(this Transform transform, out Vector3 pos, out Vector3 normal, float range = 100f)
		{
			return TransformUtil.GetGroundInfo(transform.position, out pos, out normal, range, transform);
		}

		public static bool GetGroundInfoTerrainOnly(this Transform transform, out Vector3 pos, out Vector3 normal, float range = 100f)
		{
			return TransformUtil.GetGroundInfoTerrainOnly(transform.position, out pos, out normal, range);
		}

		public static Bounds WorkoutRenderBounds(this Transform tx)
		{
			Bounds result = new Bounds(Vector3.zero, Vector3.zero);
			Renderer[] componentsInChildren = tx.GetComponentsInChildren<Renderer>();
			Renderer[] array = componentsInChildren;
			foreach (Renderer renderer in array)
			{
				if (!(renderer is ParticleSystemRenderer))
				{
					if (result.center == Vector3.zero)
					{
						result = renderer.bounds;
					}
					else
					{
						result.Encapsulate(renderer.bounds);
					}
				}
			}
			return result;
		}

		public static List<T> GetSiblings<T>(this Transform transform, bool includeSelf = false)
		{
			List<T> list = new List<T>();
			if (transform.parent == null)
			{
				return list;
			}
			for (int i = 0; i < transform.parent.childCount; i++)
			{
				Transform child = transform.parent.GetChild(i);
				if (includeSelf || !(child == transform))
				{
					T component = child.GetComponent<T>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			return list;
		}

		public static void DestroyChildren(this Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				UnityEngine.Object.Destroy(transform.GetChild(i).gameObject);
			}
		}

		public static void SetChildrenActive(this Transform transform, bool b)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(b);
			}
		}
	}
}
