// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.Cloud.Analytics.BasePlatformWrapper
using System;
using System.Collections.Generic;

namespace UnityEngine.Cloud.Analytics
{
	internal class BasePlatformWrapper : IPlatformWrapper, IApplication, ISystem, ISystemInfo, IWWWFactory
	{
		private System.Random m_Random;

		public virtual string appVersion => null;

		public virtual string appBundleIdentifier => null;

		public virtual string appInstallMode => null;

		public virtual bool isRootedOrJailbroken => false;

		public virtual string deviceMake => Application.platform.ToString();

		public virtual bool isNetworkReachable => Application.internetReachability != NetworkReachability.NotReachable;

		public virtual bool isWebPlayer => (Application.platform == RuntimePlatform.WebGLPlayer);

		public virtual bool isAndroidPlayer => Application.platform == RuntimePlatform.Android;

		public virtual bool isIPhonePlayer => Application.platform == RuntimePlatform.IPhonePlayer;

		public virtual bool isWebGLPlayer => false;

		public virtual bool isEditor => Application.isEditor;

		public virtual int levelCount => Application.levelCount;

		public virtual int loadedLevel => UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

		public virtual string loadedLevelName => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

		public virtual string persistentDataPath => Application.persistentDataPath;

		public virtual string platformName => Application.platform.ToString();

		public virtual string unityVersion => Application.unityVersion;

		public virtual string deviceModel => SystemInfo.deviceModel;

		public virtual string deviceUniqueIdentifier => SystemInfo.deviceUniqueIdentifier;

		public virtual string operatingSystem => SystemInfo.operatingSystem;

		public virtual string processorType => SystemInfo.processorType;

		public virtual int systemMemorySize => SystemInfo.systemMemorySize;

		internal BasePlatformWrapper()
		{
			m_Random = new System.Random();
		}

		public long GetLongRandom()
		{
			byte[] array = new byte[8];
			m_Random.NextBytes(array);
			return (long)(BitConverter.ToUInt64(array, 0) & long.MaxValue);
		}

		public IWWW newWWW(string url, byte[] body, Dictionary<string, string> headers)
		{
			WWW www = new WWW(url, body, headers);
			return new UnityWWW(www);
		}
	}
}
