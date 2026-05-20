// DecompilerFi decompiler from Assembly-CSharp.dll class: MapEntity
using System;

[EntityMenuHost]
public class MapEntity : HeldEntity
{
	[NonSerialized]
	public uint[] fogImages = new uint[1];

	[NonSerialized]
	public uint[] paintImages = new uint[144];

	public override void Load(LoadInfo info)
	{
		base.Load(info);
		if (info.msg.mapEntity != null)
		{
			if (info.msg.mapEntity.fogImages.Count == fogImages.Length)
			{
				fogImages = info.msg.mapEntity.fogImages.ToArray();
			}
			if (info.msg.mapEntity.paintImages.Count == paintImages.Length)
			{
				paintImages = info.msg.mapEntity.paintImages.ToArray();
			}
		}
	}

	public void FogOfWarImageUpdate(int id, uint hash, byte[] data)
	{
		fogImages[id] = hash;
		ServerRPC("ImageUpdate", (byte)0, (byte)id, hash, data);
	}

	public void PaintImageUpdate(int id, uint hash, byte[] data)
	{
		paintImages[id] = hash;
		ServerRPC("ImageUpdate", (byte)1, (byte)id, hash, data);
	}
}
