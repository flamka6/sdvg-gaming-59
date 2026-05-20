// DecompilerFi decompiler from Assembly-CSharp.dll class: Network.Write
using System.Text;
using UnityEngine;

namespace Network
{
	public abstract class Write
	{
		public abstract bool Start();

		public abstract void Send(SendInfo info);

		public abstract void PacketID(Message.Type val);

		public abstract void UInt8(byte val);

		public abstract void UInt16(ushort val);

		public abstract void UInt32(uint val);

		public abstract void UInt64(ulong val);

		public abstract void Int8(sbyte val);

		public abstract void Int16(short val);

		public abstract void Int32(int val);

		public abstract void Int64(long val);

		public abstract void Bool(bool val);

		public abstract void Float(float val);

		public abstract void Double(double val);

		public abstract void Bytes(byte[] val);

		public void Objects(params object[] obj)
		{
			for (int i = 0; i < obj.Length; i++)
			{
				WriteObject(obj[i]);
			}
		}

		public void String(string val)
		{
			if (string.IsNullOrEmpty(val))
			{
				BytesWithSize(null);
				return;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(val);
			BytesWithSize(bytes);
		}

		public void WriteObject(object obj)
		{
			if (obj is Vector3)
			{
				Vector3((Vector3)obj);
			}
			else if (obj is Ray)
			{
				Ray((Ray)obj);
			}
			else if (obj is float)
			{
				Float((float)obj);
			}
			else if (obj is short)
			{
				Int16((short)obj);
			}
			else if (obj is ushort)
			{
				UInt16((ushort)obj);
			}
			else if (obj is int)
			{
				Int32((int)obj);
			}
			else if (obj is uint)
			{
				UInt32((uint)obj);
			}
			else if (obj is byte[])
			{
				BytesWithSize((byte[])obj);
			}
			else if (obj is long)
			{
				Int64((long)obj);
			}
			else if (obj is ulong)
			{
				UInt64((ulong)obj);
			}
			else if (obj is string)
			{
				String((string)obj);
			}
			else if (obj is sbyte)
			{
				Int8((sbyte)obj);
			}
			else if (obj is byte)
			{
				UInt8((byte)obj);
			}
			else if (obj is bool)
			{
				Bool((bool)obj);
			}
			else
			{
				UnityEngine.Debug.LogError("NetworkData.Write - no handler to write " + obj + " -> " + obj.GetType());
			}
		}

		public void Vector3(Vector3 obj)
		{
			Float(obj.x);
			Float(obj.y);
			Float(obj.z);
		}

		public void Ray(Ray obj)
		{
			Vector3(obj.origin);
			Vector3(obj.direction);
		}

		public void EntityID(uint id)
		{
			UInt32(id);
		}

		public void GroupID(uint id)
		{
			UInt32(id);
		}

		public void BytesWithSize(byte[] val)
		{
			if (val == null || val.Length == 0)
			{
				UInt32(0u);
				Bytes(val);
			}
			else if ((uint)val.Length > uint.MaxValue)
			{
				UnityEngine.Debug.LogError("BytesWithSize: Too big " + val.Length);
			}
			else
			{
				UInt32((uint)val.Length);
				Bytes(val);
			}
		}
	}
}
