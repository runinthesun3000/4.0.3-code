using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000286 RID: 646
public class OpenXManager : MonoBehaviour
{
	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06001326 RID: 4902 RVA: 0x0005AA2C File Offset: 0x00058C2C
	// (set) Token: 0x06001327 RID: 4903 RVA: 0x0005AA34 File Offset: 0x00058C34
	public static OpenXManager Instance { get; private set; }

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x06001328 RID: 4904 RVA: 0x0005AA3C File Offset: 0x00058C3C
	// (set) Token: 0x06001329 RID: 4905 RVA: 0x0005AA44 File Offset: 0x00058C44
	public bool AdReady { get; private set; }

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x0600132A RID: 4906 RVA: 0x0005AA50 File Offset: 0x00058C50
	// (set) Token: 0x0600132B RID: 4907 RVA: 0x0005AA58 File Offset: 0x00058C58
	public int UserLevel { get; set; }

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x0600132C RID: 4908 RVA: 0x0005AA64 File Offset: 0x00058C64
	// (set) Token: 0x0600132D RID: 4909 RVA: 0x0005AA6C File Offset: 0x00058C6C
	public bool TutorialComplete { get; set; }

	// Token: 0x0600132E RID: 4910 RVA: 0x0005AA78 File Offset: 0x00058C78
	public void Awake()
	{
		OpenXManager.Instance = this;
		this.Init();
		OXAndroid.onInterstitialAdDidLoad += this.OnAdReady;
		OXAndroid.onInterstitialAdFailedToLoad += this.OnAdFailedToLoad;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x0005AAB4 File Offset: 0x00058CB4
	private void Init()
	{
		this.UserLevel = 0;
		this.TutorialComplete = false;
		this._pluginObj = new GameObject("OpenXPlugin", new Type[] { typeof(OXAndroid) });
		global::UnityEngine.Object.DontDestroyOnLoad(this._pluginObj);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x0005AB00 File Offset: 0x00058D00
	private void OnAdReady()
	{
		global::EB.Debug.LogWarning("OnAdReady", new object[0]);
		this.AdReady = true;
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x0005AB1C File Offset: 0x00058D1C
	private void OnAdFailedToLoad()
	{
		global::EB.Debug.LogWarning("OnAdFailedToLoad", new object[0]);
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x0005AB30 File Offset: 0x00058D30
	public void CreateInterstitial(string domain, string puid, string luid, float dimAmount, ClosePosition closePosition)
	{
		this.AdReady = false;
		User localUser = Hub.Instance.LoginManager.LocalUser;
		this.DebugPrintParameters(domain, puid, luid, dimAmount, closePosition, localUser);
		string text = "126";
		OXAndroid.createInterstitial(domain, puid, luid, dimAmount, closePosition);
		if (localUser != null)
		{
			OXAndroid.setCustomParameter("naid", localUser.Naid);
			OXAndroid.setCustomParameter("kfid", localUser.Id.ToString());
			OXAndroid.setCustomParameter("gameid", text);
			OXAndroid.setCustomParameter("install", this.DaysSinceTime(localUser.CohortDate));
			OXAndroid.setCustomParameter("lastpayment", this.DaysSinceTime(localUser.RevenueDate));
			OXAndroid.setCustomParameter("ttlspd", localUser.Revenue.ToString());
			OXAndroid.setCustomParameter("userlevel", this.UserLevel.ToString());
			OXAndroid.setCustomParameter("tutorial", this.TutorialComplete.ToString());
		}
		OXAndroid.loadInterstitial();
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x0005AC24 File Offset: 0x00058E24
	private void DebugPrintParameters(string domain, string puid, string luid, float dimAmount, ClosePosition closePosition, User localUser)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "[OpenX]: domain = ", domain, ", puid = ", puid, ", luid = ", luid, ", dimAmount = ", dimAmount, " closePosition = ", closePosition }), new object[0]);
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"[OpenX]: naid = ",
			localUser.Naid,
			", kfid = ",
			localUser.Id.ToString(),
			", install = ",
			this.DaysSinceTime(localUser.CohortDate),
			", lastpayment = ",
			this.DaysSinceTime(localUser.RevenueDate),
			", ttlspd = ",
			localUser.Revenue,
			", userlevel = ",
			this.UserLevel,
			", tutorial = ",
			this.TutorialComplete
		}), new object[0]);
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x0005AD4C File Offset: 0x00058F4C
	private string DaysSinceTime(int time)
	{
		int now = global::EB.Time.Now;
		int num = now - time;
		return (time != 0) ? (num / 86400).ToString() : "999999999";
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x0005AD84 File Offset: 0x00058F84
	public void ShowInterstitial()
	{
		if (this.AdReady)
		{
			OXAndroid.showInterstitial();
		}
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x0005AD98 File Offset: 0x00058F98
	private void OnDestroy()
	{
		OXAndroid.onInterstitialAdDidLoad -= this.OnAdReady;
		OXAndroid.onInterstitialAdFailedToLoad -= this.OnAdFailedToLoad;
	}

	// Token: 0x04000C52 RID: 3154
	private GameObject _pluginObj;
}
