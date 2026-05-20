// DecompilerFi decompiler from Assembly-CSharp.dll class: Page
using System.Runtime.InteropServices;

namespace PVT
{
	[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 8)]
	public struct Page
	{
		public uint virtualAddress;

		public PhysAddr physicalAddress;

		public ushort requestCount;

		public ushort x
		{
			get
			{
				return (ushort)(virtualAddress & 0xFFF);
			}
			set
			{
				virtualAddress = (uint)(((int)virtualAddress & -4096) | (value & 0xFFF));
			}
		}

		public ushort y
		{
			get
			{
				return (ushort)((virtualAddress >> 12) & 0xFFF);
			}
			set
			{
				virtualAddress = (uint)(((int)virtualAddress & -16773121) | ((value & 0xFFF) << 12));
			}
		}

		public byte mip
		{
			get
			{
				return (byte)((virtualAddress >> 24) & 0xF);
			}
			set
			{
				virtualAddress = (uint)(((int)virtualAddress & -251658241) | ((value & 0xF) << 24));
			}
		}

		public byte asset
		{
			get
			{
				return (byte)((virtualAddress >> 28) & 0xF);
			}
			set
			{
				virtualAddress = (uint)((int)(virtualAddress & 0xFFFFFFF) | ((value & 0xF) << 28));
			}
		}

		public override int GetHashCode()
		{
			return (int)virtualAddress;
		}

		public override bool Equals(object obj)
		{
			Page page = (Page)obj;
			return virtualAddress == page.virtualAddress;
		}

		public override string ToString()
		{
			return "( Page: " + x + "_" + y + "_" + mip + " [" + asset + "] / (x: " + physicalAddress.x + ", y: " + physicalAddress.y + ") / " + GetHashCode() + " )";
		}
	}
}
