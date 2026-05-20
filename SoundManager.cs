// DecompilerFi decompiler from Assembly-CSharp.dll class: SoundManager
using UnityEngine;

public class SoundManager
{
	public static Sound PlayOneshot(SoundDefinition def, GameObject targetParent = null, bool firstPerson = false)
	{
		Sound sound = CreateSound(def, targetParent, firstPerson);
		sound.Play();
		sound.RecycleAfterPlaying();
		return sound;
	}

	public static Sound CreateSound(SoundDefinition def, GameObject targetParent = null, bool firstPerson = false)
	{
		if (def == null)
		{
			UnityEngine.Debug.LogError("Attempted to create Sound from null SoundDefinition. targetParent: " + targetParent);
		}
		if (def.soundTemplate == null)
		{
			UnityEngine.Debug.LogError("SoundDefinition " + def + " has null sound template!");
		}
		GameObject soundObject = GetSoundObject(def);
		SoundVoiceLimiter source = null;
		if (targetParent != null)
		{
			soundObject.transform.position = targetParent.transform.position;
			soundObject.transform.rotation = targetParent.transform.rotation;
			soundObject.transform.parent = targetParent.transform;
			source = targetParent.GetComponentInParent<SoundVoiceLimiter>();
		}
		Sound component = soundObject.GetComponent<Sound>();
		component.definition = def;
		component.Init(source);
		SoundRandomizer.Randomize(component);
		if (firstPerson)
		{
			component.MakeFirstPerson();
		}
		else
		{
			component.MakeThirdPerson();
		}
		return component;
	}

	private static GameObject GetSoundObject(SoundDefinition soundDef)
	{
		return Object.Instantiate(soundDef.soundTemplate);
	}

	public static void RecycleSound(Sound sound)
	{
		UnityEngine.Object.Destroy(sound.gameObject);
	}
}
