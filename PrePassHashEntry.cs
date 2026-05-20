// DecompilerFi decompiler from Assembly-CSharp.dll class: PrePassHashEntry
using System.Runtime.InteropServices;

namespace PVT
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct PrePassHashEntry
	{
		public uint key;

		public ushort count;

		public ushort next;
	}
}
