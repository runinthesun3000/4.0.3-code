using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B0 RID: 688
public class OnlineResultsUI : ResultsUI
{
	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0007D45C File Offset: 0x0007B65C
	// (set) Token: 0x060013A8 RID: 5032 RVA: 0x0007D464 File Offset: 0x0007B664
	public global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> Callback
	{
		get
		{
			return this._callback;
		}
		set
		{
			this._callback = value;
		}
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x0007D470 File Offset: 0x0007B670
	private void Awake()
	{
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._xpLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPVal").GetComponent<UILabel>();
		this._xpExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelXPExtraVal").GetComponent<UILabel>();
		this._respectLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectVal").GetComponent<UILabel>();
		this._respectExtraLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRespectExtraVal").GetComponent<UILabel>();
		this._streakProgress = Util.GetObjectExactMatch(base.gameObject, "StreakProgress").GetComponent<StreakProgress>();
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(4, OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() - 1, Util.GetObjectExactMatch(base.gameObject, "bestStreak"), this.LostOnlineRace(), true, false);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Restart_btn"), this.LostOnlineRace());
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Share_btn");
		NGUITools.SetActive(objectExactMatch, !this.LostOnlineRace());
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch2, false);
		base.SetupVipStamp();
		if (!this.LostOnlineRace() && !Tuning.Instance.EnableFacebookPhotoShare)
		{
			objectExactMatch.collider.enabled = false;
			UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
		Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue").GetComponent<UILabel>().text = Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetCurrentDisplayBonus() });
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x0007D688 File Offset: 0x0007B888
	private void Start()
	{
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusFrame"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		UIUtils.SetWidgetColor(Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue"), (!this.LostOnlineRace()) ? this._bonusStampWonColor : this._bonusStampLostColor);
		this.calculateRewards();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(objectExactMatch, false);
		base.InitXpBar();
		this._menuIsSkippable = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			if (this.stampAnimations[i] != null)
			{
				NGUITools.SetActive(this.stampAnimations[i].gameObject, false);
			}
		}
		this._xpLabel.text = Localizer.FormatNumber((float)this._prevXPReward, true);
		this._xpExtraLabel.text = "--";
		this._respectLabel.text = Localizer.FormatNumber((float)this._prevRespectReward, true);
		this._respectExtraLabel.text = "--";
		this.CacheOnlineRaceResults();
		this._levelLabel.text = Profile.Instance.Level.ToString();
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x060013AB RID: 5035 RVA: 0x0007D7E0 File Offset: 0x0007B9E0
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x060013AC RID: 5036 RVA: 0x0007D800 File Offset: 0x0007BA00
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._streakProgress.ForceFinishAnimations();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountXpBonus > 0f)
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus));
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label");
			UIUtils.SetLabelContents(objectExactMatch, "+" + this._xpReward);
			base.DoVipStamp();
		}
		base.CalculateNewXpAndLevel();
		base.ForceXPBar();
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
	}

	// Token: 0x060013AD RID: 5037 RVA: 0x0007D8E4 File Offset: 0x0007BAE4
	private void calculateRewards()
	{
		this._xpReward = ((Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 1) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward2);
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.LossXpMultiplier);
		}
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.RaceXpMultiplier);
		this._prevXPReward = this._xpReward;
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * OnlineRaceManager.Instance.Multiplier);
		this._newXPReward = this._xpReward;
		if (RaceManager.Instance.HasPlayerWon())
		{
			int respectReward = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectReward;
			this._prevRespectReward = Mathf.RoundToInt((float)respectReward * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWin, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
		else
		{
			int respectPenalty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty;
			this._prevRespectReward = Mathf.RoundToInt((float)respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
			this._newRespectReward = Mathf.RoundToInt((float)this._prevRespectReward * OnlineRaceManager.Instance.Multiplier);
		}
	}

	// Token: 0x060013AE RID: 5038 RVA: 0x0007DA8C File Offset: 0x0007BC8C
	private void CacheOnlineRaceResults()
	{
		if (!this._xpAwarded)
		{
			Profile.Instance.CacheXp("result", this._newXPReward);
			if (PremiumAccountManager.Instance.IsMember())
			{
				Profile.Instance.CacheXp("result", Mathf.RoundToInt((float)this._newXPReward * Tuning.Instance.PremiumAccountXpBonus));
			}
			this._xpAwarded = true;
		}
		Profile.Instance.CacheRespect("result", this._newRespectReward);
		this.ReportTournamentStats();
		this.ReportTelemetry();
	}

	// Token: 0x060013AF RID: 5039 RVA: 0x0007DB18 File Offset: 0x0007BD18
	private IEnumerator DoAnimations()
	{
		float delay = 0f;
		if (!this.LostOnlineRace())
		{
			this._streakProgress.AnimatePrevBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), this._animationDuration, 0f, !this.LostOnlineRace());
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
			delay += this._animationDuration;
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetPreviousDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		else
		{
			this._streakProgress.AnimateCurrentBonusStreak(OnlineRaceUIHelper.GetCurrentDisplayBonus(), OnlineRaceUIHelper.GetCurrentDisplayBonus(), this._animationDuration, delay);
			delay += this._animationDuration;
		}
		this._animationStarted = true;
		yield return new WaitForSeconds(delay);
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		yield break;
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x0007DB34 File Offset: 0x0007BD34
	private IEnumerator StartBonusStampAnimation()
	{
		if (this._bonusAnimationStarted)
		{
			yield return null;
		}
		this._bonusAnimationStarted = true;
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			float stampTotalDelay = 0f;
			if (i < this.stampAnimationDelays.Length)
			{
				stampTotalDelay = this.stampAnimationDelays[i];
			}
			yield return new WaitForSeconds(stampTotalDelay);
			if (this.stampAnimations[i] != null)
			{
				if ((OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate2") || (!OnlineRaceManager.Instance.IsMultiplierMax && this.stampAnimations[i].name == "Animate1"))
				{
					this.stampAnimations[i].OnAnimationFinishedDelegate = SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation ezAnim)
					{
						AnimateText.Do(this._respectExtraLabel, 0f, (float)this._newRespectReward, (!this.LostOnlineRace()) ? "+" : string.Empty, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						AnimateText.TextAnimation textAnimation = AnimateText.Do(this._xpExtraLabel, 0f, (float)this._newXPReward, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
						textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
						{
							base.GlowText(this._respectExtraLabel);
							base.GlowText(this._xpExtraLabel);
							base.StartCoroutine("AnimateXPBar", 0.0);
						});
					});
				}
				if (this.stampAnimations[i].name != "Animate2" || OnlineRaceManager.Instance.IsMultiplierMax)
				{
					this.stampAnimations[i].Begin(1f, false);
				}
			}
		}
		yield break;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0007DB50 File Offset: 0x0007BD50
	private new void OnNextClicked()
	{
		PhotoManager.Instance.RemovePhoto("sharing");
		if (this.Callback != null)
		{
			this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x0007DB84 File Offset: 0x0007BD84
	private new void OnShareClicked()
	{
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			string[] array = new string[] { "publish_actions" };
			Hub.Instance.FacebookManager.SDK.CheckPermissions(array, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
				}
				else
				{
					ScreenManager.Instance.ShowConfirmation("ID_UI_FB_PERMISSION_TITLE", "ID_UI_FB_PERMISSION_WARNING", true, null);
				}
			}));
		}
		else
		{
			ScreenManager.Instance.ShowConfirmation("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", true, null);
		}
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x0007DC08 File Offset: 0x0007BE08
	private new void OnRestartClicked()
	{
		if (this.ShouldResetStreak())
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("StreakEndedUI", true);
			StreakEndedUI component = gameObject.GetComponent<StreakEndedUI>();
			component.SetCallback(delegate(PopupScript.CALLBACK_BUTTON cbButton)
			{
				global::EB.Debug.Log("streak ended UI callback: " + cbButton.ToString(), new object[0]);
				if (cbButton != PopupScript.CALLBACK_BUTTON.OK)
				{
					if (cbButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
					}
				}
				else
				{
					if (this._prevRespectReward < 0)
					{
						int num = Mathf.Abs(this._newRespectReward);
						num += Mathf.Abs(this._prevRespectReward);
						Profile.Instance.AddRespectPoints(num);
						Hashtable hashtable = new Hashtable();
						hashtable["respect"] = num;
						Telemetry.Event("custom/streak_continue", 1, hashtable);
					}
					this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
				}
			});
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_RESULTS_CONFIRM_RESTART_TITLE", "ID_UI_RESULTS_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.Callback(OnlineResultsUI.ONLINE_RESULT_ACTION.RESTART);
				}
			});
		}
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x0007DC70 File Offset: 0x0007BE70
	private new void OnBackClicked()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Restart_btn");
		if (objectExactMatch.activeInHierarchy && objectExactMatch.collider.enabled)
		{
			this.OnRestartClicked();
		}
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x0007DCB0 File Offset: 0x0007BEB0
	private bool LostOnlineRace()
	{
		return OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST;
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x0007DCC0 File Offset: 0x0007BEC0
	private bool ShouldResetStreak()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && OnlineRaceManager.Instance.GetOnlineRaceTotalStreak() > 0 && (OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now <= 0 || this.LostOnlineRace());
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x0007DD18 File Offset: 0x0007BF18
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["respect"] = this._newRespectReward;
		hashtable2["raceid"] = RaceManager.Instance.RaceData.raceID;
		hashtable3["recipe"] = RaceManager.Instance.PlayerCarRecipe.ToHashtable();
		hashtable3["tier"] = (int)(RaceManager.Instance.PlayerCarRecipe.CarClass + 1);
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0007DDF8 File Offset: 0x0007BFF8
	private void ReportTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["respect"] = this._newRespectReward;
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._newXPReward : Mathf.RoundToInt((float)this._newXPReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		hashtable["xp"] = num;
		hashtable["totalXp"] = Profile.Instance.XP + num;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
		hashtable["ors"] = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak();
		Telemetry.Event("custom/online_race_complete", 1, hashtable);
	}

	// Token: 0x0400138D RID: 5005
	public StampAnimation[] stampAnimations;

	// Token: 0x0400138E RID: 5006
	public float[] stampAnimationDelays;

	// Token: 0x0400138F RID: 5007
	public Color _bonusStampLostColor = Color.white;

	// Token: 0x04001390 RID: 5008
	public Color _bonusStampWonColor = Color.white;

	// Token: 0x04001391 RID: 5009
	public float _animationDuration = 1f;

	// Token: 0x04001392 RID: 5010
	private global::EB.Action<OnlineResultsUI.ONLINE_RESULT_ACTION> _callback;

	// Token: 0x04001393 RID: 5011
	private StreakProgress _streakProgress;

	// Token: 0x04001394 RID: 5012
	private int _newRespectReward;

	// Token: 0x04001395 RID: 5013
	private int _prevRespectReward;

	// Token: 0x04001396 RID: 5014
	private int _newXPReward;

	// Token: 0x04001397 RID: 5015
	private int _prevXPReward;

	// Token: 0x04001398 RID: 5016
	private bool _animationStarted;

	// Token: 0x04001399 RID: 5017
	private bool _bonusAnimationStarted;

	// Token: 0x0400139A RID: 5018
	private UILabel _xpLabel;

	// Token: 0x0400139B RID: 5019
	private UILabel _xpExtraLabel;

	// Token: 0x0400139C RID: 5020
	private UILabel _respectLabel;

	// Token: 0x0400139D RID: 5021
	private UILabel _respectExtraLabel;

	// Token: 0x020002B1 RID: 689
	public enum ONLINE_RESULT_ACTION
	{
		// Token: 0x040013A0 RID: 5024
		NEXT,
		// Token: 0x040013A1 RID: 5025
		RESTART
	}
}
