// DecompilerFi decompiler from Assembly-CSharp.dll class: ClientStorage
public class ClientStorage : FileStorage
{
	public override string StorageFilename(uint crc, Type type)
	{
		return global::client.GetCacheFolder(type.ToString()) + "/" + crc.ToString() + "." + type.ToString();
	}
}
