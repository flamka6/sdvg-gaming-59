// DecompilerFi decompiler from Assembly-CSharp.dll class: LootContainer
public class LootContainer : StorageContainer
{
	public bool destroyOnEmpty = true;

	public LootSpawn lootDefinition;

	public int maxDefinitionsToSpawn;

	public float minSecondsBetweenRefresh = 3600f;

	public float maxSecondsBetweenRefresh = 7200f;

	public bool shouldRefreshContents => minSecondsBetweenRefresh > 0f && maxSecondsBetweenRefresh > 0f;
}
