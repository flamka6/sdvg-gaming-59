// DecompilerFi decompiler from Assembly-CSharp.dll class: PrefabAttribute
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class PrefabAttribute : MonoBehaviour, IPrefabPreProcess
{
	public class AttributeCollection
	{
		private Dictionary<Type, List<PrefabAttribute>> attributes = new Dictionary<Type, List<PrefabAttribute>>();

		private Dictionary<Type, object> cache = new Dictionary<Type, object>();

		internal List<PrefabAttribute> Find(Type t)
		{
			if (attributes.TryGetValue(t, out List<PrefabAttribute> value))
			{
				return value;
			}
			value = new List<PrefabAttribute>();
			attributes.Add(t, value);
			return value;
		}

		public T[] Find<T>()
		{
			if (cache == null)
			{
				cache = new Dictionary<Type, object>();
			}
			if (cache.TryGetValue(typeof(T), out object value))
			{
				return (T[])value;
			}
			value = Find(typeof(T)).Cast<T>().ToArray();
			cache.Add(typeof(T), value);
			return (T[])value;
		}

		public void Add(PrefabAttribute attribute)
		{
			List<PrefabAttribute> list = Find(attribute.GetIndexedType());
			Assert.Test(!list.Contains(attribute), "AttributeCollection.Add: Adding twice to list");
			list.Add(attribute);
			cache = null;
		}
	}

	public class Library
	{
		private AttributeCollection all = new AttributeCollection();

		private Dictionary<uint, AttributeCollection> prefabs = new Dictionary<uint, AttributeCollection>();

		public AttributeCollection Find(uint prefabID)
		{
			if (prefabs.TryGetValue(prefabID, out AttributeCollection value))
			{
				return value;
			}
			value = new AttributeCollection();
			prefabs.Add(prefabID, value);
			return value;
		}

		public T Find<T>(uint prefabID) where T : PrefabAttribute
		{
			T[] array = Find(prefabID).Find<T>();
			if (array.Length == 0)
			{
				return (T)null;
			}
			return (T)array[0];
		}

		public T[] FindAll<T>(uint prefabID) where T : PrefabAttribute
		{
			return Find(prefabID).Find<T>();
		}

		public T[] GetAll<T>() where T : PrefabAttribute
		{
			return all.Find<T>();
		}

		public void Add(uint prefabID, PrefabAttribute attribute)
		{
			AttributeCollection attributeCollection = Find(prefabID);
			attributeCollection.Add(attribute);
			all.Add(attribute);
		}
	}

	[NonSerialized]
	public Vector3 worldPosition;

	[NonSerialized]
	public Quaternion worldRotation;

	[NonSerialized]
	public Vector3 localPosition;

	[NonSerialized]
	public Quaternion localRotation;

	[NonSerialized]
	public string fullName;

	[NonSerialized]
	public string hierachyName;

	[NonSerialized]
	public uint prefabID;

	public static Library client = new Library();

	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		fullName = name;
		hierachyName = base.transform.GetRecursiveName(string.Empty);
		prefabID = StringPool.Get(name);
		worldPosition = base.transform.position;
		worldRotation = base.transform.rotation;
		localPosition = base.transform.localPosition;
		localRotation = base.transform.localRotation;
		AttributeSetup(rootObj, name, serverside, clientside);
		if (clientside)
		{
			client.Add(prefabID, this);
		}
		preProcess.RemoveComponent(this);
		preProcess.NominateForDeletion(base.gameObject);
	}

	protected virtual void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside)
	{
	}

	protected abstract Type GetIndexedType();

	public override bool Equals(object o)
	{
		if (!(o is PrefabAttribute))
		{
			return false;
		}
		return ComparePrefabAttribute(this, (PrefabAttribute)o);
	}

	public override int GetHashCode()
	{
		return hierachyName.GetHashCode();
	}

	internal static bool ComparePrefabAttribute(PrefabAttribute x, PrefabAttribute y)
	{
		bool flag = object.ReferenceEquals(x, null);
		bool flag2 = object.ReferenceEquals(y, null);
		if (flag && flag2)
		{
			return true;
		}
		if (flag || flag2)
		{
			return false;
		}
		return x.GetInstanceID() == y.GetInstanceID();
	}

	public static bool operator ==(PrefabAttribute x, PrefabAttribute y)
	{
		return ComparePrefabAttribute(x, y);
	}

	public static bool operator !=(PrefabAttribute x, PrefabAttribute y)
	{
		return !ComparePrefabAttribute(x, y);
	}

	public static implicit operator bool(PrefabAttribute exists)
	{
		return exists != null;
	}
}
