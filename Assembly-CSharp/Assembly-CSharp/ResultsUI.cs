using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002D4 RID: 724
public class ResultsUI : MonoBehaviour
{
	// Token: 0x0600155E RID: 5470 RVA: 0x0008CE0C File Offset: 0x0008B00C
	private void Awake()
	{
		this._tournamentScore = 0;
		this._singleDriverPanel = Util.GetObjectExactMatch(base.gameObject, "1Driver");
		this._singleDriverPanel.SetActive(false);
		this._doubleDriverPanel = Util.GetObjectExactMatch(base.gameObject, "2Driver");
		this._doubleDriverPanel.SetActive(false);
		this._heistStatPanel = Util.GetObjectExactMatch(base.gameObject, "ContentsHeist");
		this._heistStatPanel.SetActive(false);
		this._warehouseStatPanel = Util.GetObjectExactMatch(base.gameObject, "ContentsWarehouse");
		this._warehouseStatPanel.SetActive(false);
		this._doubleStatPanel = Util.GetObjectExactMatch(base.gameObject, "ContentsDouble");
		this._doubleStatPanel.SetActive(false);
		this._lapsPanel = Util.GetObjectExactMatch(base.gameObject, "ContentsLaps");
		this._lapsPanel.SetActive(false);
		this._speedTrapPanel = Util.GetObjectExactMatch(base.gameObject, "ContentsSpeedTrap");
		this._speedTrapPanel.SetActive(false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "BonusBox");
		this._bonusAnimRows = Util.GetObjects(objectExactMatch, "AnimRow");
		Array.Sort<GameObject>(this._bonusAnimRows, (GameObject g1, GameObject g2) => g1.name.CompareTo(g2.name));
		foreach (GameObject gameObject in this._bonusAnimRows)
		{
			gameObject.SetActive(false);
		}
		this._bonusLabels = Util.GetObjects(objectExactMatch, "Label");
		Array.Sort<GameObject>(this._bonusLabels, (GameObject g1, GameObject g2) => g1.transform.parent.gameObject.name.CompareTo(g2.transform.parent.gameObject.name));
		this._bonusValueLabels = Util.GetObjects(objectExactMatch, "Value");
		Array.Sort<GameObject>(this._bonusValueLabels, (GameObject g1, GameObject g2) => g1.transform.parent.gameObject.name.CompareTo(g2.transform.parent.gameObject.name));
		this._bonusIcon = Util.GetObjectExactMatch(this._bonusBox, "CurrencyIcon");
		this._bonusTotal = Util.GetObjectExactMatch(this._bonusBox, "BonusTotalVal").GetComponent<UILabel>();
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._playerGradient = Util.GetObjectExactMatch(this._doubleDriverPanel, "Player_Gradient");
		this._opponentGradient = Util.GetObjectExactMatch(this._doubleDriverPanel, "Opponent_Gradient");
		this._playerWinRibbon = Util.GetObjectExactMatch(this._doubleDriverPanel, "Player_WinRibbon");
		this._opponentWinRibbon = Util.GetObjectExactMatch(this._doubleDriverPanel, "Opponent_WinRibbon");
		this._versus = Util.GetObjectExactMatch(this._doubleDriverPanel, "vs");
		this._animBG = global::UnityEngine.Object.Instantiate(Resources.Load("UI/ClosingBG")) as GameObject;
		this._animBG.transform.parent = base.gameObject.transform;
		this._animBG.transform.localScale = Vector3.one;
		this._animBG.transform.localPosition = Vector3.zero;
		this._tournamentXp = Util.GetObjectExactMatch(base.gameObject, "TournamentXp");
		NGUITools.SetActive(this._tournamentXp, false);
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f)
		{
			this.SetupVipStamp();
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._bonusBox, "BonusRow");
			objectExactMatch2.transform.localPosition = new Vector3(-465f, -285f, -5f);
		}
		AudioControl.Pause(true);
		Messenger.BroadcastToAllListeners("Restart");
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x0008D1A8 File Offset: 0x0008B3A8
	protected void SetupVipStamp()
	{
		this._vipIcon = Util.GetObjectExactMatch(this._topInfo, "VipTexture");
		this._vipCoinsIcon = Util.GetObjectExactMatch(this._bonusBox, "VipTexture");
		this._thumbnailName = "ui_misc/VIP_Text";
		TexturePoolManager.Instance.LoadTexture(this._thumbnailName, this, new global::EB.Action<Texture2D>(this.OnVipTextureLoaded));
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x0008D20C File Offset: 0x0008B40C
	private void OnVipTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture uitexture = Util.FindComponent<UITexture>(this._vipIcon);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			uitexture = Util.FindComponent<UITexture>(this._vipCoinsIcon);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x0008D264 File Offset: 0x0008B464
	private void OnCloseLevelUpUI()
	{
		if (this._levelLabel != null)
		{
			this._levelLabel.text = Profile.Instance.Level.ToString();
		}
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x0008D2A0 File Offset: 0x0008B4A0
	public void SetParameters(ResultsUI.ResultType type)
	{
		this._resultType = type;
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x0008D2AC File Offset: 0x0008B4AC
	private void SetupBonusMetaData()
	{
		ArrayList arrayList = new ArrayList();
		int num = ((Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 0) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).softReward : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).softReward2);
		if (!RaceManager.Instance.HasPlayerWon())
		{
			float num2 = ((RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.HEIST) ? Tuning.Instance.RewardMultiplierOnLoss : Tuning.Instance.HeistRewardMultiplierOnLoss);
			num = Mathf.RoundToInt((float)num * num2);
		}
		arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[0].GetComponent<UILabel>(), this._bonusValueLabels[0].GetComponent<UILabel>(), "ID_UI_RESULTS_RACE", (float)num, AnimateText.Formatting.Int, "icon_race", 0f));
		this._baseSoftCurrency += num;
		string text = "ID_UI_RESULTS_START_BONUS";
		float num3 = 0f;
		if (RaceManager.Instance.LocalPlayerController.StartShiftQuality == PlayerController.START_SHIFT_QUALITY.PERFECT)
		{
			text = "ID_UI_RESULTS_START_PERFECT";
			num3 = (float)Economy.GetStartBonusCashPerfect();
		}
		else if (RaceManager.Instance.LocalPlayerController.StartShiftQuality == PlayerController.START_SHIFT_QUALITY.GREAT)
		{
			text = "ID_UI_RESULTS_START_GREAT";
			num3 = (float)Economy.GetStartBonusCashGreat();
		}
		arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[1].GetComponent<UILabel>(), this._bonusValueLabels[1].GetComponent<UILabel>(), text, num3, AnimateText.Formatting.Int, "icon_start", 0f));
		this._otherSoftCurrency += (int)num3;
		arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[2].GetComponent<UILabel>(), this._bonusValueLabels[2].GetComponent<UILabel>(), "ID_UI_RESULTS_SHIFT_PERFECT", (float)(RaceManager.Instance.LocalPlayerController.NumShiftPerfect * Economy.GetShiftBonusCashPerfect()), AnimateText.Formatting.Int, "icon_shift_" + RaceManager.Instance.LocalPlayerController.NumShiftPerfect, 0f));
		this._otherSoftCurrency += RaceManager.Instance.LocalPlayerController.NumShiftPerfect * Economy.GetShiftBonusCashPerfect();
		arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[3].GetComponent<UILabel>(), this._bonusValueLabels[3].GetComponent<UILabel>(), "ID_UI_RESULTS_SHIFT_GREAT", (float)(RaceManager.Instance.LocalPlayerController.NumShiftGreat * Economy.GetShiftBonusCashGreat()), AnimateText.Formatting.Int, "icon_shift_" + RaceManager.Instance.LocalPlayerController.NumShiftGreat, 0f));
		this._otherSoftCurrency += RaceManager.Instance.LocalPlayerController.NumShiftGreat * Economy.GetShiftBonusCashGreat();
		int num4 = 4;
		if (this._resultType == ResultsUI.ResultType.LAP || this._resultType == ResultsUI.ResultType.DRIFT_LAP)
		{
			ArrayList driftBonuses = RaceManager.Instance.LocalPlayerController.DriftBonuses;
			float num5 = 0f;
			for (int i = 0; i < driftBonuses.Count; i++)
			{
				float num6 = 0f;
				float.TryParse(driftBonuses[i].ToString(), out num6);
				num5 += num6;
				this._otherSoftCurrency += (int)num6;
			}
			arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[num4].GetComponent<UILabel>(), this._bonusValueLabels[num4].GetComponent<UILabel>(), Localizer.Format("ID_UI_RESULTS_DRIFT_TOTAL", new object[0]), num5, AnimateText.Formatting.Int, "icon_driftenter", 0f));
			num4++;
		}
		else if (this._resultType != ResultsUI.ResultType.DRAG)
		{
			ArrayList driftBonuses2 = RaceManager.Instance.LocalPlayerController.DriftBonuses;
			for (int j = 0; j < driftBonuses2.Count; j++)
			{
				float num7 = 0f;
				float.TryParse(driftBonuses2[j].ToString(), out num7);
				if (num4 < this._bonusLabels.Length && num4 < this._bonusValueLabels.Length)
				{
					arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[num4].GetComponent<UILabel>(), this._bonusValueLabels[num4].GetComponent<UILabel>(), Localizer.Format("ID_UI_RESULTS_DRIFT_BONUS", new object[] { j + 1 }), num7, AnimateText.Formatting.Int, "icon_driftenter", 0f));
				}
				this._otherSoftCurrency += (int)num7;
				num4++;
			}
		}
		if (num4 < this._bonusLabels.Length && num4 < this._bonusValueLabels.Length)
		{
			arrayList.Add(new ResultsUI.BonusMetaData(this._bonusLabels[num4].GetComponent<UILabel>(), this._bonusValueLabels[num4].GetComponent<UILabel>(), "ID_UI_RESULTS_STYLE", this.GetTotalStyleBonusCashAward(), AnimateText.Formatting.Int, "icon_style", 0f));
		}
		this._otherSoftCurrency += (int)this.GetTotalStyleBonusCashAward();
		this._bonusItemMetaData = arrayList.ToArray(typeof(ResultsUI.BonusMetaData)) as ResultsUI.BonusMetaData[];
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x0008D778 File Offset: 0x0008B978
	private void SetupStatsMetaData()
	{
		ArrayList arrayList = new ArrayList();
		switch (this._resultType)
		{
		case ResultsUI.ResultType.DRAG:
			this._statPanel = this._doubleStatPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			if (Options.UseImperial)
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], this._statOtherValueLabels[0], this._statPlayerUnitLabels[0], this._statOtherUnitLabels[0], "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale, "ID_UI_RESULTS_UNIT_MPH", true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], this._statOtherValueLabels[1], this._statPlayerUnitLabels[1], this._statOtherUnitLabels[1], "ID_UI_RESULTS_0_60_MPH", RaceManager.Instance.LocalPlayerController.ZeroToSixtyTimeMPH, RaceManager.Instance.AiPlayerController.ZeroToSixtyTimeMPH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], this._statOtherValueLabels[2], this._statPlayerUnitLabels[2], this._statOtherUnitLabels[2], "ID_UI_RESULTS_0_100_MPH", RaceManager.Instance.LocalPlayerController.ZeroToOneHundredTimeMPH, RaceManager.Instance.AiPlayerController.ZeroToOneHundredTimeMPH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			}
			else
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], this._statOtherValueLabels[0], this._statPlayerUnitLabels[0], this._statOtherUnitLabels[0], "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale, "ID_UI_RESULTS_UNIT_KMH", true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], this._statOtherValueLabels[1], this._statPlayerUnitLabels[1], this._statOtherUnitLabels[1], "ID_UI_RESULTS_0_100_KMH", RaceManager.Instance.LocalPlayerController.ZeroToOneHundredTimeKMH, RaceManager.Instance.AiPlayerController.ZeroToOneHundredTimeKMH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], this._statOtherValueLabels[2], this._statPlayerUnitLabels[2], this._statOtherUnitLabels[2], "ID_UI_RESULTS_0_160_KMH", RaceManager.Instance.LocalPlayerController.ZeroToOneSixtyTimeKMH, RaceManager.Instance.AiPlayerController.ZeroToOneSixtyTimeKMH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			}
			break;
		case ResultsUI.ResultType.DRIFT:
		case ResultsUI.ResultType.DRIFT_LAP:
			this._statPanel = this._doubleStatPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			if (Options.UseImperial)
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], this._statOtherValueLabels[0], this._statPlayerUnitLabels[0], this._statOtherUnitLabels[0], "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale, "ID_UI_RESULTS_UNIT_MPH", true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], this._statOtherValueLabels[1], this._statPlayerUnitLabels[1], this._statOtherUnitLabels[1], "ID_UI_RESULTS_0_60_MPH", RaceManager.Instance.LocalPlayerController.ZeroToSixtyTimeMPH, RaceManager.Instance.AiPlayerController.ZeroToSixtyTimeMPH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], this._statOtherValueLabels[2], this._statPlayerUnitLabels[2], this._statOtherUnitLabels[2], "ID_UI_RESULTS_AVG_CORNER_SPEED", RaceManager.Instance.LocalPlayerController.AvgCornerSpeed(), RaceManager.Instance.AiPlayerController.AvgCornerSpeed(), "ID_UI_RESULTS_UNIT_MPH", true, AnimateText.Formatting.Int, 0f));
			}
			else
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], this._statOtherValueLabels[0], this._statPlayerUnitLabels[0], this._statOtherUnitLabels[0], "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale, "ID_UI_RESULTS_UNIT_KMH", true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], this._statOtherValueLabels[1], this._statPlayerUnitLabels[1], this._statOtherUnitLabels[1], "ID_UI_RESULTS_0_100_KMH", RaceManager.Instance.LocalPlayerController.ZeroToOneHundredTimeKMH, RaceManager.Instance.AiPlayerController.ZeroToOneHundredTimeKMH, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], this._statOtherValueLabels[2], this._statPlayerUnitLabels[2], this._statOtherUnitLabels[2], "ID_UI_RESULTS_AVG_CORNER_SPEED", RaceManager.Instance.LocalPlayerController.AvgCornerSpeed(), RaceManager.Instance.AiPlayerController.AvgCornerSpeed(), "ID_UI_RESULTS_UNIT_KMH", true, AnimateText.Formatting.Int, 0f));
			}
			break;
		case ResultsUI.ResultType.HEIST:
		{
			this._statPanel = this._heistStatPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			float num = RaceManager.Instance.LocalPlayerController.HeistGateTimes[0];
			float num2 = ((num <= 0f) ? 0f : (num - RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).heistGateTimes[0]));
			float num3 = RaceManager.Instance.LocalPlayerController.HeistGateTimes[1];
			float num4 = ((num3 <= 0f) ? 0f : (num3 - RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).heistGateTimes[1]));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], this._statOtherValueLabels[0], null, null, "ID_UI_RESULTS_GATE1", num, num2, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], this._statOtherValueLabels[1], null, null, "ID_UI_RESULTS_GATE2", num3, num4, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			if (RaceManager.Instance.LocalPlayerController.HeistGateTimes.Count > 2)
			{
				float num5 = RaceManager.Instance.LocalPlayerController.HeistGateTimes[2];
				float num6 = ((num5 <= 0f) ? 0f : (num5 - RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).heistGateTimes[2]));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], this._statOtherValueLabels[2], null, null, "ID_UI_RESULTS_GATE3", num5, num6, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				if (num6 > 0f)
				{
					this._statOtherValueLabels[2].color = Color.red;
				}
			}
			if (num2 > 0f)
			{
				this._statOtherValueLabels[0].color = Color.red;
			}
			if (num4 > 0f)
			{
				this._statOtherValueLabels[1].color = Color.red;
			}
			break;
		}
		case ResultsUI.ResultType.WAREHOUSE:
		{
			this._statPanel = this._warehouseStatPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			string text = ((!Options.UseImperial) ? "ID_UI_RESULTS_UNIT_KMH" : "ID_UI_RESULTS_UNIT_MPH");
			if (Options.UseImperial)
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], null, this._statPlayerUnitLabels[0], null, "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, 0f, text, true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], null, this._statPlayerUnitLabels[1], null, "ID_UI_RESULTS_0_60_MPH", RaceManager.Instance.LocalPlayerController.ZeroToSixtyTimeMPH, 0f, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], null, this._statPlayerUnitLabels[2], null, "ID_UI_RESULTS_AVG_CORNER_SPEED", RaceManager.Instance.LocalPlayerController.AvgCornerSpeed(), 0f, text, true, AnimateText.Formatting.Int, 0f));
			}
			else
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], null, this._statPlayerUnitLabels[0], null, "ID_UI_RESULTS_TOPSPEED", RaceManager.Instance.LocalPlayerController.TopSpeedInUserSettingScale, 0f, text, true, AnimateText.Formatting.Int, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], null, this._statPlayerUnitLabels[1], null, "ID_UI_RESULTS_0_100_KMH", RaceManager.Instance.LocalPlayerController.ZeroToOneHundredTimeKMH, 0f, "ID_UI_RESULTS_UNIT_SECS", false, AnimateText.Formatting.SecondsThreeDecimal, 0f));
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], null, this._statPlayerUnitLabels[2], null, "ID_UI_RESULTS_AVG_CORNER_SPEED", RaceManager.Instance.LocalPlayerController.AvgCornerSpeed(), 0f, text, true, AnimateText.Formatting.Int, 0f));
			}
			break;
		}
		case ResultsUI.ResultType.LAP:
		{
			float num7 = float.MaxValue;
			float finishTime = RaceManager.Instance.LocalPlayerController.FinishTime;
			int num8 = 0;
			global::EB.Debug.Log("ResultsUI > SetupStatsMetaData > Lap times follow ...", new object[0]);
			float num9 = 0f;
			foreach (float num10 in RaceManager.Instance.LocalPlayerController.LapTimes)
			{
				global::EB.Debug.Log("ResultsUI > SetupStatsMetaData > lapTime: " + num10, new object[0]);
				if (num10 > 0f)
				{
					float num11 = num10 - num9;
					num9 = num10;
					num7 = Mathf.Min(num7, num11);
					num8++;
				}
			}
			if (num7 == 3.40282347E+38f)
			{
				num7 = RaceManager.Instance.LocalPlayerController.FinishTime;
			}
			this._statPanel = this._lapsPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			float num12 = 0f;
			int num13 = 0;
			float num14 = 0f;
			foreach (float num15 in raceDB.heistGateTimes)
			{
				if (num13 <= num8)
				{
					float num16 = num15 - num14;
					num12 += num16;
					num14 = num15;
				}
				num13++;
			}
			Color color = ((!RaceManager.Instance.HasPlayerWon()) ? Color.red : Color.green);
			this._statLabels[2].color = color;
			this._statPlayerValueLabels[2].color = color;
			int num17 = num8;
			string @string = Localizer.GetString("ID_UI_RESULTS_UNIT_SECS");
			string text2 = " (" + @string + ")";
			string text3 = "[606060]" + text2 + "[-]";
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], null, null, null, Localizer.Format("ID_UI_RESULTS_LAPS_COMPLETE", new object[] { num17 }) + text2, finishTime, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.MinutesThreeDecimal, 0f));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], null, null, null, Localizer.GetString("ID_UI_HUD_TARGET_TIME") + text3, num12, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.MinutesThreeDecimal, 0f));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], null, null, null, Localizer.GetString("ID_UI_RESULTS_DIFF") + text2, finishTime - num12, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			if (num7 > 0f)
			{
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[3], this._statPlayerValueLabels[3], null, null, null, Localizer.GetString("ID_UI_RESULTS_LAPS_BEST") + text3, num7, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			}
			else
			{
				this._statLabels[3].color = Color.gray;
				this._statPlayerValueLabels[3].color = Color.gray;
				arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[3], this._statPlayerValueLabels[3], null, null, null, Localizer.GetString("ID_UI_RESULTS_LAPS_BEST") + text3, 0f, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.SecondsThreeDecimal, 0f));
			}
			break;
		}
		case ResultsUI.ResultType.SPEED_TRAP:
		{
			this._statPanel = this._speedTrapPanel;
			this._statPanel.SetActive(true);
			this.CacheStatPanelReferences();
			Color color2 = ((!RaceManager.Instance.HasPlayerWon()) ? Color.red : Color.green);
			this._statLabels[2].color = color2;
			this._statPlayerValueLabels[2].color = color2;
			float num18 = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeed);
			float num19 = (float)GameHud.GetTargetSpeedInPreferredUnits();
			string text4 = ((!Options.UseImperial) ? "ID_UI_RESULTS_UNIT_KMH" : "ID_UI_RESULTS_UNIT_MPH");
			string string2 = Localizer.GetString(text4);
			string text5 = " (" + string2 + ")";
			string text6 = "[606060]" + text5 + "[-]";
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[0], this._statPlayerValueLabels[0], null, null, null, Localizer.GetString("ID_UI_RESULTS_TOPSPEED") + text5, num18, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.Int, 0f));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[1], this._statPlayerValueLabels[1], null, null, null, Localizer.GetString("ID_UI_RESULTS_TARGET_SPEED") + text6, num19, 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.Int, 0f));
			arrayList.Add(new ResultsUI.StatMetaData(this._statLabels[2], this._statPlayerValueLabels[2], null, null, null, Localizer.GetString("ID_UI_RESULTS_DIFF") + text5, Mathf.Abs(num19 - num18), 0f, "ID_UI_RESULTS_UNIT_SECS", true, AnimateText.Formatting.Int, 0f));
			break;
		}
		default:
			global::EB.Debug.LogError("ResultsUI.SetupStatsMetaData: missing implementation for result type '{0}'", new object[] { this._resultType });
			break;
		}
		this._statItemMetaData = arrayList.ToArray(typeof(ResultsUI.StatMetaData)) as ResultsUI.StatMetaData[];
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x0008E7D8 File Offset: 0x0008C9D8
	private void Start()
	{
		this._xpReward = ((Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 0) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).xpReward2);
		if (!RaceManager.Instance.HasPlayerWon())
		{
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.LossXpMultiplier);
		}
		this._xpReward = Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.RaceXpMultiplier);
		Profile.Instance.JustFinishedRaceId = Profile.Instance.CurrentRaceId;
		this.SetupBonusMetaData();
		this.SetupStatsMetaData();
		this.SetupPanels();
		this._levelLabel.text = Profile.Instance.Level.ToString();
		base.StartCoroutine("AnimateIn");
		this.HideButtons(this._shareButton, this._restartButton);
		this.StopEngines();
		this.CacheRewards();
		this.InitXpBar();
		GameObject gameObject = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		NGUITools.SetActive(gameObject, false);
		gameObject = Util.GetObjectExactMatch(this._bonusBox, "VipCoinsContainer");
		if (gameObject != null && PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f)
		{
			int num = Mathf.RoundToInt(Tuning.Instance.PremiumAccountCoinsBonus * 100f);
			UIUtils.SetLabelContents(gameObject, "VipBonus", Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num }));
		}
		NGUITools.SetActive(gameObject, false);
		GameObject gameObject2 = Util.GetObjectExactMatch(this._topInfo, "EliteContainer");
		NGUITools.SetActive(gameObject2, false);
		gameObject2 = Util.GetObjectExactMatch(this._bonusBox, "EliteCoinsContainer");
		if (gameObject2 != null && Profile.Instance.Recipe.IsCurrentlyElite() && Tuning.Instance.EliteCarCoinBonus > 0f)
		{
			int num2 = Mathf.RoundToInt(Tuning.Instance.EliteCarCoinBonus * 100f);
			UIUtils.SetLabelContents(gameObject2, "EliteBonus", Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { num2 }));
		}
		NGUITools.SetActive(gameObject2, false);
		this._initialized = true;
		UIUtils.SetLabelContents(base.gameObject, "RaceType", RaceManager.Instance.RaceData.RaceType.ToString());
		UIUtils.SetLabelContents(base.gameObject, "ResultType", this._resultType.ToString());
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x0008EA78 File Offset: 0x0008CC78
	private void StopDirectorCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			Camera camera = gameObject.camera;
			if (camera != null)
			{
				camera.enabled = false;
			}
		}
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x0008EAB8 File Offset: 0x0008CCB8
	private void SetupPanels()
	{
		bool flag = RaceManager.Instance.HasPlayerWon();
		bool flag2;
		switch (this._resultType)
		{
		case ResultsUI.ResultType.DRAG:
		case ResultsUI.ResultType.DRIFT:
		case ResultsUI.ResultType.DRIFT_LAP:
			flag2 = false;
			goto IL_004B;
		}
		flag2 = true;
		IL_004B:
		string text = ((!flag) ? "LOSE" : "WIN");
		string text2 = this._resultType.ToString().ToUpper();
		if (this._resultType == ResultsUI.ResultType.DRIFT_LAP)
		{
			text2 = ResultsUI.ResultType.DRIFT.ToString().ToUpper();
		}
		this._title.GetComponent<UILabel>().text = "ID_UI_RESULTS_" + text2 + "_" + text;
		this._targetAnimStates.Add(this._bonusBox, new ResultsUI.AnimTargetState
		{
			position = this._bonusBox.transform.localPosition
		});
		this._bonusBox.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._statsBox, new ResultsUI.AnimTargetState
		{
			position = this._statsBox.transform.localPosition
		});
		this._statsBox.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._shareButton, new ResultsUI.AnimTargetState
		{
			position = this._shareButton.transform.localPosition
		});
		this._shareButton.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._nextButton, new ResultsUI.AnimTargetState
		{
			position = this._nextButton.transform.localPosition
		});
		this._nextButton.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._restartButton, new ResultsUI.AnimTargetState
		{
			position = this._restartButton.transform.localPosition
		});
		this._restartButton.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._xpBar, new ResultsUI.AnimTargetState
		{
			position = this._xpBar.transform.localPosition
		});
		this._xpBar.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._title, new ResultsUI.AnimTargetState
		{
			position = this._title.transform.localPosition
		});
		this._title.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._targetAnimStates.Add(this._playerWinRibbon, new ResultsUI.AnimTargetState
		{
			position = this._playerWinRibbon.transform.localPosition
		});
		this._targetAnimStates.Add(this._opponentWinRibbon, new ResultsUI.AnimTargetState
		{
			position = this._opponentWinRibbon.transform.localPosition
		});
		this._playerWinRibbon.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this._opponentWinRibbon.transform.localPosition = new Vector3(0f, -3000f, 0f);
		this.SetupBonusStats();
		if (flag2)
		{
			this.SetupSinglePlayerDriverPanel();
		}
		else
		{
			this.SetupDoublePlayerDriverPanel();
		}
		switch (this._resultType)
		{
		case ResultsUI.ResultType.DRAG:
		case ResultsUI.ResultType.DRIFT:
		case ResultsUI.ResultType.DRIFT_LAP:
			this.SetupCompetitiveStatsPanel();
			break;
		case ResultsUI.ResultType.HEIST:
			this._playerTime = Util.GetObjectExactMatch(this._statPanel, "Player_Time_Label").GetComponent<UILabel>();
			this._playerTime.text = " ";
			if (this._statItemMetaData.Length < 3)
			{
				Util.GetObjectExactMatch(this._statPanel, "AnimRow5").SetActive(false);
				Util.GetObjectExactMatch(this._statPanel, "AnimRow6").SetActive(false);
			}
			break;
		case ResultsUI.ResultType.WAREHOUSE:
		{
			this._playerTime = Util.GetObjectExactMatch(this._statPanel, "Player_Time_Label").GetComponent<UILabel>();
			this._difference = Util.GetObjectExactMatch(this._statPanel, "Difference_Lbl").GetComponent<UILabel>();
			this._playerTime.text = " ";
			this._difference.text = " ";
			this._difference.color = ((!RaceManager.Instance.HasPlayerWon()) ? Color.red : Color.green);
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._statPanel, "Glow");
			objectExactMatch.SetActive(RaceManager.Instance.HasPlayerWon());
			break;
		}
		case ResultsUI.ResultType.LAP:
		case ResultsUI.ResultType.SPEED_TRAP:
			break;
		default:
			global::EB.Debug.LogError("ResultsUI.SetupPanels: result type not handled: '{0}'", new object[] { this._resultType });
			break;
		}
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x0008F008 File Offset: 0x0008D208
	private void CacheStatPanelReferences()
	{
		this._statPanelAnimRows = ArrayUtils.ToList<GameObject>(Util.GetObjects(this._statPanel, "AnimRow"));
		this._statPanelAnimRows.Sort((GameObject g1, GameObject g2) => g1.name.CompareTo(g2.name));
		this._statLabels = new List<UILabel>();
		this._statPlayerValueLabels = new List<UILabel>();
		this._statOtherValueLabels = new List<UILabel>();
		this._statPlayerUnitLabels = new List<UILabel>();
		this._statOtherUnitLabels = new List<UILabel>();
		foreach (GameObject gameObject in this._statPanelAnimRows)
		{
			foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(gameObject))
			{
				this._targetAnimStates.Add(uiwidget.gameObject, new ResultsUI.AnimTargetState
				{
					alpha = uiwidget.alpha
				});
			}
		}
		for (int j = 0; j < this._statPanelAnimRows.Count; j++)
		{
			this.AddIfExists<UILabel>(this._statLabels, Util.GetObjectExactMatch(this._statPanelAnimRows[j], "Label"));
			this.AddIfExists<UILabel>(this._statPlayerValueLabels, Util.GetObjectExactMatch(this._statPanelAnimRows[j], "Value"));
			this.AddIfExists<UILabel>(this._statOtherValueLabels, Util.GetObjectExactMatch(this._statPanelAnimRows[j], "OtherValue"));
			this.AddIfExists<UILabel>(this._statPlayerUnitLabels, Util.GetObjectExactMatch(this._statPanelAnimRows[j], "Unit"));
			this.AddIfExists<UILabel>(this._statOtherUnitLabels, Util.GetObjectExactMatch(this._statPanelAnimRows[j], "OtherUnit"));
		}
		global::EB.Debug.Log("> Found {0}x _statLabels", new object[] { this._statLabels.Count });
		global::EB.Debug.Log("> Found {0}x _statPlayerValueLabels", new object[] { this._statPlayerValueLabels.Count });
		global::EB.Debug.Log("> Found {0}x _statOtherValueLabels", new object[] { this._statOtherValueLabels.Count });
		global::EB.Debug.Log("> Found {0}x _statPlayerUnitLabels", new object[] { this._statPlayerUnitLabels.Count });
		global::EB.Debug.Log("> Found {0}x _statOtherUnitLabels", new object[] { this._statOtherUnitLabels.Count });
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x0008F2AC File Offset: 0x0008D4AC
	private void AddIfExists<T>(List<T> list, GameObject container) where T : MonoBehaviour
	{
		if (container != null)
		{
			T component = container.GetComponent<T>();
			if (component != null)
			{
				list.Add(component);
			}
		}
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x0008F2E4 File Offset: 0x0008D4E4
	protected void InitXpBar()
	{
		int num = Profile.Instance.XP + this._xpReward;
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._xpBar, "BG");
		this._xpBarTotalWidth = objectExactMatch.transform.localScale.x * 1.1f;
		this._xpCurrent = Util.GetObjectExactMatch(this._xpBar, "OrangeBar");
		this._xpNew = Util.GetObjectExactMatch(this._xpBar, "BlueBar");
		UILabel component = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label").GetComponent<UILabel>();
		component.text = " ";
		int num2 = Profile.Instance.Level;
		int num3;
		int num4;
		Profile.Instance.GetXPRangeForLevel(num2, out num3, out num4);
		float num5 = (float)(Profile.Instance.XP - num3) / (float)(num4 - num3) * this._xpBarTotalWidth;
		this._xpCurrent.transform.localScale = new Vector3(num5, this._xpCurrent.transform.localScale.y, this._xpCurrent.transform.localScale.z);
		this._xpNew.transform.localScale = new Vector3(num5, this._xpNew.transform.localScale.y, this._xpNew.transform.localScale.z);
		while (Profile.Instance.GetXPRangeForLevel(num2, out num3, out num4))
		{
			int num6 = ((this._xpBarAnimData.Count != 0) ? num3 : Profile.Instance.XP);
			int num7 = Math.Min(num4, num);
			int num8 = num4 - num3;
			float num9 = (float)(num6 - num3) / (float)num8 * this._xpBarTotalWidth;
			float num10 = (float)(num7 - num3) / (float)num8 * this._xpBarTotalWidth;
			this._xpBarAnimData.Add(new ResultsUI.XPBarAnimData(num9, num10, 0f));
			num2++;
			if (num < num4)
			{
				IL_01F3:
				int num11 = 0;
				if (PremiumAccountManager.Instance.IsMember())
				{
					num2--;
					num11 = num + Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.PremiumAccountXpBonus);
					while (Profile.Instance.GetXPRangeForLevel(num2, out num3, out num4))
					{
						int num12 = ((num2 != Profile.Instance.Level) ? num3 : num);
						int num13 = Math.Min(num4, num11);
						int num14 = num4 - num3;
						float num15 = (float)(num12 - num3) / (float)num14 * this._xpBarTotalWidth;
						float num16 = (float)(num13 - num3) / (float)num14 * this._xpBarTotalWidth;
						this._xpBarAnimData.Add(new ResultsUI.XPBarAnimData(num15, num16, 0.5f));
						num2++;
						if (num11 < num4)
						{
							break;
						}
					}
				}
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					num2--;
					int num17 = ((num11 <= 0) ? (num + Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.EliteCarXPBonus)) : (num11 + Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.EliteCarXPBonus)));
					while (Profile.Instance.GetXPRangeForLevel(num2, out num3, out num4))
					{
						int num18 = ((num2 != Profile.Instance.Level) ? num3 : num);
						int num19 = Math.Min(num4, num17);
						int num20 = num4 - num3;
						float num21 = (float)(num18 - num3) / (float)num20 * this._xpBarTotalWidth;
						float num22 = (float)(num19 - num3) / (float)num20 * this._xpBarTotalWidth;
						this._xpBarAnimData.Add(new ResultsUI.XPBarAnimData(num21, num22, 0.5f));
						num2++;
						if (num17 < num4)
						{
							break;
						}
					}
				}
				return;
			}
		}
		goto IL_01F3;
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x0008F694 File Offset: 0x0008D894
	protected void CalculateNewXpAndLevel()
	{
		int level = Profile.Instance.Level;
		this._newXp = Profile.Instance.XP + Mathf.Max(0, this._xpReward);
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		foreach (Tuning.LevelInfo levelInfo in levels)
		{
			if (levelInfo.XP > this._newXp)
			{
				break;
			}
			this._newLevel = levelInfo.Level;
		}
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x0008F71C File Offset: 0x0008D91C
	private IEnumerator AnimateXPBar(float startDelay)
	{
		GameObject addedXpObj = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label");
		UILabel addedXpLabel = addedXpObj.GetComponent<UILabel>();
		this._textAnimations.Add(AnimateText.Do(addedXpLabel, 0f, (float)this._xpReward, "+", null, AnimateText.Formatting.Int, 0.8f, startDelay, null, this._emitter));
		yield return new WaitForSeconds(startDelay);
		this.CalculateNewXpAndLevel();
		this._levelLabel.text = this._newLevel.ToString();
		float totalTimeFullBar = 3f;
		while (this._xpBarAnimData.Count > 0)
		{
			ResultsUI.XPBarAnimData curAnimData = this._xpBarAnimData[0];
			this._xpBarAnimData.RemoveAt(0);
			TweenScale ts = this._xpNew.GetComponent<TweenScale>();
			if (null != ts)
			{
				global::UnityEngine.Object.Destroy(ts);
			}
			ts = this._xpNew.AddComponent<TweenScale>();
			float duration = totalTimeFullBar * ((curAnimData.endXScale - curAnimData.startXScale) / this._xpBarTotalWidth);
			ts.from = new Vector3(curAnimData.startXScale, this._xpNew.transform.localScale.y, this._xpNew.transform.localScale.z);
			ts.to = new Vector3(curAnimData.endXScale, this._xpNew.transform.localScale.y, this._xpNew.transform.localScale.z);
			ts.duration = duration;
			ts.delay = curAnimData.delay;
			ts.enabled = true;
			if (curAnimData.delay > 0f && PremiumAccountManager.Instance.IsMember())
			{
				this.DoVipStamp();
				this._textAnimations.Add(AnimateText.Do(addedXpLabel, (float)this._xpReward, (float)Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus)), "+", null, AnimateText.Formatting.Int, 0.8f, this.vipBonusDelay, null, this._emitter));
			}
			if (curAnimData.delay > 0f)
			{
				base.StartCoroutine("ShowEliteXPBonusTotal");
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					if (PremiumAccountManager.Instance.IsMember())
					{
						int initXP = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus));
						int newFinalXPReward = initXP + Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.EliteCarXPBonus);
						global::EB.Debug.LogError(string.Concat(new object[] { "Running animation from ", initXP, " to ", newFinalXPReward }), new object[0]);
						this._textAnimations[this._textAnimations.Count - 1].OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
						{
							this._textAnimations.Add(AnimateText.Do(addedXpLabel, (float)initXP, (float)newFinalXPReward, "+", null, AnimateText.Formatting.Int, 0.8f, this.eliteBonusDelay + this.vipBonusDelay, null, this._emitter));
						});
					}
					else
					{
						int newXPReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.EliteCarXPBonus));
						this._textAnimations.Add(AnimateText.Do(addedXpLabel, (float)this._xpReward, (float)newXPReward, "+", null, AnimateText.Formatting.Int, 0.8f, this.eliteBonusDelay + 0.5f, null, this._emitter));
					}
				}
			}
			bool animFinished = false;
			ts.onFinished = delegate(UITweener tween)
			{
				animFinished = true;
				if (RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId) == RaceDB.RACE_MODE.ONLINE)
				{
					Profile.Instance.GrantCachedRewards("result");
					this._animFinished = true;
				}
			};
			while (!animFinished)
			{
				yield return new WaitForFixedUpdate();
			}
			if (this._xpBarAnimData.Count > 0 && this._newLevel != Profile.Instance.Level)
			{
				this._xpCurrent.SetActive(false);
			}
			else if (this._xpBarAnimData.Count == 0)
			{
				this.GlowText(addedXpLabel);
			}
		}
		if (this._tournamentScore > 0)
		{
			base.StartCoroutine(this.AnimateTournamentXp());
		}
		yield break;
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x0008F748 File Offset: 0x0008D948
	protected void ForceXPBar()
	{
		this._levelLabel.text = this._newLevel.ToString();
		int num;
		int num2;
		Profile.Instance.GetXPRangeForLevel(this._newLevel, out num, out num2);
		this._xpCurrent.transform.localScale = new Vector3(this._xpBarTotalWidth * (float)(this._newXp - num) / (float)(num2 - num), this._xpCurrent.transform.localScale.y, this._xpCurrent.transform.localScale.z);
		this._xpNew.transform.localScale = this._xpCurrent.transform.localScale;
		UILabel component = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label").GetComponent<UILabel>();
		this.GlowText(component);
		if (this._tournamentScore > 0)
		{
			base.StartCoroutine(this.AnimateTournamentXp());
		}
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x0008F834 File Offset: 0x0008DA34
	private void FadeAndShift(GameObject obj, float delay, float duration, bool bAlpha = true, bool bPosition = true)
	{
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			if (bAlpha)
			{
				TweenAlpha tweenAlpha = uiwidget.gameObject.AddComponent<TweenAlpha>();
				tweenAlpha.from = 0f;
				tweenAlpha.to = uiwidget.alpha;
				uiwidget.alpha = 0f;
				tweenAlpha.duration = duration;
				tweenAlpha.enabled = true;
				tweenAlpha.delay = delay;
				tweenAlpha.Reset();
				this._tweenAnimations.Add(tweenAlpha);
			}
			if (bPosition)
			{
				TweenPosition tweenPosition = uiwidget.gameObject.AddComponent<TweenPosition>();
				tweenPosition.from = uiwidget.gameObject.transform.localPosition + new Vector3(300f, 0f, 0f);
				tweenPosition.to = uiwidget.gameObject.transform.localPosition;
				tweenPosition.duration = duration;
				tweenPosition.enabled = true;
				tweenPosition.delay = delay;
				tweenPosition.Reset();
				this._tweenAnimations.Add(tweenPosition);
			}
		}
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x0008F944 File Offset: 0x0008DB44
	private void SetupBonusStats()
	{
		for (int i = 0; i < this._bonusItemMetaData.Length; i++)
		{
			this._bonusItemMetaData[i].itemLabel = this._bonusLabels[i].GetComponent<UILabel>();
			this._bonusItemMetaData[i].itemLabel.text = this._bonusItemMetaData[i].itemLabelText;
			this._bonusItemMetaData[i].itemValueLabel = this._bonusValueLabels[i].GetComponent<UILabel>();
			this._bonusItemMetaData[i].itemValueLabel.text = " ";
			GameObject gameObject = this._bonusItemMetaData[i].itemLabel.transform.parent.gameObject;
			if (this._bonusItemMetaData[i].iconType != null)
			{
				UIAtlas.Sprite sprite = this._bonusIconAtlas.GetSprite(this._bonusItemMetaData[i].iconType);
				if (sprite != null)
				{
					GameObject gameObject2 = new GameObject(this._bonusItemMetaData[i].iconType);
					gameObject2.layer = gameObject.layer;
					gameObject2.transform.parent = gameObject.transform;
					gameObject2.transform.localScale = new Vector3(sprite.outer.width, sprite.outer.height, 1f);
					gameObject2.transform.localRotation = Quaternion.identity;
					UISprite uisprite = gameObject2.AddComponent<UISprite>();
					uisprite.pivot = UIWidget.Pivot.TopLeft;
					uisprite.atlas = this._bonusIconAtlas;
					uisprite.spriteName = this._bonusItemMetaData[i].iconType;
					uisprite.color = Color.white;
					uisprite.depth = 5;
					gameObject2.transform.localPosition = new Vector3(this._bonusItemMetaData[i].itemLabel.gameObject.transform.localPosition.x - gameObject2.transform.localScale.x - 20f, this._bonusItemMetaData[i].itemLabel.transform.localPosition.y, 5f);
				}
			}
			this._totalSoftBonus += (int)this._bonusItemMetaData[i].itemValue;
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f)
		{
			this._totalSoftBonus += Mathf.RoundToInt((float)this._totalSoftBonus * Tuning.Instance.PremiumAccountCoinsBonus);
		}
		this._bonusTotal.text = "--";
		this._bonusIcon.SetActive(this._totalSoftBonus > 0);
		this.DockBonusIconToText(true);
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x0008FBD4 File Offset: 0x0008DDD4
	private void DockBonusIconToText(bool bOverride = false)
	{
		if (this._bonusTotal == null)
		{
			return;
		}
		float num = NGUIMath.CalculateRelativeWidgetBounds(this._bonusTotal.transform).size.x * this._bonusTotal.transform.localScale.x;
		float num2 = this._bonusTotal.transform.localPosition.x - num - 20f;
		if (bOverride || num2 < this._bonusIcon.transform.localPosition.x)
		{
			this._bonusIcon.transform.localPosition = new Vector3(num2, this._bonusIcon.transform.localPosition.y, this._bonusIcon.transform.localPosition.z);
		}
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x0008FCC0 File Offset: 0x0008DEC0
	private void AnimateBonusStats(ref float curDelay)
	{
		this._bonusAnimRows[0].SetActive(true);
		this.FadeAndShift(this._bonusAnimRows[0], curDelay, this.textFadeInDuration, true, true);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._bonusBox, "BonusRow");
		this.FadeAndShift(objectExactMatch, curDelay, this.textFadeInDuration, true, false);
		curDelay += this.bonusItemAnimStaggerTime;
		int runningSoftTotal = 0;
		for (int i = 0; i < this._bonusItemMetaData.Length; i++)
		{
			GameObject gameObject = this._bonusAnimRows[i + 1];
			gameObject.SetActive(true);
			this.FadeAndShift(gameObject, curDelay, this.textFadeInDuration, true, true);
			ResultsUI.BonusMetaData bonusMetaData = this._bonusItemMetaData[i];
			float num = curDelay + this.textFadeInDuration / 2f;
			AudioEmitter audioEmitter = ((bonusMetaData.itemValue <= 0f) ? null : this._emitter);
			this._textAnimations.Add(AnimateText.Do(bonusMetaData.itemValueLabel, 0f, bonusMetaData.itemValue, string.Empty, null, bonusMetaData.animType, bonusMetaData.animDuration, num, null, audioEmitter));
			num += bonusMetaData.animDuration;
			int runningSoftTotal2 = runningSoftTotal;
			runningSoftTotal += (int)bonusMetaData.itemValue;
			audioEmitter = ((runningSoftTotal2 >= runningSoftTotal) ? null : this._emitter);
			this._textAnimations.Add(AnimateText.Do(this._bonusTotal, (float)runningSoftTotal2, (float)runningSoftTotal, string.Empty, null, AnimateText.Formatting.Int, 0.4f, num, SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
			{
				this._generalEmitter.Play(this._textSlide);
			}), audioEmitter));
			curDelay += this.bonusItemAnimStaggerTime + 0.4f;
		}
		this._textAnimations[this._textAnimations.Count - 1].OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			this._bBonusTotalAnimFinished = true;
			if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f)
			{
				AnimateText.Do(this._bonusTotal, (float)runningSoftTotal, (float)this._totalSoftBonus, string.Empty, null, AnimateText.Formatting.Int, 0.4f, 0f, SafeAction.Wrap<UILabel>(this, delegate(UILabel lab)
				{
					this.StartCoroutine("ShowEliteCoinBonusTotal");
				}), null);
			}
			else
			{
				this.StartCoroutine("ShowEliteCoinBonusTotal");
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._bonusBox, "VipCoinsContainer");
			if (objectExactMatch2 == null)
			{
				global::EB.Debug.LogError("cannot find VipCoinsContainer", new object[0]);
			}
			foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(objectExactMatch2))
			{
				uiwidget.alpha = 1f;
			}
			this.DoVipStamp(objectExactMatch2);
		});
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x0008FEB8 File Offset: 0x0008E0B8
	protected IEnumerator ShowEliteCoinBonusTotal()
	{
		float delay = 1f;
		if (Profile.Instance.Recipe.IsCurrentlyElite() && Tuning.Instance.EliteCarCoinBonus > 0f)
		{
			yield return new WaitForSeconds(delay);
			GameObject vipObj = Util.GetObjectExactMatch(this._bonusBox, "VipCoinsContainer");
			GameObject eliteObj = Util.GetObjectExactMatch(this._bonusBox, "EliteCoinsContainer");
			NGUITools.SetActive(vipObj, false);
			int newTotalSoftBonus = this._totalSoftBonus + Mathf.RoundToInt((float)this._totalSoftBonus * Tuning.Instance.EliteCarCoinBonus);
			AnimateText.Do(this._bonusTotal, (float)this._totalSoftBonus, (float)newTotalSoftBonus, string.Empty, null, AnimateText.Formatting.Int, 0.4f, 0f, SafeAction.Wrap<UILabel>(this, delegate(UILabel lab)
			{
				this.GlowText(this._bonusTotal);
			}), null);
			foreach (UIWidget w in Util.FindAllComponents<UIWidget>(eliteObj))
			{
				w.alpha = 1f;
			}
			this.DoEliteStamp(eliteObj);
		}
		else
		{
			this.GlowText(this._bonusTotal);
		}
		yield break;
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x0008FED4 File Offset: 0x0008E0D4
	protected IEnumerator ShowEliteXPBonusTotal()
	{
		float delay = 1f;
		if (Profile.Instance.Recipe.IsCurrentlyElite() && Tuning.Instance.EliteCarXPBonus > 0f)
		{
			yield return new WaitForSeconds(delay);
			GameObject vipObj = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
			GameObject eliteObj = Util.GetObjectExactMatch(this._topInfo, "EliteContainer");
			NGUITools.SetActive(vipObj, false);
			foreach (UIWidget w in Util.FindAllComponents<UIWidget>(eliteObj))
			{
				w.alpha = 1f;
			}
			this.DoEliteStamp(eliteObj);
		}
		yield break;
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x0008FEF0 File Offset: 0x0008E0F0
	protected void GlowText(UILabel label)
	{
		this._generalEmitter.Play(this._textFlash);
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * this.textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this.textGlowScaleEnd;
		tweenScale.duration = this.textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this.textGlowAlphaStart;
		tweenAlpha.to = this.textGlowAlphaEnd;
		tweenAlpha.duration = this.textGlowDurationSecs;
		tweenAlpha.enabled = true;
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x00090050 File Offset: 0x0008E250
	private void SetupCompetitiveStatsPanel()
	{
		this._playerTime = Util.GetObjectExactMatch(this._statPanel, "Player_Time_Label").GetComponent<UILabel>();
		this._opponentTime = Util.GetObjectExactMatch(this._statPanel, "Opponent_Time_Label").GetComponent<UILabel>();
		this._difference = Util.GetObjectExactMatch(this._statPanel, "Difference_Lbl").GetComponent<UILabel>();
		this._playerNameLabel = Util.GetObjectExactMatch(this._statPanel, "Player_Label").GetComponent<UILabel>();
		this._opponentNameLabel = Util.GetObjectExactMatch(this._statPanel, "Opponent_Label").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._statPanelAnimRows[0], "Glow");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._statPanelAnimRows[0], "PlayerGlow");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._statPanelAnimRows[0], "OpponentGlow");
		if (RaceManager.Instance.LocalPlayerController.FinishTime <= RaceManager.Instance.AiPlayerController.FinishTime)
		{
			this._playerTime.color = Color.white;
			this._opponentTime.color = new Color(1f, 1f, 1f, 0.5f);
			objectExactMatch.SetActive(true);
			objectExactMatch2.SetActive(false);
			objectExactMatch3.SetActive(false);
		}
		else if (RaceManager.Instance.LocalPlayerController.FinishTime == 0f && RaceManager.Instance.LocalPlayerController.FinishTime == 0f)
		{
			this._playerTime.color = new Color(1f, 1f, 1f, 0.5f);
			this._opponentTime.color = new Color(1f, 1f, 1f, 0.5f);
			objectExactMatch.SetActive(false);
			objectExactMatch2.SetActive(false);
			objectExactMatch3.SetActive(false);
		}
		else
		{
			this._playerTime.color = new Color(1f, 1f, 1f, 0.5f);
			this._opponentTime.color = Color.white;
			objectExactMatch.SetActive(false);
			objectExactMatch2.SetActive(false);
			objectExactMatch3.SetActive(false);
		}
		this._playerTime.text = " ";
		this._opponentTime.text = " ";
		this._difference.text = " ";
		this._difference.color = ((!RaceManager.Instance.HasPlayerWon()) ? Color.red : Color.green);
		Color white = Color.white;
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
		{
			this._playerNameLabel.text = Hub.Instance.LoginManager.LocalUser.Name;
			User user = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				this._opponentNameLabel.text = user.Name;
			}
		}
		for (int i = 0; i < this._statItemMetaData.Length; i++)
		{
			bool flag;
			bool flag2;
			if (this._resultType == ResultsUI.ResultType.DRIFT || this._resultType == ResultsUI.ResultType.WAREHOUSE || this._resultType == ResultsUI.ResultType.DRIFT_LAP)
			{
				if (i == 0 || i == 2 || i == 6)
				{
					flag = (this._statItemMetaData[i].playerValue > this._statItemMetaData[i].otherValue && this._statItemMetaData[i].playerValue != 0f) || (this._statItemMetaData[i].otherValue == 0f && this._statItemMetaData[i].playerValue != 0f);
					flag2 = (this._statItemMetaData[i].otherValue > this._statItemMetaData[i].playerValue && this._statItemMetaData[i].otherValue != 0f) || (this._statItemMetaData[i].playerValue == 0f && this._statItemMetaData[i].otherValue != 0f);
				}
				else
				{
					flag = (this._statItemMetaData[i].playerValue < this._statItemMetaData[i].otherValue && this._statItemMetaData[i].playerValue != 0f) || (this._statItemMetaData[i].otherValue == 0f && this._statItemMetaData[i].playerValue != 0f);
					flag2 = (this._statItemMetaData[i].otherValue < this._statItemMetaData[i].playerValue && this._statItemMetaData[i].otherValue != 0f) || (this._statItemMetaData[i].playerValue == 0f && this._statItemMetaData[i].otherValue != 0f);
				}
			}
			else if (i == 0)
			{
				flag = (this._statItemMetaData[i].playerValue > this._statItemMetaData[i].otherValue && this._statItemMetaData[i].playerValue != 0f) || (this._statItemMetaData[i].otherValue == 0f && this._statItemMetaData[i].playerValue != 0f);
				flag2 = (this._statItemMetaData[i].otherValue > this._statItemMetaData[i].playerValue && this._statItemMetaData[i].otherValue != 0f) || (this._statItemMetaData[i].playerValue == 0f && this._statItemMetaData[i].otherValue != 0f);
			}
			else
			{
				flag = (this._statItemMetaData[i].playerValue < this._statItemMetaData[i].otherValue && this._statItemMetaData[i].playerValue != 0f) || (this._statItemMetaData[i].otherValue == 0f && this._statItemMetaData[i].playerValue != 0f);
				flag2 = (this._statItemMetaData[i].otherValue < this._statItemMetaData[i].playerValue && this._statItemMetaData[i].otherValue != 0f) || (this._statItemMetaData[i].playerValue == 0f && this._statItemMetaData[i].otherValue != 0f);
			}
			this._statItemMetaData[i].playerValueLabel.color = ((!flag) ? new Color(1f, 1f, 1f, 0.5f) : white);
			this._statItemMetaData[i].otherValueLabel.color = ((!flag2) ? new Color(1f, 1f, 1f, 0.5f) : white);
			int num = (i + 1) * 2;
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._statPanel, "AnimRow" + num);
			Util.GetObjectExactMatch(objectExactMatch4, "PlayerGlow").SetActive(false);
			Util.GetObjectExactMatch(objectExactMatch4, "OpponentGlow").SetActive(false);
		}
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x00090814 File Offset: 0x0008EA14
	private void AnimateLapStats(ref float curDelay)
	{
		global::EB.Action<UILabel> action = new global::EB.Action<UILabel>(this.OnStatLabelAnimationComplete);
		for (int i = 1; i < this._statPanelAnimRows.Count; i++)
		{
			if (this._statPanelAnimRows[i].activeSelf)
			{
				this.FadeAndShift(this._statPanelAnimRows[i], curDelay, this.textFadeInDuration, true, false);
				if (i % 2 == 1)
				{
					int num = i / 2;
					ResultsUI.StatMetaData statMetaData = this._statItemMetaData[num];
					this.statShouldInvokeCallback.Add(statMetaData.playerValueLabel, true);
					this._textAnimations.Add(AnimateText.Do(statMetaData.playerValueLabel, 0f, statMetaData.playerValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay + this.textFadeInDuration, SafeAction.Wrap<UILabel>(this, action), this._emitter));
				}
				curDelay += this.statItemAnimStaggerTime;
			}
		}
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x000908F4 File Offset: 0x0008EAF4
	private void AnimateSpeedTrapStats(ref float curDelay)
	{
		for (int i = 1; i < this._statPanelAnimRows.Count; i++)
		{
			if (this._statPanelAnimRows[i].activeSelf)
			{
				this.FadeAndShift(this._statPanelAnimRows[i], curDelay, this.textFadeInDuration, true, false);
				if (i % 2 == 1)
				{
					int num = i / 2;
					ResultsUI.StatMetaData statMetaData = this._statItemMetaData[num];
					this._textAnimations.Add(AnimateText.Do(statMetaData.playerValueLabel, 0f, statMetaData.playerValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay, null, this._emitter));
				}
				curDelay += this.statItemAnimStaggerTime;
			}
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x000909A8 File Offset: 0x0008EBA8
	private void AnimateCompetitiveStats(ref float curDelay)
	{
		string text = ((!RaceManager.Instance.HasPlayerWon()) ? "+" : string.Empty);
		float num = (float)Math.Round((double)RaceManager.Instance.LocalPlayerController.FinishTime, 3);
		float num2 = (float)Math.Round((double)RaceManager.Instance.AiPlayerController.FinishTime, 3);
		if (num2 == 0f)
		{
			float num3 = (RaceManager.Instance.RaceTrackInfo._totalTrackLength - RaceManager.Instance.AiCarController.DistanceTravelled) / RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale;
			if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				int num4 = RaceManager.Instance.RaceData.heistGateTimes.Length;
				num3 = (RaceManager.Instance.RaceTrackInfo._totalTrackLength * (float)num4 - RaceManager.Instance.AiCarController.DistanceTravelled) / RaceManager.Instance.AiPlayerController.TopSpeedInUserSettingScale;
			}
			global::EB.Debug.Log("OPPONENT HAS NOT FINISHED RACE YET!", new object[0]);
			global::EB.Debug.Log("CALCULATING REMAINING AI TIME: " + num3, new object[0]);
			num2 = RaceManager.Instance.AiPlayerController.TotalRaceTime + num3;
			global::EB.Debug.Log("ESTIMATED OPPONENT FINISHT TIME: " + num2, new object[0]);
			RaceManager.Instance.AiPlayerController.FinishTime = num2;
		}
		float num5 = num - num2;
		this.statShouldInvokeCallback.Add(this._playerTime, num5 < 0f);
		global::EB.Action<UILabel> action = new global::EB.Action<UILabel>(this.OnPlayerTimeAnimComplete);
		this._textAnimations.Add(AnimateText.Do(this._playerTime, 0f, num, string.Empty, null, AnimateText.Formatting.SecondsThreeDecimal, 0f, curDelay, SafeAction.Wrap<UILabel>(this, action), this._emitter));
		this.statShouldInvokeCallback.Add(this._opponentTime, num5 > 0f);
		global::EB.Action<UILabel> action2 = new global::EB.Action<UILabel>(this.OnOpponentTimeAnimComplete);
		this._textAnimations.Add(AnimateText.Do(this._opponentTime, 0f, num2, string.Empty, null, AnimateText.Formatting.SecondsThreeDecimal, 0f, curDelay, SafeAction.Wrap<UILabel>(this, action2), this._emitter));
		this._textAnimations.Add(AnimateText.Do(this._difference, 0f, num5, text, null, AnimateText.Formatting.SecondsThreeDecimal, 0.8f, curDelay, null, this._emitter));
		curDelay += this.statItemAnimStaggerTime;
		for (int i = 0; i < this._statPanelAnimRows.Count; i++)
		{
			if (this._statPanelAnimRows[i].activeSelf)
			{
				this.FadeAndShift(this._statPanelAnimRows[i], curDelay, this.textFadeInDuration, true, false);
				if (i > 0 && i % 2 == 0)
				{
					int num6 = i / 2 - 1;
					ResultsUI.StatMetaData statMetaData = this._statItemMetaData[num6];
					bool flag;
					bool flag2;
					if (statMetaData.higherIsBetter)
					{
						flag = (statMetaData.playerValue > statMetaData.otherValue && statMetaData.playerValue != 0f) || (statMetaData.otherValue == 0f && statMetaData.playerValue != 0f);
						flag2 = (statMetaData.otherValue > statMetaData.playerValue && statMetaData.otherValue != 0f) || (statMetaData.playerValue == 0f && statMetaData.otherValue != 0f);
					}
					else
					{
						flag = (statMetaData.playerValue < statMetaData.otherValue && statMetaData.playerValue != 0f) || (statMetaData.otherValue == 0f && statMetaData.playerValue != 0f);
						flag2 = (statMetaData.otherValue < statMetaData.playerValue && statMetaData.otherValue != 0f) || (statMetaData.playerValue == 0f && statMetaData.otherValue != 0f);
					}
					this.statShouldInvokeCallback.Add(statMetaData.playerValueLabel, flag);
					global::EB.Action<UILabel> action3 = new global::EB.Action<UILabel>(this.OnStatLabelAnimationComplete);
					this._textAnimations.Add(AnimateText.Do(statMetaData.playerValueLabel, 0f, statMetaData.playerValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay + this.textFadeInDuration, SafeAction.Wrap<UILabel>(this, action3), this._emitter));
					this.statShouldInvokeCallback.Add(statMetaData.otherValueLabel, flag2);
					this._textAnimations.Add(AnimateText.Do(statMetaData.otherValueLabel, 0f, statMetaData.otherValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay + this.textFadeInDuration, SafeAction.Wrap<UILabel>(this, action3), this._emitter));
				}
				curDelay += this.statItemAnimStaggerTime;
			}
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00090EA0 File Offset: 0x0008F0A0
	private void OnStatLabelAnimationComplete(UILabel label)
	{
		if (this.statShouldInvokeCallback.ContainsKey(label) && this.statShouldInvokeCallback[label])
		{
			this.GlowText(label);
			string text = ((!label.gameObject.name.StartsWith("Other")) ? "PlayerGlow" : "OpponentGlow");
			GameObject objectExactMatch = Util.GetObjectExactMatch(label.gameObject.transform.parent.gameObject, text);
			if (objectExactMatch != null)
			{
				objectExactMatch.SetActive(true);
			}
		}
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x00090F30 File Offset: 0x0008F130
	private void OnPlayerTimeAnimComplete(UILabel label)
	{
		if (RaceManager.Instance.HasPlayerWon())
		{
			Util.GetObjectExactMatch(label.gameObject.transform.parent.gameObject, "PlayerGlow").SetActive(true);
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x00090F74 File Offset: 0x0008F174
	private void OnOpponentTimeAnimComplete(UILabel label)
	{
		if (!RaceManager.Instance.HasPlayerWon())
		{
			Util.GetObjectExactMatch(label.gameObject.transform.parent.gameObject, "OpponentGlow").SetActive(true);
		}
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00090FB8 File Offset: 0x0008F1B8
	private void AnimateHeistStats(ref float curDelay)
	{
		this.FadeAndShift(this._statPanelAnimRows[0], curDelay, this.textFadeInDuration, true, false);
		this._textAnimations.Add(AnimateText.Do(this._playerTime, 0f, this._statItemMetaData[this._statItemMetaData.Length - 1].playerValue, string.Empty, null, AnimateText.Formatting.SecondsThreeDecimal, 0.8f, curDelay, null, this._emitter));
		curDelay += this.statItemAnimStaggerTime;
		for (int i = 1; i < this._statPanelAnimRows.Count; i++)
		{
			if (this._statPanelAnimRows[i].activeSelf)
			{
				this.FadeAndShift(this._statPanelAnimRows[i], curDelay, this.textFadeInDuration, true, false);
				if (i > 0 && i % 2 == 0)
				{
					int num = i / 2 - 1;
					ResultsUI.StatMetaData statMetaData = this._statItemMetaData[num];
					this._textAnimations.Add(AnimateText.Do(statMetaData.playerValueLabel, 0f, statMetaData.playerValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay, null, this._emitter));
					this._textAnimations.Add(AnimateText.Do(statMetaData.otherValueLabel, 0f, statMetaData.otherValue, null, null, statMetaData.animType, statMetaData.animDuration, curDelay, null, this._emitter));
				}
				curDelay += this.statItemAnimStaggerTime;
			}
		}
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0009111C File Offset: 0x0008F31C
	private void AnimateWarehouseStats(ref float curDelay)
	{
		this.FadeAndShift(this._statPanelAnimRows[0], curDelay, this.textFadeInDuration, true, false);
		float num = RaceManager.Instance.LocalPlayerController.FinishTime - RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).heistGateTimes[0];
		float finishTime = RaceManager.Instance.LocalPlayerController.FinishTime;
		this._textAnimations.Add(AnimateText.Do(this._playerTime, 0f, finishTime, string.Empty, null, AnimateText.Formatting.SecondsThreeDecimal, 0.4f, curDelay, null, this._emitter));
		this._textAnimations.Add(AnimateText.Do(this._difference, 0f, num, string.Empty, null, AnimateText.Formatting.SecondsThreeDecimal, 0.4f, curDelay, null, this._emitter));
		for (int i = 1; i < this._statPanelAnimRows.Count; i++)
		{
			if (this._statPanelAnimRows[i].activeSelf)
			{
				this.FadeAndShift(this._statPanelAnimRows[i], curDelay, this.textFadeInDuration, true, false);
				if (i > 0 && i % 2 == 0)
				{
					int num2 = i / 2 - 1;
					this._textAnimations.Add(AnimateText.Do(this._statItemMetaData[num2].playerValueLabel, 0f, this._statItemMetaData[num2].playerValue, null, null, this._statItemMetaData[num2].animType, this._statItemMetaData[num2].animDuration, curDelay + this.textFadeInDuration, null, this._emitter));
				}
				curDelay += this.statItemAnimStaggerTime;
			}
		}
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x000912A8 File Offset: 0x0008F4A8
	private void SetupSinglePlayerDriverPanel()
	{
		this._singleDriverPanel.SetActive(true);
		UILabel component = Util.GetObjectExactMatch(this._singleDriverPanel, "Player_PI").GetComponent<UILabel>();
		int num = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		component.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(RaceManager.Instance.PlayerCarRecipe).ToString();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._singleDriverPanel, "Player_PI_Icon");
		objectExactMatch.GetComponent<UISprite>().color = Tuning.Instance.TierColors[num];
		UITexture component2 = Util.GetObjectExactMatch(this._singleDriverPanel, "Texture_Player").GetComponent<UITexture>();
		component2.mainTexture = PhotoManager.Instance.GetPhoto("player");
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x0009137C File Offset: 0x0008F57C
	private void SetupDoublePlayerDriverPanel()
	{
		this._doubleDriverPanel.SetActive(true);
		UILabel component = Util.GetObjectExactMatch(this._doubleDriverPanel, "Player_PI").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(this._doubleDriverPanel, "Opponent_PI").GetComponent<UILabel>();
		string engineUpgradeIndexString = RaceManager.Instance.AiCarGameObject.GetComponentInChildren<CarEngineUpgrade>().EngineUpgradeIndexString;
		int num = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		component.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(RaceManager.Instance.PlayerCarRecipe).ToString();
		GameObject gameObject = Util.GetObjectExactMatch(this._doubleDriverPanel, "Player_PI_Icon");
		gameObject.GetComponent<UISprite>().color = Tuning.Instance.TierColors[num];
		num = (int)RaceManager.Instance.AiCarRecipe.CarClass;
		num = Mathf.Clamp(num, 0, Tuning.Instance.TierColors.Length - 1);
		component2.text = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(RaceManager.Instance.AiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId)).ToString();
		gameObject = Util.GetObjectExactMatch(this._doubleDriverPanel, "Opponent_PI_Icon");
		gameObject.GetComponent<UISprite>().color = Tuning.Instance.TierColors[num];
		this._playerWinRibbon.SetActive(RaceManager.Instance.HasPlayerWon());
		this._opponentWinRibbon.SetActive(!RaceManager.Instance.HasPlayerWon());
		UITexture component3 = Util.GetObjectExactMatch(this._doubleDriverPanel, "Texture_Player").GetComponent<UITexture>();
		component3.mainTexture = PhotoManager.Instance.GetPhoto("player");
		UITexture component4 = Util.GetObjectExactMatch(this._doubleDriverPanel, "Texture_AI").GetComponent<UITexture>();
		component4.mainTexture = PhotoManager.Instance.GetPhoto("ai");
		if (RaceManager.Instance.HasPlayerWon())
		{
			this._opponentGradient.SetActive(false);
		}
		else
		{
			this._playerGradient.SetActive(false);
		}
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00091590 File Offset: 0x0008F790
	private IEnumerator AnimateIn()
	{
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		ScreenManager.Instance.BroadcastMessage("ShowBackButton", false, SendMessageOptions.DontRequireReceiver);
		ClosingBG closingBG = this._animBG.GetComponent<ClosingBG>();
		float curDelay = closingBG._bounceAnimDuration + closingBG._closeAnimDuration;
		this._ezAnimations.Add(AnimatePosition.Do(this._title, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._title].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._title].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null));
		this._ezAnimations.Add(AnimatePosition.Do(this._xpBar, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._xpBar].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._xpBar].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay + 0.1f, null, null));
		curDelay += 0.4f;
		float BOUNCE_DISTANCE = 30f;
		this._ezAnimations.Add(AnimatePosition.Do(this._statsBox, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._statsBox].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._statsBox].position + new Vector3(-160f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim1)
		{
			this._generalEmitter.Play(this._panelTransition);
		}), null));
		curDelay += 0.4f;
		if (this._doubleDriverPanel.activeSelf)
		{
			GameObject winFlag = ((!this._playerWinRibbon.activeSelf) ? this._opponentWinRibbon : this._playerWinRibbon);
			Vector3 origPos = ((!this._playerWinRibbon.activeSelf) ? this._targetAnimStates[this._opponentWinRibbon].position : this._targetAnimStates[this._playerWinRibbon].position);
			this._ezAnimations.Add(AnimatePosition.Do(winFlag, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(0f, 40f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, curDelay, null, null));
			GameObject light = Util.GetObjectExactMatch(this._statsBox, "Light");
			this.FadeAndShift(light, curDelay, 0.2f, true, false);
			if (RaceManager.Instance.HasPlayerWon())
			{
				this.FadeAndShift(this._playerGradient, curDelay, 0.4f, true, false);
			}
			else
			{
				this.FadeAndShift(this._opponentGradient, curDelay, 0.4f, true, false);
			}
			TweenAlpha ta = this._versus.AddComponent<TweenAlpha>();
			ta.from = 0f;
			ta.to = this._versus.GetComponent<UILabel>().alpha;
			ta.duration = 0.4f;
			ta.delay = curDelay;
			ta.Reset();
			this._tweenAnimations.Add(ta);
			TweenScale ts = this._versus.AddComponent<TweenScale>();
			ts.from = this._versus.transform.localScale * 4f;
			ts.to = this._versus.transform.localScale;
			ts.duration = 0.4f;
			ts.delay = curDelay;
			ts.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener tween)
			{
				this.GlowText(this._versus.GetComponent<UILabel>());
			});
			ts.Reset();
			this._tweenAnimations.Add(ts);
			curDelay += 0.4f;
		}
		switch (this._resultType)
		{
		case ResultsUI.ResultType.DRAG:
		case ResultsUI.ResultType.DRIFT:
		case ResultsUI.ResultType.DRIFT_LAP:
			this.AnimateCompetitiveStats(ref curDelay);
			break;
		case ResultsUI.ResultType.HEIST:
			this.AnimateHeistStats(ref curDelay);
			break;
		case ResultsUI.ResultType.WAREHOUSE:
			this.AnimateWarehouseStats(ref curDelay);
			break;
		case ResultsUI.ResultType.LAP:
			this.AnimateLapStats(ref curDelay);
			break;
		case ResultsUI.ResultType.SPEED_TRAP:
			this.AnimateSpeedTrapStats(ref curDelay);
			break;
		default:
			global::EB.Debug.LogError("Unhandled _resultType in ResultsUI.AnimateIn(): '{0}'", new object[] { this._resultType });
			break;
		}
		curDelay += 0.4f;
		Vector3 bonusBoxOrigPos = this._targetAnimStates[this._bonusBox].position;
		Vector3 statsBoxOrigPos = this._targetAnimStates[this._statsBox].position;
		this._ezAnimations.Add(AnimatePosition.Do(this._bonusBox, EZAnimation.ANIM_MODE.FromTo, bonusBoxOrigPos + new Vector3(-2000f, 0f, 0f), bonusBoxOrigPos + new Vector3(-160f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._generalEmitter.Play(this._panelTransition);
		})));
		curDelay += 0.4f;
		this._ezAnimations.Add(AnimatePosition.Do(this._bonusBox, EZAnimation.ANIM_MODE.FromTo, bonusBoxOrigPos + new Vector3(-160f, 0f, 0f), bonusBoxOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, curDelay, null, null));
		this._ezAnimations.Add(AnimatePosition.Do(this._statsBox, EZAnimation.ANIM_MODE.FromTo, statsBoxOrigPos + new Vector3(-160f, 0f, 0f), statsBoxOrigPos + new Vector3(BOUNCE_DISTANCE, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, curDelay, null, null));
		curDelay += 0.2f;
		this._ezAnimations.Add(AnimatePosition.Do(this._statsBox, EZAnimation.ANIM_MODE.FromTo, statsBoxOrigPos + new Vector3(BOUNCE_DISTANCE, 0f, 0f), statsBoxOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.1f, curDelay, null, null));
		curDelay += 0.1f;
		this.AnimateBonusStats(ref curDelay);
		base.StartCoroutine("AnimateXPBar", curDelay);
		this._ezAnimations.Add(AnimatePosition.Do(this._shareButton, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._shareButton].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._shareButton].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null));
		this._ezAnimations.Add(AnimatePosition.Do(this._restartButton, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._restartButton].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._restartButton].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null));
		curDelay += 0.1f;
		this._ezAnimations.Add(AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, this._targetAnimStates[this._nextButton].position + new Vector3(2000f, 0f, 0f), this._targetAnimStates[this._nextButton].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			if (!this._animFinished)
			{
				Profile.Instance.GrantCachedRewards("result");
			}
			this._animFinished = true;
			this.SignalAnimationComplete();
		})));
		while (!closingBG.AnimationFinished)
		{
			yield return new WaitForFixedUpdate();
		}
		this.StopDirectorCamera();
		this._menuIsSkippable = true;
		yield break;
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x000915AC File Offset: 0x0008F7AC
	private void SignalAnimationComplete()
	{
		switch (this._resultType)
		{
		case ResultsUI.ResultType.DRAG:
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDragResultsFinished", typeof(SequenceEvent_GameEvent));
			break;
		case ResultsUI.ResultType.DRIFT:
		case ResultsUI.ResultType.DRIFT_LAP:
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftResultsFinished", typeof(SequenceEvent_GameEvent));
			break;
		}
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x0009162C File Offset: 0x0008F82C
	private IEnumerator AnimateTournamentXp()
	{
		NGUITools.SetActive(this._tournamentXp, true);
		UIUtils.SetLabelContents(this._tournamentXp, "Label_TournamentXp", Localizer.Format("ID_UI_TOURNAMENT_XP", new object[] { this._tournamentScore }));
		StampAnimation anim = this._tournamentXp.GetComponent<StampAnimation>();
		anim.Begin(1f, false);
		float waitTime = anim._downScaleDuration + anim._bounceDuration + this.tournamentXpHoldTime;
		yield return new WaitForSeconds(waitTime);
		this._xpAnimFinished = true;
		NGUITools.SetActive(this._tournamentXp, false);
		yield break;
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00091648 File Offset: 0x0008F848
	private void Update()
	{
		if (!this._animFinished && this._menuIsSkippable && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()))
		{
			this.FinishAnimations();
		}
		if (!this._bBonusTotalAnimFinished)
		{
			this.DockBonusIconToText(false);
		}
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x000916A4 File Offset: 0x0008F8A4
	private void FinishAnimations()
	{
		global::EB.Debug.Log("FINISH ANIMATIONS", new object[0]);
		base.StopCoroutine("AnimateIn");
		ClosingBG component = this._animBG.GetComponent<ClosingBG>();
		component.FinishAnimations();
		List<EZAnimation> list = new List<EZAnimation>(this._ezAnimations);
		foreach (EZAnimation ezanimation in list)
		{
			ezanimation.End();
		}
		List<AnimateText.TextAnimation> list2 = new List<AnimateText.TextAnimation>(this._textAnimations);
		foreach (AnimateText.TextAnimation textAnimation in list2)
		{
			textAnimation.End();
		}
		foreach (UITweener uitweener in this._tweenAnimations)
		{
			uitweener.enabled = false;
			TweenAlpha tweenAlpha = uitweener as TweenAlpha;
			if (null != tweenAlpha)
			{
				UIWidget component2 = uitweener.gameObject.GetComponent<UIWidget>();
				component2.alpha = tweenAlpha.to;
				if (tweenAlpha.onFinished != null)
				{
					tweenAlpha.onFinished(tweenAlpha);
				}
			}
			TweenPosition tweenPosition = uitweener as TweenPosition;
			if (null != tweenPosition)
			{
				uitweener.gameObject.transform.localPosition = tweenPosition.to;
				if (tweenPosition.onFinished != null)
				{
					tweenPosition.onFinished(tweenPosition);
				}
			}
			TweenScale tweenScale = uitweener as TweenScale;
			if (null != tweenScale)
			{
				uitweener.gameObject.transform.localScale = tweenScale.to;
				if (tweenScale.onFinished != null)
				{
					tweenScale.onFinished(tweenScale);
				}
			}
		}
		this.DockBonusIconToText(true);
		if (!this._animFinished)
		{
			Profile.Instance.GrantCachedRewards("result");
		}
		this._animFinished = true;
		this.SignalAnimationComplete();
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountXpBonus > 0f)
		{
			base.StopCoroutine("AnimateXPBar");
			UILabel uilabel = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label").GetComponent<UILabel>();
			this._textAnimations.Add(AnimateText.Do(uilabel, (float)this._xpReward, (float)Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus)), "+", null, AnimateText.Formatting.Int, 0.8f, this.vipBonusDelay / 2f, null, this._emitter));
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus));
			this.DoVipStamp();
			if (Tuning.Instance.PremiumAccountCoinsBonus > 0f)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._bonusBox, "VipCoinsContainer");
				this.DoVipStamp(objectExactMatch);
			}
		}
		if (Profile.Instance.Recipe.IsCurrentlyElite() && Tuning.Instance.EliteCarXPBonus > 0f)
		{
			base.StopCoroutine("AnimateXPBar");
			UILabel uilabel = Util.GetObjectExactMatch(this._topInfo, "XP_Added_Label").GetComponent<UILabel>();
			this._textAnimations.Add(AnimateText.Do(uilabel, (float)this._xpReward, (float)Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.EliteCarXPBonus)), "+", null, AnimateText.Formatting.Int, 0.8f, this.vipBonusDelay / 2f + this.eliteBonusDelay / 2f, null, this._emitter));
			this._xpReward = Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.EliteCarXPBonus));
			base.StartCoroutine("ShowEliteXPBonusTotal");
		}
		this.CalculateNewXpAndLevel();
		this.ForceXPBar();
		this.StopDirectorCamera();
		this._menuIsSkippable = true;
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x00091AE8 File Offset: 0x0008FCE8
	protected void DoVipStamp()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._topInfo, "VipContainer");
		this.DoVipStamp(objectExactMatch);
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x00091B10 File Offset: 0x0008FD10
	private void DoVipStamp(GameObject vipContainer)
	{
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f && vipContainer != null)
		{
			StampAnimation component = vipContainer.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, true);
			}
			else
			{
				global::EB.Debug.LogError("Cannot find stamp animation in " + vipContainer, new object[0]);
			}
		}
		else if (Tuning.Instance.EliteCarCoinBonus > 0f)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._bonusBox, "EliteCoinsContainer");
			this.DoEliteStamp(objectExactMatch);
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x00091BB8 File Offset: 0x0008FDB8
	private void DoEliteStamp(GameObject eliteContainer)
	{
		if (Profile.Instance.Recipe.IsCurrentlyElite() && (Tuning.Instance.EliteCarCoinBonus > 0f || Tuning.Instance.EliteCarXPBonus > 0f) && eliteContainer != null)
		{
			StampAnimation component = eliteContainer.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, true);
			}
			else
			{
				global::EB.Debug.LogError("Cannot find stamp animation in " + eliteContainer, new object[0]);
			}
		}
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x00091C48 File Offset: 0x0008FE48
	protected float GetTotalStyleBonusCashAward()
	{
		if (!RaceManager.Instance.HasPlayerWon() || RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.DAILY)
		{
			return 0f;
		}
		float num = 0f;
		CarDB.Recipe playerCarRecipe = RaceManager.Instance.PlayerCarRecipe;
		float num2 = Tuning.Instance.CashBonusCarClassMultiplier[(int)playerCarRecipe.CarClass];
		foreach (object obj in Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)))
		{
			CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY = (CarDB.VISUAL_UPGRADE_CATEGORY)((int)obj);
			CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(playerCarRecipe.GetVisualUpgradeHash(visual_UPGRADE_CATEGORY));
			if (visualUpgradeMetaData != null)
			{
				num += num2 * visualUpgradeMetaData.visualUpgradeSoftCurrencyStyleBonus;
			}
		}
		return num;
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x00091D30 File Offset: 0x0008FF30
	private void CacheRewards()
	{
		Profile.Instance.RemoveFailsafe();
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		RaceReportingManager.Instance.ReportRaceComplete(Profile.Instance.JustFinishedRaceId, RaceManager.Instance.HasPlayerWon(), false, SafeAction.Wrap<string, Hashtable>(this, delegate(string error, Hashtable data)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (RaceManager.Instance.HasPlayerWon())
			{
				this.CacheHeistRewards();
				Profile.Instance.AddRaceWon(Profile.Instance.JustFinishedRaceId);
				this._eventPointsReward = 0;
				RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId);
				MapManager.Class @class = MapManager.GetClass(Profile.Instance.JustFinishedRaceId);
				if (raceMode == RaceDB.RACE_MODE.TEST_TRACK)
				{
					int num = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
					TournamentCarUseTracker.Instance.SetCarProgress(Profile.Instance.ActiveCarId, ++num);
					this._eventPointsReward = ((num <= 0) ? 0 : TournamentManager.Instance.GetEPForTestTrack(@class, num - 1));
					if (TournamentManager.Instance.Latest != null)
					{
						TournamentManager.Instance.Latest.score += this._eventPointsReward;
					}
				}
				Profile.Instance.UpdateRaceLeaderboard(Profile.Instance.JustFinishedRaceId, RaceManager.Instance.LocalPlayerController.FinishTime);
				int num2 = Mathf.RoundToInt((float)RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectReward * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForWin, Profile.Instance.RespectPoints));
				if (num2 > 0)
				{
					Profile.Instance.CacheRespect("result", num2);
				}
			}
			else
			{
				Profile.Instance.AddRaceLost(Profile.Instance.JustFinishedRaceId);
				int num3 = Mathf.RoundToInt((float)RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty * Tuning.Instance.GetRespectMultiplier(Tuning.Instance.RespectTableForLoss, Profile.Instance.RespectPoints));
				if (num3 < 0)
				{
					Profile.Instance.CacheRespect("result", num3);
				}
				this._eventPointsReward = 0;
			}
			AchievementManager.AddRaceFinished(Profile.Instance.JustFinishedRaceId, RaceManager.Instance.LocalPlayerController.FinishTime, RaceManager.Instance.LocalPlayerController.TopSpeedInMilesPerHour);
			if (RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.DAILY)
			{
				DailyRaceManager.Instance.RaceComplete(RaceManager.Instance.RaceData.raceID, RaceManager.Instance.HasPlayerWon());
				if (DailyRaceManager.Instance.TodaysRacesComplete())
				{
					DailyRaceManager.Instance.IncrementConsecutiveDays();
				}
				if (DailyRaceManager.Instance.JackpotWon())
				{
					bool flag = true;
					int num4 = DailyRaceManager.Instance.GetJackpotSize(flag);
					if (PremiumAccountManager.Instance.IsMember())
					{
						global::EB.Debug.Log("Adjusting jackpot size for premium membership bonus: was " + num4, new object[0]);
						num4 += Mathf.RoundToInt((float)num4 * Tuning.Instance.PremiumAccountCoinsBonus);
					}
					global::EB.Debug.LogWarning("Granting Jackpot of size " + num4, new object[0]);
					Profile.Instance.CacheSoftCurrency("result", num4);
					this._jackpotCurrency = num4;
				}
				else
				{
					this._jackpotCurrency = 0;
				}
			}
			if (!this._currencyAdded)
			{
				this._currencyAdded = true;
				Profile.Instance.CacheSoftCurrency("result", this._totalSoftBonus);
			}
			if (!this._xpAwarded)
			{
				Profile.Instance.CacheXp("result", this._xpReward);
				if (PremiumAccountManager.Instance.IsMember())
				{
					Profile.Instance.CacheXp("result", Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.PremiumAccountXpBonus));
				}
				if (Profile.Instance.Recipe.IsCurrentlyElite())
				{
					Profile.Instance.CacheXp("result", Mathf.RoundToInt((float)this._xpReward * Tuning.Instance.EliteCarXPBonus));
				}
				this._xpAwarded = true;
			}
			if (RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceWarsManager.Instance.ReportResult(RaceManager.Instance.HasPlayerWon());
			}
			else
			{
				this.ReportTournamentStats();
			}
		}));
		this.ReportDeviceInfoTelemetry();
		this.ReportRewardTelemetry();
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x00091D9C File Offset: 0x0008FF9C
	protected void OnNextClicked()
	{
		ScreenManager.Instance.CloseScreen();
		if (!this._nextClicked)
		{
			if (!RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).rewardAiCar || Profile.Instance.IsAiCarRewarded(Profile.Instance.CurrentRaceId))
			{
				this.GetReadyForGarageScene();
				return;
			}
			if (!RaceManager.Instance.HasPlayerWon())
			{
				this.GetReadyForGarageScene();
				return;
			}
			this.DestroyAiCar();
			Profile.Instance.AiCarRewarded(Profile.Instance.CurrentRaceId);
			CarManager.CarRecord newRecord = new CarManager.CarRecord();
			newRecord.recipe = CarDB.GetRecipe(RaceManager.Instance.AiCarRecipe.Name);
			newRecord.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(RaceManager.Instance.AiCarRecipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
			newRecord.recipe.SetVisualUpgradeFromVUString(RaceManager.Instance.AiCarRecipe.GetVisualUpgradeString());
			CarManager.Instance.SaveCar(newRecord, delegate(bool success)
			{
				if (success)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["car"] = newRecord.recipe.Name.Replace("car_attribute_", string.Empty);
					hashtable["race"] = Profile.Instance.CurrentRaceId;
					Telemetry.Event("custom/car_won", 1, hashtable);
					GameObject gameObject = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
					if (gameObject != null)
					{
						CarPurchasedUI component = gameObject.GetComponent<CarPurchasedUI>();
						if (component != null)
						{
							int hash = newRecord.recipe.hash;
							CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(hash);
							string friendlyName = carMetaData.friendlyName;
							string text = Localizer.Format("ID_UI_REWARD_DESC", new object[] { friendlyName });
							component.SetParamsPinkSlip(carMetaData, "ID_UI_REWARD_CONFIRM_TITLE", "ID_UI_REWARD_CONFIRM_SUB", text, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
							{
								this.GetReadyForGarageScene();
							});
						}
					}
				}
			});
		}
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x00091EC4 File Offset: 0x000900C4
	private void CacheHeistRewards()
	{
		if (Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) == 0)
		{
			string heistReward = RaceManager.Instance.RaceData.heistReward;
			int num = 0;
			if (!int.TryParse(heistReward, out num))
			{
				num = 0;
			}
			if (num > 0)
			{
				if (PremiumAccountManager.Instance.IsMember())
				{
					global::EB.Debug.Log("Adjusting heist reward for premium account bonus: was " + num, new object[0]);
					num += Mathf.RoundToInt((float)num * Tuning.Instance.PremiumAccountCoinsBonus);
				}
				global::EB.Debug.Log("Caching soft currency: " + num, new object[0]);
				Profile.Instance.CacheSoftCurrency("heist", num);
			}
			else if (!string.IsNullOrEmpty(heistReward))
			{
				global::EB.Debug.LogWarning("Unlocking " + heistReward, new object[0]);
				UnlocksManager.Instance.Unlock(heistReward);
			}
			num = 0;
			if (!int.TryParse(RaceManager.Instance.RaceData.heistHardCurrencyReward, out num))
			{
				num = 0;
			}
			if (num > 0)
			{
				global::EB.Debug.Log("Caching hard currency: " + num, new object[0]);
				Profile.Instance.CacheHardCurrency("heistHardCurrency", num);
			}
		}
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x00092000 File Offset: 0x00090200
	protected void DestroyAiCar()
	{
		if (RaceManager.Instance.AiPlayerController != null)
		{
			global::UnityEngine.Object.Destroy(RaceManager.Instance.AiPlayerController.gameObject);
		}
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00092038 File Offset: 0x00090238
	protected void GetReadyForGarageScene()
	{
		this.DestroyAiCar();
		this._nextClicked = true;
		global::EB.Sequence.Component.Activate(null, "OnRaceCompleteNextHit", typeof(SequenceEvent_GameEvent));
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
		if (raceMode != RaceDB.RACE_MODE.ONLINE && raceMode != RaceDB.RACE_MODE.RACE_WARS && raceMode != RaceDB.RACE_MODE.TEST_TRACK)
		{
			PhotoManager.Instance.RemovePhoto("sharing");
		}
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0009209C File Offset: 0x0009029C
	protected void OnShareClicked()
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

	// Token: 0x0600158F RID: 5519 RVA: 0x00092120 File Offset: 0x00090320
	protected void OnRestartClicked()
	{
		if (UserGuideManager.Instance.StartGuideOnLossRestart(SafeAction.Wrap(this, delegate
		{
			this.RestartRace();
		})))
		{
			return;
		}
		this.RestartRace();
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x00092158 File Offset: 0x00090358
	private void RestartRace()
	{
		if (!UnlocksManager.Instance.IsUnlocked("fuel"))
		{
			Profile.Instance.LastCompletedTutorialId = TutorialManager.GetCorrectedLastCompletedTutorialID(Profile.Instance.LastCompletedTutorialId);
			Setup.Instance.Restart();
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_RESULTS_CONFIRM_RESTART_TITLE", "ID_UI_RESULTS_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK && Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId))
				{
					Profile.Instance.LastCompletedTutorialId = TutorialManager.GetCorrectedLastCompletedTutorialID(Profile.Instance.LastCompletedTutorialId);
					Setup.Instance.Restart();
				}
			});
		}
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x000921D4 File Offset: 0x000903D4
	public void HideButtons(GameObject ShareButton, GameObject RestartButton)
	{
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
		if (RaceManager.Instance.HasPlayerWon() || raceMode == RaceDB.RACE_MODE.DAILY || raceMode == RaceDB.RACE_MODE.ONLINE || raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			NGUITools.SetActive(RestartButton, false);
		}
		else
		{
			NGUITools.SetActive(RestartButton, true);
		}
		ShareButton.SetActive(RaceManager.Instance.HasPlayerWon());
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			ShareButton.collider.enabled = false;
			UIWidget[] componentsInChildren = ShareButton.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x00092284 File Offset: 0x00090484
	protected void StopEngines()
	{
		RaceManager.EnableAIEngine(false);
		RaceManager.EnablePlayerEngine(false);
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x00092294 File Offset: 0x00090494
	protected void OnTournamentXPScore(int score)
	{
		this._tournamentScore = score;
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x000922A0 File Offset: 0x000904A0
	private void OnDestroy()
	{
		if (this._resultType.Equals(ResultsUI.ResultType.DRAG) || this._resultType.Equals(ResultsUI.ResultType.DRIFT) || this._resultType.Equals(ResultsUI.ResultType.DRIFT_LAP))
		{
			PhotoManager.Instance.RemovePhoto("player");
			PhotoManager.Instance.RemovePhoto("ai");
		}
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x00092330 File Offset: 0x00090530
	private void OnApplicationFocus(bool focusStatus)
	{
		if (focusStatus && !this._animFinished && this._initialized)
		{
			this.FinishAnimations();
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x00092360 File Offset: 0x00090560
	protected virtual void OnBackClicked()
	{
		if (this._restartButton.activeInHierarchy && this._restartButton.collider.enabled && (!ScreenManager.Instance.IsScreenOpen("RaceWarsResultsUI") || !ScreenManager.Instance.IsScreenOpen("TestTrackResultsUI")))
		{
			this.OnRestartClicked();
		}
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x000923C0 File Offset: 0x000905C0
	private void ReportDeviceInfoTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["os"] = SystemInfo.operatingSystem;
		hashtable["qs"] = RenderQualitySettings.Instance.QualitySetting().ToString();
		hashtable["name"] = SystemInfo.deviceName;
		hashtable["model"] = SystemInfo.deviceModel;
		hashtable["type"] = SystemInfo.deviceType;
		hashtable["cpu"] = SystemInfo.processorType;
		hashtable["gpu"] = SystemInfo.graphicsDeviceName;
		hashtable["fps"] = FPSHUD.Instance.AverageRaceFPS;
		hashtable["gt"] = EBGamepad.Instance.GamepadType.ToString();
		if (RaceManager.Instance.AiCarRecipe != null)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.AiCarRecipe.hash);
			if (carMetaData != null)
			{
				hashtable["ai"] = carMetaData.name;
			}
		}
		if (RaceManager.Instance.PlayerCarRecipe != null)
		{
			CarDB.CarMetaData carMetaData2 = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			if (carMetaData2 != null)
			{
				hashtable["pl"] = carMetaData2.name;
			}
		}
		hashtable["race"] = Profile.Instance.CurrentRaceId;
		Telemetry.Event("custom/device_info", 1, hashtable);
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x00092528 File Offset: 0x00090728
	private void ReportRewardTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		RaceDB.RaceData raceData = RaceManager.Instance.RaceData;
		hashtable["race_id"] = raceData.raceID;
		hashtable["race_type"] = raceData.RaceType;
		hashtable["race_mode"] = raceData.raceMode;
		bool flag = RaceManager.Instance.HasPlayerWon();
		hashtable["won"] = flag;
		CarDB.Recipe playerCarRecipe = RaceManager.Instance.PlayerCarRecipe;
		hashtable["tier"] = playerCarRecipe.CarClass + 1;
		hashtable["pi"] = CarStatsDisplayHelper.Instance.GetPIFromRecipe(playerCarRecipe);
		PlayerController localPlayerController = RaceManager.Instance.LocalPlayerController;
		hashtable["time"] = localPlayerController.FinishTime;
		hashtable["car"] = playerCarRecipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["upg"] = playerCarRecipe._engineUpgradeList;
		hashtable["elite_status"] = playerCarRecipe.GetEliteStatusString();
		hashtable["startQuality"] = localPlayerController.StartShiftQuality.ToString();
		hashtable["shift_perfect"] = localPlayerController.NumShiftPerfect;
		hashtable["shift_great"] = localPlayerController.NumShiftGreat;
		hashtable["shift_late"] = localPlayerController.NumShiftLate;
		hashtable["shift_good"] = localPlayerController.NumShiftGood;
		hashtable["shift_early"] = localPlayerController.NumShiftEarly;
		hashtable["drift_perfect"] = localPlayerController.NumDriftPerfect;
		hashtable["drift_great"] = localPlayerController.NumDriftGreat;
		hashtable["drift_missed"] = localPlayerController.NumDriftMissed;
		hashtable["drift_good"] = localPlayerController.NumDriftGood;
		hashtable["drift_early"] = localPlayerController.NumDriftEarly;
		hashtable["drift_boost"] = localPlayerController.NumDriftBoost;
		hashtable["nosGear"] = localPlayerController.NosGear;
		hashtable["nosTime"] = localPlayerController.NosTime;
		hashtable["nosDuration"] = localPlayerController.NosDuration;
		hashtable["superNosUsed"] = localPlayerController.SuperNosUsed;
		hashtable["doubleNosGear"] = localPlayerController.DoubleNosGear;
		hashtable["doubleNosTime"] = localPlayerController.DoubleNosTime;
		int num = ((!PremiumAccountManager.Instance.IsMember()) ? this._xpReward : Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.PremiumAccountXpBonus)));
		num += ((!Profile.Instance.Recipe.IsCurrentlyElite()) ? this._xpReward : Mathf.RoundToInt((float)this._xpReward * (1f + Tuning.Instance.EliteCarXPBonus)));
		hashtable["xp"] = num;
		hashtable["totalXp"] = num + Profile.Instance.XP;
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId);
		if (raceMode == RaceDB.RACE_MODE.TEST_TRACK || raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			hashtable["ep"] = this._eventPointsReward;
			if (TournamentManager.Instance.Latest != null)
			{
				hashtable["epTotal"] = TournamentManager.Instance.Latest.score;
			}
		}
		if (raceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			hashtable["finishSpeedMph"] = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeedMph);
			hashtable["finishSpeedKph"] = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeedKph);
		}
		hashtable["baseCoins"] = this._baseSoftCurrency;
		hashtable["otherCoins"] = this._otherSoftCurrency;
		hashtable["raceCoins"] = this._totalSoftBonus;
		hashtable["jackpotCoins"] = this._jackpotCurrency;
		hashtable["totalCoins"] = this._totalSoftBonus + this._jackpotCurrency + Profile.Instance.SoftCurrency;
		if (flag)
		{
			hashtable["respect"] = raceData.respectReward;
		}
		else
		{
			hashtable["respect"] = raceData.respectPenalty;
		}
		PlayerController aiPlayerController = RaceManager.Instance.AiPlayerController;
		if (aiPlayerController)
		{
			CarDB.Recipe aiCarRecipe = RaceManager.Instance.AiCarRecipe;
			hashtable["ai_time"] = aiPlayerController.FinishTime;
			hashtable["ai_tier"] = (int)(aiCarRecipe.CarClass + 1);
			hashtable["ai_pi"] = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(aiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId));
			hashtable["ai_car"] = aiCarRecipe.Name.Replace("car_attribute_", string.Empty);
			hashtable["ai_upg"] = aiCarRecipe._engineUpgradeList;
		}
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
		{
			this.ReportRaceWarsData();
		}
		Telemetry.Event("custom/race_complete", 1, hashtable);
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x00092AD8 File Offset: 0x00090CD8
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		float num = (float)this._xpReward;
		num *= ((!PremiumAccountManager.Instance.IsMember()) ? 1f : (1f + Tuning.Instance.PremiumAccountXpBonus));
		num *= ((!Profile.Instance.Recipe.IsCurrentlyElite()) ? 1f : (1f + Tuning.Instance.EliteCarXPBonus));
		hashtable["xp"] = Mathf.RoundToInt(num);
		hashtable["coins"] = this._totalSoftBonus + this._jackpotCurrency;
		hashtable["respect"] = ((!RaceManager.Instance.HasPlayerWon()) ? RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectPenalty : RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).respectReward);
		hashtable["streak"] = OnlineRaceManager.Instance.GetOnlineRaceTotalStreak();
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.JustFinishedRaceId);
		if (raceMode == RaceDB.RACE_MODE.TEST_TRACK || raceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			MapManager.Class @class = RaceDB.GetClass(Profile.Instance.JustFinishedRaceId);
			int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
			hashtable["ep"] = ((carProgress <= 0) ? 0 : TournamentManager.Instance.GetEPForTestTrack(@class, carProgress - 1));
			global::EB.Debug.LogError("Reporting event points: " + hashtable["ep"], new object[0]);
		}
		hashtable2["won"] = RaceManager.Instance.HasPlayerWon();
		hashtable2["raceid"] = RaceManager.Instance.RaceData.raceID;
		hashtable2["time"] = RaceManager.Instance.LocalPlayerController.FinishTime;
		hashtable3["recipe"] = RaceManager.Instance.PlayerCarRecipe.ToHashtable();
		hashtable3["tier"] = (int)(RaceManager.Instance.PlayerCarRecipe.CarClass + 1);
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x00092D28 File Offset: 0x00090F28
	private void ReportRaceWarsData()
	{
		if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
		{
			Hashtable hashtable = new Hashtable();
			RaceWarsManager.RaceWarsPlayerInfo playerInfo = RaceWarsManager.Instance.PlayerInfo;
			List<RaceWarsManager.MileStoneReward> rewardListAtIndex = RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK));
			Hashtable hashtable2 = new Hashtable();
			if (rewardListAtIndex != null && rewardListAtIndex.Count > 0)
			{
				for (int i = 0; i < rewardListAtIndex.Count; i++)
				{
					hashtable2[i] = rewardListAtIndex[i].GetString();
				}
			}
			hashtable["race_id"] = RaceManager.Instance.RaceData.raceID;
			hashtable["streak"] = playerInfo.currentStreak;
			hashtable["current_race_challenge"] = ((playerInfo.currentStreak % 3 != 0 || playerInfo.currentStreak == 0) ? (playerInfo.currentStreak % 3) : 3);
			hashtable["next_milestone"] = RaceWarsManager.Instance.GetNextMileStone(RaceWarsManager.REWARD_TYPE.STREAK);
			hashtable["current_milestone_rewards"] = JSON.Stringify(hashtable2);
			hashtable["super_nos_purchased"] = RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS();
			hashtable["double_nos_purchased"] = RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS();
			hashtable["rw_track_type"] = RaceManager.Instance.RaceData.RaceType;
			Telemetry.Event("custom/race_wars_results", 1, hashtable);
		}
	}

	// Token: 0x04001571 RID: 5489
	public float bonusItemAnimStaggerTime = 0.2f;

	// Token: 0x04001572 RID: 5490
	public float statItemAnimStaggerTime = 0.2f;

	// Token: 0x04001573 RID: 5491
	public float tournamentXpHoldTime = 1f;

	// Token: 0x04001574 RID: 5492
	public float textGlowDurationSecs = 0.5f;

	// Token: 0x04001575 RID: 5493
	public float textGlowScaleStart = 1f;

	// Token: 0x04001576 RID: 5494
	public float textGlowScaleEnd = 2f;

	// Token: 0x04001577 RID: 5495
	public float textGlowAlphaStart = 1f;

	// Token: 0x04001578 RID: 5496
	public float textGlowAlphaEnd;

	// Token: 0x04001579 RID: 5497
	public float textFadeInDuration = 0.25f;

	// Token: 0x0400157A RID: 5498
	public GameObject _topInfo;

	// Token: 0x0400157B RID: 5499
	public GameObject _shareButton;

	// Token: 0x0400157C RID: 5500
	public GameObject _nextButton;

	// Token: 0x0400157D RID: 5501
	public GameObject _restartButton;

	// Token: 0x0400157E RID: 5502
	public GameObject _bonusBox;

	// Token: 0x0400157F RID: 5503
	public GameObject _statsBox;

	// Token: 0x04001580 RID: 5504
	public GameObject _xpBar;

	// Token: 0x04001581 RID: 5505
	public GameObject _title;

	// Token: 0x04001582 RID: 5506
	public UILabel _levelLabel;

	// Token: 0x04001583 RID: 5507
	public UIAtlas _bonusIconAtlas;

	// Token: 0x04001584 RID: 5508
	public AudioEvent _intro;

	// Token: 0x04001585 RID: 5509
	public AudioEvent _panelTransition;

	// Token: 0x04001586 RID: 5510
	public AudioEvent _textFlash;

	// Token: 0x04001587 RID: 5511
	public AudioEvent _textSlide;

	// Token: 0x04001588 RID: 5512
	private GameObject _animBG;

	// Token: 0x04001589 RID: 5513
	private GameObject _singleDriverPanel;

	// Token: 0x0400158A RID: 5514
	private GameObject _doubleDriverPanel;

	// Token: 0x0400158B RID: 5515
	private GameObject _statPanel;

	// Token: 0x0400158C RID: 5516
	private GameObject _heistStatPanel;

	// Token: 0x0400158D RID: 5517
	private GameObject _warehouseStatPanel;

	// Token: 0x0400158E RID: 5518
	private GameObject _doubleStatPanel;

	// Token: 0x0400158F RID: 5519
	private GameObject _lapsPanel;

	// Token: 0x04001590 RID: 5520
	private GameObject _speedTrapPanel;

	// Token: 0x04001591 RID: 5521
	private GameObject _playerGradient;

	// Token: 0x04001592 RID: 5522
	private GameObject _opponentGradient;

	// Token: 0x04001593 RID: 5523
	private GameObject _versus;

	// Token: 0x04001594 RID: 5524
	private GameObject _playerWinRibbon;

	// Token: 0x04001595 RID: 5525
	private GameObject _opponentWinRibbon;

	// Token: 0x04001596 RID: 5526
	private GameObject _bonusIcon;

	// Token: 0x04001597 RID: 5527
	private UILabel _bonusTotal;

	// Token: 0x04001598 RID: 5528
	private int _tournamentScore;

	// Token: 0x04001599 RID: 5529
	private Dictionary<GameObject, ResultsUI.AnimTargetState> _targetAnimStates = new Dictionary<GameObject, ResultsUI.AnimTargetState>();

	// Token: 0x0400159A RID: 5530
	protected bool _animFinished;

	// Token: 0x0400159B RID: 5531
	private bool _currencyAdded;

	// Token: 0x0400159C RID: 5532
	protected bool _xpAwarded;

	// Token: 0x0400159D RID: 5533
	private int _totalSoftBonus;

	// Token: 0x0400159E RID: 5534
	private int _baseSoftCurrency;

	// Token: 0x0400159F RID: 5535
	private int _otherSoftCurrency;

	// Token: 0x040015A0 RID: 5536
	private int _jackpotCurrency;

	// Token: 0x040015A1 RID: 5537
	protected bool _menuIsSkippable;

	// Token: 0x040015A2 RID: 5538
	private bool _bBonusTotalAnimFinished;

	// Token: 0x040015A3 RID: 5539
	protected bool _xpAnimFinished;

	// Token: 0x040015A4 RID: 5540
	private ResultsUI.ResultType _resultType;

	// Token: 0x040015A5 RID: 5541
	protected bool _nextClicked;

	// Token: 0x040015A6 RID: 5542
	private UILabel _playerTime;

	// Token: 0x040015A7 RID: 5543
	private UILabel _opponentTime;

	// Token: 0x040015A8 RID: 5544
	private UILabel _difference;

	// Token: 0x040015A9 RID: 5545
	private UILabel _playerNameLabel;

	// Token: 0x040015AA RID: 5546
	private UILabel _opponentNameLabel;

	// Token: 0x040015AB RID: 5547
	protected int _xpReward;

	// Token: 0x040015AC RID: 5548
	private GameObject _xpCurrent;

	// Token: 0x040015AD RID: 5549
	private GameObject _xpNew;

	// Token: 0x040015AE RID: 5550
	private float _xpBarTotalWidth;

	// Token: 0x040015AF RID: 5551
	protected AudioEmitter _emitter;

	// Token: 0x040015B0 RID: 5552
	protected AudioEmitter _generalEmitter;

	// Token: 0x040015B1 RID: 5553
	protected GameObject _tournamentXp;

	// Token: 0x040015B2 RID: 5554
	private GameObject _vipIcon;

	// Token: 0x040015B3 RID: 5555
	private GameObject _vipCoinsIcon;

	// Token: 0x040015B4 RID: 5556
	private int _eventPointsReward;

	// Token: 0x040015B5 RID: 5557
	private ResultsUI.BonusMetaData[] _bonusItemMetaData;

	// Token: 0x040015B6 RID: 5558
	private ResultsUI.StatMetaData[] _statItemMetaData;

	// Token: 0x040015B7 RID: 5559
	private List<ResultsUI.XPBarAnimData> _xpBarAnimData = new List<ResultsUI.XPBarAnimData>();

	// Token: 0x040015B8 RID: 5560
	private GameObject[] _bonusAnimRows;

	// Token: 0x040015B9 RID: 5561
	private GameObject[] _bonusLabels;

	// Token: 0x040015BA RID: 5562
	private GameObject[] _bonusValueLabels;

	// Token: 0x040015BB RID: 5563
	private List<GameObject> _statPanelAnimRows;

	// Token: 0x040015BC RID: 5564
	private List<UILabel> _statLabels;

	// Token: 0x040015BD RID: 5565
	private List<UILabel> _statPlayerValueLabels;

	// Token: 0x040015BE RID: 5566
	private List<UILabel> _statOtherValueLabels;

	// Token: 0x040015BF RID: 5567
	private List<UILabel> _statPlayerUnitLabels;

	// Token: 0x040015C0 RID: 5568
	private List<UILabel> _statOtherUnitLabels;

	// Token: 0x040015C1 RID: 5569
	private Dictionary<UILabel, bool> statShouldInvokeCallback = new Dictionary<UILabel, bool>();

	// Token: 0x040015C2 RID: 5570
	private List<AnimateText.TextAnimation> _textAnimations = new List<AnimateText.TextAnimation>();

	// Token: 0x040015C3 RID: 5571
	private List<EZAnimation> _ezAnimations = new List<EZAnimation>();

	// Token: 0x040015C4 RID: 5572
	private List<UITweener> _tweenAnimations = new List<UITweener>();

	// Token: 0x040015C5 RID: 5573
	private int _newLevel;

	// Token: 0x040015C6 RID: 5574
	private int _newXp;

	// Token: 0x040015C7 RID: 5575
	private string _thumbnailName;

	// Token: 0x040015C8 RID: 5576
	private bool _initialized;

	// Token: 0x040015C9 RID: 5577
	private float vipBonusDelay = 1.5f;

	// Token: 0x040015CA RID: 5578
	private float eliteBonusDelay = 1f;

	// Token: 0x020002D5 RID: 725
	public enum ResultType
	{
		// Token: 0x040015D2 RID: 5586
		DRAG,
		// Token: 0x040015D3 RID: 5587
		DRIFT,
		// Token: 0x040015D4 RID: 5588
		HEIST,
		// Token: 0x040015D5 RID: 5589
		WAREHOUSE,
		// Token: 0x040015D6 RID: 5590
		LAP,
		// Token: 0x040015D7 RID: 5591
		SPEED_TRAP,
		// Token: 0x040015D8 RID: 5592
		DRIFT_LAP
	}

	// Token: 0x020002D6 RID: 726
	private class AnimTargetState
	{
		// Token: 0x040015D9 RID: 5593
		public Vector3 position;

		// Token: 0x040015DA RID: 5594
		public float alpha;

		// Token: 0x040015DB RID: 5595
		public Color color;
	}

	// Token: 0x020002D7 RID: 727
	private class BonusMetaData
	{
		// Token: 0x060015A4 RID: 5540 RVA: 0x000933FC File Offset: 0x000915FC
		public BonusMetaData(UILabel itemLabel, UILabel itemValueLabel, string itemLabelText, float itemValue, AnimateText.Formatting animType = AnimateText.Formatting.Int, string iconType = null, float animDuration = 0f)
		{
			this.itemLabel = itemLabel;
			this.itemValueLabel = itemValueLabel;
			this.itemLabelText = itemLabelText;
			this.itemValue = itemValue;
			this.animType = animType;
			this.animDuration = animDuration;
			this.iconType = iconType;
			this.itemLabel.text = itemLabelText;
		}

		// Token: 0x040015DC RID: 5596
		public string itemLabelText;

		// Token: 0x040015DD RID: 5597
		public float itemValue;

		// Token: 0x040015DE RID: 5598
		public AnimateText.Formatting animType;

		// Token: 0x040015DF RID: 5599
		public float animDuration;

		// Token: 0x040015E0 RID: 5600
		public string iconType;

		// Token: 0x040015E1 RID: 5601
		public UILabel itemLabel;

		// Token: 0x040015E2 RID: 5602
		public UILabel itemValueLabel;
	}

	// Token: 0x020002D8 RID: 728
	private class StatMetaData
	{
		// Token: 0x060015A5 RID: 5541 RVA: 0x00093450 File Offset: 0x00091650
		public StatMetaData(UILabel itemLabel, UILabel playerValueLabel, UILabel otherValueLabel, UILabel playerUnitLabel, UILabel otherUnitLabel, string itemLabelText, float playerValue, float otherValue, string suffix, bool higherIsBetter, AnimateText.Formatting animType = AnimateText.Formatting.Int, float animDuration = 0f)
		{
			this.itemLabelText = itemLabelText;
			this.itemLabel = itemLabel;
			this.itemLabel.text = itemLabelText;
			this.playerValueLabel = playerValueLabel;
			this.playerValueLabel.text = string.Empty;
			this.playerValue = playerValue;
			this.otherValueLabel = otherValueLabel;
			if (this.otherValueLabel != null)
			{
				this.otherValueLabel.text = string.Empty;
			}
			this.otherValue = otherValue;
			this.playerUnitLabel = playerUnitLabel;
			this.otherUnitLabel = otherUnitLabel;
			this.animType = animType;
			this.animDuration = animDuration;
			this.suffix = suffix;
			if (suffix.StartsWith("ID_"))
			{
				this.suffix = Localizer.GetString(this.suffix);
			}
			this.higherIsBetter = higherIsBetter;
			if (this.playerUnitLabel != null)
			{
				this.playerUnitLabel.text = this.suffix;
			}
			if (this.otherUnitLabel != null)
			{
				this.otherUnitLabel.text = this.suffix;
			}
		}

		// Token: 0x040015E3 RID: 5603
		public string itemLabelText;

		// Token: 0x040015E4 RID: 5604
		public float playerValue;

		// Token: 0x040015E5 RID: 5605
		public float otherValue;

		// Token: 0x040015E6 RID: 5606
		public AnimateText.Formatting animType;

		// Token: 0x040015E7 RID: 5607
		public float animDuration;

		// Token: 0x040015E8 RID: 5608
		public string suffix;

		// Token: 0x040015E9 RID: 5609
		public bool higherIsBetter;

		// Token: 0x040015EA RID: 5610
		public UILabel itemLabel;

		// Token: 0x040015EB RID: 5611
		public UILabel playerValueLabel;

		// Token: 0x040015EC RID: 5612
		public UILabel otherValueLabel;

		// Token: 0x040015ED RID: 5613
		public UILabel playerUnitLabel;

		// Token: 0x040015EE RID: 5614
		public UILabel otherUnitLabel;
	}

	// Token: 0x020002D9 RID: 729
	private class XPBarAnimData
	{
		// Token: 0x060015A6 RID: 5542 RVA: 0x00093564 File Offset: 0x00091764
		public XPBarAnimData(float startXScale, float endXScale, float delay)
		{
			this.startXScale = startXScale;
			this.endXScale = endXScale;
			this.delay = delay;
		}

		// Token: 0x040015EF RID: 5615
		public float startXScale;

		// Token: 0x040015F0 RID: 5616
		public float endXScale;

		// Token: 0x040015F1 RID: 5617
		public float delay;
	}
}
