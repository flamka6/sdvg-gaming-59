// DecompilerFi decompiler from Assembly-CSharp.dll class: Screenshot
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Screenshot : MonoBehaviour
{
	public string[] screenshotPaths = new string[2]
	{
		"C:/MY PROJECT ROOT",
		"E:/SS SVN/Client"
	};

	public int sizeMultiplier = 4;

	private string screenshotPath;

	private int count;

	private void Start()
	{
		UnityEngine.Debug.Log("Trying to find valid Screenshot output path.");
		List<string> list = new List<string>(screenshotPaths);
		list.Add(Application.persistentDataPath);
		screenshotPaths = list.ToArray();
		foreach (string item in list)
		{
			if (item != "C:/MY PROJECT ROOT")
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(item);
				if (directoryInfo.Exists)
				{
					DirectoryInfo directoryInfo2 = new DirectoryInfo(item + "/Screenshots");
					if (!directoryInfo2.Exists)
					{
						directoryInfo2 = directoryInfo.CreateSubdirectory("Screenshots");
					}
					screenshotPath = item + "/Screenshots";
					count = DirCount(directoryInfo2);
					UnityEngine.Debug.Log("Screenshot output path: " + screenshotPath);
					break;
				}
			}
		}
		if (screenshotPath == string.Empty)
		{
			throw new InvalidOperationException("None of the screenshot paths were valid!");
		}
	}

	private void Update()
	{
		if (UnityEngine.Input.GetKeyDown(KeyCode.F12) && screenshotPath != string.Empty)
		{
			SaveScreenshot();
		}
	}

	private void SaveScreenshot()
	{
		UnityEngine.Debug.Log("Saved " + screenshotPath + "/screenshot" + count + ".png");
		count++;
		string filename = screenshotPath + "/Screenshot_" + count + ".png";
		UnityEngine.ScreenCapture.CaptureScreenshot(filename, sizeMultiplier);
	}

	private int DirCount(DirectoryInfo d)
	{
		int num = 0;
		FileInfo[] files = d.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (fileInfo.Extension.Contains("png"))
			{
				num++;
			}
		}
		return num;
	}
}
