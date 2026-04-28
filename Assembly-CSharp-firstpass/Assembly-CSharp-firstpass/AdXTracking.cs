using System;
using EB;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class AdXTracking
{
	// Token: 0x06000002 RID: 2 RVA: 0x000020F4 File Offset: 0x000002F4
	public static void reportAppOpen(string clientID, string unused)
	{
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getApplicationContext", new object[0]);
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.AdX.Override.AdXOverride");
			androidJavaClass2.CallStatic("sendInstall", new object[] { androidJavaObject, @static });
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("AdX reportAppOpen error: " + ex.ToString(), new object[0]);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002194 File Offset: 0x00000394
	public static void SendAdXEvent(string clientID, string eventname, string valuestr, string currency)
	{
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getApplicationContext", new object[0]);
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.AdX.Override.AdXOverride");
			androidJavaClass2.CallStatic("sendEvent", new object[] { androidJavaObject, @static, eventname, valuestr, currency });
		}
		catch
		{
		}
	}
}
