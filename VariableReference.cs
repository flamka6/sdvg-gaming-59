// DecompilerFi decompiler from Assembly-CSharp.dll class: VariableReference
using System;
using System.Reflection;
using UnityEngine;

[Serializable]
public class VariableReference
{
	public UnityEngine.Object targetObject;

	public Component targetComponent;

	public string variablePath;

	internal object variableObject;

	internal string[] pathParts;

	internal MemberInfo memberInfo
	{
		get
		{
			if (targetComponent == null)
			{
				return null;
			}
			if (pathParts == null)
			{
				pathParts = variablePath.Split('.');
			}
			Type type = targetComponent.GetType();
			variableObject = targetComponent;
			for (int i = 0; i < pathParts.Length; i++)
			{
				if (variableObject == null)
				{
					return null;
				}
				if (i < pathParts.Length - 1)
				{
					FieldInfo field = type.GetField(pathParts[i], BindingFlags.Instance | BindingFlags.Public);
					if (field != null)
					{
						type = field.FieldType;
						variableObject = field.GetValue(variableObject);
						continue;
					}
					PropertyInfo property = type.GetProperty(pathParts[i], BindingFlags.Instance | BindingFlags.Public);
					if (property != null)
					{
						type = property.PropertyType;
						variableObject = property.GetGetMethod().Invoke(variableObject, null);
						continue;
					}
				}
				FieldInfo field2 = type.GetField(pathParts[i], BindingFlags.Instance | BindingFlags.Public);
				if (field2 != null)
				{
					return field2;
				}
				PropertyInfo property2 = type.GetProperty(pathParts[i], BindingFlags.Instance | BindingFlags.Public);
				if (property2 != null)
				{
					return property2;
				}
			}
			return null;
		}
	}

	public bool isValid => memberInfo != null;

	public string stringValue
	{
		get
		{
			if (targetComponent == null)
			{
				return "UNSET";
			}
			object value = GetValue();
			if (value == null)
			{
				return "NULL";
			}
			if (value is string)
			{
				return value as string;
			}
			return value.ToString();
		}
	}

	public float floatValue
	{
		get
		{
			if (targetComponent == null)
			{
				return 0f;
			}
			object value = GetValue();
			if (value == null)
			{
				return 0f;
			}
			return (float)value;
		}
	}

	public object GetValue()
	{
		MemberInfo memberInfo = this.memberInfo;
		object result = null;
		if (variableObject != null && memberInfo != null)
		{
			if (memberInfo is FieldInfo)
			{
				result = (memberInfo as FieldInfo).GetValue(variableObject);
			}
			if (memberInfo is PropertyInfo)
			{
				result = (memberInfo as PropertyInfo).GetGetMethod().Invoke(variableObject, null);
			}
		}
		return result;
	}

	public T GetValue<T>()
	{
		object value = GetValue();
		if (value == null)
		{
			return default(T);
		}
		return (T)value;
	}
}
