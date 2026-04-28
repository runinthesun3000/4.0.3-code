using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002AF RID: 687
public class OnlineRaceWhileAwayUI : MonoBehaviour
{
	// Token: 0x0600139D RID: 5021 RVA: 0x0007CEC0 File Offset: 0x0007B0C0
	private void Awake()
	{
		this.InitializeOnlineAwayScrollList(this._scrollListItem);
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x0007CED0 File Offset: 0x0007B0D0
	private void Start()
	{
		this.PopulateScreenData();
		Profile.Instance.CacheSoftCurrency("OnlineWAwayCur", this._totalRewardedCurrency);
		Profile.Instance.CacheRespect("OnlineWAwayResp", this._totalRewardedRespect);
		Hashtable hashtable = new Hashtable();
		hashtable["respect"] = this._totalRewardedRespect;
		hashtable["coins"] = this._totalRewardedCurrency;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency + this._totalRewardedCurrency;
		Telemetry.Event("custom/online_while_away", 1, hashtable);
		this.ReportTournamentStats();
		OnlineRaceManager.Instance.SetWhileAwayRewardScreenDisplayed();
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x0007CFA4 File Offset: 0x0007B1A4
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		hashtable["coins"] = this._totalRewardedCurrency;
		hashtable["respect"] = this._totalRewardedRespect;
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x0007CFFC File Offset: 0x0007B1FC
	private void InitializeOnlineAwayScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		this._scrollBar = (global::UnityEngine.Object.Instantiate(Resources.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.Center;
		uianchor.relativeOffset = new Vector2(0f, 0.06f);
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x0007D10C File Offset: 0x0007B30C
	private void PopulateScreenData()
	{
		int num = 0;
		int num2 = 0;
		this._totalRewardedCurrency = 0;
		this._totalRewardedRespect = 0;
		List<OnlineRaceManager.AwayRaceResult> list = OnlineRaceManager.Instance.CalculateAwayWinLoss(Profile.Instance.TotalAwayTimeSinceLastLogout);
		foreach (OnlineRaceManager.AwayRaceResult awayRaceResult in list)
		{
			string text = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				awayRaceResult.CarRecord.carId.ToString(),
				".jpg"
			});
			string text2 = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				awayRaceResult.CarRecord.recipe.hash.ToString(),
				".jpg"
			});
			ScrollListItemOnline scrollListItemOnline = this._scrollBar.AddItemToPanel((float)awayRaceResult.Wins, (float)awayRaceResult.Losses, (float)awayRaceResult.RewardedCurrency, (float)awayRaceResult.RewardedRespect, text, text2, awayRaceResult.CarRecord.recipe.Name, 2f);
			this._scrollItemList.Add(scrollListItemOnline);
			num += awayRaceResult.Wins;
			num2 += awayRaceResult.Losses;
			this._totalRewardedCurrency += awayRaceResult.RewardedCurrency;
			this._totalRewardedRespect += awayRaceResult.RewardedRespect;
		}
		if (this._scrollItemList.Count > 0)
		{
			this._scrollItemList[this._scrollItemList.Count - 1].ToggleSeparator(false);
		}
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageWon").GetComponent<UILabel>().text = Localizer.FormatNumber((float)num, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageLost").GetComponent<UILabel>().text = Localizer.FormatNumber((float)num2, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageCurrency").GetComponent<UILabel>().text = Localizer.FormatNumber((float)this._totalRewardedCurrency, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageRespect").GetComponent<UILabel>().text = Localizer.FormatNumber((float)this._totalRewardedRespect, true);
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x0007D3B0 File Offset: 0x0007B5B0
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			UIGrid componentInChildren = this._scrollBar.GetComponentInChildren<UIGrid>();
			UICenterOnChild componentInChildren2 = this._scrollBar.GetComponentInChildren<UICenterOnChild>();
			componentInChildren2.Recenter();
			componentInChildren.repositionNow = true;
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x0007D3F4 File Offset: 0x0007B5F4
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = Util.GetObjectExactMatch(base.gameObject, "contents");
		UIPanel panel = Util.FindComponent<UIPanel>(contents);
		panel.clipping = UIDrawCall.Clipping.SoftClip;
		panel.clipRange = new Vector4(0f, 0f, 1024f, 0f);
		this._repositionNow = true;
		yield break;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x0007D410 File Offset: 0x0007B610
	private void OnCollect()
	{
		Profile.Instance.GrantAllCachedRewards();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x0007D428 File Offset: 0x0007B628
	private void OnBackClicked()
	{
		this.OnCollect();
	}

	// Token: 0x04001387 RID: 4999
	public GameObject _scrollListItem;

	// Token: 0x04001388 RID: 5000
	private List<ScrollListItemOnline> _scrollItemList = new List<ScrollListItemOnline>();

	// Token: 0x04001389 RID: 5001
	private ScrollListPanel _scrollBar;

	// Token: 0x0400138A RID: 5002
	private bool _repositionNow;

	// Token: 0x0400138B RID: 5003
	private int _totalRewardedCurrency;

	// Token: 0x0400138C RID: 5004
	private int _totalRewardedRespect;
}
