using System;
using EB;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class ChartboostPlugin : MonoBehaviour
{
	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000293 RID: 659 RVA: 0x0000D920 File Offset: 0x0000BB20
	// (set) Token: 0x06000294 RID: 660 RVA: 0x0000D928 File Offset: 0x0000BB28
	public static ChartboostPlugin Instance { get; private set; }

	// Token: 0x06000295 RID: 661 RVA: 0x0000D930 File Offset: 0x0000BB30
	private void Start()
	{
		ChartboostPlugin.Instance = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (!string.IsNullOrEmpty(this.appId) && !string.IsNullOrEmpty(this.appSignature))
		{
			ChartBoostAndroid.init(this.appId.Trim(), this.appSignature.Trim());
			ChartBoostAndroid.onStart();
		}
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000D990 File Offset: 0x0000BB90
	public void CacheInterstitial()
	{
		ChartBoostAndroid.cacheInterstitial(null);
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000D998 File Offset: 0x0000BB98
	public void ShowInterstitial(string location)
	{
		global::EB.Debug.Log("ShowInterstitial: " + location, new object[0]);
		if (!string.IsNullOrEmpty(location))
		{
			ChartBoostAndroid.showInterstitial(location);
		}
		else
		{
			ChartBoostAndroid.showInterstitial(null);
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
	public void ShowMoreApps()
	{
		ChartBoostAndroid.showMoreApps();
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000D9E0 File Offset: 0x0000BBE0
	public void CacheMoreApps()
	{
		ChartBoostAndroid.cacheMoreApps();
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
	private void OnApplicationPause(bool pause)
	{
		if (!pause && this._paused)
		{
			this.Start();
		}
		this._paused = pause;
	}

	// Token: 0x040001A4 RID: 420
	private static AndroidJavaClass _chartboost_wrapper;

	// Token: 0x040001A5 RID: 421
	public string appId = string.Empty;

	// Token: 0x040001A6 RID: 422
	public string appSignature = string.Empty;

	// Token: 0x040001A7 RID: 423
	public bool showInterstitial;

	// Token: 0x040001A8 RID: 424
	private bool _paused;
}
