// DecompilerFi decompiler from Assembly-CSharp.dll class: Facepunch.Utility.Reflection
using System;
using System.Reflection;

namespace Facepunch.Utility
{
	public class Reflection
	{
		public static bool HasAttribute(MemberInfo method, Type attribute)
		{
			object[] customAttributes = method.GetCustomAttributes(attribute, inherit: true);
			return customAttributes.Length > 0;
		}
	}
}
