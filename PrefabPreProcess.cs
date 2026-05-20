// DecompilerFi decompiler from Assembly-CSharp.dll class: PrefabPreProcess
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class PrefabPreProcess : IPrefabProcessor
{
	public static Type[] notInReleaseBuilds = new Type[1]
	{
		typeof(CommentComponent)
	};

	public static Type[] clientsideOnlyTypes = new Type[35]
	{
		typeof(BoneInfoComponent),
		typeof(MeshFilter),
		typeof(Renderer),
		typeof(AudioSource),
		typeof(AudioListener),
		typeof(ParticleSystem),
		typeof(ParticleEmitFromParentObject),
		typeof(Light),
		typeof(LightEx),
		typeof(LODGroup),
		typeof(Animator),
		typeof(AnimationEvents),
		typeof(PlayerVoiceSpeaker),
		typeof(PlayerVoiceRecorder),
		typeof(TreeMesh),
		typeof(LightLOD),
		typeof(ParticleScaler),
		typeof(PostEffectsBase),
		typeof(TOD_ImageEffect),
		typeof(ICullable),
		typeof(AmbienceManager),
		typeof(AmbienceNode),
		typeof(Sound),
		typeof(HideIfOwnerFirstPerson),
		typeof(ViewModel),
		typeof(RotateToCamera),
		typeof(RockMaterial),
		typeof(Tree),
		typeof(Projector),
		typeof(ConstructionRenderer),
		typeof(ConstructionSkin),
		typeof(Gibbable),
		typeof(SoundPlayer),
		typeof(SoundPlayerCull),
		typeof(IClientComponent)
	};

	public static Type[] serversideOnlyTypes = new Type[5]
	{
		typeof(Spawnable),
		typeof(AIObstacle),
		typeof(AISenseRedirect),
		typeof(ResourceDispenser),
		typeof(IServerComponent)
	};

	public bool isClientside;

	public bool isServerside;

	internal Dictionary<string, GameObject> prefabList = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

	private List<Component> destroyList = new List<Component>();

	private List<GameObject> cleanupList = new List<GameObject>();

	public PrefabPreProcess(bool clientside, bool serverside)
	{
		isClientside = clientside;
		isServerside = serverside;
	}

	public GameObject Find(string strPrefab)
	{
		if (prefabList.TryGetValue(strPrefab, out GameObject value))
		{
			if (value == null)
			{
				prefabList.Remove(strPrefab);
				return null;
			}
			return value;
		}
		return null;
	}

	private bool NeedsProcessing(GameObject go)
	{
		if (go.GetComponentsInChildren<IPrefabPreProcess>(includeInactive: true).Length > 0)
		{
			return true;
		}
		return false;
	}

	public void Process(string name, GameObject go)
	{
		if (NeedsProcessing(go))
		{
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			IPrefabPreProcess[] componentsInChildren = go.GetComponentsInChildren<IPrefabPreProcess>(includeInactive: true);
			foreach (IPrefabPreProcess prefabPreProcess in componentsInChildren)
			{
				prefabPreProcess.PreProcess(this, go, name, isServerside, isClientside);
			}
			RunCleanupQueue();
		}
		go.SetActive(value: false);
		prefabList.Add(name, go);
	}

	public void RemoveComponent(Component c)
	{
		if (!(c == null))
		{
			destroyList.Add(c);
		}
	}

	public void NominateForDeletion(GameObject gameObj)
	{
		cleanupList.Add(gameObj);
	}

	private void RunCleanupQueue()
	{
		foreach (Component destroy in destroyList)
		{
			UnityEngine.Object.DestroyImmediate(destroy, allowDestroyingAssets: true);
		}
		destroyList.Clear();
		foreach (GameObject cleanup in cleanupList)
		{
			DoCleanup(cleanup);
		}
		cleanupList.Clear();
	}

	private void DoCleanup(GameObject go)
	{
		if (!(go == null) && (from x in go.GetComponentsInChildren<Component>(includeInactive: true)
			where !(x is Transform)
			select x).Count() <= 0)
		{
			Transform parent = go.transform.parent;
			if (!(parent == null))
			{
				UnityEngine.Object.DestroyImmediate(go, allowDestroyingAssets: true);
				DoCleanup(parent.gameObject);
			}
		}
	}
}
