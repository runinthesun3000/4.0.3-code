using System;
using System.Runtime.InteropServices;

// Token: 0x02000285 RID: 645
public class OpenXAdsPluginIOS
{
	// Token: 0x06001314 RID: 4884
	[DllImport("__Internal")]
	private static extern void OXMCreateBanner(string domain, string adUnit, uint location);

	// Token: 0x06001315 RID: 4885
	[DllImport("__Internal")]
	private static extern void OXMCreateBannerAdvanced(string domain, string adUnit, uint location, float interval, bool toRefresh);

	// Token: 0x06001316 RID: 4886
	[DllImport("__Internal")]
	private static extern void OXMShowBanner();

	// Token: 0x06001317 RID: 4887
	[DllImport("__Internal")]
	private static extern void OXMHideBanner();

	// Token: 0x06001318 RID: 4888
	[DllImport("__Internal")]
	private static extern void OXMCreateInterstitial(string domain, string adUnit);

	// Token: 0x06001319 RID: 4889
	[DllImport("__Internal")]
	private static extern void OXMShowInterstitial();

	// Token: 0x0600131A RID: 4890
	[DllImport("__Internal")]
	private static extern void OXMSetCallbackHandlerName(string name);

	// Token: 0x0600131B RID: 4891
	[DllImport("__Internal")]
	private static extern void OXMAddInterstitialCustomParameter(string key, string value);

	// Token: 0x0600131C RID: 4892
	[DllImport("__Internal")]
	private static extern void OXMAddBannerCustomParameter(string key, string value);

	// Token: 0x0600131D RID: 4893 RVA: 0x0005A9D0 File Offset: 0x00058BD0
	public static void CreateBanner(string domain, string adUnit, uint location, float interval = -1f, bool autoRefresh = true)
	{
		OpenXAdsPluginIOS.OXMCreateBannerAdvanced(domain, adUnit, location, interval, autoRefresh);
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0005A9E0 File Offset: 0x00058BE0
	public static void ShowBanner()
	{
		OpenXAdsPluginIOS.OXMShowBanner();
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x0005A9E8 File Offset: 0x00058BE8
	public static void HideBanner()
	{
		OpenXAdsPluginIOS.OXMHideBanner();
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x0005A9F0 File Offset: 0x00058BF0
	public static void SetCallbackHandlerName(string name)
	{
		OpenXAdsPluginIOS.OXMSetCallbackHandlerName(name);
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x0005A9F8 File Offset: 0x00058BF8
	public static void CreateInterstitial(string domain, string adUnit)
	{
		OpenXAdsPluginIOS.OXMCreateInterstitial(domain, adUnit);
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0005AA04 File Offset: 0x00058C04
	public static void ShowInterstitial()
	{
		OpenXAdsPluginIOS.OXMShowInterstitial();
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x0005AA0C File Offset: 0x00058C0C
	public static void AddInterstitialCustomParameter(string key, string value)
	{
		OpenXAdsPluginIOS.OXMAddInterstitialCustomParameter(key, value);
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x0005AA18 File Offset: 0x00058C18
	public static void AddBannerCustomParameter(string key, string value)
	{
		OpenXAdsPluginIOS.OXMAddBannerCustomParameter(key, value);
	}
}
