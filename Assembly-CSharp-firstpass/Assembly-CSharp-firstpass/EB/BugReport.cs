using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000051 RID: 81
	public static class BugReport
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000358 RID: 856 RVA: 0x00010A04 File Offset: 0x0000EC04
		// (remove) Token: 0x06000359 RID: 857 RVA: 0x00010A1C File Offset: 0x0000EC1C
		public static event Action OnBugReport;

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00010A34 File Offset: 0x0000EC34
		public static bool DidCrash
		{
			get
			{
				return BugReport._sent;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00010A3C File Offset: 0x0000EC3C
		public static void Init(string url)
		{
			BugReport._url = url.Replace("https://", "http://");
			Application.RegisterLogCallback(new Application.LogCallback(BugReport.LogCallback));
			BugReport.AddData("os", SystemInfo.operatingSystem);
			BugReport.AddData("sl", SystemInfo.graphicsShaderLevel);
			BugReport.AddData("graphics", SystemInfo.graphicsDeviceName);
			BugReport.AddData("unity", Application.unityVersion);
			BugReport.AddData("version", Version.GetVersion());
			BugReport.AddData("changelist", Version.GetChangeList());
			BugReport.AddData("locale", Version.GetLocale());
			BugReport.AddData("device", SystemInfo.deviceModel);
			BugReport.AddData("processor", SystemInfo.processorType);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00010B00 File Offset: 0x0000ED00
		public static void AddData(string key, object value)
		{
			BugReport._data[key] = value;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00010B10 File Offset: 0x0000ED10
		private static IEnumerator SendBugReport()
		{
			Debug.Dump(BugReport._data);
			yield return new WaitForEndOfFrame();
			BugReport.TakeScreenShot();
			try
			{
				if (BugReport.OnBugReport != null)
				{
					BugReport.OnBugReport();
				}
			}
			catch
			{
			}
			if (Application.isEditor)
			{
				yield break;
			}
			string json = JSON.Stringify(BugReport._data);
			byte[] bytes = Encoding.GetBytes(json);
			Hashtable headers = new Hashtable();
			headers["Content-Type"] = "application/json";
			WWW www = new WWW(BugReport._url, bytes, headers);
			yield return www;
			yield break;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00010B24 File Offset: 0x0000ED24
		private static void TakeScreenShot()
		{
			try
			{
				if (Camera.main != null)
				{
					Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.ARGB32, false);
					texture2D.ReadPixels(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), 0, 0);
					texture2D.Apply();
					float num = 360f / (float)Screen.width;
					JPGEncoder jpgencoder = new JPGEncoder(texture2D, 25f, num);
					byte[] bytes = jpgencoder.GetBytes();
					global::UnityEngine.Object.Destroy(texture2D);
					BugReport.AddData("screen", Encoding.ToBase64String(bytes));
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed to create screenshot " + ex);
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00010BEC File Offset: 0x0000EDEC
		private static void LogCallback(string condition, string stackTrace, LogType type)
		{
			if (BugReport._sent)
			{
				return;
			}
			if (type == LogType.Exception)
			{
				BugReport._sent = true;
				BugReport.AddData("type", "exception");
				BugReport.AddData("condition", condition);
				BugReport.AddData("stack", stackTrace);
				Coroutines.Run(BugReport.SendBugReport());
			}
		}

		// Token: 0x040001E6 RID: 486
		private static string _url;

		// Token: 0x040001E7 RID: 487
		private static Hashtable _data = new Hashtable();

		// Token: 0x040001E8 RID: 488
		private static bool _sent;
	}
}
