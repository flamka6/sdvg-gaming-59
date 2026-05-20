// DecompilerFi decompiler from Assembly-CSharp.dll class: RenderBenchmark
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class RenderBenchmark : MonoBehaviour
{
	public Text outputText;

	private Camera currentTestCamera;

	private int currentTestCamera_Mask;

	public void StartTest()
	{
		StopAllCoroutines();
		OnDisable();
		StartCoroutine(RunTest());
	}

	public void OnDisable()
	{
		if ((bool)currentTestCamera)
		{
			currentTestCamera.enabled = true;
			currentTestCamera.cullingMask = currentTestCamera_Mask;
			Terrain.activeTerrain.drawHeightmap = true;
			Terrain.activeTerrain.drawTreesAndFoliage = true;
			SingletonComponent<MainCamera>.Instance.CullDistanceMultiply(1f);
		}
	}

	public IEnumerator RunTest()
	{
		currentTestCamera = MainCamera.mainCamera;
		currentTestCamera_Mask = MainCamera.mainCamera.cullingMask;
		outputText.text = string.Empty;
		yield return StartCoroutine(RunTest("Normal"));
		Clean();
		if ((bool)Terrain.activeTerrain)
		{
			Terrain.activeTerrain.drawHeightmap = false;
			yield return StartCoroutine(RunTest("No Terrain"));
			Terrain.activeTerrain.drawHeightmap = true;
		}
		Clean();
		if ((bool)Terrain.activeTerrain)
		{
			Terrain.activeTerrain.drawTreesAndFoliage = false;
			yield return StartCoroutine(RunTest("No Terrain Trees"));
			Terrain.activeTerrain.drawTreesAndFoliage = true;
		}
		Clean();
		if ((bool)Terrain.activeTerrain)
		{
			SingletonComponent<MainCamera>.Instance.CullDistanceMultiply(0.5f);
			yield return StartCoroutine(RunTest("Layer Cull 0.5"));
			SingletonComponent<MainCamera>.Instance.CullDistanceMultiply(1f);
		}
		Clean();
		if ((bool)Terrain.activeTerrain)
		{
			MainCamera.mainCamera.layerCullSpherical = false;
			yield return StartCoroutine(RunTest("layerCullSpherical"));
			MainCamera.mainCamera.layerCullSpherical = true;
		}
		Clean();
		if ((bool)Terrain.activeTerrain)
		{
			SingletonComponent<MainCamera>.Instance.CullDistanceMultiply(0.1f);
			yield return StartCoroutine(RunTest("Layer Cull 0.1"));
			SingletonComponent<MainCamera>.Instance.CullDistanceMultiply(1f);
		}
		Clean();
		int mask = MainCamera.mainCamera.cullingMask;
		for (int i = 0; i < 32; i++)
		{
			string layerName = LayerMask.LayerToName(i);
			int layerMask = LayerMask.GetMask(layerName);
			if (!string.IsNullOrEmpty(layerName) && (mask & layerMask) != 0)
			{
				MainCamera.mainCamera.cullingMask = layerMask;
				yield return StartCoroutine(RunTest("\"" + layerName + "\""));
				Clean();
			}
		}
		MainCamera.mainCamera.cullingMask = mask;
		currentTestCamera = null;
	}

	private IEnumerator RunTest(string name)
	{
		yield return null;
		Clean();
		Stopwatch sw = Stopwatch.StartNew();
		sw.Stop();
		sw.Reset();
		for (int i = 0; i < 32; i++)
		{
			yield return null;
			sw.Start();
			MainCamera.mainCamera.Render();
			sw.Stop();
		}
		Text text = outputText;
		string text2 = text.text;
		text.text = text2 + name + ": " + (sw.Elapsed.TotalMilliseconds / 32.0).ToString("0.00").PadLeft(8) + "\n";
		Clean();
		yield return null;
	}

	private void Clean()
	{
		MainCamera.mainCamera.Render();
	}
}
