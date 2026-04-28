using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001AB RID: 427
public class GameHud : MonoBehaviour
{
	// Token: 0x060009D7 RID: 2519 RVA: 0x00039790 File Offset: 0x00037990
	public void Start()
	{
		ControllerCursor.Enable(true, true);
		Camera componentInChildren = base.transform.root.GetComponentInChildren<Camera>();
		foreach (UIAnchor uianchor in base.gameObject.GetComponentsInChildren<UIAnchor>())
		{
			if (uianchor != null)
			{
				uianchor.uiCamera = componentInChildren;
			}
		}
		this.TogglePitchBtns(false);
		this.ToggleShiftBtns(false);
		this.ToggleEngineInfo(false);
		this.ToggleTurnBtns(false);
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		this._raceType = raceDB.RaceType;
		if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
		{
			NGUITools.SetActive(this._topBar_DragDrift, true);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, false);
			this._activeTopBar = this._topBar_DragDrift;
			UILabel component = Util.GetObjectExactMatch(this._activeTopBar, "Opponent_Label").GetComponent<UILabel>();
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
			{
				User user = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
				if (user != null && user.HasName)
				{
					component.text = user.Name.ToUpper();
				}
			}
			else
			{
				component.text = RaceManager.Instance.AiName.ToUpper();
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, true);
			NGUITools.SetActive(this._topBar_Heist, false);
			this._activeTopBar = this._topBar_Solo;
		}
		else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, true);
			this._activeTopBar = this._topBar_Heist;
			this._numLaps = raceDB.heistGateTimes.Length;
		}
		this._bonusFeedback = Util.GetObjectExactMatch(base.gameObject, "BonusFeedback");
		this._bonusFeedbackAmountLbl = Util.GetObjectExactMatch(this._bonusFeedback, "Bonus_Amount_Label").GetComponent<UILabel>();
		this._bonusFeedbackLbl = Util.GetObjectExactMatch(this._bonusFeedback, "Bonus_Label").GetComponent<UILabel>();
		this._bonusFeedbackBG = Util.GetObjectExactMatch(this._bonusFeedback, "BG").GetComponent<UISprite>();
		this._bonusFeedbackCoin = Util.GetObjectExactMatch(this._bonusFeedback, "Coin_Icon").GetComponent<UISprite>();
		this._bonusFeedbackEdgeTop = Util.GetObjectExactMatch(this._bonusFeedback, "edge_top").GetComponent<UISprite>();
		this._bonusFeedbackEdgeBottom = Util.GetObjectExactMatch(this._bonusFeedback, "edge_bottom").GetComponent<UISprite>();
		this._bonusFeedbackAdditive = Util.GetObjectExactMatch(this._bonusFeedback, "additive");
		string text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
		if (string.IsNullOrEmpty(text))
		{
			text = "ID_UI_INFO_PANEL_YOU".ToUpper();
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._activeTopBar, "You_Label");
		if (objectExactMatch != null)
		{
			UILabel component2 = objectExactMatch.GetComponent<UILabel>();
			component2.text = text;
		}
		if (Profile.Instance.CurrentRaceId != "tutorial_01")
		{
			this._infoPlayer_panel = Util.GetObjectExactMatch(base.gameObject, "InfoPanel_Player");
			this._infoPlayer_BG = Util.GetObjectExactMatch(this._infoPlayer_panel, "BG");
			this._infoPlayer_carNameLbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "CarNameLabel").GetComponent<UILabel>();
			this._infoPlayer_driverNameLbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "PlayerNameLabel").GetComponent<UILabel>();
			this._infoPlayer_logo = Util.GetObjectExactMatch(this._infoPlayer_panel, "Logo").GetComponent<UISprite>();
			this._infoPlayer_PIicon = Util.GetObjectExactMatch(this._infoPlayer_panel, "PI_Icon").GetComponent<UISprite>();
			this._infoPlayer_PILbl = Util.GetObjectExactMatch(this._infoPlayer_panel, "PILabel").GetComponent<UILabel>();
			this._infoPlayer_ribbon = Util.GetObjectExactMatch(this._infoPlayer_panel, "FlagBG");
			this._infoPlayer_whiteBG = Util.GetObjectExactMatch(this._infoPlayer_panel, "WhiteBG");
			this._infoPlayer_whiteBG_2 = Util.GetObjectExactMatch(this._infoPlayer_panel, "WhiteBG_2");
			this._infoAI_panel = Util.GetObjectExactMatch(base.gameObject, "InfoPanel_AI");
			this._infoAI_BG = Util.GetObjectExactMatch(this._infoAI_panel, "BG");
			this._infoAI_carNameLbl = Util.GetObjectExactMatch(this._infoAI_panel, "CarNameLabel").GetComponent<UILabel>();
			this._infoAI_driverNameLbl = Util.GetObjectExactMatch(this._infoAI_panel, "PlayerNameLabel").GetComponent<UILabel>();
			this._infoAI_logo = Util.GetObjectExactMatch(this._infoAI_panel, "Logo").GetComponent<UISprite>();
			this._infoAI_PIicon = Util.GetObjectExactMatch(this._infoAI_panel, "PI_Icon").GetComponent<UISprite>();
			this._infoAI_PILbl = Util.GetObjectExactMatch(this._infoAI_panel, "PILabel").GetComponent<UILabel>();
			this._infoAI_ribbon = Util.GetObjectExactMatch(this._infoAI_panel, "FlagBG");
			this._infoAI_whiteBG = Util.GetObjectExactMatch(this._infoAI_panel, "WhiteBG");
			this._infoAI_whiteBG_2 = Util.GetObjectExactMatch(this._infoAI_panel, "WhiteBG_2");
			this._info_carNameLbl_origScale = this._infoAI_carNameLbl.transform.localScale;
			this._info_ribbon_origScale = this._infoAI_ribbon.transform.localScale;
			this._info_pi_icon_origScale = this._infoAI_PIicon.transform.localScale;
			this._info_piLbl_origScale = this._infoAI_PILbl.transform.localScale;
			this._info_username_origScale = this._infoAI_driverNameLbl.transform.localScale;
			this._info_whiteBG_origScale = this._infoAI_whiteBG.transform.localScale;
			this._info_whiteBG_2_origScale = this._infoAI_whiteBG_2.transform.localScale;
			NGUITools.SetActive(this._infoPlayer_panel, true);
			this._infoPlayer_panel.transform.parent = this._callBackHudManager._localPlayerCar.transform;
			this._infoPlayer_panel.transform.localPosition = new Vector3(0f, 1.7f, 0f);
			this._infoPlayer_panel.transform.position = new Vector3(this._infoPlayer_panel.transform.position.x, this._infoPlayer_panel.transform.position.y, -2f);
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceManager.Instance.PlayerCarRecipe.hash);
			string text2 = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			if (string.IsNullOrEmpty(text2))
			{
				this._infoPlayer_driverNameLbl.text = "ID_UI_INFO_PANEL_YOU".ToUpper();
			}
			else
			{
				this._infoPlayer_driverNameLbl.text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			}
			this._infoPlayer_carNameLbl.text = carMetaData.friendlyName;
			this._infoPlayer_logo.spriteName = carMetaData.logoSpriteName;
			this._infoPlayer_logo.MakePixelPerfect();
			this._info_logo_origScale = Vector3.Scale(this._infoPlayer_logo.transform.localScale, new Vector3(1.5f, 1.5f, 1.5f));
			this._infoPlayer_PILbl.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(RaceManager.Instance.PlayerCarRecipe).ToString();
			if (RaceManager.Instance.AiPlayerController != null)
			{
				NGUITools.SetActive(this._infoAI_panel, true);
				this._infoAI_panel.transform.parent = this._callBackHudManager._aiCar.transform;
				this._infoAI_panel.transform.localPosition = new Vector3(0f, 1.7f, 0f);
				this._infoAI_panel.transform.position = new Vector3(this._infoAI_panel.transform.position.x, this._infoAI_panel.transform.position.y, -2f);
				CarDB.CarMetaData carMetaData2 = CarDB.GetCarMetaData(RaceManager.Instance.AiCarRecipe.hash);
				if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
				{
					User user2 = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
					if (user2 != null && user2.HasName)
					{
						this._infoAI_driverNameLbl.text = user2.Name.ToUpper();
					}
				}
				else
				{
					this._infoAI_driverNameLbl.text = RaceManager.Instance.AiName.ToUpper();
				}
				this._infoAI_carNameLbl.text = carMetaData2.friendlyName;
				this._infoAI_logo.spriteName = carMetaData2.logoSpriteName;
				this._infoAI_logo.MakePixelPerfect();
				this._info_logo_origScale_ai = Vector3.Scale(this._infoAI_logo.transform.localScale, new Vector3(1.5f, 1.5f, 1.5f));
				this._infoAI_PILbl.text = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(RaceManager.Instance.AiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId)).ToString();
				CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(RaceManager.Instance.AiCarRecipe, RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId)).ToString();
			}
			this._infoPlayer_BG.transform.localScale = Vector3.zero;
			this._infoPlayer_ribbon.transform.localScale = Vector3.zero;
			this._infoPlayer_whiteBG.transform.localScale = Vector3.Scale(this._infoPlayer_whiteBG.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoPlayer_whiteBG_2.transform.localScale = Vector3.Scale(this._infoPlayer_whiteBG_2.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoPlayer_carNameLbl.enabled = false;
			this._infoPlayer_driverNameLbl.enabled = false;
			this._infoPlayer_logo.enabled = false;
			this._infoPlayer_PIicon.enabled = false;
			this._infoPlayer_PILbl.enabled = false;
			this._infoAI_BG.transform.localScale = Vector3.zero;
			this._infoAI_ribbon.transform.localScale = Vector3.zero;
			this._infoAI_whiteBG.transform.localScale = Vector3.Scale(this._infoAI_whiteBG.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoAI_whiteBG_2.transform.localScale = Vector3.Scale(this._infoAI_whiteBG_2.transform.localScale, new Vector3(0f, 1f, 1f));
			this._infoAI_carNameLbl.enabled = false;
			this._infoAI_driverNameLbl.enabled = false;
			this._infoAI_logo.enabled = false;
			this._infoAI_PIicon.enabled = false;
			this._infoAI_PILbl.enabled = false;
		}
		this._bonusFeedbackCoinOrigScale = this._bonusFeedbackCoin.transform.localScale;
		this._bonusFeedbackLblOrigScale = this._bonusFeedbackLbl.transform.localScale;
		this._bonusFeedbackAmountLblOrigScale = this._bonusFeedbackAmountLbl.transform.localScale;
		this._bonusFeedbackBGOrigScale = this._bonusFeedbackBG.transform.localScale;
		this._bonusFeedbackEdgeTopOrigScale = this._bonusFeedbackEdgeTop.transform.localScale;
		this._bonusFeedbackEdgeBottomOrigScale = this._bonusFeedbackEdgeBottom.transform.localScale;
		this._bonusFeedbackAdditiveOrigScale = this._bonusFeedbackAdditive.transform.localScale;
		this._countdownTextOrigScale = this._countdownText.gameObject.transform.localScale;
		this._countdownBGOrigScale = this._countdownBG.gameObject.transform.localScale;
		this._countdownGlowOrigScale = this._countdownGlow.gameObject.transform.localScale;
		this._countdownAdditiveOrigScale = this._countdownAdditive.transform.localScale;
		this._countdownFlareOrigScale = this._countdownFlare.transform.localScale;
		this._feedbackTextOrigScale = this._feedbackText.gameObject.transform.localScale;
		this._feedbackGreyBarOrigScale = this._feedbackGreyBar.gameObject.transform.localScale;
		this._feedbackColorBarOrigScale = this._feedbackColorBar.gameObject.transform.localScale;
		this._feedbackTextOrigScale_Small = this._feedbackText_Small.gameObject.transform.localScale;
		this._feedbackGreyBarOrigScale_Small = this._feedbackGreyBar_Small.gameObject.transform.localScale;
		this._feedbackColorBarOrigScale_Small = this._feedbackColorBar_Small.gameObject.transform.localScale;
		this._modeChange_Text_OrigScale = this._modeChange_Text.gameObject.transform.localScale;
		this._modeChange_Grey_OrigScale = this._modeChange_Grey.gameObject.transform.localScale;
		this._modeChange_Color_OrigScale = this._modeChange_Color.gameObject.transform.localScale;
		this._lapComplete_Text_OrigScale = this._lapComplete_Text.gameObject.transform.localScale;
		this._lapComplete_Text2_OrigScale = this._lapComplete_Text2.gameObject.transform.localScale;
		this._lapComplete_Grey_OrigScale = this._lapComplete_Grey.gameObject.transform.localScale;
		this._lapComplete_Color_OrigScale = this._lapComplete_Color.gameObject.transform.localScale;
		this._bonusFeedbackCoin.transform.localScale = Vector3.zero;
		this._bonusFeedbackLbl.transform.localScale = Vector3.zero;
		this._bonusFeedbackAmountLbl.transform.localScale = Vector3.zero;
		this._bonusFeedbackBG.transform.localScale = Vector3.zero;
		this._bonusFeedbackAdditive.transform.localScale = Vector3.zero;
		this._bonusFeedbackEdgeTop.transform.localScale = Vector3.zero;
		this._bonusFeedbackEdgeBottom.transform.localScale = Vector3.zero;
		this._countdownText.gameObject.transform.localScale = Vector3.zero;
		this._countdownBG.gameObject.transform.localScale = new Vector3(this._countdownBG.gameObject.transform.localScale.x, 0f, 1f);
		this._countdownGlow.gameObject.transform.localScale = new Vector3(this._countdownGlow.gameObject.transform.localScale.x, 0f, 1f);
		this._countdownFlare.transform.localScale = Vector3.zero;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 0f);
		this._feedbackText.gameObject.transform.localScale = Vector3.zero;
		this._feedbackGreyBar.gameObject.transform.localScale = new Vector3(this._feedbackGreyBar.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackColorBar.gameObject.transform.localScale = new Vector3(this._feedbackColorBar.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackText_Small.gameObject.transform.localScale = Vector3.zero;
		this._feedbackGreyBar_Small.gameObject.transform.localScale = new Vector3(this._feedbackGreyBar_Small.gameObject.transform.localScale.x, 0f, 1f);
		this._feedbackColorBar_Small.gameObject.transform.localScale = new Vector3(this._feedbackColorBar_Small.gameObject.transform.localScale.x, 0f, 1f);
		this._modeChange_Text.gameObject.transform.localPosition = new Vector3(-1000f, this._modeChange_Text.gameObject.transform.localPosition.y, this._modeChange_Text.gameObject.transform.localPosition.z);
		this._modeChange_Stripe1.gameObject.transform.localPosition = new Vector3(-1800f, this._modeChange_Stripe1.gameObject.transform.localPosition.y, this._modeChange_Stripe1.gameObject.transform.localPosition.z);
		this._modeChange_Stripe2.gameObject.transform.localPosition = new Vector3(1800f, this._modeChange_Stripe2.gameObject.transform.localPosition.y, this._modeChange_Stripe2.gameObject.transform.localPosition.z);
		this._modeChange_Grey.gameObject.transform.localScale = new Vector3(this._modeChange_Grey.gameObject.transform.localScale.x, 0f, 1f);
		this._modeChange_Color.gameObject.transform.localScale = new Vector3(this._modeChange_Color.gameObject.transform.localScale.x, 0f, 1f);
		this.MAX_TACH_RPM = this._callBackHudManager._localPlayerCar.CarTorque.MaxDisplayedRPM;
		this._speedNeedleAngleMultiplier = Mathf.Abs(this.MAX_SPEED_NEEDLE_ANGLE - this.MIN_SPEED_NEEDLE_ANGLE) / this.MAX_TACH_RPM;
		this._speedNeedleOrigAngle = this._speedNeedle.transform.localEulerAngles;
		this._debugEngineInfo = Util.GetObject(base.gameObject, "DebugEngineInfo", true);
		this._debugPitchBtns = Util.GetObject(base.gameObject, "DebugPitchBtns", true);
		this._debugShiftBtns = Util.GetObject(base.gameObject, "DebugShiftBtns", true);
		this._debugTurnBtns = Util.GetObject(base.gameObject, "DebugTurnBtns", true);
		this.TogglePitchBtns(DebugSettings.HudApplyPitchBtn);
		this.ToggleShiftBtns(DebugSettings.HudGearShiftDownBtn);
		this.ToggleEngineInfo(DebugSettings.HudEngineInfo);
		this.ToggleTurnBtns(DebugSettings.HudTurnBtn);
		this._feedbackState = 0;
		this.Position = 1;
		this._gearLabelPositions = new Vector3[this._gearLabels.Length];
		this._gearLabelSizes = new Vector3[this._gearLabels.Length];
		this._gearLabelColors = new Color[this._gearLabels.Length];
		this._lastGear = this._callBackHudManager._localPlayerCar.Gear;
		for (int j = 0; j < this._gearLabels.Length; j++)
		{
			this._gearLabelPositions[j] = this._gearLabels[j].transform.localPosition;
			this._gearLabelSizes[j] = this._gearLabels[j].transform.localScale;
			this._gearLabelColors[j] = this._gearLabels[j].color;
		}
		this._gearLabels[0].text = " ";
		this._gearLabels[1].text = " ";
		this._gearLabels[2].text = "0";
		this._gearLabels[3].text = "1";
		this._gearLabels[4].text = "2";
		this._swipeThreshold = (float)Screen.width * 0.025f;
		this.ShowButtonImmediate(this._eBrake, false);
		this.ToggleClearShiftPrompts();
		this._boostFeedbackTextOrigScale = this._boostFeedbackText.transform.localScale;
		this._boostFeedbackGreyBarOrigScale = this._boostFeedbackGreyBar.transform.localScale;
		this._boostFeedbackColorBarOrigScale = this._boostFeedbackColorBar.transform.localScale;
		this._boostFeedbackLeftFlareOrigLoc = this._boostFeedbackLeftFlare.transform.localPosition;
		this._boostFeedbackRightFlareOrigLoc = this._boostFeedbackRightFlare.transform.localPosition;
		this._boostFeedbackText.transform.localScale = Vector3.zero;
		this._boostFeedbackGreyBar.transform.localScale = Vector3.zero;
		this._boostFeedbackColorBar.transform.localScale = Vector3.zero;
		foreach (GameObject gameObject in this._boostFeedbackFlames)
		{
			if (gameObject != null)
			{
				gameObject.renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0f));
			}
		}
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this.EnableButtonImmediate(this._launchBtn, false);
		this.EnableButtonImmediate(this._shiftArrows, false);
		this.EnableButtonImmediate(this._activeTopBar, false);
		this.EnableButtonImmediate(this._tachometer, false);
		this.EnableButtonImmediate(this._shifter, false);
		this.EnableButtonImmediate(this._eBrake, false);
		this.EnableButtonImmediate(this._nosButton, false);
		this.EnableButtonImmediate(this._doubleNosButton, false);
		if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS())
		{
			this._doubleNosButton.GetComponent<NOSButton>().ToggleNOSButton(false);
		}
		if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS())
		{
			this._nosButton.GetComponent<NOSButton>().ToggleNOSButton(false);
		}
		this._colorOriginal = this._driftGlow.renderer.material.GetColor("_Color");
		this._colorAlpha = new Color(this._colorOriginal.r, this._colorOriginal.g, this._colorOriginal.b, 0f);
		this._speedLblType.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0003AE2C File Offset: 0x0003902C
	private void OnDisconnect()
	{
		this._enabled = false;
		base.StopAllCoroutines();
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x0003AE3C File Offset: 0x0003903C
	public void FixedUpdate()
	{
		if (!this._initialized && this._callBackHudManager != null)
		{
			this.Initialize();
		}
		if (this._messageQueue.Count != 0 && this._canDisplayNewMessage)
		{
			this._canDisplayNewMessage = false;
			base.StopCoroutine("AnimateFeedbackLbl");
			base.StartCoroutine("AnimateFeedbackLbl");
		}
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x0003AEA0 File Offset: 0x000390A0
	private void Update()
	{
		if (this._approachingDrift)
		{
			this.UpdateCurrentDriftApproachPercent();
		}
		else if (this._callBackHudManager != null && this._callBackHudManager._localPlayerController.DriftState != PlayerController.DRIFT_STATE.NONE)
		{
			this.Drift();
		}
		if (this._nosEnabled && FastGamepad.Instance.NitrousPressed())
		{
			this.OnNOSButtonPressed();
		}
		if (this._doubleNosEnabled && FastGamepad.Instance.DoubleNitrousPressed())
		{
			this.OnDoubleNOSButtonPressed();
		}
		if (this._launchBtnEnabled && FastGamepad.Instance.LaunchPressed())
		{
			this.OnLaunchButtonPressed();
		}
		if (this._driftBtnEnabled && FastGamepad.Instance.DriftPressed())
		{
			this.OnDriftTurnPressed();
		}
		if (this._driftBtnEnabled && FastGamepad.Instance.DriftReleased())
		{
			this.OnDriftTurnReleased();
		}
	}

	// Token: 0x1700019E RID: 414
	// (set) Token: 0x060009DB RID: 2523 RVA: 0x0003AF8C File Offset: 0x0003918C
	public SequenceAction_HudManager CallbackHudManager
	{
		set
		{
			this._callBackHudManager = value;
		}
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0003AF98 File Offset: 0x00039198
	private void Initialize()
	{
		this._totalTrackDistance = RaceManager.Instance.RaceTrackInfo._totalTrackLength;
		this._totalTrackDistanceAI = RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI;
		this._initialized = true;
		int num = 0;
		if (this._raceType == RaceDB.RACE_TYPE.HEIST)
		{
			NGUITools.SetActive(this._topBar_DragDrift, false);
			NGUITools.SetActive(this._topBar_Solo, false);
			NGUITools.SetActive(this._topBar_Heist, true);
			foreach (GateHeist gateHeist in RaceManager.Instance.GateHeistList)
			{
				if (gateHeist == null)
				{
					return;
				}
				if (this._totalTrackDistance == 0f)
				{
					return;
				}
				float num2 = gateHeist.DistanceFromStartLine / this._totalTrackDistance;
				UIAnchor component = this._gates[num].GetComponent<UIAnchor>();
				if (component != null)
				{
					component.relativeOffset = new Vector2(-0.5f + num2, 0f);
				}
				if (this._gates[num] != null)
				{
					this._gates[num].color = this._great;
				}
				num++;
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this._targetTimeLbl.text = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0].ToString("0:00.000");
		}
		else if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.SetupLapMarkers();
			this._lapLabel.text = Localizer.FormatNumber(1f, true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist");
			objectExactMatch.GetComponent<UILabel>().text = "ID_UI_HUD_TIME_LEFT";
			objectExactMatch.transform.localPosition = new Vector3(-47f, objectExactMatch.transform.localPosition.y, objectExactMatch.transform.localPosition.z);
			this._youDistance_Heist.transform.parent.localScale = new Vector3(1.38f, this._youDistance_Heist.transform.parent.localScale.y, this._youDistance_Heist.transform.parent.localScale.z);
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._lapLabel.text = Localizer.FormatNumber(1f, true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist");
			this._youDistance_Heist.SetActive(false);
			this._distanceBarBG_Heist.SetActive(false);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._topBar_Heist, "You_Arrow");
			if (objectExactMatch3 != null)
			{
				objectExactMatch3.SetActive(false);
			}
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._topBar_Heist, "You_Label");
			if (objectExactMatch4 != null)
			{
				objectExactMatch4.SetActive(false);
			}
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._topBar_Heist, "You_Label_DLP"));
			string text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			if (string.IsNullOrEmpty(text))
			{
				uilabel.text = "ID_UI_INFO_PANEL_YOU".ToUpper();
			}
			else
			{
				uilabel.text = Hub.Instance.LoginManager.LocalUser.Name.ToUpper();
			}
			UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._topBar_Heist, "Opponent_Label_DLP"));
			User user = Hub.Instance.UserManager.GetUser(RaceWarsManager.Instance.CurrentOpponent.carRecord.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				uilabel2.text = user.Name.ToUpper();
			}
			else
			{
				uilabel2.text = "ID_UI_HUD_OPPONENT";
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			Util.GetObjectExactMatch(base.gameObject, "Stage_Time_Label_Heist").GetComponent<UILabel>().text = "ID_UI_HUD_TARGET_SPEED";
			this._totalTimeLbl_Heist.font = this._targetSpeedFontBase;
			this._totalTimeLbl_Heist.pivot = UIWidget.Pivot.TopRight;
			this._totalTimeLbl_Heist.transform.localScale = new Vector3(30f, 30f, 1f);
			this._totalTimeLbl_Heist.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
			this._totalTimeLbl_Heist.text = GameHud.GetTargetSpeedInPreferredUnits() + " " + this._totalTimeLbl_Heist.text;
			this._totalTimeLbl_Heist.transform.localPosition = new Vector3(-32f, -30f, -132f);
			Vector3 localScale = this._speedTargetPrompt.transform.localScale;
			this._speedTargetPrompt.transform.localScale = new Vector3(this._speedTargetPrompt.transform.localScale.x, 0f, 1f);
			this._speedTargetPrompt.SetActive(true);
			this._speedTargetPrompt_Label.text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
			this._speedTargetPrompt_Label.text = GameHud.GetTargetSpeedInPreferredUnits().ToString() + " " + this._speedTargetPrompt_Label.text;
			AnimateScale.Do(this._speedTargetPrompt, EZAnimation.ANIM_MODE.To, localScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0.5f, null, null);
		}
		base.StartCoroutine("WaitToEnableSkipping");
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0003B594 File Offset: 0x00039794
	private void SetupLapMarkers()
	{
		for (int i = 1; i < this._numLaps; i++)
		{
			float num = (float)i / (float)this._numLaps;
			UIAnchor component = this._gates[i - 1].GetComponent<UIAnchor>();
			if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				component.widgetContainer = this._distanceBarBG.GetComponent<UIWidget>();
			}
			component.enabled = true;
			if (component != null)
			{
				component.relativeOffset = new Vector2(-0.5f + num, 0f);
				this._gates[i - 1].color = this._great;
				global::EB.Debug.Log("Setting Gate: " + this._gates[i - 1].name + " to color: " + this._great.ToString(), new object[0]);
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this._gates[i - 1].gameObject, this._gates[i - 1].transform.position, this._gates[i - 1].transform.rotation);
					gameObject.transform.parent = this._gates[i - 1].transform.parent;
					gameObject.transform.localScale = this._gates[i - 1].transform.localScale;
					gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, this._opponentDistance.transform.localPosition.y, gameObject.transform.localPosition.z);
					UIAnchor component2 = gameObject.GetComponent<UIAnchor>();
					component2.relativeOffset = new Vector2(component2.relativeOffset.x, 1.7f);
				}
			}
		}
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x0003B768 File Offset: 0x00039968
	public static int GetTargetSpeedInPreferredUnits()
	{
		return Mathf.FloorToInt((!Options.UseImperial) ? RaceManager.Instance.RaceData.heistGateTimes[0] : (RaceManager.Instance.RaceData.heistGateTimes[0] / 1.6f));
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0003B7B4 File Offset: 0x000399B4
	private IEnumerator WaitToEnableSkipping()
	{
		yield return new WaitForSeconds(1f);
		this._canSkipIntro = true;
		yield break;
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0003B7D0 File Offset: 0x000399D0
	public void AnimateIn()
	{
		if (this._animateIn == null)
		{
			this._animateIn = base.StartCoroutine("DoAnimateIn");
		}
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x0003B7F0 File Offset: 0x000399F0
	private IEnumerator DoAnimateIn()
	{
		yield return new WaitForEndOfFrame();
		this._launchOrigLoc = this._launchBtn.transform.localPosition;
		this._nosOrigLoc = this._nosButton.transform.localPosition;
		this._doubleNosOrigLoc = this._doubleNosButton.transform.localPosition;
		this._eBrakeOrigLoc = this._eBrake.transform.localPosition;
		this._shifterOrigLoc = this._shifter.transform.localPosition;
		this._shiftArrowsOrigLoc = this._shiftArrows.transform.localPosition;
		yield return new WaitForEndOfFrame();
		this.EnableButtonImmediate(this._launchBtn, true);
		this.EnableButtonImmediate(this._shiftArrows, true);
		this.EnableButtonImmediate(this._activeTopBar, true);
		this.EnableButtonImmediate(this._tachometer, true);
		this.EnableButtonImmediate(this._shifter, true);
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS())
		{
			this.EnableButtonImmediate(this._nosButton, true);
		}
		else
		{
			this._nosButton.GetComponent<NOSButton>().ToggleNOSButton(true);
		}
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS())
		{
			this.EnableButtonImmediate(this._doubleNosButton, true);
		}
		if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			GameObject driftLapProgressBars = Util.GetObjectExactMatch(this._topBar_Heist, "Drift_Lap_Progress_Bars");
			driftLapProgressBars.SetActive(true);
			this._youDistance = Util.GetObjectExactMatch(driftLapProgressBars, "You_bar_DLP");
			this._opponentDistance = Util.GetObjectExactMatch(driftLapProgressBars, "Opponent_bar_DLP");
			this._distanceBarBG = Util.GetObjectExactMatch(driftLapProgressBars, "You_bg_DLP");
			this.SetupLapMarkers();
		}
		else if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.SetupLapMarkers();
		}
		foreach (UIAnchor anchor in base.gameObject.GetComponentsInChildren<UIAnchor>())
		{
			if (anchor != null && !anchor.gameObject.name.Contains("Gate"))
			{
				anchor.enabled = false;
			}
		}
		if (this._activeTopBar != null)
		{
			Vector3 topBarOrigLoc = this._activeTopBar.transform.localPosition;
			AnimatePosition.Do(this._activeTopBar, EZAnimation.ANIM_MODE.FromTo, topBarOrigLoc + new Vector3(0f, 200f, 0f), topBarOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
			{
				this._hasCompletedIntroAnim = true;
			}));
		}
		this._tachometerOrigLoc = this._tachometer.transform.localPosition;
		AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.FromTo, this._tachometerOrigLoc + new Vector3(0f, -500f, 0f), this._tachometerOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._launchBtn, EZAnimation.ANIM_MODE.FromTo, this._launchOrigLoc + new Vector3(250f, 0f, 0f), this._launchOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._shifter, EZAnimation.ANIM_MODE.FromTo, this._shifterOrigLoc + new Vector3(250f, 0f, 0f), this._shifterOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._nosButton, EZAnimation.ANIM_MODE.FromTo, this._nosOrigLoc + new Vector3(-250f, 0f, 0f), this._nosOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._doubleNosButton, EZAnimation.ANIM_MODE.FromTo, this._doubleNosOrigLoc + new Vector3(250f, 0f, 0f), this._doubleNosOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._eBrake, EZAnimation.ANIM_MODE.FromTo, this._eBrakeOrigLoc + new Vector3(250f, 0f, 0f), this._eBrakeOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		AnimatePosition.Do(this._shiftArrows, EZAnimation.ANIM_MODE.FromTo, this._shiftArrowsOrigLoc + new Vector3(250f, 0f, 0f), this._shiftArrowsOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		base.StartCoroutine("SetUpTachometer");
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.LAP || RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._lapsLabel.SetActive(true);
			this._lapsDivider.SetActive(true);
			this._lapLabel.gameObject.SetActive(true);
		}
		this.ToggleEnableGear(false);
		this.ToggleEnableBrake(false);
		this.ToggleEnableNOS(false);
		this.ToggleEnableDoubleNOS(false);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnHudDisplayed", typeof(SequenceEvent_GameEvent));
		yield break;
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0003B80C File Offset: 0x00039A0C
	private IEnumerator SetUpTachometer()
	{
		this._tachBG.GetComponent<UISprite>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
		this._speedNeedle.GetComponent<UISprite>().color = new Color(0.25f, 0.25f, 0.25f, 1f);
		this._redLineFill.fillAmount = 0f;
		this._redLineFill.depth = 0;
		yield return new WaitForSeconds(0.5f);
		TweenColor.Begin(this._speedNeedle, 0.15f, Color.white);
		yield return new WaitForSeconds(0.15f);
		TweenColor.Begin(this._tachBG, 0.15f, Color.white);
		yield return new WaitForSeconds(0.15f);
		int numTeeth = (int)(this._callBackHudManager._localPlayerCar.CarTorque._maxDisplayedRPM / 1000f) * 2 + 1;
		for (int i = 0; i < numTeeth; i++)
		{
			float angle = 0f;
			GameObject newTooth;
			if (i % 2 == 0)
			{
				newTooth = new GameObject(i.ToString("00") + "_tooth_big");
				newTooth.transform.parent = this._tachometer.transform;
				newTooth.transform.localPosition = Vector3.zero;
				newTooth.transform.localScale = Vector3.one;
				GameObject bigTooth = new GameObject("BigTooth");
				bigTooth.transform.parent = newTooth.transform;
				bigTooth.transform.localPosition = new Vector3(0f, 126f, 0f);
				bigTooth.transform.localScale = new Vector3(23f, 27f, 1f);
				bigTooth.layer = LayerMask.NameToLayer("GUI");
				UISprite sprite = bigTooth.AddComponent<UISprite>();
				sprite.atlas = this._hudAtlas;
				sprite.spriteName = "blue_pin";
				sprite.pivot = UIWidget.Pivot.Top;
				sprite.depth = 5;
				this._tachometerTeeth.Add(sprite);
				GameObject number = new GameObject("Number");
				number.transform.parent = newTooth.transform;
				number.transform.localPosition = new Vector3(0f, 105f, -1f);
				number.transform.localScale = new Vector3((float)this._rpmNumberSize, (float)this._rpmNumberSize, 1f);
				number.layer = LayerMask.NameToLayer("GUI");
				UILabel label = number.AddComponent<UILabel>();
				label.font = this._rpmNumberFontBase;
				label.text = (i / 2).ToString();
				label.color = new Color(1f, 1f, 1f, 0f);
				label.depth = 5;
				this._tachometerNumbers.Add(label);
				angle = (float)i / (float)(numTeeth - 1) * 208f;
				TachometerColorChanger tcc = number.AddComponent<TachometerColorChanger>();
				tcc.Angle = angle;
				TachometerColorChanger tcc2 = bigTooth.AddComponent<TachometerColorChanger>();
				tcc2.Angle = angle;
			}
			else
			{
				newTooth = new GameObject(i.ToString("00") + "_tooth_small");
				newTooth.transform.parent = this._tachometer.transform;
				newTooth.transform.localPosition = Vector3.zero;
				newTooth.transform.localScale = Vector3.one;
				GameObject smallTooth = new GameObject("SmallTooth");
				smallTooth.transform.parent = newTooth.transform;
				smallTooth.transform.localPosition = new Vector3(0f, 126f, 0f);
				smallTooth.transform.localScale = new Vector3(25f, 27f, 1f);
				smallTooth.layer = LayerMask.NameToLayer("GUI");
				UISprite sprite2 = smallTooth.AddComponent<UISprite>();
				sprite2.atlas = this._hudAtlas;
				sprite2.spriteName = "blue_pin_long";
				sprite2.pivot = UIWidget.Pivot.Top;
				sprite2.depth = 5;
				this._tachometerTeeth.Add(sprite2);
				angle = (float)i / (float)(numTeeth - 1) * 208f;
				TachometerColorChanger tcc3 = smallTooth.AddComponent<TachometerColorChanger>();
				tcc3.Angle = angle;
			}
			newTooth.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
			AnimateRotation.Do(newTooth, EZAnimation.ANIM_MODE.To, new Vector3(0f, 0f, 104f - angle), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, (float)i * 0.04f, null, null);
		}
		yield return new WaitForSeconds(0.4f);
		foreach (UILabel lab in this._tachometerNumbers)
		{
			if (lab != null)
			{
				lab.transform.eulerAngles = Vector3.zero;
				lab.color = new Color(0.7411765f, 0.980392158f, 1f, 1f);
				TachometerColorChanger tcc4 = lab.GetComponent<TachometerColorChanger>();
				if (tcc4 != null)
				{
					tcc4.OriginalColor = lab.color;
				}
				yield return new WaitForSeconds(0.08f);
			}
		}
		float redLineFillValue = (1f - this._callBackHudManager._localPlayerCar.CarTorque.RedZone / this._callBackHudManager._localPlayerCar.CarTorque.MaxDisplayedRPM) * 208f / 90f + 0.1f;
		float timer = 0f;
		while (timer < redLineFillValue)
		{
			timer += global::UnityEngine.Time.deltaTime;
			if (timer > redLineFillValue)
			{
				this._redLineFill.fillAmount = redLineFillValue;
			}
			else
			{
				this._redLineFill.fillAmount = timer;
			}
			foreach (UISprite tooth in this._tachometerTeeth)
			{
				if (tooth != null)
				{
					TachometerColorChanger tcc5 = tooth.GetComponent<TachometerColorChanger>();
					if (tcc5 != null)
					{
						tcc5.UpdateTint(Color.red, 217f - 90f * timer, 208f);
						tcc5.OriginalSpriteName = tooth.spriteName;
					}
				}
			}
			foreach (UILabel number2 in this._tachometerNumbers)
			{
				if (number2 != null)
				{
					TachometerColorChanger tcc6 = number2.GetComponent<TachometerColorChanger>();
					if (tcc6 != null)
					{
						tcc6.UpdateTint(Color.red, 217f - 90f * timer, 208f);
						tcc6.OriginalColor = number2.color;
					}
				}
			}
			yield return new WaitForEndOfFrame();
			GameObject staticPanel = Util.GetObjectExactMatch(base.gameObject, "StaticPanel");
			if (staticPanel != null)
			{
				staticPanel.isStatic = true;
				staticPanel.GetComponent<UIPanel>().widgetsAreStatic = true;
			}
			GameObject topStaticPanel = Util.GetObjectExactMatch(this._activeTopBar, "BG_Panel");
			if (topStaticPanel != null)
			{
				topStaticPanel.isStatic = true;
				topStaticPanel.GetComponent<UIPanel>().widgetsAreStatic = true;
			}
		}
		yield break;
	}

	// Token: 0x1700019F RID: 415
	// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0003B828 File Offset: 0x00039A28
	public float RPM
	{
		set
		{
			if (!this._enabled || !this._callBackHudManager._localPlayerCar.EngineOn || this._callBackHudManager == null)
			{
				return;
			}
			if (this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE && !this._approachingDrift && !this._callBackHudManager.Skidding)
			{
				if (this._callBackHudManager._localPlayerCar.Speed > 5f)
				{
					if (this._callBackHudManager._localPlayerCar.Gear == 1)
					{
						if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.75f)
						{
							this.ToggleShiftFeedback(0);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.95f)
						{
							this.ToggleShiftFeedback(1);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1f)
						{
							this.ToggleShiftFeedback(2);
						}
						else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1.02f)
						{
							this.ToggleShiftFeedback(3);
							this.UpdateShiftArrowWarning();
							global::EB.Sequence.Component.Activate(base.gameObject, "OnRedlining", typeof(SequenceEvent_GameEvent));
						}
						else
						{
							this.UpdateShiftArrowWarning();
						}
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.925f)
					{
						this.ToggleShiftFeedback(0);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 0.975f)
					{
						this.ToggleShiftFeedback(1);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1f)
					{
						this.ToggleShiftFeedback(2);
					}
					else if (value <= this._callBackHudManager._localPlayerCar.PerfectShiftRPM * 1.02f)
					{
						this.ToggleShiftFeedback(3);
						this.UpdateShiftArrowWarning();
						global::EB.Sequence.Component.Activate(base.gameObject, "OnRedlining", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						this.UpdateShiftArrowWarning();
					}
				}
				else
				{
					this.ToggleShiftFeedback(0);
				}
			}
			else
			{
				this.ToggleShiftFeedback(0);
			}
			if (this._rpmLbl != null)
			{
				this._rpmLbl.text = string.Format("RPM: {0:0.00}", value.ToString());
			}
			if (!this._speedNeedleAnimating)
			{
				this._curSpeedNeedleAngle = Mathf.Clamp(this.MIN_SPEED_NEEDLE_ANGLE - this._speedNeedleAngleMultiplier * value, this.MAX_SPEED_NEEDLE_ANGLE, this.MIN_SPEED_NEEDLE_ANGLE);
				if (Mathf.Abs(this._prevSpeedNeedleAngle - this._curSpeedNeedleAngle) > this.MIN_DELTA_RPM_TO_ANIMATE && this.RaceStarted())
				{
					this._speedNeedleAnimating = true;
					base.StopCoroutine("AnimateNeedle");
					base.StartCoroutine("AnimateNeedle");
				}
				else
				{
					this._prevSpeedNeedleAngle = this._curSpeedNeedleAngle;
					if (this._speedNeedle != null)
					{
						this._speedNeedle.transform.localRotation = Quaternion.Euler(new Vector3(this._speedNeedleOrigAngle.x, this._speedNeedleOrigAngle.y, this._curSpeedNeedleAngle));
					}
				}
			}
		}
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x0003BB68 File Offset: 0x00039D68
	public void OnInfoPanelsOpen()
	{
		if (Profile.Instance.CurrentRaceId != "tutorial_01")
		{
			base.StartCoroutine("ShowInfoPanels");
		}
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x0003BB90 File Offset: 0x00039D90
	private IEnumerator ShowInfoPanels()
	{
		if (!this._callBackHudManager.CountdownStarted())
		{
			RaceDB.RaceData _raceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			this._raceType = _raceData.RaceType;
			if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				yield return new WaitForSeconds(2f);
			}
			else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._infoPlayer_panel.transform.localPosition = new Vector3(0f, 1.7f, -1.8f);
				this._infoPlayer_panel.transform.localEulerAngles += new Vector3(0f, 180f, 0f);
				yield return new WaitForSeconds(1.5f);
			}
			else if (this._raceType == RaceDB.RACE_TYPE.HEIST)
			{
				yield return new WaitForSeconds(4.25f);
			}
		}
		float delay = 0f;
		if (!this._callBackHudManager.CountdownStarted())
		{
			if (RaceManager.Instance.AiCarController != null)
			{
				if (this._raceType != RaceDB.RACE_TYPE.LAP && this._raceType != RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					delay = 2.25f;
				}
				this._infoAI_driverNameLbl.transform.localScale = this._info_username_origScale;
				this._infoAI_carNameLbl.transform.localScale = this._info_carNameLbl_origScale;
				this._infoAI_PIicon.transform.localScale = this._info_pi_icon_origScale;
				this._infoAI_PILbl.transform.localScale = this._info_piLbl_origScale;
				this._infoAI_logo.transform.localScale = this._info_logo_origScale_ai;
				AnimateScale.Do(this._infoAI_BG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(1f, 25.5f, 80f), new Vector3(378f, 25.5f, 80f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.1f, 0f, null, null);
				AnimateScale.Do(this._infoAI_whiteBG.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.1f, null, null);
				AnimateScale.Do(this._infoAI_whiteBG_2.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_2_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_2_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.2f, null, null);
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_driverNameLbl, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_carNameLbl, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_PIicon, 0.2f));
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_PILbl, 0.2f));
				AnimateScale.Do(this._infoAI_ribbon.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_ribbon_origScale, new Vector3(1f, 0f, 0f)), this._info_ribbon_origScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.8f, 0.5f, null, null);
				base.StartCoroutine(this.BlinkOnUIObject(this._infoAI_logo, 1f));
			}
			this._infoPlayer_driverNameLbl.transform.localScale = this._info_username_origScale;
			this._infoPlayer_carNameLbl.transform.localScale = this._info_carNameLbl_origScale;
			this._infoPlayer_PIicon.transform.localScale = this._info_pi_icon_origScale;
			this._infoPlayer_PILbl.transform.localScale = this._info_piLbl_origScale;
			this._infoPlayer_logo.transform.localScale = this._info_logo_origScale;
			AnimateScale.Do(this._infoPlayer_BG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(1f, 25.5f, 80f), new Vector3(378f, 25.5f, 80f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.1f, 0f + delay, null, null);
			AnimateScale.Do(this._infoPlayer_whiteBG.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.1f + delay, null, null);
			AnimateScale.Do(this._infoPlayer_whiteBG_2.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_whiteBG_2_origScale, new Vector3(0f, 1f, 1f)), this._info_whiteBG_2_origScale, new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.5f, 0.2f + delay, null, null);
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_driverNameLbl, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_carNameLbl, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_PIicon, 0.2f + delay));
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_PILbl, 0.2f + delay));
			AnimateScale.Do(this._infoPlayer_ribbon.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._info_ribbon_origScale, new Vector3(1f, 0f, 0f)), this._info_ribbon_origScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.8f, 0.5f + delay, null, null);
			base.StartCoroutine(this.BlinkOnUIObject(this._infoPlayer_logo, 1.1f + delay));
			this._infoPanelsOpened = true;
		}
		yield break;
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0003BBAC File Offset: 0x00039DAC
	public bool InfoPanelsOpened
	{
		get
		{
			return this._infoPanelsOpened;
		}
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x0003BBB4 File Offset: 0x00039DB4
	private IEnumerator BlinkOnUIObject(UISprite spr, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (!this._callBackHudManager.CountdownStarted())
		{
			for (int i = 0; i < 2; i++)
			{
				if (spr != null)
				{
					spr.enabled = true;
					yield return new WaitForSeconds(0.05f);
				}
				if (spr != null)
				{
					spr.enabled = false;
					yield return new WaitForSeconds(0.05f);
				}
			}
			if (!this._callBackHudManager.CountdownStarted())
			{
				yield return new WaitForSeconds(0.05f);
				if (spr != null)
				{
					spr.enabled = true;
				}
			}
		}
		yield break;
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x0003BBEC File Offset: 0x00039DEC
	private IEnumerator BlinkOnUIObject(UILabel spr, float delay)
	{
		yield return new WaitForSeconds(delay);
		if (!this._callBackHudManager.CountdownStarted())
		{
			for (int i = 0; i < 2; i++)
			{
				if (!this._callBackHudManager.CountdownStarted())
				{
					if (spr != null)
					{
						spr.enabled = true;
					}
					yield return new WaitForSeconds(0.05f);
					if (spr != null)
					{
						spr.enabled = false;
					}
					yield return new WaitForSeconds(0.05f);
				}
			}
			if (!this._callBackHudManager.CountdownStarted())
			{
				yield return new WaitForSeconds(0.05f);
				if (spr != null)
				{
					spr.enabled = true;
				}
			}
		}
		yield break;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0003BC24 File Offset: 0x00039E24
	public void OnInfoPanelsClear()
	{
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			AnimateScale.Do(this._speedTargetPrompt, EZAnimation.ANIM_MODE.To, new Vector3(this._speedTargetPrompt.transform.localScale.x, 0f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		}
		base.StopCoroutine("ShowInfoPanels");
		if (this._infoAI_panel != null)
		{
			global::UnityEngine.Object.Destroy(this._infoAI_panel);
		}
		if (this._infoPlayer_panel != null)
		{
			global::UnityEngine.Object.Destroy(this._infoPlayer_panel);
		}
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0003BCD8 File Offset: 0x00039ED8
	public void OnTutorialPause()
	{
		this._tutorialPaused = true;
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0003BCE4 File Offset: 0x00039EE4
	public void OnTutorialResume()
	{
		this._tutorialPaused = false;
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0003BCF0 File Offset: 0x00039EF0
	public void LapComplete()
	{
		if (this._callBackHudManager._localPlayerController.CurrentLap == RaceManager.Instance.RaceData.heistGateTimes.Length - 1)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_FINAL_LAP";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 1)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_2";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 2)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_3";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 3)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_4";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 4)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_5";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 5)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_6";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 6)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_7";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 7)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_8";
		}
		else if (this._callBackHudManager._localPlayerController.CurrentLap == 8)
		{
			this._lapComplete_Text.text = "ID_UI_HUD_LAP_9";
		}
		if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._lapComplete_Text2.text = "ID_UI_RESULTS_UNIT_SECS";
			this._lapComplete_Text2.text = this._lapComplete_Text2.text.ToUpper();
			this._lapComplete_Text2.text = string.Concat(new object[]
			{
				"+",
				(int)(RaceManager.Instance.RaceData.heistGateTimes[this._callBackHudManager._localPlayerController.CurrentLap] - this._callBackHudManager._localPlayerController.TotalRaceTime) - (int)(RaceManager.Instance.RaceData.heistGateTimes[this._callBackHudManager._localPlayerController.CurrentLap - 1] - this._callBackHudManager._localPlayerController.TotalRaceTime),
				"  ",
				this._lapComplete_Text2.text
			});
		}
		else
		{
			this._lapComplete_Text2.text = "ID_UI_RESULTS_UNIT_SECS";
			this._lapComplete_Text2.text = this._lapComplete_Text2.text.ToUpper();
			float num = 0f;
			if (this._callBackHudManager._localPlayerController.LastDistanceMeasured > this._callBackHudManager._aiPlayerController.LastDistanceMeasured)
			{
				num = this._callBackHudManager._aiPlayerController.LastDistanceMeasured;
			}
			else if (this._callBackHudManager._localPlayerController.LastDistanceMeasured < this._callBackHudManager._aiPlayerController.LastDistanceMeasured)
			{
				num = this._callBackHudManager._localPlayerController.LastDistanceMeasured;
			}
			float num2 = this._callBackHudManager._localPlayerController.TimeAtDistance[num] - this._callBackHudManager._aiPlayerController.TimeAtDistance[num];
			this._lapComplete_Text2.text = ((num2 <= 0f) ? string.Empty : "+") + num2.ToString("0.000") + " " + this._lapComplete_Text2.text;
		}
		this.AnimateLapCompleteLbl();
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x060009ED RID: 2541 RVA: 0x0003C088 File Offset: 0x0003A288
	public bool Resuming
	{
		get
		{
			return this._resuming;
		}
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0003C090 File Offset: 0x0003A290
	public void OnGameplayResume()
	{
		this._resuming = true;
		base.StopCoroutine("ResumeGameplay");
		base.StartCoroutine("ResumeGameplay");
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0003C0B0 File Offset: 0x0003A2B0
	private IEnumerator ResumeGameplay()
	{
		CameraShake cs = GameObject.Find("DC").GetComponent<CameraShake>();
		cs.Enable(false);
		global::UnityEngine.Time.timeScale = 1f;
		base.StopCoroutine("AnimateCountdown3");
		base.StopCoroutine("AnimateCountdown2");
		base.StopCoroutine("AnimateCountdown1");
		base.StopCoroutine("AnimateCountdownGO");
		this.ShowButton(this._shifter, false, false);
		this.ShowButton(this._shiftArrows, false, false);
		this.ShowButton(this._driftGlow.transform.parent.gameObject, false, false);
		this.ShowButton(this._nosButton, false, false);
		this.ShowButton(this._doubleNosButton, false, false);
		if ((!this._driftTutorialPaused || !this._driftTutorialOn) && !this._tutorialPaused)
		{
			float remainingTime = 3.2f;
			float _countdownCurTime = 4f;
			while (remainingTime > 0f)
			{
				remainingTime += -global::UnityEngine.Time.deltaTime;
				int time = Mathf.CeilToInt(remainingTime);
				if ((float)time != _countdownCurTime)
				{
					_countdownCurTime = (float)time;
					float timeDiff = 0f;
					if (time == 0)
					{
						this.SetStartFeedbackGO(timeDiff);
					}
					else if (time == 3)
					{
						timeDiff = 3f - remainingTime;
						this.SetStartFeedback3(timeDiff);
					}
					else if (time == 2)
					{
						timeDiff = 2f - remainingTime;
						this.SetStartFeedback2(timeDiff);
					}
					else if (time == 1)
					{
						timeDiff = 1f - remainingTime;
						this.SetStartFeedback1(timeDiff);
					}
				}
				yield return new WaitForEndOfFrame();
			}
		}
		this.ShowButton(this._shifter, true, false);
		this.ShowButton(this._shiftArrows, true, false);
		this.ShowButton(this._nosButton, true, false);
		this.ShowButton(this._doubleNosButton, true, false);
		if (this._driftBtnEnabled)
		{
			this.ShowButton(this._driftGlow.transform.parent.gameObject, true, false);
		}
		foreach (GameObject dir in GameObject.FindGameObjectsWithTag("Director"))
		{
			if (dir != null)
			{
				Director director = dir.GetComponent<Director>();
				if (director != null)
				{
					director.Resume();
				}
			}
		}
		RaceManager.EnablePlayerEngine(true);
		RaceManager.EnableAIEngine(true);
		AudioControl.Mute(false);
		PauseManager.ResumeAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		cs.Enable(true);
		global::EB.Sequence.Component.Activate(base.gameObject, "GameplayResumed", typeof(SequenceEvent_GameEvent));
		this._resuming = false;
		yield break;
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0003C0CC File Offset: 0x0003A2CC
	private void OnBackClicked()
	{
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			return;
		}
		if (!this._hasCompletedIntroAnim)
		{
			return;
		}
		if (this._activeTopBar != null)
		{
			GameObject[] objects = Util.GetObjects(this._activeTopBar, "PauseButton");
			GameObject[] array = objects;
			int num = 0;
			if (num < array.Length)
			{
				GameObject gameObject = array[num];
				PauseButton pauseButton = Util.FindComponent<PauseButton>(gameObject);
				pauseButton.ButtonHit();
				return;
			}
		}
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0003C144 File Offset: 0x0003A344
	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			if (this._resuming)
			{
				base.StopCoroutine("ResumeGameplay");
			}
		}
		else if (this._driftTutorialOn && this._callBackHudManager != null && this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.OnDriftTurnReleased();
		}
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0003C1A4 File Offset: 0x0003A3A4
	public void StartShiftMode()
	{
		global::EB.Sequence.Component.Activate(null, "OnShiftModeStarted", typeof(SequenceEvent_GameEvent));
		global::EB.Sequence.Component.Activate(null, "ResetSpecialNumberCamera", typeof(SequenceEvent_GameEvent));
		global::EB.Sequence.Component.Activate(null, "NextDirector", typeof(SequenceEvent_GameEvent));
		this._callBackHudManager._localPlayerController.CurrentGameMode = PlayerController.GAME_MODE.SHIFTING;
		this.EnableButtonImmediate(this._eBrake, false);
		this.ToggleEnableNOS(true);
		this.ToggleEnableDoubleNOS(true);
		this.EnableButtonImmediate(this._shifter, true);
		this.EnableButtonImmediate(this._shiftArrows, true);
		this._callBackHudManager._localPlayerCar.AutoShift = false;
		base.StartCoroutine("WaitToTurnShiftingOn");
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.HEIST)
		{
			GameObject gameObject = GameObject.Find("Flip Car");
			if (gameObject != null)
			{
				gameObject.transform.root.gameObject.SendMessage("OnStraightaway");
			}
		}
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0003C2A0 File Offset: 0x0003A4A0
	public void StartDriftMode()
	{
		this.EnableButtonImmediate(this._shifter, false);
		this.EnableButtonImmediate(this._shiftArrows, false);
		this.AnimateModeChangeLbl();
		this._callBackHudManager._localPlayerCar.AutoShift = true;
		global::EB.Sequence.Component.Activate(null, "OnDriftModeStarted", typeof(SequenceEvent_GameEvent));
		if (this._callBackHudManager._localPlayerCar.RPM > this._callBackHudManager._localPlayerCar.PerfectShiftRPM)
		{
			this.OnShiftUpTouched();
		}
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x0003C320 File Offset: 0x0003A520
	public void UpdateCurrentDriftApproachPercent()
	{
		if (this._callBackHudManager == null || this._callBackHudManager._localPlayerController == null || this._callBackHudManager._localPlayerController.DriftStartTrigger == null)
		{
			return;
		}
		float num = this._callBackHudManager._localPlayerCar.transform.InverseTransformPoint(this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.position).z - this._callBackHudManager._localPlayerController.HalfCarLength;
		this._currentDriftApproachPercent = Mathf.Clamp((1f - num / (this._callBackHudManager._localPlayerController.DriftStartDistance - this._callBackHudManager._localPlayerController.HalfCarLength)) * 100f, 0f, 101f);
		if (this._currentDriftApproachPercent > 95f && !this._driftApproachPerfectFired)
		{
			global::EB.Debug.Log("GameHud - UpdateCurrentDriftApproachPercent: _currentDriftApproachPercent > 95", new object[0]);
			this._driftApproachPerfectFired = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "DriftApproachPerfect", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0003C444 File Offset: 0x0003A644
	public void Drift()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerDriftCarController.UpdateDriftApproach();
		if (this._driftTurnPressed && !this._driftTutorialPaused && this._callBackHudManager._localPlayerCar.EngineOn && this._callBackHudManager._localPlayerController.DriftTimeSinceCompletion < 110f)
		{
			if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.L90 || this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R90)
			{
				this._bonusAmt += (float)Tuning.Instance.DriftBonus90 * 0.01f * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass] * this._callBackHudManager._localPlayerController.DriftDeltaTurnProgress;
			}
			else
			{
				this._bonusAmt += (float)Tuning.Instance.DriftBonus180 * 0.01f * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass] * this._callBackHudManager._localPlayerController.DriftDeltaTurnProgress;
			}
			this._bonusFeedbackAmountLbl.text = ((int)this._bonusAmt).ToString();
		}
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0003C590 File Offset: 0x0003A790
	private IEnumerator FailDriftBonusFeedback()
	{
		yield return new WaitForEndOfFrame();
		this._bonusAmt = 0f;
		this._bonusFeedbackAmountLbl.text = ((int)this._bonusAmt).ToString();
		if (this._bonusFeedbackEdgeTop.color.a > 0f && this._bonusFeedbackEdgeTop.transform.localScale.x > 0f)
		{
			this._bonusFeedbackEdgeTop.color = this._missHighlight;
		}
		if (this._bonusFeedbackEdgeBottom.color.a > 0f && this._bonusFeedbackEdgeBottom.transform.localScale.x > 0f)
		{
			this._bonusFeedbackEdgeBottom.color = this._missHighlight;
		}
		if (this._bonusFeedbackAdditive.renderer.material.color.a > 0f && this._bonusFeedbackAdditive.transform.localScale.x > 0f)
		{
			this._bonusFeedbackAdditive.renderer.material.color = this._missHighlight;
		}
		if (this._bonusFeedbackBG.color.a > 0f && this._bonusFeedbackBG.transform.localScale.y > 0f)
		{
			this._bonusFeedbackBG.color = this._missHighlight;
		}
		base.StopCoroutine("AnimateBonusFeedbackCoroutine");
		base.StopCoroutine("BlinkBonusLabels");
		base.StopCoroutine("BlinkBonusLabelsUntilStopped");
		TweenColor tc = this._bonusFeedbackEdgeTop.GetComponent<TweenColor>();
		if (tc != null)
		{
			tc.from = this._bonusFeedbackEdgeTop.color;
			tc.to = new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f);
			tc.duration = 0.25f;
			tc.Reset();
			tc.Play(true);
		}
		TweenColor tc2 = this._bonusFeedbackEdgeBottom.GetComponent<TweenColor>();
		if (tc2 != null)
		{
			tc2.from = this._bonusFeedbackEdgeBottom.color;
			tc2.to = new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f);
			tc2.duration = 0.25f;
			tc2.Reset();
			tc2.Play(true);
		}
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), 0.1f, 0f);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 53f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-29f, 53f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackAmountLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(29f, 53f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(3f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0.2f, null, null);
		yield return new WaitForSeconds(0.2f);
		TweenColor tc3 = this._bonusFeedbackCoin.GetComponent<TweenColor>();
		if (tc3 != null)
		{
			tc3.from = this._bonusFeedbackCoin.color;
			tc3.to = new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f);
			tc3.duration = 0.25f;
			tc3.Reset();
			tc3.Play(true);
		}
		TweenColor.Begin(this._bonusFeedbackBG.gameObject, 0.25f, new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.25f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.25f, new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f));
		yield return new WaitForSeconds(0.5f);
		this._animatingBonusFeedback = false;
		this._canDisplayNewMessage = true;
		yield break;
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0003C5AC File Offset: 0x0003A7AC
	private void ShowBoostSuccessFeedback()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._boostChecked = true;
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("ExitCornerSuccessfully");
		int carClass = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
		this._callBackHudManager._localPlayerCar.CarNOS.ApplyBoost(Tuning.Instance.PerfectLaunchBoostDuration, Tuning.Instance.PerfectDriftBoostTorque[carClass] + Tuning.Instance.PerfectDriftBoostTorque[carClass] * this._callBackHudManager._localPlayerCar.CarNOS.PerfectLaunchBoostIncPercentage);
		this._callBackHudManager._localPlayerController.NumDriftBoost++;
		base.StartCoroutine("BoostSuccess");
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x0003C674 File Offset: 0x0003A874
	private void ShowBoostFailFeedback()
	{
		this._boostChecked = true;
		base.StartCoroutine("FailDriftBonusFeedback");
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x0003C68C File Offset: 0x0003A88C
	private IEnumerator BoostSuccess()
	{
		this._boostFeedbackText.color = Color.white;
		this._boostFeedbackGreyBar.transform.localScale = Vector3.zero;
		this._boostFeedbackText.transform.localScale = Vector3.zero;
		this._boostFeedbackText.text = "ID_UI_HUD_DRIFT_METER_BOOST_TEXT";
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 0f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1.5f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, null);
		AnimateScale.Do(this._boostFeedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackGreyBarOrigScale, new Vector3(1f, 0f, 1f)), this._boostFeedbackGreyBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0.2f, null, null);
		AnimateScale.Do(this._boostFeedbackText.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.zero, this._boostFeedbackTextOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		this._boostFeedbackText.color = Color.white;
		FadeRenderer.Do(this._boostFeedbackText.gameObject, Color.white, new Color(1f, 1f, 1f, 0.5f), 0.1f, 0.2f);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, new Color(1f, 1f, 1f, 0.3f), Color.white, 0.2f, 0.4f);
		AnimatePosition.Do(this._boostFeedbackLeftFlare, EZAnimation.ANIM_MODE.FromTo, new Vector3(-1500f, this._boostFeedbackLeftFlareOrigLoc.y, this._boostFeedbackLeftFlareOrigLoc.z), new Vector3(1500f, this._boostFeedbackLeftFlareOrigLoc.y, this._boostFeedbackLeftFlareOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.6f, 0f, null, null);
		AnimatePosition.Do(this._boostFeedbackRightFlare, EZAnimation.ANIM_MODE.FromTo, new Vector3(1500f, this._boostFeedbackRightFlareOrigLoc.y, this._boostFeedbackRightFlareOrigLoc.z), new Vector3(-1500f, this._boostFeedbackRightFlareOrigLoc.y, this._boostFeedbackRightFlareOrigLoc.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.6f, 0f, null, null);
		foreach (GameObject flame in this._boostFeedbackFlames)
		{
			if (flame != null)
			{
				FadeRenderer.Do(flame, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.5f), 0.1f, 0.1f);
			}
		}
		yield return new WaitForSeconds(0.2f);
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 2f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.1f, 0.1f, null, null);
		yield return new WaitForSeconds(0.2f);
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.FromTo, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1f, 1f)), Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 1.25f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, Color.white, new Color(1f, 1f, 1f, 0.5f), 0.2f, 0f);
		FadeRenderer.Do(this._boostFeedbackText.gameObject, new Color(1f, 1f, 1f, 0.3f), Color.white, 0.2f, 0.2f);
		yield return new WaitForSeconds(1f);
		foreach (GameObject flame2 in this._boostFeedbackFlames)
		{
			if (flame2 != null)
			{
				FadeRenderer.Do(flame2, new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f), 0.1f, 0f);
			}
		}
		TweenColor.Begin(this._boostFeedbackText.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
		AnimateScale.Do(this._boostFeedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._boostFeedbackColorBarOrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0.1f, null, null);
		AnimateScale.Do(this._boostFeedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._boostFeedbackGreyBarOrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0.1f, null, null);
		this._driftTutorialOn = false;
		yield break;
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x0003C6A8 File Offset: 0x0003A8A8
	private void FailDrift()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0.8f;
		this.SetFeedback("ID_UI_HUD_FEEDBACK_MISSED_DRIFT_ENTRY", this._good, 1f, 0, false, this._badDrift);
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
		global::EB.Sequence.Component.Activate(null, "OnDriftMiss", typeof(SequenceEvent_GameEvent));
		TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._good);
		this._callBackHudManager._localPlayerController.NumDriftEarly++;
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerEarly");
		this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS;
		this._driftExitPerfectFired = false;
		this.ToggleEnableBrake(false);
		this.ToggleClearShiftPrompts();
		this._boostChecked = false;
		this._callBackHudManager._localPlayerController.ResetDriftValues();
		this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
		this._approachingDrift = false;
		this._driftAttempted = true;
		if (this._callBackHudManager._localPlayerController != null)
		{
			this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
		}
		else
		{
			global::EB.Debug.LogError("_callBackHudManager._localPlayerController is null!!!", new object[0]);
		}
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x0003C834 File Offset: 0x0003AA34
	private void EarlyExit()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._boostChecked)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R180 || this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.R90)
		{
			global::EB.Sequence.Component.Activate(null, "OnDriftRightExit", typeof(SequenceEvent_GameEvent));
		}
		else if (this._callBackHudManager._localPlayerController.TurnType == PlayerController.TURN_TYPE.L90)
		{
			global::EB.Sequence.Component.Activate(null, "OnDriftLeftExit", typeof(SequenceEvent_GameEvent));
		}
		this.ToggleEnableBrake(false);
		if (this._callBackHudManager._localPlayerController.DriftTotalTurnProgress < 50f)
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_HOLD_DRIFT_BUTTON", this._miss, 3f, 0, false, this._badDrift);
		}
		else
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_DRIFT_EXIT", this._miss, 2f, 0, false, this._badDrift);
		}
		this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0003C950 File Offset: 0x0003AB50
	private void LateExit()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._driftButtonLight.color != new Color(1f, 1f, 1f, 0f))
		{
			this.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_DRIFT_EXIT", this._miss, 2f, 0, false, this._badDrift);
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("FailCorner");
		}
		this.ToggleEnableBrake(false);
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x0003C9E0 File Offset: 0x0003ABE0
	public void ShowDriftEntranceFeedback()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		global::EB.Debug.Log("Current Drift Approach Percent: " + this._currentDriftApproachPercent, new object[0]);
		if (this._currentDriftApproachPercent > 87.5f)
		{
			this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.PERFECT;
			this.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_DRIFT_ENTRY", this._perfect, 1f, (int)((float)Tuning.Instance.DriftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), true, this._perfectDrift);
			TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._perfect);
			this._callBackHudManager._localPlayerController.NumDriftPerfect++;
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerPerfect");
		}
		else
		{
			this._callBackHudManager._localPlayerController.PressedDriftType = PlayerController.DRIFT_TYPE.GOOD;
			this.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_DRIFT_ENTRY", this._good, 1f, 0, false, this._badDrift);
			TweenColor.Begin(this._driftButtonLight.gameObject, 0.2f, this._good);
			this._callBackHudManager._localPlayerController.NumDriftEarly++;
			this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("EnterCornerEarly");
		}
		this._driftExitPerfectFired = false;
		this.ToggleClearShiftPrompts();
		this._boostChecked = false;
		this._callBackHudManager._localPlayerController.ResetDriftValues();
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x0003CB88 File Offset: 0x0003AD88
	public void ToggleDriftTutorial(bool isTutorial)
	{
		this._driftTutorialOn = isTutorial;
		global::EB.Debug.LogWarning("WE'RE SETTING THIS DRIFT TUTORIAL THINGY TO: " + isTutorial, new object[0]);
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
	public void OnDriftExitPerfectStart()
	{
		this._inDriftExitPerfectZone = true;
		global::EB.Sequence.Component.Activate(base.gameObject, "DriftExitPerfect", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x0003CBDC File Offset: 0x0003ADDC
	public void OnDriftExitPerfectEnd()
	{
		this._inDriftExitPerfectZone = false;
		if (!this._awardDriftBonus)
		{
			this._awardDriftBonus = false;
			this._showBonusFeedback = false;
		}
		if (this._driftTurnPressed || !this._boostChecked)
		{
			this.ShowBoostFailFeedback();
			this.OnDriftTurnReleased();
			this._driftTurnPressed = false;
			global::EB.Sequence.Component.Activate(null, "OnDriftCameraExit", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x0003CC48 File Offset: 0x0003AE48
	private void OnDriftTurnPressed()
	{
		if (this._resuming)
		{
			this._driftTurnPressed = true;
		}
		if (this._driftTutorialPaused)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "TutorialDriftResumed", typeof(SequenceEvent_GameEvent));
			this._driftTutorialPaused = false;
			if (!this._inDriftExitPerfectZone)
			{
				return;
			}
		}
		if (this._callBackHudManager == null || this._driftAttempted)
		{
			return;
		}
		if (this._currentDriftApproachPercent < 100f || this._driftTutorialOn)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftTurnPressed", typeof(SequenceEvent_GameEvent));
			this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = this._currentDriftApproachPercent;
			this.ShowDriftEntranceFeedback();
			this._driftAttempted = true;
			this._driftTurnPressed = true;
			this._approachingDrift = false;
			this._callBackHudManager._localPlayerController.DriftValue = 1f;
			return;
		}
		this.FailDrift();
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x0003CD40 File Offset: 0x0003AF40
	private void OnDriftTurnReleased()
	{
		if (this._driftTutorialOn && !this._inDriftExitPerfectZone)
		{
			this._driftTutorialPaused = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "TutorialDriftPaused", typeof(SequenceEvent_GameEvent));
			return;
		}
		if (this._callBackHudManager == null || this._callBackHudManager._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			return;
		}
		this._callBackHudManager._localPlayerController.DriftValue = 1f;
		this.ToggleEnableBrake(false);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftTurnReleased", typeof(SequenceEvent_GameEvent));
		this._driftTurnPressed = false;
		global::EB.Debug.LogWarning("PRESSED DRIFT TYPE = " + this._callBackHudManager._localPlayerController.PressedDriftType, new object[0]);
		if (this._callBackHudManager._localPlayerController.PressedDriftType != PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS)
		{
			global::EB.Debug.LogWarning("_inDriftExitPerfectZone = {0}, _driftTutorialOn = {1}", new object[] { this._inDriftExitPerfectZone, this._driftTutorialOn });
			if (this._inDriftExitPerfectZone)
			{
				this._callBackHudManager._localPlayerController.DriftStartTrigger.transform.root.SendMessage("ExitCornerSuccessfully");
				this._awardDriftBonus = true;
				if (this._callBackHudManager._localPlayerController.PressedDriftType == PlayerController.DRIFT_TYPE.PERFECT)
				{
					global::ObjectivesManager.Instance.LogObjectiveAction(global::ObjectivesManager.ObjectiveRequirementType.PERFECT_DRIFT, true, null);
				}
				this._showBonusFeedback = false;
				this.ShowBoostSuccessFeedback();
			}
			else
			{
				if (this._callBackHudManager._localPlayerController.DriftTotalTurnProgress < 100f)
				{
					this.EarlyExit();
				}
				else
				{
					this.LateExit();
				}
				this._awardDriftBonus = false;
				this._showBonusFeedback = false;
				this.ShowBoostFailFeedback();
			}
		}
		if (this._callBackHudManager._localPlayerController.OnLastCorner && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.LAP && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._callBackHudManager.ClearShiftChecks();
			this.StartShiftMode();
		}
	}

	// Token: 0x06000A03 RID: 2563 RVA: 0x0003CF4C File Offset: 0x0003B14C
	public void OnDriftModeEnter()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerController.CurrentGameMode == PlayerController.GAME_MODE.SHIFTING)
		{
			this.StartDriftMode();
		}
	}

	// Token: 0x06000A04 RID: 2564 RVA: 0x0003CF78 File Offset: 0x0003B178
	public void OnDriftLeadUp()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager._localPlayerCar.InitializeAngles();
		this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0f;
		this.EnableButtonImmediate(this._eBrake, true);
		this.ToggleEnableBrake(true);
		global::EB.Sequence.Component.Activate(null, "OnDriftButtonShown", typeof(SequenceEvent_GameEvent));
		this._approachingDrift = true;
		this._currentDriftApproachPercent = 0f;
		this._bonusAmt = 0f;
		this._driftAttempted = false;
		this._awardDriftBonus = false;
		this._showBonusFeedback = false;
		this.ToggleShiftFeedback(0);
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x0003D018 File Offset: 0x0003B218
	public void OnDrifting()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._driftTutorialOn && !this._driftTurnPressed)
		{
			this.OnDriftTurnPressed();
		}
		else if (this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent == 0f && !this._driftAttempted && !this._driftTurnPressed)
		{
			this._callBackHudManager._localPlayerController.CurrentDriftEntryPercent = 0.8f;
			this.FailDrift();
		}
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x0003D0A0 File Offset: 0x0003B2A0
	private IEnumerator DoThis()
	{
		yield return new WaitForEndOfFrame();
		this.OnDriftTurnPressed();
		yield break;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x0003D0BC File Offset: 0x0003B2BC
	public void EndDrift()
	{
		this._inDriftExitPerfectZone = false;
		if (!this._boostChecked)
		{
			this.ShowBoostFailFeedback();
		}
		this.ToggleEnableBrake(false);
		this._driftTurnPressed = false;
		this._bonusAmt = 0f;
		if (this._callBackHudManager != null && this._callBackHudManager._localPlayerController.OnLastCorner && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.LAP && RaceManager.Instance.RaceData.RaceType != RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.StartShiftMode();
		}
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x0003D14C File Offset: 0x0003B34C
	private IEnumerator WaitToTurnShiftingOn()
	{
		if (this._callBackHudManager != null)
		{
			for (int i = 0; i < 3; i++)
			{
				if (this._callBackHudManager._localPlayerCar.RPM > this._callBackHudManager._localPlayerCar.PerfectShiftRPM)
				{
					this._callBackHudManager._localPlayerCar.ShiftUp();
				}
				yield return new WaitForSeconds(0.1f);
			}
		}
		this.ToggleEnableGear(true);
		yield break;
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x0003D168 File Offset: 0x0003B368
	public void ShowOnComingTrafficTransition()
	{
		this._driftTransitionArrow.depth = -13;
		this._driftTransitionBG.depth = -14;
		this._driftTransitionArrow.spriteName = "shift_feedback_arrow";
		this._driftTransitionArrow.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		base.StartCoroutine("OncomingTrafficTransition");
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x0003D1D0 File Offset: 0x0003B3D0
	private IEnumerator OncomingTrafficTransition()
	{
		AnimatePosition.Do(this._driftTransition, EZAnimation.ANIM_MODE.FromTo, Vector3.zero, new Vector3(0f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.3f);
		this._driftTransitionArrow.depth = 7;
		this._driftTransitionBG.depth = 6;
		for (int i = 0; i < 2; i++)
		{
			TweenColor.Begin(this._driftTransitionBG.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
			TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.1f, new Color(1f, 1f, 1f, 0f));
			yield return new WaitForSeconds(0.1f);
			TweenColor.Begin(this._driftTransitionBG.gameObject, 0.1f, new Color(1f, 1f, 1f, 1f));
			TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.1f, new Color(1f, 1f, 1f, 1f));
			yield return new WaitForSeconds(0.1f);
		}
		AnimatePosition.Do(this._driftTransition, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 350f, 0f), Vector3.zero, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		TweenColor.Begin(this._driftTransitionBG.gameObject, 0.3f, new Color(0.498039216f, 0.870588243f, 0.164705887f, 0f));
		TweenColor.Begin(this._driftTransitionArrow.gameObject, 0.3f, new Color(0.498039216f, 0.870588243f, 0.164705887f, 0f));
		yield return new WaitForSeconds(0.2f);
		yield break;
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x0003D1EC File Offset: 0x0003B3EC
	private void ListenForTrafficSwipe()
	{
		if ((Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android) && Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase == TouchPhase.Began)
			{
				this._touchStartPosition = Input.GetTouch(0).position;
			}
			if (Input.GetTouch(0).phase == TouchPhase.Moved)
			{
				float num = Input.GetTouch(0).position.x - this._touchStartPosition.x;
				global::EB.Debug.Log("INPUTDELTA FOR IPHONE: " + num, new object[0]);
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"START X: ",
					this._touchStartPosition.x,
					", CURRENT X: ",
					Input.GetTouch(0).position.x
				}), new object[0]);
				if (Mathf.Abs(num) > this._swipeThreshold)
				{
					global::EB.Debug.Log("InputDelta iOS: " + num, new object[0]);
					if (num > 0f)
					{
						global::EB.Debug.Log("Setting Swipe to: " + GameHud.Swipe.Right.ToString(), new object[0]);
						this._currentSwipe = GameHud.Swipe.Right;
						this._callBackHudManager._localPlayerController.CurrentSwerveType = PlayerController.SWERVE_TYPE.RIGHT;
					}
					else if (num < 0f)
					{
						global::EB.Debug.Log("Setting Swipe to: " + GameHud.Swipe.Left.ToString(), new object[0]);
						this._currentSwipe = GameHud.Swipe.Left;
						this._callBackHudManager._localPlayerController.CurrentSwerveType = PlayerController.SWERVE_TYPE.LEFT;
					}
					this._listenForTrafficSwipe = false;
					this.CheckForSwipeInput();
				}
			}
		}
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x0003D3B4 File Offset: 0x0003B5B4
	public void EnableSwipeInput()
	{
		this._listenForTrafficSwipe = true;
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x0003D3C0 File Offset: 0x0003B5C0
	public void CheckForSwipeInput()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "AnimNode");
		if (this._callBackHudManager._localPlayerController.CollisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			global::EB.Debug.Log("PLAYER SHOULD SWERVE RIGHT", new object[0]);
			if (this._currentSwipe == GameHud.Swipe.Right)
			{
				global::EB.Debug.Log("PLAYER SWERVED RIGHT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Right_Success");
				foreach (object obj in objectExactMatch.animation)
				{
					AnimationState animationState = (AnimationState)obj;
					if (animationState != null)
					{
						animationState.speed = 2f;
					}
				}
			}
			else if (this._currentSwipe == GameHud.Swipe.Left)
			{
				global::EB.Debug.Log("PLAYER SWERVED LEFT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Left_Fail");
			}
			else
			{
				global::EB.Debug.Log("PLAYER DID NOT SWERVE", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.Log("PLAYER SHOULD SWERVE LEFT", new object[0]);
			if (this._currentSwipe == GameHud.Swipe.Left)
			{
				global::EB.Debug.Log("PLAYER SWERVED LEFT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Left_Success");
				foreach (object obj2 in objectExactMatch.animation)
				{
					AnimationState animationState2 = (AnimationState)obj2;
					if (animationState2 != null)
					{
						animationState2.speed = 2f;
					}
				}
			}
			else if (this._currentSwipe == GameHud.Swipe.Right)
			{
				global::EB.Debug.Log("PLAYER SWERVED RIGHT", new object[0]);
				objectExactMatch.animation.Play("Swerve_Right_Fail");
			}
			else
			{
				global::EB.Debug.Log("PLAYER DID NOT SWERVE", new object[0]);
			}
		}
		this._listenForTrafficSwipe = false;
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x0003D5F8 File Offset: 0x0003B7F8
	public void ShowTrafficArrows()
	{
		this._touchStartPosition = Vector2.zero;
		if (this._callBackHudManager._localPlayerController.CollisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			this._oncomingTrafficArrow.transform.eulerAngles = Vector3.zero;
			this._oncomingTrafficArrow.transform.localPosition = new Vector3(-160f, 350f, 0f);
			this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 1f);
			base.StartCoroutine(this.AnimateTrafficArrows(1));
		}
		else
		{
			this._oncomingTrafficArrow.transform.eulerAngles = new Vector3(0f, 180f, 0f);
			this._oncomingTrafficArrow.transform.localPosition = new Vector3(160f, 35f, 0f);
			this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 1f);
			base.StartCoroutine(this.AnimateTrafficArrows(-1));
		}
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x0003D71C File Offset: 0x0003B91C
	private IEnumerator AnimateTrafficArrows(int direction)
	{
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		AnimatePosition.Do(this._oncomingTrafficArrow, EZAnimation.ANIM_MODE.FromTo, new Vector3((float)direction * -160f, 350f, 0f), new Vector3((float)direction * 160f, 350f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 0f, null, null);
		yield return new WaitForSeconds(0.15f);
		yield return new WaitForSeconds(0.15f);
		this._oncomingTrafficArrow.GetComponent<UISprite>().color = new Color(1f, 1f, 1f, 0f);
		this._listenForTrafficSwipe = false;
		yield break;
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x0003D748 File Offset: 0x0003B948
	private IEnumerator AnimateNeedle()
	{
		int direction = 1;
		float incrementValue = this.SPEED_NEEDLE_ANIMATION_SPEED * global::UnityEngine.Time.deltaTime;
		if (this._prevSpeedNeedleAngle > this._curSpeedNeedleAngle)
		{
			direction = -1;
		}
		while (Mathf.Abs(this._curSpeedNeedleAngle - this._prevSpeedNeedleAngle) > incrementValue)
		{
			this._prevSpeedNeedleAngle += incrementValue * (float)direction;
			this._prevSpeedNeedleAngle = Mathf.Clamp(this._prevSpeedNeedleAngle, this.MAX_SPEED_NEEDLE_ANGLE, this.MIN_SPEED_NEEDLE_ANGLE);
			this._speedNeedle.transform.localRotation = Quaternion.Euler(new Vector3(this._speedNeedleOrigAngle.x, this._speedNeedleOrigAngle.y, this._prevSpeedNeedleAngle));
			yield return null;
		}
		this._speedNeedleAnimating = false;
		yield break;
	}

	// Token: 0x170001A2 RID: 418
	// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0003D764 File Offset: 0x0003B964
	public float Speed
	{
		set
		{
			this._speedLbl.text = string.Format("{0:0}", value);
			this._speedDebugLbl.text = string.Format("Speed: {0:00}", value);
		}
	}

	// Token: 0x170001A3 RID: 419
	// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0003D7A8 File Offset: 0x0003B9A8
	public float PlayerDistance
	{
		set
		{
			if (this._initialized && this._enabled)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
				{
					this._youDistance.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG.transform.localScale.x + 13f), 0f, this._distanceBarBG.transform.localScale.x + 13f), this._youDistance.transform.localScale.y, this._youDistance.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
				{
					this._youDistance_Heist.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 0f, this._distanceBarBG_Heist.transform.localScale.x + 13f), this._youDistance_Heist.transform.localScale.y, this._youDistance_Heist.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
				{
					this._youDistance_Solo.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistance * (this._distanceBarBG_Solo.transform.localScale.x + 13f), 0f, this._distanceBarBG_Solo.transform.localScale.x + 13f), this._youDistance_Solo.transform.localScale.y, this._youDistance_Solo.transform.localScale.z);
				}
				else if (this._raceType == RaceDB.RACE_TYPE.LAP)
				{
					if (this._callBackHudManager._localPlayerController.CurrentLap == 0)
					{
						float num = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._youDistance_Heist.transform.localScale = new Vector3(num * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 24f, this._youDistance_Heist.transform.localScale.z);
					}
					else
					{
						float num2 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._youDistance_Heist.transform.localScale = new Vector3(num2 * (this._distanceBarBG_Heist.transform.localScale.x + 13f), 24f, this._youDistance_Heist.transform.localScale.z);
					}
				}
				else if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					if (this._callBackHudManager._localPlayerController.CurrentLap == 0)
					{
						float num3 = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._youDistance.transform.localScale = new Vector3(num3 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._youDistance.transform.localScale.z);
					}
					else
					{
						float num4 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._youDistance.transform.localScale = new Vector3(num4 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._youDistance.transform.localScale.z);
					}
				}
				if (this._position == 1 && value / RaceManager.Instance.RaceTrackInfo._totalTrackLength < this._opponentDistanceValue / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI)
				{
					this.Position = 2;
				}
				else if (this._position == 2 && value / RaceManager.Instance.RaceTrackInfo._totalTrackLength > this._opponentDistanceValue / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI)
				{
					this.Position = 1;
				}
			}
		}
	}

	// Token: 0x170001A4 RID: 420
	// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
	public float OpponentDistance
	{
		set
		{
			if (this._initialized && this._enabled && this._opponentDistance != null)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					if (this._callBackHudManager._aiPlayerController.CurrentLap == 0)
					{
						float num = Mathf.Clamp01(value / (this._totalTrackDistance - 66f)) * (1f / (float)this._numLaps + 0.02f);
						this._opponentDistance.transform.localScale = new Vector3(num * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._opponentDistance.transform.localScale.z);
					}
					else
					{
						float num2 = 1f / (float)this._numLaps + 0.02f + Mathf.Clamp01((value - (this._totalTrackDistance - 66f)) / (this._totalTrackDistance * (float)(this._numLaps - 1))) * (1f - (1f / (float)this._numLaps + 0.02f));
						this._opponentDistance.transform.localScale = new Vector3(num2 * (this._distanceBarBG.transform.localScale.x + 13f), 24f, this._opponentDistance.transform.localScale.z);
					}
				}
				else
				{
					this._opponentDistance.transform.localScale = new Vector3(Mathf.Clamp(value / this._totalTrackDistanceAI * (this._distanceBarBG.transform.localScale.x + 13f), 0f, this._distanceBarBG.transform.localScale.x + 13f), this._opponentDistance.transform.localScale.y, this._opponentDistance.transform.localScale.z);
				}
				this._opponentDistanceValue = value;
			}
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0003DF8C File Offset: 0x0003C18C
	// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0003DF18 File Offset: 0x0003C118
	public int Position
	{
		get
		{
			return this._position;
		}
		set
		{
			if (!this._enabled)
			{
				return;
			}
			if (value == 1)
			{
				this._positionNumberLbl.text = "1";
				this._positionSuffixLbl.text = "ID_UI_HUD_POSITION_SUFFIX_1";
			}
			else if (value == 2)
			{
				this._positionNumberLbl.text = "2";
				this._positionSuffixLbl.text = "ID_UI_HUD_POSITION_SUFFIX_2";
			}
			this._position = value;
		}
	}

	// Token: 0x170001A6 RID: 422
	// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0003DF94 File Offset: 0x0003C194
	public float Torque
	{
		set
		{
			if (this._enabled)
			{
				this._torqueLbl.text = string.Format("Torque Lb-ft: {0:0.00}", value);
			}
		}
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x0003DFC8 File Offset: 0x0003C1C8
	public void UpdateShiftArrowWarning()
	{
		this._shiftArrowWarningTimer += global::UnityEngine.Time.deltaTime;
		if (this._turningRed)
		{
			if (this._shiftArrowWarningTimer < this.halfBlinkTime)
			{
				this._shiftUpArrowFull.color = Color.Lerp(this._shiftUpArrowFull.color, new Color(1f, 0f, 0f, 1f), this._shiftArrowWarningTimer / this.halfBlinkTime);
			}
			else
			{
				this._shiftArrowWarningTimer = 0f;
				this._turningRed = false;
			}
		}
		else if (this._shiftArrowWarningTimer < this.halfBlinkTime)
		{
			this._shiftUpArrowFull.color = Color.Lerp(this._shiftUpArrowFull.color, new Color(1f, 0f, 0f, 0f), this._shiftArrowWarningTimer / this.halfBlinkTime);
		}
		else
		{
			this._shiftArrowWarningTimer = 0f;
			this._turningRed = true;
		}
	}

	// Token: 0x170001A7 RID: 423
	// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0003E0CC File Offset: 0x0003C2CC
	public int Gear
	{
		set
		{
			if (value != this._lastGear)
			{
				if (!this._changingGearLabel)
				{
					base.StartCoroutine(this.AnimateGearLabel(value));
				}
				else
				{
					this.WaitToChangeGearLabel(value);
				}
			}
		}
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x0003E10C File Offset: 0x0003C30C
	private IEnumerator WaitToChangeGearLabel(int newGear)
	{
		while (this._changingGearLabel)
		{
			yield return new WaitForEndOfFrame();
		}
		base.StartCoroutine(this.AnimateGearLabel(newGear));
		yield break;
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x0003E138 File Offset: 0x0003C338
	private IEnumerator AnimateGearLabel(int target)
	{
		this._changingGearLabel = true;
		while (target != this._lastGear)
		{
			if (target > this._lastGear)
			{
				for (int i = 1; i < this._gearLabels.Length; i++)
				{
					AnimateScale.Do(this._gearLabels[i].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelSizes[i - 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
					AnimatePosition.Do(this._gearLabels[i].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelPositions[i - 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
				}
				for (int j = 1; j < this._gearLabels.Length; j++)
				{
					this._gearLabels[j].color = this._gearLabelColors[j - 1];
				}
				this._gearLabels[0].transform.localPosition = this._gearLabelPositions[this._gearLabels.Length - 1];
				this._lastGear++;
				UILabel[] tempLabels = new UILabel[5];
				for (int k = 0; k < this._gearLabels.Length - 1; k++)
				{
					tempLabels[k] = this._gearLabels[k + 1];
				}
				tempLabels[this._gearLabels.Length - 1] = this._gearLabels[0];
				this._gearLabels = tempLabels;
			}
			else if (target < this._lastGear)
			{
				if (this._lastGear - 2 >= 0)
				{
					this._gearLabels[0].text = (this._lastGear - 1).ToString();
					this._gearLabels[0].color = this._gearLabelColors[1];
				}
				else
				{
					this._gearLabels[0].text = " ";
				}
				for (int l = 0; l < this._gearLabels.Length - 1; l++)
				{
					AnimateScale.Do(this._gearLabels[l].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelSizes[l + 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
					AnimatePosition.Do(this._gearLabels[l].gameObject, EZAnimation.ANIM_MODE.To, this._gearLabelPositions[l + 1], new EZAnimation.Interpolator(EZAnimation.linear), 0.25f, 0f, null, null);
				}
				for (int m = 1; m < this._gearLabels.Length - 1; m++)
				{
					this._gearLabels[m].color = this._gearLabelColors[m + 1];
				}
				this._gearLabels[this._gearLabels.Length - 1].transform.localPosition = this._gearLabelPositions[0];
				this._lastGear--;
				UILabel[] tempLabels2 = new UILabel[5];
				for (int n = 1; n < this._gearLabels.Length; n++)
				{
					tempLabels2[n] = this._gearLabels[n - 1];
				}
				tempLabels2[0] = this._gearLabels[this._gearLabels.Length - 1];
				this._gearLabels = tempLabels2;
			}
			for (int i2 = 0; i2 < this._gearLabels.Length; i2++)
			{
				string newLabel = string.Empty;
				if (this._lastGear + i2 - 2 < 0)
				{
					newLabel = string.Empty;
				}
				else if (this._lastGear + i2 - 2 <= this._callBackHudManager._localPlayerCar.CarTorque._perfectShiftRPM.Length - 1)
				{
					newLabel = (this._lastGear + i2 - 2).ToString();
				}
				this._gearLabels[i2].text = newLabel;
			}
			yield return 0;
		}
		this._changingGearLabel = false;
		yield break;
	}

	// Token: 0x170001A8 RID: 424
	// (set) Token: 0x06000A1B RID: 2587 RVA: 0x0003E164 File Offset: 0x0003C364
	public float Acceleration
	{
		set
		{
			this._accelerationLbl.text = string.Format("Accel: {0:0.00}", value);
		}
	}

	// Token: 0x170001A9 RID: 425
	// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0003E184 File Offset: 0x0003C384
	public float TotalTime
	{
		set
		{
			if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				this._totalTimeLbl.text = value.ToString("0:00.000");
			}
			else if (this._raceType == RaceDB.RACE_TYPE.HEIST || this._raceType == RaceDB.RACE_TYPE.LAP)
			{
				this._totalTimeLbl_Heist.text = value.ToString("0:00.000");
			}
			else if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				this._totalTimeLbl_Solo.text = value.ToString("0:00.000");
			}
			else if (this._raceType != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					this._totalTimeLbl_Heist.text = value.ToString("0:00.000");
				}
			}
		}
	}

	// Token: 0x170001AA RID: 426
	// (set) Token: 0x06000A1D RID: 2589 RVA: 0x0003E254 File Offset: 0x0003C454
	public bool TiresSkidding
	{
		set
		{
			if (value)
			{
				this._wheelSpin.spriteName = "wheelspin_on";
			}
			else
			{
				this._wheelSpin.spriteName = "wheelspin_off";
			}
		}
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x0003E284 File Offset: 0x0003C484
	public void SetNOSMask(float amount)
	{
		this._nosButton.GetComponent<NOSButton>().SetFillBarAmount(amount);
		if (amount == 1f)
		{
			this.ToggleEnableNOS(false);
		}
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x0003E2AC File Offset: 0x0003C4AC
	public void SetDoubleNOSMask(float amount)
	{
		this._doubleNosButton.GetComponent<NOSButton>().SetFillBarAmount(amount);
		if (amount == 1f)
		{
			this.ToggleEnableDoubleNOS(false);
		}
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x0003E2D4 File Offset: 0x0003C4D4
	public void SetFeedback(string message, Color color, float displayTime, int bonusAmt, bool isDrift, AudioEvent audioFeedback)
	{
		GameHud.FeedbackMessage feedbackMessage = new GameHud.FeedbackMessage(message, color, displayTime, bonusAmt, isDrift, audioFeedback);
		this._messageQueue.Enqueue(feedbackMessage);
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x0003E300 File Offset: 0x0003C500
	public void SetStartFeedback3(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown3(timeDiff));
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x0003E310 File Offset: 0x0003C510
	public void SetStartFeedback2(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown2(timeDiff));
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x0003E320 File Offset: 0x0003C520
	public void SetStartFeedback1(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdown1(timeDiff));
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x0003E330 File Offset: 0x0003C530
	public void SetStartFeedbackGO(float timeDiff)
	{
		base.StartCoroutine(this.AnimateCountdownGO(timeDiff));
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x0003E340 File Offset: 0x0003C540
	private IEnumerator AnimateCountdownGO(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown1");
		this._audioEmitter.Play(this._raceGO);
		this._countdownText.text = "ID_UI_HUD_FEEDBACK_GO";
		this._countdownText.color = Color.green;
		this._countdownGlow.color = Color.green;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = new Color(0.6f, 1f, 0f, 1f);
		this._countdownAdditive.renderer.material.color = new Color(0.5f, 1f, 0.5f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = Vector3.Scale(this._countdownTextOrigScale, new Vector3(0.5f, 0.5f, 0.5f));
		this._countdownText.transform.localPosition = new Vector3(0f, 8f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownFlareOrigScale, this._countdownAdditiveOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 0f), new Color(0.5f, 1f, 0.5f, 0.5f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 0f), new Color(0.5f, 1f, 0.5f, 0.5f), 0.1f, 0f);
		yield return new WaitForSeconds(0.1f);
		FadeRenderer.Do(this._countdownAdditive, new Color(0.5f, 1f, 0.5f, 1f), new Color(0.5f, 1f, 0.5f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.3f);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x0003E35C File Offset: 0x0003C55C
	private IEnumerator AnimateCountdown3(float timeDiff)
	{
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "3";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x0003E388 File Offset: 0x0003C588
	private IEnumerator AnimateCountdown2(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown3");
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "2";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x0003E3B4 File Offset: 0x0003C5B4
	private IEnumerator AnimateCountdown1(float timeDiff)
	{
		base.StopCoroutine("AnimateCountdown2");
		this._audioEmitter.Play(this._raceCountdown);
		this._countdownText.text = "1";
		this._countdownText.color = Color.red;
		this._countdownGlow.color = Color.red;
		this._countdownBG.color = Color.white;
		this._countdownFlare.renderer.material.color = Color.red;
		this._countdownAdditive.renderer.material.color = new Color(1f, 1f, 1f, 1f);
		this._countdownBG.transform.localScale = this._countdownBGOrigScale;
		this._countdownGlow.transform.localScale = this._countdownGlowOrigScale;
		this._countdownText.transform.localScale = this._countdownTextOrigScale;
		this._countdownText.transform.localPosition = new Vector3(-1f, 14f, 0f);
		AnimateScale.Do(this._countdownFlare, EZAnimation.ANIM_MODE.FromTo, this._countdownAdditiveOrigScale, this._countdownFlareOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		FadeRenderer.Do(this._countdownFlare, new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 1f), new Color(this._countdownFlare.renderer.material.color.r, this._countdownFlare.renderer.material.color.g, this._countdownFlare.renderer.material.color.b, 0f), 0.3f, 0f);
		FadeRenderer.Do(this._countdownAdditive, new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0f), 0.3f, 0f);
		yield return new WaitForSeconds(0.5f - timeDiff);
		TweenColor.Begin(this._countdownBG.gameObject, 0.2f, new Color(this._countdownBG.color.r, this._countdownBG.color.g, this._countdownBG.color.b, 0f));
		TweenColor.Begin(this._countdownGlow.gameObject, 0.2f, new Color(this._countdownGlow.color.r, this._countdownGlow.color.g, this._countdownGlow.color.b, 0f));
		TweenColor.Begin(this._countdownText.gameObject, 0.2f, new Color(this._countdownText.color.r, this._countdownText.color.g, this._countdownText.color.b, 0f));
		yield break;
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x0003E3E0 File Offset: 0x0003C5E0
	public void SetFeedbackSmall(string message, Color color)
	{
		this.AnimateFeedbackSmallLbl(message, color);
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x0003E3EC File Offset: 0x0003C5EC
	public void ToggleEnableBrake(bool enabled)
	{
		if (enabled)
		{
			this._driftButtonLight.color = Color.white;
		}
		else
		{
			this._driftButtonLight.color = new Color(1f, 1f, 1f, 0f);
		}
		this._driftBtnEnabled = enabled;
		this.ShowButton(this._eBrake, enabled, false);
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x0003E450 File Offset: 0x0003C650
	public void ToggleEnableGear(bool enableGear)
	{
		this._shiftingEnabled = enableGear;
		this.ShowButton(this._shifter, enableGear, false);
		this._shiftUpArrowFull.color = new Color(1f, 1f, 1f, 0f);
		this._shiftDownArrowFull.color = new Color(1f, 1f, 1f, 0f);
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x0003E4BC File Offset: 0x0003C6BC
	public void FadeLaunchBtn(bool enable)
	{
		this.ShowButton(this._launchBtn, enable, false);
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x0003E4CC File Offset: 0x0003C6CC
	public void ToggleEnableLaunchBtn(bool enable)
	{
		this._launchBtnEnabled = enable;
		if (enable)
		{
			this.ShowButtonImmediate(this._launchBtn, enable);
		}
		else
		{
			this.ShowButton(this._launchBtn, enable, true);
		}
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x0003E4FC File Offset: 0x0003C6FC
	public void ToggleEnableNOS(bool enabled)
	{
		if (enabled)
		{
			if (this._callBackHudManager._localPlayerCar.CarNOS.HasNOS() || this._callBackHudManager.CanUseSuperNOS())
			{
				this._nosEnabled = enabled;
				this.ShowButton(this._nosButton, enabled, false);
			}
		}
		else
		{
			this._nosEnabled = enabled;
			this.ShowButton(this._nosButton, enabled, false);
		}
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x0003E568 File Offset: 0x0003C768
	public void ToggleEnableDoubleNOS(bool enabled)
	{
		if (enabled)
		{
			if (this._callBackHudManager._localPlayerCar.CarNOS.CanUseDoubleNOS() && this._callBackHudManager._localPlayerCar.CarNOS.HasNOS())
			{
				this._doubleNosEnabled = enabled;
				this.ShowButton(this._doubleNosButton, enabled, false);
			}
		}
		else
		{
			this._doubleNosEnabled = enabled;
			this.ShowButton(this._doubleNosButton, enabled, false);
		}
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x0003E5E0 File Offset: 0x0003C7E0
	private void EnableButtonImmediate(GameObject go, bool show)
	{
		if (go != null)
		{
			foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
			{
				if (uilabel != null)
				{
					uilabel.enabled = show;
				}
			}
			foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>())
			{
				if (renderer != null)
				{
					renderer.enabled = show;
				}
			}
			foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
			{
				if (uisprite != null)
				{
					uisprite.enabled = show;
				}
			}
			foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
			{
				if (uislicedSprite != null)
				{
					uislicedSprite.enabled = show;
				}
			}
			foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
			{
				if (uifilledSprite != null)
				{
					uifilledSprite.enabled = show;
				}
			}
			foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
			{
				if (uilabel2 != null)
				{
					uilabel2.enabled = show;
				}
			}
			foreach (Collider collider in go.GetComponentsInChildren<Collider>())
			{
				if (collider != null)
				{
					collider.enabled = show;
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x0003E7AC File Offset: 0x0003C9AC
	private void ShowButtonImmediate(GameObject go, bool show)
	{
		if (go != null)
		{
			if (show)
			{
				foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel != null)
					{
						uilabel.color = new Color(uilabel.color.r, uilabel.color.g, uilabel.color.b, 1f);
					}
				}
				foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite != null)
					{
						uisprite.color = new Color(uisprite.color.r, uisprite.color.g, uisprite.color.b, 1f);
					}
				}
				foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite != null)
					{
						uislicedSprite.color = new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f);
					}
				}
				foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite != null)
					{
						uifilledSprite.color = new Color(uifilledSprite.color.r, uifilledSprite.color.g, uifilledSprite.color.b, 1f);
					}
				}
				foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel2 != null)
					{
						uilabel2.color = new Color(uilabel2.color.r, uilabel2.color.g, uilabel2.color.b, 1f);
					}
				}
				foreach (Collider collider in go.GetComponentsInChildren<Collider>())
				{
					if (collider != null)
					{
						collider.enabled = true;
					}
				}
			}
			else
			{
				foreach (UILabel uilabel3 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel3 != null)
					{
						uilabel3.color = new Color(uilabel3.color.r, uilabel3.color.g, uilabel3.color.b, 0.25f);
					}
				}
				foreach (UISprite uisprite2 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite2 != null)
					{
						uisprite2.color = new Color(uisprite2.color.r, uisprite2.color.g, uisprite2.color.b, 0.25f);
					}
				}
				foreach (UISlicedSprite uislicedSprite2 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite2 != null)
					{
						uislicedSprite2.color = new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0.25f);
					}
				}
				foreach (UIFilledSprite uifilledSprite2 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite2 != null)
					{
						uifilledSprite2.color = new Color(uifilledSprite2.color.r, uifilledSprite2.color.g, uifilledSprite2.color.b, 0.25f);
					}
				}
				foreach (UILabel uilabel4 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel4 != null)
					{
						uilabel4.color = new Color(uilabel4.color.r, uilabel4.color.g, uilabel4.color.b, 0.25f);
					}
				}
				foreach (Collider collider2 in go.GetComponentsInChildren<Collider>())
				{
					if (collider2 != null)
					{
						collider2.enabled = false;
					}
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x0003ECE8 File Offset: 0x0003CEE8
	private void ShowButton(GameObject go, bool show, bool fadeOutCompletely)
	{
		if (go != null)
		{
			if (show)
			{
				foreach (UILabel uilabel in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel != null)
					{
						TweenColor.Begin(uilabel.gameObject, 0.25f, new Color(uilabel.color.r, uilabel.color.g, uilabel.color.b, 1f));
					}
				}
				foreach (UISprite uisprite in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite != null)
					{
						TweenColor.Begin(uisprite.gameObject, 0.25f, new Color(uisprite.color.r, uisprite.color.g, uisprite.color.b, 1f));
					}
				}
				foreach (UISlicedSprite uislicedSprite in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite != null)
					{
						TweenColor.Begin(uislicedSprite.gameObject, 0.25f, new Color(uislicedSprite.color.r, uislicedSprite.color.g, uislicedSprite.color.b, 1f));
					}
				}
				foreach (UIFilledSprite uifilledSprite in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite != null)
					{
						TweenColor.Begin(uifilledSprite.gameObject, 0.25f, new Color(uifilledSprite.color.r, uifilledSprite.color.g, uifilledSprite.color.b, 1f));
					}
				}
				foreach (UILabel uilabel2 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel2 != null)
					{
						TweenColor.Begin(uilabel2.gameObject, 0.25f, new Color(uilabel2.color.r, uilabel2.color.g, uilabel2.color.b, 1f));
					}
				}
				foreach (Collider collider in go.GetComponentsInChildren<Collider>())
				{
					if (collider != null)
					{
						collider.enabled = true;
					}
				}
			}
			else if (fadeOutCompletely)
			{
				foreach (UILabel uilabel3 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel3 != null)
					{
						TweenColor.Begin(uilabel3.gameObject, 0.25f, new Color(uilabel3.color.r, uilabel3.color.g, uilabel3.color.b, 0f));
					}
				}
				foreach (UISprite uisprite2 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite2 != null)
					{
						TweenColor.Begin(uisprite2.gameObject, 0.25f, new Color(uisprite2.color.r, uisprite2.color.g, uisprite2.color.b, 0f));
					}
				}
				foreach (UISlicedSprite uislicedSprite2 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite2 != null)
					{
						TweenColor.Begin(uislicedSprite2.gameObject, 0.25f, new Color(uislicedSprite2.color.r, uislicedSprite2.color.g, uislicedSprite2.color.b, 0f));
					}
				}
				foreach (UIFilledSprite uifilledSprite2 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite2 != null)
					{
						TweenColor.Begin(uifilledSprite2.gameObject, 0.25f, new Color(uifilledSprite2.color.r, uifilledSprite2.color.g, uifilledSprite2.color.b, 0f));
					}
				}
				foreach (UILabel uilabel4 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel4 != null)
					{
						TweenColor.Begin(uilabel4.gameObject, 0.25f, new Color(uilabel4.color.r, uilabel4.color.g, uilabel4.color.b, 0f));
					}
				}
				foreach (Collider collider2 in go.GetComponentsInChildren<Collider>())
				{
					if (collider2 != null)
					{
						collider2.enabled = false;
					}
				}
			}
			else
			{
				foreach (UILabel uilabel5 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel5 != null)
					{
						TweenColor.Begin(uilabel5.gameObject, 0.25f, new Color(uilabel5.color.r, uilabel5.color.g, uilabel5.color.b, 0.25f));
					}
				}
				foreach (UISprite uisprite3 in go.GetComponentsInChildren<UISprite>())
				{
					if (uisprite3 != null)
					{
						TweenColor.Begin(uisprite3.gameObject, 0.25f, new Color(uisprite3.color.r, uisprite3.color.g, uisprite3.color.b, 0.25f));
					}
				}
				foreach (UISlicedSprite uislicedSprite3 in go.GetComponentsInChildren<UISlicedSprite>())
				{
					if (uislicedSprite3 != null)
					{
						TweenColor.Begin(uislicedSprite3.gameObject, 0.25f, new Color(uislicedSprite3.color.r, uislicedSprite3.color.g, uislicedSprite3.color.b, 0.25f));
					}
				}
				foreach (UIFilledSprite uifilledSprite3 in go.GetComponentsInChildren<UIFilledSprite>())
				{
					if (uifilledSprite3 != null)
					{
						TweenColor.Begin(uifilledSprite3.gameObject, 0.25f, new Color(uifilledSprite3.color.r, uifilledSprite3.color.g, uifilledSprite3.color.b, 0.25f));
					}
				}
				foreach (UILabel uilabel6 in go.GetComponentsInChildren<UILabel>())
				{
					if (uilabel6 != null)
					{
						TweenColor.Begin(uilabel6.gameObject, 0.25f, new Color(uilabel6.color.r, uilabel6.color.g, uilabel6.color.b, 0.25f));
					}
				}
				foreach (Collider collider3 in go.GetComponentsInChildren<Collider>())
				{
					if (collider3 != null)
					{
						collider3.enabled = false;
					}
				}
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot show button on hud. GameObject is null!", new object[0]);
		}
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x0003F560 File Offset: 0x0003D760
	public void ToggleTimer(bool visible)
	{
		this.ToggleObject(visible, this._totalTimeLbl.gameObject, ref this._timerOriginalLocation);
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0003F57C File Offset: 0x0003D77C
	public void ToggleEngineInfo(bool visible)
	{
		this.ToggleObject(visible, this._debugEngineInfo, ref this._engineInfoOrigLoc);
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x0003F594 File Offset: 0x0003D794
	public void TogglePitchBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugPitchBtns, ref this._pitchBtnsOrigLoc);
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x0003F5AC File Offset: 0x0003D7AC
	public void ToggleShiftBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugShiftBtns, ref this._shiftBtnsOrigLoc);
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x0003F5C4 File Offset: 0x0003D7C4
	public void ToggleTurnBtns(bool visible)
	{
		this.ToggleObject(visible, this._debugTurnBtns, ref this._turnBtnsOrigLoc);
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x0003F5DC File Offset: 0x0003D7DC
	public void ToggleShifter(bool visible)
	{
		this.ToggleObject(visible, this._shifter, ref this._shifterOrigLoc);
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x0003F5F4 File Offset: 0x0003D7F4
	public void ToggleTach(bool visible)
	{
		if (visible)
		{
			AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.To, this._tachometerOrigLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._tachometer, EZAnimation.ANIM_MODE.To, this._tachometerOrigLoc + new Vector3(0f, -500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
		}
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x0003F67C File Offset: 0x0003D87C
	private IEnumerator WaitAndTryAgain(string message, bool flag, float delay)
	{
		yield return new WaitForSeconds(delay);
		base.gameObject.SendMessage(message, flag);
		yield break;
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x0003F6C4 File Offset: 0x0003D8C4
	public void ToggleShiftFeedback(int state)
	{
		if (state == this._feedbackState)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar.AutoShift || this._callBackHudManager._localPlayerCar.Gear == this._callBackHudManager._localPlayerCar.CarGear.GetTotalGears())
		{
			this.ToggleClearShiftPrompts();
			return;
		}
		this._feedbackState = state;
		if (this._feedbackState == 0)
		{
			this.ToggleClearShiftPrompts();
		}
		else if (this._feedbackState == 1)
		{
			this.ToggleGetReady();
		}
		else if (this._feedbackState == 2)
		{
			this.ToggleShiftNow();
		}
		else if (this._feedbackState == 3)
		{
			this.ToggleLate();
		}
	}

	// Token: 0x06000A3C RID: 2620 RVA: 0x0003F784 File Offset: 0x0003D984
	public void ToggleClearShiftPrompts()
	{
		this.SetFeedbackSmall(string.Empty, Color.clear);
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x0003F798 File Offset: 0x0003D998
	public void ToggleGetReady()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_GET_READY", this._getReady);
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x0003F7AC File Offset: 0x0003D9AC
	public void ToggleShiftNow()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_NOW", this._perfect);
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x0003F7C0 File Offset: 0x0003D9C0
	public void ToggleLate()
	{
		this.SetFeedbackSmall("ID_UI_HUD_FEEDBACK_SHIFT_NOW", this._miss);
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x0003F7D4 File Offset: 0x0003D9D4
	private void ToggleObject(bool visible, GameObject gameObject, ref Vector3 originalLocation)
	{
		if (gameObject == null)
		{
			return;
		}
		NGUITools.SetActive(gameObject, visible);
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x0003F7EC File Offset: 0x0003D9EC
	private IEnumerator AnimateFeedbackLbl()
	{
		if (this._feedbackText == null || this._feedbackColorBar == null || this._feedbackGreyBar == null)
		{
			yield return false;
		}
		this._animatingFeedback = true;
		this._feedbackColorBar.gameObject.SetActive(true);
		this._feedbackText.gameObject.SetActive(true);
		this._feedbackGreyBar.gameObject.SetActive(true);
		GameHud.FeedbackMessage message = this._messageQueue.Dequeue();
		if (message.bonusAmount > 0)
		{
			base.StartCoroutine(this.AnimateBonusFeedbackCoroutine((float)message.bonusAmount, message.color, message.stayOn));
		}
		if (message.audioEvent != null)
		{
			this._audioEmitter.Play(message.audioEvent);
		}
		this._feedbackText.text = message.massage;
		this._feedbackText.color = Color.white;
		this._feedbackColorBar.color = message.color;
		if (this._feedbackColorBar.color == this._perfect)
		{
			this._feedbackColorBar.color = Color.white;
			this._feedbackColorBar.spriteName = "boost_glow_feedback";
		}
		else
		{
			this._feedbackColorBar.spriteName = "feedback_bg_color";
		}
		this._feedbackTotalDisplayTime = message.displayTime;
		this._feedbackAnims[0] = AnimateScale.Do(this._feedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackColorBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
		this._feedbackAnims[1] = AnimateScale.Do(this._feedbackText.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackTextOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0.1f, null, null);
		this._feedbackAnims[2] = AnimateScale.Do(this._feedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, this._feedbackGreyBarOrigScale, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.15f, 0.2f, null, null);
		yield return new WaitForSeconds(this._feedbackTotalDisplayTime);
		this._feedbackAnims[0] = AnimateScale.Do(this._feedbackColorBar.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._feedbackColorBar.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		this._feedbackAnims[1] = AnimateScale.Do(this._feedbackText.gameObject, EZAnimation.ANIM_MODE.To, Vector3.zero, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		this._feedbackAnims[2] = AnimateScale.Do(this._feedbackGreyBar.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(this._feedbackGreyBar.gameObject.transform.localScale.x, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.1f, 0f, null, null);
		yield return new WaitForSeconds(0.25f);
		if (message.bonusAmount == 0)
		{
			this._canDisplayNewMessage = true;
		}
		this._animatingFeedback = false;
		yield break;
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x0003F808 File Offset: 0x0003DA08
	public void CloseFeedbackLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseBonusFeedbackLbl();
			base.StopCoroutine("AnimateFeedbackLbl");
			this._feedbackColorBar.gameObject.SetActive(false);
			this._feedbackText.gameObject.SetActive(false);
			this._feedbackGreyBar.gameObject.SetActive(false);
			this._animatingFeedback = false;
			this._canDisplayNewMessage = true;
		}
	}

	// Token: 0x06000A43 RID: 2627 RVA: 0x0003F874 File Offset: 0x0003DA74
	public void AnimateBonusFeedback(float amt, Color color, bool stayOn)
	{
		base.StartCoroutine(this.AnimateBonusFeedbackCoroutine(amt, color, stayOn));
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x0003F888 File Offset: 0x0003DA88
	private IEnumerator AnimateBonusFeedbackCoroutine(float amt, Color color, bool stayOn)
	{
		if (this._bonusFeedbackBG == null || this._bonusFeedbackAmountLbl == null || this._bonusFeedbackLbl == null || this._bonusFeedbackCoin == null || this._bonusFeedbackAdditive == null || this._bonusFeedbackEdgeTop == null || this._bonusFeedbackEdgeBottom == null)
		{
			yield return 0;
		}
		this._animatingBonusFeedback = true;
		this._showBonusFeedback = stayOn;
		if (this._bonusFeedbackBG.GetComponent<TweenColor>() != null)
		{
			global::UnityEngine.Object.Destroy(this._bonusFeedbackBG.GetComponent<TweenColor>());
		}
		this._bonusFeedbackBG.gameObject.SetActive(true);
		this._bonusFeedbackAmountLbl.gameObject.SetActive(true);
		this._bonusFeedbackLbl.gameObject.SetActive(true);
		this._bonusFeedbackCoin.gameObject.SetActive(true);
		this._bonusFeedbackAdditive.gameObject.SetActive(true);
		this._bonusFeedbackEdgeTop.gameObject.SetActive(true);
		this._bonusFeedbackEdgeBottom.gameObject.SetActive(true);
		this._bonusAmt = (float)((int)amt);
		this._bonusFeedbackAmountLbl.text = this._bonusAmt.ToString();
		this._bonusFeedbackBG.color = color;
		if (color == this._perfect)
		{
			this._bonusFeedbackEdgeTop.color = this._perfectHighlight;
			this._bonusFeedbackEdgeBottom.color = this._perfectHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._perfectHighlight;
		}
		else if (color == this._great)
		{
			this._bonusFeedbackEdgeTop.color = this._greatHighlight;
			this._bonusFeedbackEdgeBottom.color = this._greatHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._greatHighlight;
		}
		else if (color == this._good)
		{
			this._bonusFeedbackEdgeTop.color = this._goodHighlight;
			this._bonusFeedbackEdgeBottom.color = this._goodHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._goodHighlight;
		}
		else if (color == this._early)
		{
			this._bonusFeedbackEdgeTop.color = this._earlyHighlight;
			this._bonusFeedbackEdgeBottom.color = this._earlyHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._earlyHighlight;
		}
		else if (color == this._miss)
		{
			this._bonusFeedbackEdgeTop.color = this._missHighlight;
			this._bonusFeedbackEdgeBottom.color = this._missHighlight;
			this._bonusFeedbackAdditive.renderer.material.color = this._missHighlight;
		}
		this._bonusFeedbackBG.transform.localScale = Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(5f, 1f, 1f));
		this._bonusFeedbackEdgeTop.transform.localScale = Vector3.Scale(this._bonusFeedbackEdgeTopOrigScale, new Vector3(2f, 1f, 1f));
		this._bonusFeedbackEdgeBottom.transform.localScale = Vector3.Scale(this._bonusFeedbackEdgeBottomOrigScale, new Vector3(2f, 1f, 1f));
		this._bonusFeedbackCoin.transform.localScale = Vector3.Scale(this._bonusFeedbackCoinOrigScale, new Vector3(3f, 3f, 1f));
		this._bonusFeedbackAmountLbl.transform.localScale = this._bonusFeedbackAmountLblOrigScale;
		this._bonusFeedbackLbl.transform.localScale = this._bonusFeedbackLblOrigScale;
		this._bonusFeedbackAdditive.transform.localScale = this._bonusFeedbackAdditiveOrigScale;
		this._bonusFeedbackBG.color = new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 1f);
		this._bonusFeedbackEdgeTop.color = new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f);
		this._bonusFeedbackEdgeBottom.color = new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f);
		this._bonusFeedbackCoin.color = new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f);
		this._bonusFeedbackAmountLbl.color = new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f);
		this._bonusFeedbackLbl.color = new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f);
		this._bonusFeedbackBG.transform.localPosition = new Vector3(0f, 97f, 0f);
		this._bonusFeedbackEdgeTop.transform.localPosition = new Vector3(360f, 118f, -1f);
		this._bonusFeedbackEdgeBottom.transform.localPosition = new Vector3(-360f, 75f, -1f);
		this._bonusFeedbackCoin.transform.localPosition = new Vector3(0f, 97f, -1f);
		this._bonusFeedbackAmountLbl.transform.localPosition = new Vector3(29f, 100f, -1f);
		this._bonusFeedbackLbl.transform.localPosition = new Vector3(-29f, 100f, -1f);
		this._bonusFeedbackAdditive.transform.localPosition = new Vector3(0f, 97f, -40f);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(364f, 64f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.3f, 0f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(364f, 64f, 1f), Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(1.2f, 1f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0.5f, null, null);
		AnimateScale.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackCoinOrigScale, new EZAnimation.Interpolator(EZAnimation.bounceOut), 0.5f, 0.3f, null, null);
		AnimateScale.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackEdgeTopOrigScale, new EZAnimation.Interpolator(EZAnimation.linear), 0.5f, 0.3f, null, null);
		AnimateScale.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, this._bonusFeedbackEdgeBottomOrigScale, new EZAnimation.Interpolator(EZAnimation.linear), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 118f, -1f), new EZAnimation.Interpolator(EZAnimation.backOut), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 75f, -1f), new EZAnimation.Interpolator(EZAnimation.backOut), 0.5f, 0.3f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 118f, -1f), new Vector3(-30f, 118f, -1f), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 2f, 0.8f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 75f, -1f), new Vector3(-30f, 75f, -1f), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 2f, 0.8f, null, null);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 1f), 0.1f, 0f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), 0.1f, 0.1f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 1f), 0.1f, 0.2f);
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), 0.1f, 0.3f);
		if (!stayOn)
		{
			base.StartCoroutine("BlinkBonusLabels");
		}
		else
		{
			base.StartCoroutine("BlinkBonusLabelsUntilStopped");
		}
		yield return new WaitForSeconds(0.3f);
		if (stayOn && !this._showBonusFeedback)
		{
			yield break;
		}
		TweenColor.Begin(this._bonusFeedbackCoin.gameObject, 0.5f, new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 1f));
		TweenColor.Begin(this._bonusFeedbackEdgeTop.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 1f));
		TweenColor.Begin(this._bonusFeedbackEdgeBottom.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 1f));
		bool driftBonus = false;
		if (stayOn)
		{
			driftBonus = true;
			while (this._showBonusFeedback)
			{
				yield return new WaitForEndOfFrame();
			}
			this._canDisplayNewMessage = true;
			if (!this._awardDriftBonus)
			{
				base.StopCoroutine("BlinkBonusLabels");
				base.StopCoroutine("BlinkBonusLabelsUntilStopped");
				this._callBackHudManager._localPlayerController.DriftBonuses.Add(0);
				yield break;
			}
			this._callBackHudManager._localPlayerController.DriftBonuses.Add(this._bonusAmt);
			yield return new WaitForSeconds(0.25f);
		}
		if (!driftBonus)
		{
			yield return new WaitForSeconds(this._feedbackTotalDisplayTime * 0.8f);
		}
		base.StopCoroutine("BlinkBonusLabels");
		base.StopCoroutine("BlinkBonusLabelsUntilStopped");
		FadeRenderer.Do(this._bonusFeedbackAdditive, new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0.2f), new Color(this._bonusFeedbackAdditive.renderer.material.color.r, this._bonusFeedbackAdditive.renderer.material.color.g, this._bonusFeedbackAdditive.renderer.material.color.b, 0f), 0.1f, 0f);
		AnimatePosition.Do(this._bonusFeedbackEdgeTop.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackEdgeBottom.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(300f, 97f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackCoin.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, 140f, 0f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-29f, 140f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimatePosition.Do(this._bonusFeedbackAmountLbl.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(29f, 140f, -1f), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.25f, 0.2f, null, null);
		AnimateScale.Do(this._bonusFeedbackBG.gameObject, EZAnimation.ANIM_MODE.To, Vector3.Scale(this._bonusFeedbackBGOrigScale, new Vector3(3f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0.2f, null, null);
		TweenColor.Begin(this._bonusFeedbackEdgeTop.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeTop.color.r, this._bonusFeedbackEdgeTop.color.g, this._bonusFeedbackEdgeTop.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackEdgeBottom.gameObject, 0.25f, new Color(this._bonusFeedbackEdgeBottom.color.r, this._bonusFeedbackEdgeBottom.color.g, this._bonusFeedbackEdgeBottom.color.b, 0f));
		yield return new WaitForSeconds(0.2f);
		TweenColor.Begin(this._bonusFeedbackBG.gameObject, 0.25f, new Color(this._bonusFeedbackBG.color.r, this._bonusFeedbackBG.color.g, this._bonusFeedbackBG.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackCoin.gameObject, 0.25f, new Color(this._bonusFeedbackCoin.color.r, this._bonusFeedbackCoin.color.g, this._bonusFeedbackCoin.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.25f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0f));
		TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.25f, new Color(this._bonusFeedbackAmountLbl.color.r, this._bonusFeedbackAmountLbl.color.g, this._bonusFeedbackAmountLbl.color.b, 0f));
		yield return new WaitForSeconds(0.25f);
		this._canDisplayNewMessage = true;
		this._animatingBonusFeedback = false;
		yield break;
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x0003F8D0 File Offset: 0x0003DAD0
	private IEnumerator BlinkBonusLabels()
	{
		int totalBlinks = (int)(this._feedbackTotalDisplayTime * 5f);
		for (int i = 0; i < totalBlinks; i++)
		{
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				yield return new WaitForSeconds(0.1f);
			}
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				yield return new WaitForSeconds(0.1f);
			}
		}
		yield break;
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x0003F8EC File Offset: 0x0003DAEC
	private IEnumerator BlinkBonusLabelsUntilStopped()
	{
		for (;;)
		{
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 0.7f));
				yield return new WaitForSeconds(0.1f);
			}
			if (this._bonusFeedbackLbl != null && this._bonusFeedbackAmountLbl != null)
			{
				TweenColor.Begin(this._bonusFeedbackLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				TweenColor.Begin(this._bonusFeedbackAmountLbl.gameObject, 0.1f, new Color(this._bonusFeedbackLbl.color.r, this._bonusFeedbackLbl.color.g, this._bonusFeedbackLbl.color.b, 1f));
				yield return new WaitForSeconds(0.1f);
			}
		}
		yield break;
	}

	// Token: 0x06000A47 RID: 2631 RVA: 0x0003F908 File Offset: 0x0003DB08
	public void CloseBonusFeedbackLbl()
	{
		if (this._animatingBonusFeedback)
		{
			base.StopCoroutine("AnimateBonusFeedbackCoroutine");
			base.StopCoroutine("BlinkBonusLabels");
			this._bonusFeedbackBG.gameObject.SetActive(false);
			this._bonusFeedbackAmountLbl.gameObject.SetActive(false);
			this._bonusFeedbackLbl.gameObject.SetActive(false);
			this._bonusFeedbackCoin.gameObject.SetActive(false);
			this._bonusFeedbackAdditive.gameObject.SetActive(false);
			this._bonusFeedbackEdgeTop.gameObject.SetActive(false);
			this._bonusFeedbackEdgeBottom.gameObject.SetActive(false);
			this._animatingBonusFeedback = false;
		}
	}

	// Token: 0x06000A48 RID: 2632 RVA: 0x0003F9B4 File Offset: 0x0003DBB4
	private void AnimateFeedbackSmallLbl(string message, Color color)
	{
		if (this._feedbackColorBar_Small == null || this._feedbackText_Small == null || this._feedbackGreyBar_Small == null)
		{
			return;
		}
		if (message == string.Empty)
		{
			this._feedbackColorBar_Small.transform.localScale = Vector3.zero;
			this._feedbackText_Small.transform.localScale = Vector3.zero;
			this._feedbackGreyBar_Small.transform.localScale = Vector3.zero;
		}
		else
		{
			this._feedbackText_Small.text = message;
			this._feedbackText_Small.color = Color.white;
			this._feedbackColorBar_Small.color = color;
			this._feedbackColorBar_Small.transform.localScale = this._feedbackColorBarOrigScale_Small;
			this._feedbackText_Small.transform.localScale = this._feedbackTextOrigScale_Small;
			this._feedbackGreyBar_Small.transform.localScale = this._feedbackGreyBarOrigScale_Small;
		}
	}

	// Token: 0x06000A49 RID: 2633 RVA: 0x0003FAB4 File Offset: 0x0003DCB4
	private void AnimateLapCompleteLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseFeedbackLbl();
		}
		if (!this._lapComplete_Color.transform.parent.gameObject.activeSelf)
		{
			this._lapComplete_Color.transform.parent.gameObject.SetActive(true);
		}
		this._lapComplete_Color.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._lapComplete_Color_OrigScale);
		this._lapComplete_Grey.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._lapComplete_Grey_OrigScale);
		this._lapComplete_Text.transform.localPosition = new Vector3(-1800f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z);
		this._lapComplete_Text2.transform.localPosition = new Vector3(1800f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z);
		AnimateScale.DoRT(this._lapComplete_Color.gameObject, EZAnimation.ANIM_MODE.To, this._lapComplete_Color_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.2f, 0.1f, null, null);
		AnimateScale.DoRT(this._lapComplete_Grey.gameObject, EZAnimation.ANIM_MODE.To, this._lapComplete_Grey_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.1f, 0f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		base.StartCoroutine("BlinkDriftModeText");
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new Vector3(60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.7f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new Vector3(-60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.7f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(60f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new Vector3(1800f, this._lapComplete_Text.transform.localPosition.y, this._lapComplete_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 1.61f, null, null);
		AnimatePosition.DoRT(this._lapComplete_Text2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-60f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new Vector3(-1800f, this._lapComplete_Text2.transform.localPosition.y, this._lapComplete_Text2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 0.3f, 1.61f, null, null);
		AnimateScale.DoRT(this._lapComplete_Color.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Color_OrigScale, Vector3.Scale(this._modeChange_Color_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.7f, null, null);
		AnimateScale.DoRT(this._lapComplete_Grey.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Grey_OrigScale, Vector3.Scale(this._modeChange_Grey_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.9f, null, null);
	}

	// Token: 0x06000A4A RID: 2634 RVA: 0x0004005C File Offset: 0x0003E25C
	private void AnimateModeChangeLbl()
	{
		if (this._animatingFeedback)
		{
			this.CloseFeedbackLbl();
		}
		this._modeChange_Color.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._modeChange_Color_OrigScale);
		this._modeChange_Grey.transform.localScale = Vector3.Scale(new Vector3(1f, 0f, 1f), this._modeChange_Grey_OrigScale);
		this._modeChange_Stripe1.transform.localPosition = new Vector3(-1800f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z);
		this._modeChange_Stripe2.transform.localPosition = new Vector3(1800f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z);
		this._modeChange_Text.transform.localPosition = new Vector3(-1800f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z);
		this._modeChange_Text.text = "ID_UI_HUD_START_DRIFT_MODE";
		AnimateScale.DoRT(this._modeChange_Color.gameObject, EZAnimation.ANIM_MODE.To, this._modeChange_Color_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.2f, 0.1f, null, null);
		AnimateScale.DoRT(this._modeChange_Grey.gameObject, EZAnimation.ANIM_MODE.To, this._modeChange_Grey_OrigScale, new EZAnimation.Interpolator(EZAnimation.backOut), 0.1f, 0f, null, null);
		AnimatePosition.DoRT(this._modeChange_Text.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(0f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quadraticOut), 0.2f, 0.3f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.2f, 0.5f, null, null);
		base.StartCoroutine("BlinkDriftModeText");
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new Vector3(200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 1.3f, 0.7f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new Vector3(-200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.linear), 1.3f, 0.7f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe1.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(200f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new Vector3(1800f, this._modeChange_Stripe1.transform.localPosition.y, this._modeChange_Stripe1.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.3f, 2f, null, null);
		AnimatePosition.DoRT(this._modeChange_Stripe2.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(-200f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new Vector3(-1800f, this._modeChange_Stripe2.transform.localPosition.y, this._modeChange_Stripe2.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticOut), 0.3f, 2f, null, null);
		AnimatePosition.DoRT(this._modeChange_Text.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new Vector3(1800f, this._modeChange_Text.transform.localPosition.y, this._modeChange_Text.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.quarticIn), 0.2f, 1.7f, null, null);
		AnimateScale.DoRT(this._modeChange_Color.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Color_OrigScale, Vector3.Scale(this._modeChange_Color_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.7f, null, null);
		AnimateScale.DoRT(this._modeChange_Grey.gameObject, EZAnimation.ANIM_MODE.FromTo, this._modeChange_Grey_OrigScale, Vector3.Scale(this._modeChange_Grey_OrigScale, new Vector3(1f, 0f, 1f)), new EZAnimation.Interpolator(EZAnimation.backIn), 0.4f, 1.9f, null, null);
	}

	// Token: 0x06000A4B RID: 2635 RVA: 0x00040730 File Offset: 0x0003E930
	private IEnumerator BlinkDriftModeText()
	{
		if (this._modeChange_Text == null)
		{
			yield return 0;
		}
		float timer = 0f;
		bool fadeIn = false;
		Color lastColor = this._modeChange_Text.color;
		int blink = 0;
		int numBlinks = 10;
		bool initialDelayComplete = false;
		while (blink < numBlinks)
		{
			if (global::UnityEngine.Time.timeScale > 0f)
			{
				timer += global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
				if (timer < 0.5f && !initialDelayComplete)
				{
					yield return new WaitForEndOfFrame();
				}
				else if (!initialDelayComplete)
				{
					initialDelayComplete = true;
				}
				Color targetColor = ((!fadeIn) ? Color.white : new Color(0.23137255f, 0.235294119f, 0.235294119f, 1f));
				if (this._modeChange_Text != null)
				{
					this._modeChange_Text.color = Color.Lerp(lastColor, targetColor, timer / 0.1f);
				}
				if (timer > 0.1f)
				{
					if (this._modeChange_Text != null)
					{
						this._modeChange_Text.color = targetColor;
					}
					lastColor = targetColor;
					fadeIn = !fadeIn;
					timer = 0f;
					blink++;
				}
			}
			else
			{
				yield return new WaitForEndOfFrame();
			}
		}
		yield break;
	}

	// Token: 0x06000A4C RID: 2636 RVA: 0x0004074C File Offset: 0x0003E94C
	private IEnumerator AnimateClearHUD()
	{
		NGUITools.SetActive(this._topBar_DragDrift, false);
		NGUITools.SetActive(this._tachometer, false);
		NGUITools.SetActive(this._nosButton, false);
		NGUITools.SetActive(this._doubleNosButton, false);
		yield return new WaitForSeconds(0.15f);
		yield break;
	}

	// Token: 0x06000A4D RID: 2637 RVA: 0x00040768 File Offset: 0x0003E968
	public void OnBrakeTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnBrakeTouched();
	}

	// Token: 0x06000A4E RID: 2638 RVA: 0x00040784 File Offset: 0x0003E984
	public void OnResetPosition()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.ResetCarPosition();
	}

	// Token: 0x06000A4F RID: 2639 RVA: 0x000407A0 File Offset: 0x0003E9A0
	public void OnDebugEbrake()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrake(0.5f);
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x000407C0 File Offset: 0x0003E9C0
	public void OnDebugStopEbrake()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrake(0f);
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x000407E0 File Offset: 0x0003E9E0
	public void OnEBrakeAndStop()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.EBrakeAndStop();
	}

	// Token: 0x06000A52 RID: 2642 RVA: 0x000407FC File Offset: 0x0003E9FC
	public void OnShiftUpTouched()
	{
		if (!this._shiftingEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar == null)
		{
			return;
		}
		if (this._callBackHudManager._localPlayerCar.CarTorque == null)
		{
			return;
		}
		this._shiftUpArrowFull.color = new Color(1f, 1f, 1f, 1f);
		TweenColor.Begin(this._shiftUpArrowFull.gameObject, 0.2f, new Color(1f, 1f, 1f, 0f));
		if (this._callBackHudManager._localPlayerCar.Gear < this._callBackHudManager._localPlayerCar.CarTorque._perfectShiftRPM.Length - 1)
		{
			GameObject gameObject = GameObject.Find("CameraContainer");
			if (gameObject != null)
			{
				DragCameraController componentInChildren = gameObject.GetComponentInChildren<DragCameraController>();
				if (componentInChildren != null)
				{
					componentInChildren.ShiftEffect();
				}
			}
			this.ToggleShiftFeedback(0);
			this._callBackHudManager.OnShiftUpTouched();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnShiftUpTouched", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000A53 RID: 2643 RVA: 0x0004093C File Offset: 0x0003EB3C
	public void OnEBrakeTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x0004094C File Offset: 0x0003EB4C
	public void OnShiftDownTouched()
	{
		if (!this._shiftingEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._shiftDownArrowFull.color = new Color(1f, 1f, 1f, 1f);
		TweenColor.Begin(this._shiftDownArrowFull.gameObject, 0.2f, new Color(1f, 1f, 1f, 0f));
		this._callBackHudManager.OnShiftDownTouched();
	}

	// Token: 0x06000A55 RID: 2645 RVA: 0x000409DC File Offset: 0x0003EBDC
	public void OnNOSButtonPressed()
	{
		if (!this._nosEnabled || this._resuming)
		{
			return;
		}
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnNOSButtonPressed();
		if (this._callBackHudManager.CanUseSuperNOS())
		{
			this._nosButton.GetComponent<NOSButton>().ShowSuperFlames();
		}
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x00040A38 File Offset: 0x0003EC38
	public void OnDoubleNOSButtonPressed()
	{
		if (!this._doubleNosEnabled || this._resuming)
		{
			global::EB.Debug.LogError("doublenos not enabled", new object[0]);
			return;
		}
		if (this._callBackHudManager == null)
		{
			global::EB.Debug.LogError("hudmanager is null", new object[0]);
			return;
		}
		this._callBackHudManager.OnDoubleNOSButtonPressed();
		if (this._callBackHudManager.CanUseSuperNOS())
		{
			this._doubleNosButton.GetComponent<NOSButton>().ShowSuperFlames();
		}
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x00040AB4 File Offset: 0x0003ECB4
	public void OnLaunchButtonPressed()
	{
		if (this._callBackHudManager == null || !this._launchBtnEnabled)
		{
			return;
		}
		if (this._callBackHudManager.OnLaunchButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLaunchButtonPressed", typeof(SequenceEvent_GameEvent));
			if (this._launchBtn != null)
			{
				this._launchBtn.collider.enabled = false;
				this.ToggleEnableLaunchBtn(false);
				this.offStageLaunchButtonBG.SetActive(true);
				this.offStageLaunchButtonGlow.SetActive(true);
				this.ShowButton(this.offStageLaunchButtonBG, false, true);
				this.ShowButton(this.offStageLaunchButtonGlow, false, true);
			}
			if (TutorialManager.Instance.CurrentTutorialId != 1 && TutorialManager.Instance.CurrentTutorialId != 2)
			{
				this.ToggleEnableGear(true);
			}
		}
	}

	// Token: 0x06000A58 RID: 2648 RVA: 0x00040B88 File Offset: 0x0003ED88
	public void SetLapInfo()
	{
		if (this._callBackHudManager._localPlayerController.CurrentLap < this._numLaps)
		{
			this._lapLabel.text = Localizer.FormatNumber((float)(this._callBackHudManager._localPlayerController.CurrentLap + 1), true) + " / " + Localizer.FormatNumber((float)this._numLaps, true);
			if (this._raceType == RaceDB.RACE_TYPE.LAP)
			{
				this.TotalTime = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._callBackHudManager._localPlayerController.CurrentLap] - this._callBackHudManager._localPlayerController.TotalRaceTime;
			}
		}
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x00040C34 File Offset: 0x0003EE34
	public void SetHeistTimer(float scale, float timeRemaining, bool isStart)
	{
		this._gateTimerFilledSprite.fillAmount = scale;
		this._gateTimer.text = Mathf.Clamp(Mathf.CeilToInt((float)((int)timeRemaining)), 0, 99).ToString();
		if (!isStart)
		{
			if (timeRemaining < 3f)
			{
				this._gateTimerFilledSprite.color = Color.red;
				this._gateTimer.color = Color.red;
			}
			else if (timeRemaining < 5f)
			{
				this._gateTimerFilledSprite.color = Color.yellow;
				this._gateTimer.color = Color.yellow;
			}
			else
			{
				this._gateTimerFilledSprite.color = Color.white;
				this._gateTimer.color = Color.white;
			}
		}
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x00040CF8 File Offset: 0x0003EEF8
	public void CurrentGateCleared(bool isCleared)
	{
		global::EB.Debug.Log("GATE WAS CLEARED: " + isCleared, new object[0]);
		if (isCleared)
		{
			if (this._gates[this._currentGate] != null)
			{
				this._gates[this._currentGate].color = Color.green;
			}
		}
		else if (this._gates[this._currentGate] != null)
		{
			this._gates[this._currentGate].color = Color.red;
		}
		this._currentGate++;
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x00040D98 File Offset: 0x0003EF98
	private void OnApplyPitchForceClicked()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnApplyPitchForceClicked();
	}

	// Token: 0x06000A5C RID: 2652 RVA: 0x00040DB4 File Offset: 0x0003EFB4
	private void OnApplyRollForceClicked()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.OnApplyRollForceClicked();
	}

	// Token: 0x06000A5D RID: 2653 RVA: 0x00040DD0 File Offset: 0x0003EFD0
	private void OnTurnRightTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.TurnRight();
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x00040DEC File Offset: 0x0003EFEC
	private void OnTurnLeftTouched()
	{
		if (this._callBackHudManager == null)
		{
			return;
		}
		this._callBackHudManager.TurnLeft();
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x00040E08 File Offset: 0x0003F008
	public bool RaceStarted()
	{
		return this._callBackHudManager != null && this._callBackHudManager.RaceStarted;
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x00040E24 File Offset: 0x0003F024
	public void EndRace()
	{
		if (this._callBackHudManager != null)
		{
			this._callBackHudManager._localPlayerCar.AutoShift = false;
		}
		base.StartCoroutine("AnimateClearHUD");
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x00040E5C File Offset: 0x0003F05C
	private void OnDestroy()
	{
		this._callBackHudManager.UnloadHud();
	}

	// Token: 0x04000946 RID: 2374
	private float MIN_SPEED_NEEDLE_ANGLE = 104f;

	// Token: 0x04000947 RID: 2375
	private float MAX_SPEED_NEEDLE_ANGLE = -104f;

	// Token: 0x04000948 RID: 2376
	private float SPEED_NEEDLE_ANIMATION_SPEED = 550f;

	// Token: 0x04000949 RID: 2377
	private float MIN_DELTA_RPM_TO_ANIMATE = 20f;

	// Token: 0x0400094A RID: 2378
	private float MAX_TACH_RPM = 8000f;

	// Token: 0x0400094B RID: 2379
	public UIAtlas _hudAtlas;

	// Token: 0x0400094C RID: 2380
	public UIFontBase _rpmNumberFontBase;

	// Token: 0x0400094D RID: 2381
	public UIFontBase _targetSpeedFontBase;

	// Token: 0x0400094E RID: 2382
	public int _rpmNumberSize;

	// Token: 0x0400094F RID: 2383
	public UILabel _rpmLbl;

	// Token: 0x04000950 RID: 2384
	public UILabel _speedLbl;

	// Token: 0x04000951 RID: 2385
	public UILabel _speedLblType;

	// Token: 0x04000952 RID: 2386
	public UILabel _speedDebugLbl;

	// Token: 0x04000953 RID: 2387
	public UILabel[] _gearLabels;

	// Token: 0x04000954 RID: 2388
	public UILabel _torqueLbl;

	// Token: 0x04000955 RID: 2389
	public UILabel _totalTimeLbl;

	// Token: 0x04000956 RID: 2390
	public UILabel _totalTimeLbl_Solo;

	// Token: 0x04000957 RID: 2391
	public UILabel _targetTimeLbl;

	// Token: 0x04000958 RID: 2392
	public UILabel _totalTimeLbl_Heist;

	// Token: 0x04000959 RID: 2393
	public UILabel _accelerationLbl;

	// Token: 0x0400095A RID: 2394
	public UILabel _positionNumberLbl;

	// Token: 0x0400095B RID: 2395
	public UILabel _positionSuffixLbl;

	// Token: 0x0400095C RID: 2396
	public UISprite _wheelSpin;

	// Token: 0x0400095D RID: 2397
	private GameObject _activeTopBar;

	// Token: 0x0400095E RID: 2398
	public GameObject _topBar_DragDrift;

	// Token: 0x0400095F RID: 2399
	public GameObject _topBar_Solo;

	// Token: 0x04000960 RID: 2400
	public GameObject _topBar_Heist;

	// Token: 0x04000961 RID: 2401
	public GameObject _tachometer;

	// Token: 0x04000962 RID: 2402
	public GameObject _tachBG;

	// Token: 0x04000963 RID: 2403
	public UIFilledSprite _redLineFill;

	// Token: 0x04000964 RID: 2404
	public GameObject _speedNeedle;

	// Token: 0x04000965 RID: 2405
	public GameObject _nosButton;

	// Token: 0x04000966 RID: 2406
	public GameObject _doubleNosButton;

	// Token: 0x04000967 RID: 2407
	public UIFilledSprite _nosBar;

	// Token: 0x04000968 RID: 2408
	public UIFilledSprite _doubleNosBar;

	// Token: 0x04000969 RID: 2409
	public GameObject _eBrake;

	// Token: 0x0400096A RID: 2410
	public UISprite _driftButtonLight;

	// Token: 0x0400096B RID: 2411
	public GameObject _shifter;

	// Token: 0x0400096C RID: 2412
	public GameObject _shiftArrows;

	// Token: 0x0400096D RID: 2413
	public UISprite _shiftUpArrow;

	// Token: 0x0400096E RID: 2414
	public UISprite _shiftUpArrowFull;

	// Token: 0x0400096F RID: 2415
	public UISprite _shiftDownArrow;

	// Token: 0x04000970 RID: 2416
	public UISprite _shiftDownArrowFull;

	// Token: 0x04000971 RID: 2417
	public UILabel _feedbackText;

	// Token: 0x04000972 RID: 2418
	public UISprite _feedbackGreyBar;

	// Token: 0x04000973 RID: 2419
	public UISprite _feedbackColorBar;

	// Token: 0x04000974 RID: 2420
	public UILabel _feedbackText_Small;

	// Token: 0x04000975 RID: 2421
	public UISprite _feedbackGreyBar_Small;

	// Token: 0x04000976 RID: 2422
	public UISprite _feedbackColorBar_Small;

	// Token: 0x04000977 RID: 2423
	public GameObject _speedTargetPrompt;

	// Token: 0x04000978 RID: 2424
	public UILabel _speedTargetPrompt_Label;

	// Token: 0x04000979 RID: 2425
	public UILabel _modeChange_Text;

	// Token: 0x0400097A RID: 2426
	public UISprite _modeChange_Grey;

	// Token: 0x0400097B RID: 2427
	public GameObject _modeChange_Color;

	// Token: 0x0400097C RID: 2428
	public UISprite _modeChange_Stripe1;

	// Token: 0x0400097D RID: 2429
	public UISprite _modeChange_Stripe2;

	// Token: 0x0400097E RID: 2430
	public UILabel _lapComplete_Text;

	// Token: 0x0400097F RID: 2431
	public UILabel _lapComplete_Text2;

	// Token: 0x04000980 RID: 2432
	public UISprite _lapComplete_Grey;

	// Token: 0x04000981 RID: 2433
	public GameObject _lapComplete_Color;

	// Token: 0x04000982 RID: 2434
	public UISprite _countdownBG;

	// Token: 0x04000983 RID: 2435
	public UISprite _countdownGlow;

	// Token: 0x04000984 RID: 2436
	public UILabel _countdownText;

	// Token: 0x04000985 RID: 2437
	public GameObject _countdownAdditive;

	// Token: 0x04000986 RID: 2438
	public GameObject _countdownFlare;

	// Token: 0x04000987 RID: 2439
	public GameObject _opponentDistance;

	// Token: 0x04000988 RID: 2440
	public GameObject _youDistance;

	// Token: 0x04000989 RID: 2441
	public GameObject _youDistance_Solo;

	// Token: 0x0400098A RID: 2442
	public GameObject _youDistance_Heist;

	// Token: 0x0400098B RID: 2443
	public GameObject _lapsLabel;

	// Token: 0x0400098C RID: 2444
	public GameObject _lapsDivider;

	// Token: 0x0400098D RID: 2445
	public UILabel _lapLabel;

	// Token: 0x0400098E RID: 2446
	public GameObject _distanceBarBG;

	// Token: 0x0400098F RID: 2447
	public GameObject _distanceBarBG_Solo;

	// Token: 0x04000990 RID: 2448
	public GameObject _distanceBarBG_Heist;

	// Token: 0x04000991 RID: 2449
	public UILabel _gateTimer;

	// Token: 0x04000992 RID: 2450
	public UIFilledSprite _gateTimerFilledSprite;

	// Token: 0x04000993 RID: 2451
	public UISprite[] _gates = new UISprite[6];

	// Token: 0x04000994 RID: 2452
	public Color _offColor;

	// Token: 0x04000995 RID: 2453
	public Color _fullWhite;

	// Token: 0x04000996 RID: 2454
	public Color _early;

	// Token: 0x04000997 RID: 2455
	public Color _good;

	// Token: 0x04000998 RID: 2456
	public Color _great;

	// Token: 0x04000999 RID: 2457
	public Color _perfect;

	// Token: 0x0400099A RID: 2458
	public Color _miss;

	// Token: 0x0400099B RID: 2459
	public Color _getReady;

	// Token: 0x0400099C RID: 2460
	public Color _earlyHighlight;

	// Token: 0x0400099D RID: 2461
	public Color _goodHighlight;

	// Token: 0x0400099E RID: 2462
	public Color _greatHighlight;

	// Token: 0x0400099F RID: 2463
	public Color _perfectHighlight;

	// Token: 0x040009A0 RID: 2464
	public Color _missHighlight;

	// Token: 0x040009A1 RID: 2465
	public GameObject offStageLaunchButtonGlow;

	// Token: 0x040009A2 RID: 2466
	public GameObject offStageLaunchButtonBG;

	// Token: 0x040009A3 RID: 2467
	public bool _hasCompletedIntroAnim;

	// Token: 0x040009A4 RID: 2468
	public bool _canSkipIntro;

	// Token: 0x040009A5 RID: 2469
	private GameObject _infoPlayer_panel;

	// Token: 0x040009A6 RID: 2470
	private UILabel _infoPlayer_carNameLbl;

	// Token: 0x040009A7 RID: 2471
	private UILabel _infoPlayer_driverNameLbl;

	// Token: 0x040009A8 RID: 2472
	private UILabel _infoPlayer_PILbl;

	// Token: 0x040009A9 RID: 2473
	private UISprite _infoPlayer_PIicon;

	// Token: 0x040009AA RID: 2474
	private GameObject _infoPlayer_BG;

	// Token: 0x040009AB RID: 2475
	private GameObject _infoPlayer_whiteBG;

	// Token: 0x040009AC RID: 2476
	private GameObject _infoPlayer_whiteBG_2;

	// Token: 0x040009AD RID: 2477
	private GameObject _infoPlayer_ribbon;

	// Token: 0x040009AE RID: 2478
	private UISprite _infoPlayer_logo;

	// Token: 0x040009AF RID: 2479
	private bool _infoPanelsOpened;

	// Token: 0x040009B0 RID: 2480
	private GameObject _infoAI_panel;

	// Token: 0x040009B1 RID: 2481
	private UILabel _infoAI_carNameLbl;

	// Token: 0x040009B2 RID: 2482
	private UILabel _infoAI_driverNameLbl;

	// Token: 0x040009B3 RID: 2483
	private UILabel _infoAI_PILbl;

	// Token: 0x040009B4 RID: 2484
	private UISprite _infoAI_PIicon;

	// Token: 0x040009B5 RID: 2485
	private GameObject _infoAI_BG;

	// Token: 0x040009B6 RID: 2486
	private GameObject _infoAI_whiteBG;

	// Token: 0x040009B7 RID: 2487
	private GameObject _infoAI_whiteBG_2;

	// Token: 0x040009B8 RID: 2488
	private GameObject _infoAI_ribbon;

	// Token: 0x040009B9 RID: 2489
	private UISprite _infoAI_logo;

	// Token: 0x040009BA RID: 2490
	private GameObject _bonusFeedback;

	// Token: 0x040009BB RID: 2491
	private UILabel _bonusFeedbackLbl;

	// Token: 0x040009BC RID: 2492
	private UILabel _bonusFeedbackAmountLbl;

	// Token: 0x040009BD RID: 2493
	private UISprite _bonusFeedbackBG;

	// Token: 0x040009BE RID: 2494
	private UISprite _bonusFeedbackCoin;

	// Token: 0x040009BF RID: 2495
	private UISprite _bonusFeedbackEdgeTop;

	// Token: 0x040009C0 RID: 2496
	private UISprite _bonusFeedbackEdgeBottom;

	// Token: 0x040009C1 RID: 2497
	private GameObject _bonusFeedbackAdditive;

	// Token: 0x040009C2 RID: 2498
	private bool _showBonusFeedback;

	// Token: 0x040009C3 RID: 2499
	private float _bonusAmt;

	// Token: 0x040009C4 RID: 2500
	public GameObject _launchBtn;

	// Token: 0x040009C5 RID: 2501
	public UILabel _launchLabel;

	// Token: 0x040009C6 RID: 2502
	public GameObject _oncomingTrafficArrow;

	// Token: 0x040009C7 RID: 2503
	private bool _listenForTrafficSwipe;

	// Token: 0x040009C8 RID: 2504
	private Vector2 _touchStartPosition;

	// Token: 0x040009C9 RID: 2505
	private float _swipeThreshold;

	// Token: 0x040009CA RID: 2506
	private bool _touchDown;

	// Token: 0x040009CB RID: 2507
	private GameHud.Swipe _currentSwipe;

	// Token: 0x040009CC RID: 2508
	private bool _driftAttempted;

	// Token: 0x040009CD RID: 2509
	public GameObject _driftApproachDistanceMeter;

	// Token: 0x040009CE RID: 2510
	private bool _approachingDrift;

	// Token: 0x040009CF RID: 2511
	private float _currentDriftApproachPercent;

	// Token: 0x040009D0 RID: 2512
	private bool _driftApproachPerfectFired;

	// Token: 0x040009D1 RID: 2513
	private bool _driftExitPerfectFired;

	// Token: 0x040009D2 RID: 2514
	private bool _driftTutorialOn;

	// Token: 0x040009D3 RID: 2515
	private bool _driftTutorialPaused;

	// Token: 0x040009D4 RID: 2516
	private bool _tutorialPaused;

	// Token: 0x040009D5 RID: 2517
	private bool _inDriftExitPerfectZone;

	// Token: 0x040009D6 RID: 2518
	public UILabel _boostFeedbackText;

	// Token: 0x040009D7 RID: 2519
	public UISprite _boostFeedbackGreyBar;

	// Token: 0x040009D8 RID: 2520
	public UISprite _boostFeedbackColorBar;

	// Token: 0x040009D9 RID: 2521
	public GameObject _boostFeedbackLeftFlare;

	// Token: 0x040009DA RID: 2522
	public GameObject _boostFeedbackRightFlare;

	// Token: 0x040009DB RID: 2523
	public GameObject[] _boostFeedbackFlames;

	// Token: 0x040009DC RID: 2524
	public GameObject _driftTransition;

	// Token: 0x040009DD RID: 2525
	public UISprite _driftTransitionArrow;

	// Token: 0x040009DE RID: 2526
	public UISprite _driftTransitionBG;

	// Token: 0x040009DF RID: 2527
	private bool _initialized;

	// Token: 0x040009E0 RID: 2528
	private GameObject _debugEngineInfo;

	// Token: 0x040009E1 RID: 2529
	private GameObject _debugPitchBtns;

	// Token: 0x040009E2 RID: 2530
	private GameObject _debugShiftBtns;

	// Token: 0x040009E3 RID: 2531
	private GameObject _debugTurnBtns;

	// Token: 0x040009E4 RID: 2532
	private Vector3 _engineInfoOrigLoc;

	// Token: 0x040009E5 RID: 2533
	private Vector3 _pitchBtnsOrigLoc;

	// Token: 0x040009E6 RID: 2534
	private Vector3 _shiftBtnsOrigLoc;

	// Token: 0x040009E7 RID: 2535
	private Vector3 _turnBtnsOrigLoc;

	// Token: 0x040009E8 RID: 2536
	private Vector3 _getReadyOrigLoc;

	// Token: 0x040009E9 RID: 2537
	private Vector3 _shiftNowOrigLoc;

	// Token: 0x040009EA RID: 2538
	private Vector3 _lateOrigLoc;

	// Token: 0x040009EB RID: 2539
	private Vector3 _tachometerOrigLoc;

	// Token: 0x040009EC RID: 2540
	private Vector3 _topBarOrigLoc;

	// Token: 0x040009ED RID: 2541
	private Vector3 _shifterOrigLoc;

	// Token: 0x040009EE RID: 2542
	private Vector3 _eBrakeOrigLoc;

	// Token: 0x040009EF RID: 2543
	private Vector3 _nosOrigLoc;

	// Token: 0x040009F0 RID: 2544
	private Vector3 _doubleNosOrigLoc;

	// Token: 0x040009F1 RID: 2545
	private Vector3 _launchOrigLoc;

	// Token: 0x040009F2 RID: 2546
	private Vector3 _shiftArrowsOrigLoc;

	// Token: 0x040009F3 RID: 2547
	private int _feedbackState;

	// Token: 0x040009F4 RID: 2548
	private float _totalTrackDistance;

	// Token: 0x040009F5 RID: 2549
	private float _totalTrackDistanceAI;

	// Token: 0x040009F6 RID: 2550
	private Vector3 _info_carNameLbl_origScale;

	// Token: 0x040009F7 RID: 2551
	private Vector3 _info_ribbon_origScale;

	// Token: 0x040009F8 RID: 2552
	private Vector3 _info_logo_origScale;

	// Token: 0x040009F9 RID: 2553
	private Vector3 _info_logo_origScale_ai;

	// Token: 0x040009FA RID: 2554
	private Vector3 _info_pi_icon_origScale;

	// Token: 0x040009FB RID: 2555
	private Vector3 _info_piLbl_origScale;

	// Token: 0x040009FC RID: 2556
	private Vector3 _info_username_origScale;

	// Token: 0x040009FD RID: 2557
	private Vector3 _info_whiteBG_origScale;

	// Token: 0x040009FE RID: 2558
	private Vector3 _info_whiteBG_2_origScale;

	// Token: 0x040009FF RID: 2559
	private Vector3 _bonusFeedbackCoinOrigScale;

	// Token: 0x04000A00 RID: 2560
	private Vector3 _bonusFeedbackLblOrigScale;

	// Token: 0x04000A01 RID: 2561
	private Vector3 _bonusFeedbackAmountLblOrigScale;

	// Token: 0x04000A02 RID: 2562
	private Vector3 _bonusFeedbackBGOrigScale;

	// Token: 0x04000A03 RID: 2563
	private Vector3 _bonusFeedbackEdgeTopOrigScale;

	// Token: 0x04000A04 RID: 2564
	private Vector3 _bonusFeedbackEdgeBottomOrigScale;

	// Token: 0x04000A05 RID: 2565
	private Vector3 _bonusFeedbackAdditiveOrigScale;

	// Token: 0x04000A06 RID: 2566
	private EZAnimation[] _feedbackBonusAnims = new EZAnimation[4];

	// Token: 0x04000A07 RID: 2567
	private Vector3 _countdownTextOrigScale;

	// Token: 0x04000A08 RID: 2568
	private Vector3 _countdownBGOrigScale;

	// Token: 0x04000A09 RID: 2569
	private Vector3 _countdownGlowOrigScale;

	// Token: 0x04000A0A RID: 2570
	private Vector3 _countdownAdditiveOrigScale;

	// Token: 0x04000A0B RID: 2571
	private Vector3 _countdownFlareOrigScale;

	// Token: 0x04000A0C RID: 2572
	private Vector3 _boostFeedbackTextOrigScale;

	// Token: 0x04000A0D RID: 2573
	private Vector3 _boostFeedbackGreyBarOrigScale;

	// Token: 0x04000A0E RID: 2574
	private Vector3 _boostFeedbackColorBarOrigScale;

	// Token: 0x04000A0F RID: 2575
	private Vector3 _boostFeedbackLeftFlareOrigLoc;

	// Token: 0x04000A10 RID: 2576
	private Vector3 _boostFeedbackRightFlareOrigLoc;

	// Token: 0x04000A11 RID: 2577
	private float _opponentDistanceValue;

	// Token: 0x04000A12 RID: 2578
	private int _position = 1;

	// Token: 0x04000A13 RID: 2579
	private int _numLaps = 1;

	// Token: 0x04000A14 RID: 2580
	private int _lastGear;

	// Token: 0x04000A15 RID: 2581
	private Vector3[] _gearLabelPositions;

	// Token: 0x04000A16 RID: 2582
	private Vector3[] _gearLabelSizes;

	// Token: 0x04000A17 RID: 2583
	private Color[] _gearLabelColors;

	// Token: 0x04000A18 RID: 2584
	private bool _driftTurnPressed;

	// Token: 0x04000A19 RID: 2585
	private bool _boostChecked;

	// Token: 0x04000A1A RID: 2586
	private SequenceAction_HudManager _callBackHudManager;

	// Token: 0x04000A1B RID: 2587
	private Vector3 _feedbackTextOrigScale;

	// Token: 0x04000A1C RID: 2588
	private Vector3 _feedbackGreyBarOrigScale;

	// Token: 0x04000A1D RID: 2589
	private Vector3 _feedbackColorBarOrigScale;

	// Token: 0x04000A1E RID: 2590
	private EZAnimation[] _feedbackAnims = new EZAnimation[3];

	// Token: 0x04000A1F RID: 2591
	private Vector3 _feedbackTextOrigScale_Small;

	// Token: 0x04000A20 RID: 2592
	private Vector3 _feedbackGreyBarOrigScale_Small;

	// Token: 0x04000A21 RID: 2593
	private Vector3 _feedbackColorBarOrigScale_Small;

	// Token: 0x04000A22 RID: 2594
	private Vector3 _modeChange_Text_OrigScale;

	// Token: 0x04000A23 RID: 2595
	private Vector3 _modeChange_Grey_OrigScale;

	// Token: 0x04000A24 RID: 2596
	private Vector3 _modeChange_Color_OrigScale;

	// Token: 0x04000A25 RID: 2597
	private Vector3 _lapComplete_Text_OrigScale;

	// Token: 0x04000A26 RID: 2598
	private Vector3 _lapComplete_Text2_OrigScale;

	// Token: 0x04000A27 RID: 2599
	private Vector3 _lapComplete_Grey_OrigScale;

	// Token: 0x04000A28 RID: 2600
	private Vector3 _lapComplete_Color_OrigScale;

	// Token: 0x04000A29 RID: 2601
	private float _feedbackTotalDisplayTime = 0.8f;

	// Token: 0x04000A2A RID: 2602
	private Queue<GameHud.FeedbackMessage> _messageQueue = new Queue<GameHud.FeedbackMessage>();

	// Token: 0x04000A2B RID: 2603
	private bool _canDisplayNewMessage = true;

	// Token: 0x04000A2C RID: 2604
	private bool _animatingFeedback;

	// Token: 0x04000A2D RID: 2605
	private bool _animatingBonusFeedback;

	// Token: 0x04000A2E RID: 2606
	private bool _awardDriftBonus;

	// Token: 0x04000A2F RID: 2607
	private float _speedNeedleAngleMultiplier;

	// Token: 0x04000A30 RID: 2608
	private Vector3 _speedNeedleOrigAngle;

	// Token: 0x04000A31 RID: 2609
	private float _prevSpeedNeedleAngle;

	// Token: 0x04000A32 RID: 2610
	private float _curSpeedNeedleAngle;

	// Token: 0x04000A33 RID: 2611
	private bool _speedNeedleAnimating;

	// Token: 0x04000A34 RID: 2612
	private List<UILabel> _tachometerNumbers = new List<UILabel>();

	// Token: 0x04000A35 RID: 2613
	private List<UISprite> _tachometerTeeth = new List<UISprite>();

	// Token: 0x04000A36 RID: 2614
	private bool _changingGearLabel;

	// Token: 0x04000A37 RID: 2615
	private float _shiftArrowWarningTimer;

	// Token: 0x04000A38 RID: 2616
	private float halfBlinkTime = 0.2f;

	// Token: 0x04000A39 RID: 2617
	private bool _turningRed = true;

	// Token: 0x04000A3A RID: 2618
	private bool _shiftingEnabled;

	// Token: 0x04000A3B RID: 2619
	private bool _nosEnabled;

	// Token: 0x04000A3C RID: 2620
	private bool _doubleNosEnabled;

	// Token: 0x04000A3D RID: 2621
	private bool _launchBtnEnabled = true;

	// Token: 0x04000A3E RID: 2622
	private bool _driftBtnEnabled;

	// Token: 0x04000A3F RID: 2623
	private bool _resuming;

	// Token: 0x04000A40 RID: 2624
	private int _currentGate;

	// Token: 0x04000A41 RID: 2625
	private Vector3 _timerOriginalLocation;

	// Token: 0x04000A42 RID: 2626
	public RaceDB.RACE_TYPE _raceType;

	// Token: 0x04000A43 RID: 2627
	private bool _enabled = true;

	// Token: 0x04000A44 RID: 2628
	private AudioEmitter _audioEmitter;

	// Token: 0x04000A45 RID: 2629
	public AudioEvent _perfectShift;

	// Token: 0x04000A46 RID: 2630
	public AudioEvent _badShift;

	// Token: 0x04000A47 RID: 2631
	public AudioEvent _perfectDrift;

	// Token: 0x04000A48 RID: 2632
	public AudioEvent _badDrift;

	// Token: 0x04000A49 RID: 2633
	public AudioEvent _missedDrift;

	// Token: 0x04000A4A RID: 2634
	public AudioEvent _raceCountdown;

	// Token: 0x04000A4B RID: 2635
	public AudioEvent _heistCountdown;

	// Token: 0x04000A4C RID: 2636
	public AudioEvent _raceGO;

	// Token: 0x04000A4D RID: 2637
	public GameObject _driftGlow;

	// Token: 0x04000A4E RID: 2638
	private Color _colorOriginal;

	// Token: 0x04000A4F RID: 2639
	private Color _colorAlpha;

	// Token: 0x04000A50 RID: 2640
	public float _driftGlowPeriod = 0.5f;

	// Token: 0x04000A51 RID: 2641
	private Coroutine _animateIn;

	// Token: 0x020001AC RID: 428
	private struct FeedbackMessage
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x00040E6C File Offset: 0x0003F06C
		public FeedbackMessage(string messageContent, Color messageColor, float totalDisplayTime, int bonusAmt, bool isDrift, AudioEvent audioEvent)
		{
			this.massage = messageContent;
			this.color = messageColor;
			this.displayTime = totalDisplayTime;
			this.bonusAmount = bonusAmt;
			this.stayOn = isDrift;
			this.audioEvent = audioEvent;
		}

		// Token: 0x04000A52 RID: 2642
		public string massage;

		// Token: 0x04000A53 RID: 2643
		public Color color;

		// Token: 0x04000A54 RID: 2644
		public float displayTime;

		// Token: 0x04000A55 RID: 2645
		public bool stayOn;

		// Token: 0x04000A56 RID: 2646
		public AudioEvent audioEvent;

		// Token: 0x04000A57 RID: 2647
		public int bonusAmount;
	}

	// Token: 0x020001AD RID: 429
	public enum Swipe
	{
		// Token: 0x04000A59 RID: 2649
		Null,
		// Token: 0x04000A5A RID: 2650
		Left,
		// Token: 0x04000A5B RID: 2651
		Right
	}
}
