// DecompilerFi decompiler from Assembly-CSharp.dll class: CrashReporter
using Ionic.Zip;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class CrashReporter : MonoBehaviour
{
	public static string reportURL = "http://gameapi.facepunchstudios.com/api/crash/report/";

	private void Start()
	{
		StartCoroutine(ReportCrashes());
	}

	public static IEnumerator ReportCrashes()
	{
		SingletonComponent<Bootstrap>.Instance.messageString = "Scanning for crashes";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		IEnumerable<DirectoryInfo> crashFolders = from x in Directory.GetDirectories(Application.dataPath + "/../")
			where File.Exists(x + "/error.log") && !File.Exists(x + "/reported.zip")
			select new DirectoryInfo(x);
		int numReports = 0;
		foreach (DirectoryInfo folder in crashFolders)
		{
			if (File.Exists(folder.FullName + "/reported.zip"))
			{
				File.Delete(folder.FullName + "/reported.zip");
			}
			if (File.Exists(folder.FullName + "/error.log"))
			{
				string[] errorlog = File.ReadAllLines(folder.FullName + "/error.log");
				SingletonComponent<Bootstrap>.Instance.messageString = "Compressing Crash Report: " + folder.Name;
				yield return new WaitForEndOfFrame();
				string systemInfo3 = "rust\r\n" + folder.CreationTime + "\r\n" + folder.Name + "\r\n";
				systemInfo3 += SystemInfoGeneralText.currentInfo;
				systemInfo3 += "\r\n\r\n";
				using (ZipFile zipFile = new ZipFile())
				{
					zipFile.AddEntry("info.txt", systemInfo3);
					zipFile.AddDirectory(folder.FullName, string.Empty);
					zipFile.Save(folder.FullName + "/reported.zip");
				}
				byte[] bytes = File.ReadAllBytes(folder.FullName + "/reported.zip");
				Dictionary<string, string> headers = new Dictionary<string, string>
				{
					{
						"gameType",
						"client"
					},
					{
						"year",
						folder.CreationTime.Year.ToString()
					},
					{
						"month",
						folder.CreationTime.Month.ToString()
					},
					{
						"day",
						folder.CreationTime.Day.ToString()
					},
					{
						"player",
						errorlog[0]
					}
				};
				SingletonComponent<Bootstrap>.Instance.messageString = "Uploading Crash Report: " + folder.Name;
				yield return new WWW(reportURL, bytes, headers);
				int num;
				numReports = (num = numReports + 1);
				if (num > 10)
				{
					break;
				}
			}
		}
		SingletonComponent<Bootstrap>.Instance.messageString = "Finished Crash Reporting";
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
	}
}
