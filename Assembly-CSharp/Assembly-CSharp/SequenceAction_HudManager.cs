using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C9 RID: 201
[MenuItem(Path = "Actions/Hud Manager")]
public class SequenceAction_HudManager : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000589 RID: 1417 RVA: 0x000227E0 File Offset: 0x000209E0
	[Entry]
	public void ShowHud()
	{
		this._gameHud = GameObject.Find("HudUI").GetComponent<GameHud>();
		this._gameHud.CallbackHudManager = this;
		GameObject gameObject = this._AiCar.Value as GameObject;
		if (gameObject != null)
		{
			this._aiCar = gameObject.GetComponent<CarEngine>();
			this._aiCarController = gameObject.GetComponent<CarController>();
			this._aiPlayerController = gameObject.GetComponent<PlayerController>();
			this._aiPlayerLaunchController = gameObject.GetComponent<LaunchController>();
			this._aiPlayerLaunchController.CountdownStarted = false;
		}
		GameObject gameObject2 = this._PlayerCar.Value as GameObject;
		this._localPlayerCar = gameObject2.GetComponent<CarEngine>();
		this._localCarController = gameObject2.GetComponent<CarController>();
		this._localPlayerController = gameObject2.GetComponent<PlayerController>();
		this._localPlayerLaunchController = gameObject2.GetComponent<LaunchController>();
		this._localPlayerLaunchController.CountdownStarted = false;
		this._localPlayerDriftCarController = gameObject2.GetComponent<DriftCarController>();
		this._isHeist = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.HEIST;
		RaceManager.Instance.HUDManager = this;
		this.ResetHud();
		this.Activate();
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x000228F8 File Offset: 0x00020AF8
	[Entry]
	public void AnimateIn()
	{
		this._gameHud.AnimateIn();
		this._HudAnimatedIn.Invoke();
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x00022910 File Offset: 0x00020B10
	[Entry]
	public void ShowTrafficArrows()
	{
		this._gameHud.ShowTrafficArrows();
	}

	// Token: 0x0600058C RID: 1420 RVA: 0x00022920 File Offset: 0x00020B20
	[Entry]
	public void EnableSwipeInput()
	{
		this._gameHud.ShowOnComingTrafficTransition();
		this._gameHud.EnableSwipeInput();
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x00022938 File Offset: 0x00020B38
	[Entry]
	public void CheckForSwipeInput()
	{
		this._gameHud.CheckForSwipeInput();
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x00022948 File Offset: 0x00020B48
	public override bool Update()
	{
		if (this._localPlayerCar == null)
		{
			return true;
		}
		if (!this._raceStarted)
		{
			if (!this._countdownStarted && (Input.GetMouseButtonDown(0) || Input.touchCount > 0 || FastGamepad.ActivateButtonPressed()) && TutorialManager.Instance.IsTutorialCompleted() && !this._openingSkipped && this._gameHud._raceType != RaceDB.RACE_TYPE.HEIST && this._gameHud._canSkipIntro && (this._gameHud.InfoPanelsOpened || this._gameHud._raceType == RaceDB.RACE_TYPE.LAP || this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				this._openingSkipped = true;
				global::EB.Sequence.Component.Activate(null, "OnOpeningCinematicSkipped", typeof(SequenceEvent_GameEvent));
				this._gameHud.OnInfoPanelsClear();
				this.AnimateIn();
			}
			this.UpdateCountDown();
		}
		else if (this._localPlayerCar.Gear == 0)
		{
			this._autoLaunchTimer += global::UnityEngine.Time.deltaTime;
			if (this._autoLaunchTimer > Tuning.Instance.AutoLaunchTime)
			{
				this._gameHud.OnLaunchButtonPressed();
			}
		}
		this._gameHud.RPM = Mathf.Clamp(this._localPlayerCar.RPM, 0f, this._localPlayerCar.CarTorque.MaxRPM);
		this._gameHud.Speed = this._localPlayerController.Speed;
		this._gameHud.Torque = this._localPlayerCar.Torque;
		this._gameHud.Gear = this._localPlayerCar.Gear;
		this._gameHud.Acceleration = this._localPlayerCar.Acceleration;
		this._gameHud.TotalTime = this._localPlayerController.TotalRaceTime;
		this._gameHud.TiresSkidding = this._localPlayerCar.TiresSkidding;
		this._gameHud.PlayerDistance = this._localCarController.DistanceTravelled;
		this._gameHud.SetNOSMask(this._localPlayerCar.CarNOS.NosPercentageUsed);
		this._gameHud.SetDoubleNOSMask(this._localPlayerCar.CarNOS.DoubleNosPercentageUsed);
		if (this._aiCarController != null)
		{
			this._gameHud.OpponentDistance = this._aiCarController.DistanceTravelled;
			if (this._gameHud._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				this.UpdateLapInfo();
			}
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.HEIST && this._raceStarted)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this.UpdateHeistTimer();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this.UpdateLapInfo();
		}
		else if (this._gameHud._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this.UpdateSpeedTrapInfo();
		}
		return true;
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x00022C40 File Offset: 0x00020E40
	[Entry]
	public void EndRace()
	{
		this._gameHud.EndRace();
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x00022C50 File Offset: 0x00020E50
	[Entry]
	public void StartRace()
	{
		this._raceStarted = true;
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x06000591 RID: 1425 RVA: 0x00022C74 File Offset: 0x00020E74
	[Entry]
	public void OnEnableGear()
	{
		this._gameHud.ToggleEnableGear(true);
	}

	// Token: 0x06000592 RID: 1426 RVA: 0x00022C84 File Offset: 0x00020E84
	[Entry]
	public void OnDisableGear()
	{
		this._gameHud.ToggleEnableGear(false);
	}

	// Token: 0x06000593 RID: 1427 RVA: 0x00022C94 File Offset: 0x00020E94
	[Entry]
	public void OnDisableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(false);
	}

	// Token: 0x06000594 RID: 1428 RVA: 0x00022CA4 File Offset: 0x00020EA4
	[Entry]
	public void OnEnableLaunchBtn()
	{
		this._gameHud.ToggleEnableLaunchBtn(true);
	}

	// Token: 0x06000595 RID: 1429 RVA: 0x00022CB4 File Offset: 0x00020EB4
	[Entry]
	public void OnEnableNOS()
	{
		this._gameHud.ToggleEnableNOS(true);
		this._gameHud.ToggleEnableDoubleNOS(true);
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x00022CD0 File Offset: 0x00020ED0
	[Entry]
	public void OnDisableNOS()
	{
		this._gameHud.ToggleEnableNOS(false);
		this._gameHud.ToggleEnableDoubleNOS(false);
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x00022CEC File Offset: 0x00020EEC
	[Entry]
	public void OnEnableBrake()
	{
		this._gameHud.ToggleEnableBrake(true);
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x00022CFC File Offset: 0x00020EFC
	[Entry]
	public void OnDisableBrake()
	{
		this._gameHud.ToggleEnableBrake(false);
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x00022D0C File Offset: 0x00020F0C
	[Entry]
	public void OnGateFailed()
	{
		this._gameHud.CurrentGateCleared(false);
	}

	// Token: 0x0600059A RID: 1434 RVA: 0x00022D1C File Offset: 0x00020F1C
	[Entry]
	public void OnGateCleared()
	{
		this._gameHud.CurrentGateCleared(true);
	}

	// Token: 0x0600059B RID: 1435 RVA: 0x00022D2C File Offset: 0x00020F2C
	[Entry]
	public void OnDriftLeadUp()
	{
		this._gameHud.OnDriftLeadUp();
	}

	// Token: 0x0600059C RID: 1436 RVA: 0x00022D3C File Offset: 0x00020F3C
	[Entry]
	public void OnDrifting()
	{
		this._gameHud.OnDrifting();
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x00022D4C File Offset: 0x00020F4C
	[Entry]
	public void OnDriftExitPerfectStart()
	{
		this._gameHud.OnDriftExitPerfectStart();
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x00022D5C File Offset: 0x00020F5C
	[Entry]
	public void OnDriftExitPerfectEnd()
	{
		this._gameHud.OnDriftExitPerfectEnd();
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x00022D6C File Offset: 0x00020F6C
	[Entry]
	public void OnDriftExit()
	{
		this._gameHud.EndDrift();
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x00022D7C File Offset: 0x00020F7C
	[Entry]
	public void StartRevving()
	{
		this._localPlayerCar.ToggleEngineOn(true);
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x00022D8C File Offset: 0x00020F8C
	[Entry]
	public void EnableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(true);
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x00022D9C File Offset: 0x00020F9C
	[Entry]
	public void DisableDriftTutorial()
	{
		this._gameHud.ToggleDriftTutorial(false);
	}

	// Token: 0x060005A3 RID: 1443 RVA: 0x00022DAC File Offset: 0x00020FAC
	[Entry]
	public void ShowGateClearedFeedback()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GATE_CLEARED", this._gameHud._perfect, 1f, 0, false, null);
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x00022DD4 File Offset: 0x00020FD4
	[Entry]
	public void ShowBlownManifold()
	{
		this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_BLOWN_MANIFOLD", this._gameHud._miss, 5f, 0, false, null);
		this._gameHud._feedbackColorBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackGreyBar_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
		this._gameHud._feedbackText_Small.transform.localPosition = new Vector3(0f, 10000f, 0f);
	}

	// Token: 0x060005A5 RID: 1445 RVA: 0x00022E80 File Offset: 0x00021080
	[Entry]
	public void OnDriftModeEnter()
	{
		this._gameHud.OnDriftModeEnter();
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x00022E90 File Offset: 0x00021090
	[Entry]
	public void OnInfoPanelsOpen()
	{
		this._gameHud.OnInfoPanelsOpen();
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x00022EA0 File Offset: 0x000210A0
	[Entry]
	public void OnInfoPanelsClear()
	{
		this._gameHud.OnInfoPanelsClear();
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x00022EB0 File Offset: 0x000210B0
	[Entry]
	public void OnGameplayResume()
	{
		this._gameHud.OnGameplayResume();
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00022EC0 File Offset: 0x000210C0
	[Entry]
	public void OnTutorialPause()
	{
		this._gameHud.OnTutorialPause();
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x00022ED0 File Offset: 0x000210D0
	[Entry]
	public void OnTutorialResume()
	{
		this._gameHud.OnTutorialResume();
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00022EE0 File Offset: 0x000210E0
	[Entry]
	public void LapComplete()
	{
		this._gameHud.LapComplete();
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x00022EF0 File Offset: 0x000210F0
	public void OnGasPedalPressed(bool pressed)
	{
		if (this._raceStarted && this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			return;
		}
		if (this._localPlayerController.DriftState == PlayerController.DRIFT_STATE.NONE)
		{
			if (!this._countdownStarted && pressed)
			{
				this._OnStartCountdown.Invoke();
			}
			if (pressed)
			{
				this._localPlayerCar.RevEngine(this._localPlayerCar.CarTorque._revRPMIncAmount, this._localPlayerCar.CarTorque._minRPM, this._localPlayerCar.CarTorque._maxRPM);
				this._revvingEngine = true;
			}
			else
			{
				this._revvingEngine = false;
			}
		}
		else if (pressed)
		{
			this._revvingEngine = true;
		}
		else
		{
			this._revvingEngine = false;
		}
	}

	// Token: 0x060005AD RID: 1453 RVA: 0x00022FB8 File Offset: 0x000211B8
	public void OnBrakeTouched()
	{
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			this._localPlayerCar.Brake(false);
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x060005AE RID: 1454 RVA: 0x00022FD8 File Offset: 0x000211D8
	public bool Skidding
	{
		get
		{
			return this._localPlayerLaunchController.Skidding;
		}
	}

	// Token: 0x060005AF RID: 1455 RVA: 0x00022FE8 File Offset: 0x000211E8
	public void EBrakeAndStop()
	{
		this._localPlayerCar.ApplyEBrake(true, 15f);
		this._localPlayerCar.Brake(false);
		this.TurnLeft();
	}

	// Token: 0x060005B0 RID: 1456 RVA: 0x00023010 File Offset: 0x00021210
	public void EBrake(float eBrakeMultiplier)
	{
		if (eBrakeMultiplier > 0f)
		{
			this._localPlayerCar.ApplyEBrake(true, eBrakeMultiplier);
		}
		else
		{
			this._localPlayerCar.ApplyEBrake(false, 0f);
		}
	}

	// Token: 0x060005B1 RID: 1457 RVA: 0x0002304C File Offset: 0x0002124C
	public void ResetCarPosition()
	{
		this._localCarController.DistanceTravelled = 0f;
		this._localPlayerController.DriftState = PlayerController.DRIFT_STATE.NONE;
		this._localPlayerCar.DebugRelocateCar(Vector3.zero);
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x00023088 File Offset: 0x00021288
	public void OnShiftUpTouched()
	{
		if (!this._raceStarted)
		{
			return;
		}
		bool flag = true;
		if (this._localPlayerCar.Gear < 10 && this._shiftChecks[this._localPlayerCar.Gear] > 0)
		{
			flag = false;
		}
		this._shiftChecks[this._localPlayerCar.Gear]++;
		if (this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED && !this._localPlayerCar.AutoShift)
		{
			if (this._localPlayerCar.Gear == 1)
			{
				if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftLate++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
					if (flag)
					{
						this._localPlayerController.NumShiftPerfect++;
					}
					ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT, true, null);
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGreat++;
					}
				}
				else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
					if (flag)
					{
						this._localPlayerController.NumShiftGood++;
					}
				}
				else
				{
					this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
					if (flag)
					{
						this._localPlayerController.NumShiftEarly++;
					}
				}
			}
			else if (this._localPlayerCar.RPM > 1f * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_LATE_SHIFT", this._gameHud._miss, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftLate++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 1f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_SHIFT", this._gameHud._perfect, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, this._gameHud._perfectShift);
				if (flag)
				{
					this._localPlayerController.NumShiftPerfect++;
				}
				ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_SHIFT, true, null);
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 2f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_SHIFT", this._gameHud._great, 1f, flag ? ((int)((float)Tuning.Instance.ShiftBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass])) : 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGreat++;
				}
			}
			else if (this._localPlayerCar.RPM > (1f - this._localPlayerCar.CarTorque.ShiftWindowPercentage * 3f) * this._localPlayerCar.PerfectShiftRPM)
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_SHIFT", this._gameHud._good, 1f, 0, false, null);
				if (flag)
				{
					this._localPlayerController.NumShiftGood++;
				}
			}
			else
			{
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_SHIFT", this._gameHud._early, 1f, 0, false, this._gameHud._badShift);
				if (flag)
				{
					this._localPlayerController.NumShiftEarly++;
				}
			}
			this._localPlayerCar.ShiftUp();
		}
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00023658 File Offset: 0x00021858
	public void ClearShiftChecks()
	{
		this._shiftChecks = new int[9];
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x00023668 File Offset: 0x00021868
	public void OnShiftDownTouched()
	{
		if (this._localPlayerController.RaceState == PlayerController.RACE_STATE.FINISHED)
		{
			return;
		}
		int num = this._localPlayerCar.ShiftDown();
		if (!this._raceStarted && num == 0)
		{
			this._localPlayerCar.ForceToggleSkidding(false);
			this._localPlayerCar.ToggleAdditionalBrakingForce(true);
			this._localPlayerCar.AdditionalBrakingForceMultiplier = 900f;
		}
		this._localPlayerCar.CancelNOS();
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x000236D8 File Offset: 0x000218D8
	public void OnNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.NosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerController.NosUsed = true;
			this._localPlayerCar.ApplyNOS();
			this._localPlayerController.NosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetNosTime();
		}
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00023760 File Offset: 0x00021960
	public void OnDoubleNOSButtonPressed()
	{
		if (this._localPlayerCar.CarNOS.DoubleNosPercentageUsed == 0f && this._localPlayerController.RaceState != PlayerController.RACE_STATE.FINISHED)
		{
			global::EB.Sequence.Component.Activate(null, "OnNOSUsed", typeof(SequenceEvent_GameEvent));
			this._localPlayerCar.ApplyDoubleNOS();
			this._localPlayerController.DoubleNosUsed = true;
			this._localPlayerController.DoubleNosGear = this._localPlayerCar.Gear;
			this._localPlayerController.SetDoubleNosTime();
		}
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x000237E8 File Offset: 0x000219E8
	public bool OnLaunchButtonPressed()
	{
		if (this._localPlayerLaunchController.Launch(this._RaceCountDown.GetValue<float>()))
		{
			switch (this._localPlayerController.StartShiftQuality)
			{
			case PlayerController.START_SHIFT_QUALITY.EARLY:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_EARLY_LAUNCH", this._gameHud._early, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GOOD:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GOOD_LAUNCH", this._gameHud._good, 1f, 0, false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.GREAT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_GREAT_LAUNCH", this._gameHud._great, 1f, (int)((float)Tuning.Instance.StartBonusGreat * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				break;
			case PlayerController.START_SHIFT_QUALITY.PERFECT:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_PERFECT_LAUNCH", this._gameHud._perfect, 1f, (int)((float)Tuning.Instance.StartBonusPerfect * Tuning.Instance.SkillBonusCarClassMultiplier[(int)RaceManager.Instance.PlayerCarRecipe.CarClass]), false, null);
				ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.PERFECT_LAUNCH, true, null);
				if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG)
				{
					char[] array = new char[] { '&' };
					string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
					global::EB.Debug.LogWarning("Searching for car name in wheelie list: " + this._localPlayerCar.GetComponent<CarData>().FriendlyName, new object[0]);
					foreach (string text in array2)
					{
						global::EB.Debug.LogWarning("Checking against name: " + text, new object[0]);
						if (this._localPlayerCar.GetComponent<CarData>().FriendlyName.Equals(text) && RaceManager.Instance.PlayerCarRecipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE) >= 4)
						{
							global::EB.Debug.Log("Found name! PLAYING WHEELIE ANIMATION!", new object[0]);
							global::EB.Sequence.Component.Activate(this._localPlayerCar.gameObject, "PlayWheelieAnimation", typeof(SequenceEvent_GameEvent));
						}
					}
				}
				break;
			case PlayerController.START_SHIFT_QUALITY.LATE:
				this._gameHud.SetFeedback("ID_UI_HUD_FEEDBACK_POOR_LAUNCH", this._gameHud._miss, 1f, 0, false, null);
				break;
			}
			return true;
		}
		return false;
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00023A50 File Offset: 0x00021C50
	public void OnApplyPitchForceClicked()
	{
		this._localPlayerCar.ApplyPitchForceClicked();
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x00023A60 File Offset: 0x00021C60
	public void OnApplyRollForceClicked()
	{
		this._localPlayerCar.ApplyRollForceClicked();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x00023A70 File Offset: 0x00021C70
	public void TurnRight()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x00023A90 File Offset: 0x00021C90
	public void TurnLeft()
	{
		this._localPlayerCar.WheelTurnAngle = 10f;
		this._localPlayerCar.TurnLeft(CarEngine.TURN_ANGLE.TURN_180);
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060005BC RID: 1468 RVA: 0x00023AC0 File Offset: 0x00021CC0
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x060005BD RID: 1469 RVA: 0x00023AC8 File Offset: 0x00021CC8
	public void UpdateLapInfo()
	{
		this._gameHud.SetLapInfo();
	}

	// Token: 0x060005BE RID: 1470 RVA: 0x00023AD8 File Offset: 0x00021CD8
	public void UpdateSpeedTrapInfo()
	{
	}

	// Token: 0x060005BF RID: 1471 RVA: 0x00023ADC File Offset: 0x00021CDC
	public void UpdateHeistTimer()
	{
		this._gameHud.SetHeistTimer(1f - this._localPlayerController.CurPlayerHeistGateTime / this._localPlayerController.CurHeistGateTotalTime, this._localPlayerController.CurHeistGateTotalTime - this._localPlayerController.CurPlayerHeistGateTime, false);
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x00023B2C File Offset: 0x00021D2C
	public void CheckTargetTime()
	{
		if (this._localPlayerController.TotalRaceTime > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
		{
			this._gameHud._targetTimeLbl.color = Color.red;
		}
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x00023B74 File Offset: 0x00021D74
	public bool CanUseSuperNOS()
	{
		return this._localPlayerCar.CarNOS.CanUseSuperNOS();
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x00023B88 File Offset: 0x00021D88
	public bool CountdownStarted()
	{
		return this._countdownStarted;
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x00023B90 File Offset: 0x00021D90
	private void UpdateCountDown()
	{
		float num = this._RaceCountDown.GetValue<float>();
		if (this._aiPlayerLaunchController != null)
		{
			this._aiPlayerLaunchController.UpdateCountdown(num);
		}
		this._localPlayerLaunchController.UpdateCountdown(num);
		if (num <= 0f && !this._countdownStarted)
		{
			return;
		}
		if (!this._countdownStarted)
		{
			this._countdownStarted = true;
			this._localPlayerLaunchController.CountdownStarted = true;
			if (this._aiPlayerLaunchController != null)
			{
				this._aiPlayerLaunchController.CountdownStarted = true;
			}
		}
		if (this._isHeist)
		{
			this._gameHud.SetHeistTimer(num / this._TotalTime.GetValue<float>(), num, true);
			num -= global::UnityEngine.Time.deltaTime;
		}
		int num2 = Mathf.CeilToInt(num - 0.4f);
		if (num2 == this._countdownCurTime)
		{
			return;
		}
		float num3 = 0f;
		this._countdownCurTime = num2;
		if (num2 == 0)
		{
			this._gameHud.SetStartFeedbackGO(num3);
		}
		else if (num2 == 3)
		{
			num3 = 3f - (num - 0.4f);
			this._gameHud.SetStartFeedback3(num3);
		}
		else if (num2 == 2)
		{
			num3 = 2f - (num - 0.4f);
			this._gameHud.SetStartFeedback2(num3);
		}
		else if (num2 == 1)
		{
			num3 = 1f - (num - 0.4f);
			this._gameHud.SetStartFeedback1(num3);
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x00023CFC File Offset: 0x00021EFC
	private void ResetHud()
	{
		this._gameHud.ToggleTimer(true);
		this._countdownStarted = false;
		this._revvingEngine = false;
		this._raceStarted = false;
		this._autoLaunchTimer = 0f;
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00023D38 File Offset: 0x00021F38
	public void UnloadHud()
	{
		this._gameHud = null;
	}

	// Token: 0x04000527 RID: 1319
	private const int MAX_NUMBER_OF_GEARS = 10;

	// Token: 0x04000528 RID: 1320
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x04000529 RID: 1321
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x0400052A RID: 1322
	[Variable(ExpectedType = typeof(float))]
	public Variable _RaceCountDown = Variable.Null;

	// Token: 0x0400052B RID: 1323
	[Variable(ExpectedType = typeof(float))]
	public Variable _TotalTime = Variable.Null;

	// Token: 0x0400052C RID: 1324
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
	public Variable _HudMessage = Variable.Null;

	// Token: 0x0400052D RID: 1325
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
	public Variable _DriftQualityMessage = Variable.Null;

	// Token: 0x0400052E RID: 1326
	[Trigger]
	public Trigger _OnStartCountdown = new Trigger();

	// Token: 0x0400052F RID: 1327
	[Trigger]
	public Trigger _HudAnimatedIn = new Trigger();

	// Token: 0x04000530 RID: 1328
	public GameHud _gameHud;

	// Token: 0x04000531 RID: 1329
	public CarEngine _aiCar;

	// Token: 0x04000532 RID: 1330
	public CarEngine _localPlayerCar;

	// Token: 0x04000533 RID: 1331
	public CarController _aiCarController;

	// Token: 0x04000534 RID: 1332
	public CarController _localCarController;

	// Token: 0x04000535 RID: 1333
	public PlayerController _aiPlayerController;

	// Token: 0x04000536 RID: 1334
	public PlayerController _localPlayerController;

	// Token: 0x04000537 RID: 1335
	private LaunchController _localPlayerLaunchController;

	// Token: 0x04000538 RID: 1336
	private LaunchController _aiPlayerLaunchController;

	// Token: 0x04000539 RID: 1337
	public DriftCarController _localPlayerDriftCarController;

	// Token: 0x0400053A RID: 1338
	public DriftCarController _aiPlayerDriftCarControllerr;

	// Token: 0x0400053B RID: 1339
	private bool _raceStarted;

	// Token: 0x0400053C RID: 1340
	private bool _countdownStarted;

	// Token: 0x0400053D RID: 1341
	private bool _revvingEngine;

	// Token: 0x0400053E RID: 1342
	private bool _isHeist;

	// Token: 0x0400053F RID: 1343
	private bool _openingSkipped;

	// Token: 0x04000540 RID: 1344
	private int _countdownCurTime;

	// Token: 0x04000541 RID: 1345
	private float _timeToStopSkidding;

	// Token: 0x04000542 RID: 1346
	private float _autoLaunchTimer;

	// Token: 0x04000543 RID: 1347
	private int[] _shiftChecks = new int[10];
}
