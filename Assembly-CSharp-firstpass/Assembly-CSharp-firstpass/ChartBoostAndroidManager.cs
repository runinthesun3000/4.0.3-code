using System;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class ChartBoostAndroidManager : MonoBehaviour
{
	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000276 RID: 630 RVA: 0x0000D658 File Offset: 0x0000B858
	// (remove) Token: 0x06000277 RID: 631 RVA: 0x0000D670 File Offset: 0x0000B870
	public static event Action didFailToLoadMoreAppsEvent;

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000278 RID: 632 RVA: 0x0000D688 File Offset: 0x0000B888
	// (remove) Token: 0x06000279 RID: 633 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
	public static event Action<string> didCacheInterstitialEvent;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x0600027A RID: 634 RVA: 0x0000D6B8 File Offset: 0x0000B8B8
	// (remove) Token: 0x0600027B RID: 635 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
	public static event Action didCacheMoreAppsEvent;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x0600027C RID: 636 RVA: 0x0000D6E8 File Offset: 0x0000B8E8
	// (remove) Token: 0x0600027D RID: 637 RVA: 0x0000D700 File Offset: 0x0000B900
	public static event Action<string> didFinishInterstitialEvent;

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x0600027E RID: 638 RVA: 0x0000D718 File Offset: 0x0000B918
	// (remove) Token: 0x0600027F RID: 639 RVA: 0x0000D730 File Offset: 0x0000B930
	public static event Action<string> didFinishMoreAppsEvent;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x06000280 RID: 640 RVA: 0x0000D748 File Offset: 0x0000B948
	// (remove) Token: 0x06000281 RID: 641 RVA: 0x0000D760 File Offset: 0x0000B960
	public static event Action didCloseMoreAppsEvent;

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000282 RID: 642 RVA: 0x0000D778 File Offset: 0x0000B978
	// (remove) Token: 0x06000283 RID: 643 RVA: 0x0000D790 File Offset: 0x0000B990
	public static event Action<string> didFailToLoadInterstitialEvent;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06000284 RID: 644 RVA: 0x0000D7A8 File Offset: 0x0000B9A8
	// (remove) Token: 0x06000285 RID: 645 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
	public static event Action<string> didShowInterstitialEvent;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000286 RID: 646 RVA: 0x0000D7D8 File Offset: 0x0000B9D8
	// (remove) Token: 0x06000287 RID: 647 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
	public static event Action didShowMoreAppsEvent;

	// Token: 0x06000288 RID: 648 RVA: 0x0000D808 File Offset: 0x0000BA08
	private void Awake()
	{
		base.gameObject.name = "ChartBoostAndroidManager";
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x0000D828 File Offset: 0x0000BA28
	public void didFailToLoadMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didFailToLoadMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didFailToLoadMoreAppsEvent();
		}
	}

	// Token: 0x0600028A RID: 650 RVA: 0x0000D840 File Offset: 0x0000BA40
	public void didCacheInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didCacheInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didCacheInterstitialEvent(location);
		}
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0000D858 File Offset: 0x0000BA58
	public void didCacheMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didCacheMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didCacheMoreAppsEvent();
		}
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0000D870 File Offset: 0x0000BA70
	public void didFinishInterstitial(string param)
	{
		if (ChartBoostAndroidManager.didFinishInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didFinishInterstitialEvent(param);
		}
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0000D888 File Offset: 0x0000BA88
	public void didFinishMoreApps(string param)
	{
		if (ChartBoostAndroidManager.didFinishMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didFinishMoreAppsEvent(param);
		}
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
	public void didCloseMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didCloseMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didCloseMoreAppsEvent();
		}
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
	public void didFailToLoadInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didFailToLoadInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didFailToLoadInterstitialEvent(location);
		}
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000D8D0 File Offset: 0x0000BAD0
	public void didShowInterstitial(string location)
	{
		if (ChartBoostAndroidManager.didShowInterstitialEvent != null)
		{
			ChartBoostAndroidManager.didShowInterstitialEvent(location);
		}
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
	public void didShowMoreApps(string empty)
	{
		if (ChartBoostAndroidManager.didShowMoreAppsEvent != null)
		{
			ChartBoostAndroidManager.didShowMoreAppsEvent();
		}
	}
}
