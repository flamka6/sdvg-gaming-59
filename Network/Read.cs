// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Read
using System.Text;
using UnityEngine;

namespace Network
{
	public abstract class Read
	{
		public abstract int length
		{
			get;
		}

		public abstract int position
		{
			get;
		}

		public abstract int unread
		{
			get;
		}

		public abstract bool Bit();

		public abstract byte UInt8();

		public abstract ushort UInt16();

		public abstract uint UInt32();

		public abstract ulong UInt64();

		public abstract sbyte Int8();

		public abstract short Int16();

		public abstract int Int32();

		public abstract long Int64();

		public abstract float Float();

		public abstract double Double();

		public abstract byte[] Bytes(int length);

		public Vector3 Vector3()
		{
			return new Vector3(Float(), Float(), Float());
		}

		public Ray Ray()
		{
			return new Ray(Vector3(), Vector3());
		}

		public string String()
		{
			byte[] array = BytesWithSize();
			if (array == null)
			{
				return string.Empty;
			}
			return Encoding.UTF8.GetString(array);
		}

		public string StringPooled()
		{
			uint i = UInt32();
			return StringPool.Get(i);
		}

		public uint EntityID()
		{
			return UInt32();
		}

		public uint GroupID()
		{
			return UInt32();
		}

		public byte[] BytesWithSize()
		{
			uint num = UInt32();
			if (num == 0)
			{
				return null;
			}
			return Bytes((int)num);
		}
	}
}
