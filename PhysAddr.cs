// DecompilerFi decompiler from Assembly-CSharp.dll class: PhysAddr
using System.Runtime.InteropServices;

namespace PVT
{
	[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 2)]
	public struct PhysAddr
	{
		public ushort physicalAddress;

		public int x => (physicalAddress & 0xFC00) >> 10;

		public int y => (physicalAddress & 0x3F0) >> 4;

		public int mip => physicalAddress & 0xF;

		public PhysAddr(ushort addr)
		{
			physicalAddress = addr;
		}

		public static ushort Pack(int x, int y, int mip)
		{
			return (ushort)(((x & 0x3F) << 10) | ((y & 0x3F) << 4) | (mip & 0xF));
		}

		public void Set(int x, int y, int mip)
		{
			physicalAddress = Pack(x, y, mip);
		}

		public override string ToString()
		{
			return "(x: " + x + ", y: " + y + ", mip: " + mip + ")";
		}
	}
}
