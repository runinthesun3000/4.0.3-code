using System;
using EB;
using UnityEngine;

// Token: 0x02000283 RID: 643
public class OpenXAdsPlugin : MonoBehaviour
{
	// Token: 0x060012F1 RID: 4849 RVA: 0x0005A62C File Offset: 0x0005882C
	// Note: this type is marked as 'beforefieldinit'.
	static OpenXAdsPlugin()
	{
		OpenXAdsPlugin.AdLoaded = delegate
		{
		};
		OpenXAdsPlugin.AdFailedToLoad = delegate
		{
		};
		OpenXAdsPlugin.AdLeavingApplication = delegate
		{
		};
		OpenXAdsPlugin.AdEnteringFullscreen = delegate
		{
		};
		OpenXAdsPlugin.AdEnteredFullscreen = delegate
		{
		};
		OpenXAdsPlugin.AdLeftFullscreen = delegate
		{
		};
	}

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x060012F2 RID: 4850 RVA: 0x0005A708 File Offset: 0x00058908
	// (remove) Token: 0x060012F3 RID: 4851 RVA: 0x0005A720 File Offset: 0x00058920
	public static event global::System.Action AdLoaded;

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x060012F4 RID: 4852 RVA: 0x0005A738 File Offset: 0x00058938
	// (remove) Token: 0x060012F5 RID: 4853 RVA: 0x0005A750 File Offset: 0x00058950
	public static event global::System.Action AdFailedToLoad;

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x060012F6 RID: 4854 RVA: 0x0005A768 File Offset: 0x00058968
	// (remove) Token: 0x060012F7 RID: 4855 RVA: 0x0005A780 File Offset: 0x00058980
	public static event global::System.Action AdLeavingApplication;

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x060012F8 RID: 4856 RVA: 0x0005A798 File Offset: 0x00058998
	// (remove) Token: 0x060012F9 RID: 4857 RVA: 0x0005A7B0 File Offset: 0x000589B0
	public static event global::System.Action AdEnteringFullscreen;

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x060012FA RID: 4858 RVA: 0x0005A7C8 File Offset: 0x000589C8
	// (remove) Token: 0x060012FB RID: 4859 RVA: 0x0005A7E0 File Offset: 0x000589E0
	public static event global::System.Action AdEnteredFullscreen;

	// Token: 0x14000036 RID: 54
	// (add) Token: 0x060012FC RID: 4860 RVA: 0x0005A7F8 File Offset: 0x000589F8
	// (remove) Token: 0x060012FD RID: 4861 RVA: 0x0005A810 File Offset: 0x00058A10
	public static event global::System.Action AdLeftFullscreen;

	// Token: 0x060012FE RID: 4862 RVA: 0x0005A828 File Offset: 0x00058A28
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		OpenXAdsPlugin.SetCallbackHandlerName(base.gameObject.name);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x0005A864 File Offset: 0x00058A64
	public static void CreateBanner(string domain, string adUnit, OpenXAdsPlugin.BannerPosition position, float interval = -1f, bool autorefresh = true)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.CreateBanner(domain, adUnit, (uint)position, interval, autorefresh);
		}
	}

	// Token: 0x06001300 RID: 4864 RVA: 0x0005A87C File Offset: 0x00058A7C
	public static void ShowBanner()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.ShowBanner();
		}
	}

	// Token: 0x06001301 RID: 4865 RVA: 0x0005A890 File Offset: 0x00058A90
	public static void HideBanner()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.HideBanner();
		}
	}

	// Token: 0x06001302 RID: 4866 RVA: 0x0005A8A4 File Offset: 0x00058AA4
	public static void CreateInterstitial(string domain, string adUnit)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.CreateInterstitial(domain, adUnit);
		}
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x0005A8B8 File Offset: 0x00058AB8
	public static void ShowInterstitial()
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.ShowInterstitial();
		}
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x0005A8CC File Offset: 0x00058ACC
	public static void SetCallbackHandlerName(string name)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.SetCallbackHandlerName(name);
		}
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x0005A8E0 File Offset: 0x00058AE0
	public static void AddInterstitialCustomParameter(string key, string value)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.AddInterstitialCustomParameter(key, value);
		}
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x0005A8F4 File Offset: 0x00058AF4
	public static void AddBannerCustomParameter(string key, string value)
	{
		if (Application.platform != RuntimePlatform.OSXEditor)
		{
			OpenXAdsPluginIOS.AddBannerCustomParameter(key, value);
		}
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x0005A908 File Offset: 0x00058B08
	public void AdDidLoad(string message)
	{
		global::EB.Debug.Log("AdDidLoad", new object[0]);
		OpenXAdsPlugin.AdLoaded();
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x0005A924 File Offset: 0x00058B24
	public void AdDidFailToLoad(string message)
	{
		global::EB.Debug.Log("AdDidFailToLoad", new object[0]);
		OpenXAdsPlugin.AdFailedToLoad();
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x0005A940 File Offset: 0x00058B40
	public void AdWillLeaveApplication(string message)
	{
		global::EB.Debug.Log("AdWillLeaveApplication", new object[0]);
		OpenXAdsPlugin.AdLeavingApplication();
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x0005A95C File Offset: 0x00058B5C
	public void AdWillEnterFullscreen(string message)
	{
		global::EB.Debug.Log("AdWillEnterFullscreen", new object[0]);
		OpenXAdsPlugin.AdEnteringFullscreen();
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x0005A978 File Offset: 0x00058B78
	public void AdDidEnterFullscreen(string message)
	{
		global::EB.Debug.Log("AdDidEnterFullscreen", new object[0]);
		OpenXAdsPlugin.AdEnteredFullscreen();
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x0005A994 File Offset: 0x00058B94
	public void AdDidLeaveFullscreen(string message)
	{
		global::EB.Debug.Log("AdDidLeaveFullscreen", new object[0]);
		OpenXAdsPlugin.AdLeftFullscreen();
	}

	// Token: 0x02000284 RID: 644
	public enum BannerPosition
	{
		// Token: 0x04000C50 RID: 3152
		Top,
		// Token: 0x04000C51 RID: 3153
		Bottom
	}
}
