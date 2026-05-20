// DecompilerFi decompiler from Assembly-CSharp.dll class: FileStorage
using Ionic.Crc;
using System;
using System.IO;

public abstract class FileStorage
{
	public enum Type
	{
		png,
		jpg
	}

	public static FileStorage client = new ClientStorage();

	public uint Store(byte[] data, Type type)
	{
		CRC32 cRC = new CRC32();
		cRC.SlurpBlock(data, 0, data.Length);
		cRC.UpdateCRC((byte)type);
		uint crc32Result = (uint)cRC.Crc32Result;
		if (StorageExists(crc32Result, type))
		{
			return crc32Result;
		}
		StoragePut(crc32Result, data, type);
		return crc32Result;
	}

	public void Remove(uint id, Type type)
	{
		if (StorageExists(id, type))
		{
			StorageDelete(id, type);
		}
	}

	public byte[] Get(uint id, Type type)
	{
		if (!StorageExists(id, type))
		{
			return null;
		}
		byte[] array = StorageGet(id, type);
		CRC32 cRC = new CRC32();
		cRC.SlurpBlock(array, 0, array.Length);
		cRC.UpdateCRC((byte)type);
		if (cRC.Crc32Result != (int)id)
		{
			return null;
		}
		return array;
	}

	public bool Exists(uint crc, Type type)
	{
		return StorageExists(crc, type);
	}

	public abstract string StorageFilename(uint crc, Type type);

	private bool StorageExists(uint crc, Type type)
	{
		return File.Exists(StorageFilename(crc, type));
	}

	private void StoragePut(uint crc, byte[] data, Type type)
	{
		File.WriteAllBytes(StorageFilename(crc, type), data);
	}

	private void StorageDelete(uint crc, Type type)
	{
		File.Delete(StorageFilename(crc, type));
	}

	private byte[] StorageGet(uint crc, Type type)
	{
		string path = StorageFilename(crc, type);
		File.SetLastAccessTime(path, DateTime.Now);
		return File.ReadAllBytes(StorageFilename(crc, type));
	}
}
