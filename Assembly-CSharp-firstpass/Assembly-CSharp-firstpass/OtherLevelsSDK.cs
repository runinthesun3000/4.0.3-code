using System;
using System.IO;
using UnityEngine;

// Token: 0x02000289 RID: 649
public static class OtherLevelsSDK
{
	// Token: 0x06001349 RID: 4937 RVA: 0x0005B4C8 File Offset: 0x000596C8
	public static void LinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("linkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x0005B52C File Offset: 0x0005972C
	public static void UnlinkDeviceWithTrackingId(string trackingId)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unLinkTrackingId", new object[]
		{
			OtherLevelsSDK.appKey,
			trackingId,
			@static
		});
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x0005B590 File Offset: 0x00059790
	public static void PushPhashForTracking(string phash)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("pushPhashForTracking", new object[] { phash });
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x0005B5D0 File Offset: 0x000597D0
	public static void TrackLastPhashOpen()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("trackLastPhashOpen", new object[0]);
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x0005B60C File Offset: 0x0005980C
	public static void RegisterEvent(string eventType, string eventLabel)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerAppEvent", new object[]
		{
			OtherLevelsSDK.appKey,
			eventType,
			eventLabel,
			@static
		});
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x0005B674 File Offset: 0x00059874
	public static void ClearLocalNotificationsPending()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("clearAllPendingNotification", new object[] { @static });
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x0005B6CC File Offset: 0x000598CC
	public static void ScheduleLocalNotification(string notification, string campaign, double secondsFromNow)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
		int num = androidJavaObject.Call<int>("getIdentifier", new object[]
		{
			"app_icon",
			"drawable",
			@static.Call<string>("getPackageName", new object[0])
		});
		AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.content.Intent", new object[]
		{
			@static,
			@static.Call<AndroidJavaObject>("getClass", new object[0])
		});
		new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long num2 = (long)((int)(secondsFromNow * 1000.0));
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject3 = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject3.Call("scheduleLocalNotification", new object[] { notification, campaign, num2, androidJavaObject2, @static, num });
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x0005B7D8 File Offset: 0x000599D8
	public static void RegisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x0005B824 File Offset: 0x00059A24
	public static void RegisterDeviceEx(string deviceToken, string puid, string channel, string auth, string tags)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerUserAndDeviceToken", new object[] { puid, auth, channel, deviceToken, tags });
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x0005B874 File Offset: 0x00059A74
	public static void UnregisterDevice(string deviceToken, string puid, string channel, string auth)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("unregisterUser", new object[] { puid, auth, channel, deviceToken });
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x0005B8C0 File Offset: 0x00059AC0
	public static void writeStringToFile(string str, string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		streamWriter.WriteLine(str);
		streamWriter.Close();
		fileStream.Close();
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x0005B8F8 File Offset: 0x00059AF8
	public static string readStringFromFile(string filename)
	{
		string text = OtherLevelsSDK.pathForDocumentsFile(filename);
		if (File.Exists(text))
		{
			FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream);
			string text2 = streamReader.ReadLine();
			streamReader.Close();
			fileStream.Close();
			return text2;
		}
		return null;
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x0005B940 File Offset: 0x00059B40
	public static string pathForDocumentsFile(string filename)
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			string text = Application.dataPath.Substring(0, Application.dataPath.Length - 5);
			text = text.Substring(0, text.LastIndexOf('/'));
			return Path.Combine(Path.Combine(text, "Documents"), filename);
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			string text2 = Application.persistentDataPath;
			text2 = text2.Substring(0, text2.LastIndexOf('/'));
			return Path.Combine(text2, filename);
		}
		string text3 = Application.dataPath;
		text3 = text3.Substring(0, text3.LastIndexOf('/'));
		return Path.Combine(text3, filename);
	}

	// Token: 0x04000C66 RID: 3174
	public static string appKey = "DefaultAppKey";

	// Token: 0x04000C67 RID: 3175
	public static string androidToken = string.Empty;
}
