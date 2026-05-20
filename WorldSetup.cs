// DecompilerFi decompiler from Assembly-CSharp.dll class: WorldSetup
using System.Collections;
using UnityEngine;

public class WorldSetup : SingletonComponent<WorldSetup>
{
	public GameObject terrain;

	private TerrainMeta terrainMeta;

	public uint EditorSeed;

	private void OnValidate()
	{
		if (this.terrain == null)
		{
			Terrain terrain = Object.FindObjectOfType<Terrain>();
			if (terrain != null)
			{
				this.terrain = terrain.gameObject;
			}
		}
	}
	
	[ContextMenu("Init")]
	protected override void Awake()
	{
		base.Awake();
		TerrainGenerator component = terrain.GetComponent<TerrainGenerator>();
		if ((bool)component)
		{
			terrain = component.CreateTerrain();
		}
		terrainMeta = terrain.GetComponent<TerrainMeta>();
		terrainMeta.Init();
		terrainMeta.SetupComponents();
		Vector3 size = TerrainMeta.Size;
		World.Size = (uint)Mathf.RoundToInt(size.x);
	}

	public IEnumerator InitCoroutine()
	{
		if ((bool)SingletonComponent<SpawnHandler>.Instance)
		{
			UnityEngine.Object.Destroy(SingletonComponent<SpawnHandler>.Instance.gameObject);
		}
		ProceduralComponent[] components = GetComponentsInChildren<ProceduralComponent>(includeInactive: true);
		if (components.Length > 0)
		{
			LoadingScreen.Update("PROCEDURAL PRE PASS");
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			for (int j = 0; j < components.Length; j++)
			{
				ProceduralComponent component = components[j];
				if (component is IProceduralPrePass)
				{
					uint seed = (uint)(World.Seed + j);
					LoadingScreen.Update(component.Description.ToUpper());
					yield return new WaitForEndOfFrame();
					yield return new WaitForEndOfFrame();
					Timing timer = Timing.Start(LoadingScreen.Text);
					(component as IProceduralPrePass).PrePass(seed);
					timer.End();
				}
			}
			LoadingScreen.Update("PROCEDURAL FINAL PASS");
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			for (int i = 0; i < components.Length; i++)
			{
				ProceduralComponent component2 = components[i];
				if (component2 is IProceduralFinalPass)
				{
					uint seed2 = (uint)(World.Seed + i);
					LoadingScreen.Update(component2.Description.ToUpper());
					yield return new WaitForEndOfFrame();
					yield return new WaitForEndOfFrame();
					Timing timer2 = Timing.Start(LoadingScreen.Text);
					(component2 as IProceduralFinalPass).FinalPass(seed2);
					timer2.End();
				}
			}
		}
		LoadingScreen.Update("DONE");
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		terrainMeta.BindShaderProperties();
		terrainMeta.PostSetupComponents();
		terrainMeta.CalculateChecksum();
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
