using System;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class ChartBoostAndroid
{
	// Token: 0x06000269 RID: 617 RVA: 0x0000D3B0 File Offset: 0x0000B5B0
	static ChartBoostAndroid()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.chartboost.ChartBoostPlugin"))
		{
			ChartBoostAndroid._plugin = androidJavaClass.CallStatic<AndroidJavaObject>("instance", new object[0]);
		}
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000D41C File Offset: 0x0000B61C
	public static void onStart()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onStart", new object[0]);
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000D44C File Offset: 0x0000B64C
	public static void onDestroy()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onDestroy", new object[0]);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000D47C File Offset: 0x0000B67C
	public static void onStop()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onStop", new object[0]);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000D4AC File Offset: 0x0000B6AC
	public static void onBackPressed()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("onBackPressed", new object[0]);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000D4DC File Offset: 0x0000B6DC
	public static void init(string appId, string appSignature)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("init", new object[] { appId, appSignature });
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000D514 File Offset: 0x0000B714
	public static void cacheInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		ChartBoostAndroid._plugin.Call("cacheInterstitial", new object[] { location });
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000D54C File Offset: 0x0000B74C
	public static bool hasCachedInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		return ChartBoostAndroid._plugin.Call<bool>("hasCachedInterstitial", new object[] { location });
	}

	// Token: 0x06000271 RID: 625 RVA: 0x0000D590 File Offset: 0x0000B790
	public static void showInterstitial(string location)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		if (location == null)
		{
			location = string.Empty;
		}
		ChartBoostAndroid._plugin.Call("showInterstitial", new object[] { location });
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
	public static void cacheMoreApps()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("cacheMoreApps", new object[0]);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
	public static bool hasCachedMoreApps()
	{
		return Application.platform == RuntimePlatform.Android && ChartBoostAndroid._plugin.Call<bool>("hasCachedMoreApps", new object[0]);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0000D620 File Offset: 0x0000B820
	public static void showMoreApps()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		ChartBoostAndroid._plugin.Call("showMoreApps", new object[0]);
	}

	// Token: 0x0400019A RID: 410
	private static AndroidJavaObject _plugin;
}
