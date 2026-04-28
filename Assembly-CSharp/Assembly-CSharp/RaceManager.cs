using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001A3 RID: 419
public class RaceManager : MonoBehaviour
{
	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000968 RID: 2408 RVA: 0x00035F90 File Offset: 0x00034190
	// (set) Token: 0x06000969 RID: 2409 RVA: 0x00035F98 File Offset: 0x00034198
	public static RaceManager Instance { get; set; }

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x00035FA0 File Offset: 0x000341A0
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x00035FA8 File Offset: 0x000341A8
	public bool IsOnlineOpponent { get; set; }

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x00035FB4 File Offset: 0x000341B4
	// (set) Token: 0x0600096D RID: 2413 RVA: 0x00035FBC File Offset: 0x000341BC
	public SequenceAction_HudManager HUDManager
	{
		get
		{
			return this._hudManager;
		}
		set
		{
			this._hudManager = value;
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x0600096E RID: 2414 RVA: 0x00035FC8 File Offset: 0x000341C8
	// (set) Token: 0x0600096F RID: 2415 RVA: 0x00035FD0 File Offset: 0x000341D0
	public TrackGenerator TrackGenerator
	{
		get
		{
			return this._trackGenerator;
		}
		set
		{
			this._trackGenerator = value;
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06000970 RID: 2416 RVA: 0x00035FDC File Offset: 0x000341DC
	// (set) Token: 0x06000971 RID: 2417 RVA: 0x00035FE4 File Offset: 0x000341E4
	public CarDB.Recipe PlayerCarRecipe
	{
		get
		{
			return this._playerCarRecipe;
		}
		set
		{
			this._playerCarRecipe = value;
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000972 RID: 2418 RVA: 0x00035FF0 File Offset: 0x000341F0
	// (set) Token: 0x06000973 RID: 2419 RVA: 0x00035FF8 File Offset: 0x000341F8
	public CarDB.Recipe AiCarRecipe
	{
		get
		{
			return this._aiCarRecipe;
		}
		set
		{
			this._aiCarRecipe = value;
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000974 RID: 2420 RVA: 0x00036004 File Offset: 0x00034204
	// (set) Token: 0x06000975 RID: 2421 RVA: 0x0003600C File Offset: 0x0003420C
	public string AiName
	{
		get
		{
			return this._aiName;
		}
		set
		{
			this._aiName = value;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000976 RID: 2422 RVA: 0x00036018 File Offset: 0x00034218
	// (set) Token: 0x06000977 RID: 2423 RVA: 0x00036020 File Offset: 0x00034220
	public GameObject AiCarGameObject
	{
		get
		{
			return this._aiCarGameObj;
		}
		set
		{
			this._aiCarGameObj = value;
			if (this._aiCarGameObj != null)
			{
				this._aiCarEngine = this._aiCarGameObj.GetComponent<CarEngine>();
				this._aiCarController = this._aiCarGameObj.GetComponent<CarController>();
				this._aiPlayerController = this._aiCarGameObj.GetComponent<PlayerController>();
				AiDragDriver aiDragDriver = this._aiCarGameObj.AddComponent(typeof(AiDragDriver)) as AiDragDriver;
				AiDriftDriver aiDriftDriver = this._aiCarGameObj.AddComponent(typeof(AiDriftDriver)) as AiDriftDriver;
				this._aiLaunchController = this._aiCarGameObj.AddComponent<LaunchController>();
				if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
				{
					UserSettings.DIFFICULTY curOnlineRaceAiDifficulty = OnlineRaceManager.Instance.GetCurOnlineRaceAiDifficulty(this._raceData.raceClass);
					aiDragDriver.Difficulty = curOnlineRaceAiDifficulty;
					aiDriftDriver.Difficulty = curOnlineRaceAiDifficulty;
					this._aiLaunchController.Difficulty = curOnlineRaceAiDifficulty;
				}
				else if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
				{
					UserSettings.DIFFICULTY opponentDiff = RaceWarsManager.Instance.CurrentOpponent.opponentDiff;
					aiDragDriver.Difficulty = opponentDiff;
					aiDriftDriver.Difficulty = opponentDiff;
					this._aiLaunchController.Difficulty = opponentDiff;
				}
				else if (this._raceData.raceMode == RaceDB.RACE_MODE.UNDERGROUND)
				{
					aiDragDriver.Difficulty = UndergroundSeriesManager.Instance.DragDifficulty;
					aiDriftDriver.Difficulty = UndergroundSeriesManager.Instance.DriftDifficulty;
					this._aiLaunchController.Difficulty = UndergroundSeriesManager.Instance.LaunchDifficulty;
				}
				else
				{
					aiDragDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).ShiftDifficulty;
					aiDriftDriver.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).DriftDifficulty;
					this._aiLaunchController.Difficulty = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).LaunchDifficulty;
				}
				this._aiDriftCarController = this._aiCarGameObj.AddComponent<DriftCarController>();
			}
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000978 RID: 2424 RVA: 0x000361F8 File Offset: 0x000343F8
	public CarController AiCarController
	{
		get
		{
			return this._aiCarController;
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000979 RID: 2425 RVA: 0x00036200 File Offset: 0x00034400
	public PlayerController AiPlayerController
	{
		get
		{
			return this._aiPlayerController;
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x0600097A RID: 2426 RVA: 0x00036208 File Offset: 0x00034408
	// (set) Token: 0x0600097B RID: 2427 RVA: 0x00036210 File Offset: 0x00034410
	public GameObject PlayerCarGameObject
	{
		get
		{
			return this._playerCarGameObj;
		}
		set
		{
			this._playerCarGameObj = value;
			this._localPlayerCarEngine = this._playerCarGameObj.GetComponent<CarEngine>();
			this._localCarController = this._playerCarGameObj.GetComponent<CarController>();
			this._localPlayerController = this._playerCarGameObj.GetComponent<PlayerController>();
			this._localPlayerLaunchController = this._playerCarGameObj.AddComponent<LaunchController>();
			this._localPlayerDriftCarController = this._playerCarGameObj.AddComponent<DriftCarController>();
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x0600097C RID: 2428 RVA: 0x0003627C File Offset: 0x0003447C
	public CarEngine LocalPlayerCarEngine
	{
		get
		{
			return this._localPlayerCarEngine;
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x0600097D RID: 2429 RVA: 0x00036284 File Offset: 0x00034484
	public CarController LocalCarController
	{
		get
		{
			return this._localCarController;
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x0600097E RID: 2430 RVA: 0x0003628C File Offset: 0x0003448C
	public PlayerController LocalPlayerController
	{
		get
		{
			return this._localPlayerController;
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x0600097F RID: 2431 RVA: 0x00036294 File Offset: 0x00034494
	// (set) Token: 0x06000980 RID: 2432 RVA: 0x0003629C File Offset: 0x0003449C
	public SequenceVariable_RaceTrack.RaceTrackInfo RaceTrackInfo
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = value;
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000981 RID: 2433 RVA: 0x000362A8 File Offset: 0x000344A8
	// (set) Token: 0x06000982 RID: 2434 RVA: 0x000362B0 File Offset: 0x000344B0
	public RaceDB.RaceData RaceData
	{
		get
		{
			return this._raceData;
		}
		set
		{
			this._raceData = value;
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000983 RID: 2435 RVA: 0x000362BC File Offset: 0x000344BC
	// (set) Token: 0x06000984 RID: 2436 RVA: 0x000362CC File Offset: 0x000344CC
	public bool EnableDoubleNOS
	{
		get
		{
			return this._enableDoubleNos;
		}
		set
		{
			this._enableDoubleNos = value;
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06000985 RID: 2437 RVA: 0x000362DC File Offset: 0x000344DC
	// (set) Token: 0x06000986 RID: 2438 RVA: 0x000362EC File Offset: 0x000344EC
	public bool EnableAiDoubleNOS
	{
		get
		{
			return this._enableAiDoubleNos;
		}
		set
		{
			this._enableAiDoubleNos = value;
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06000987 RID: 2439 RVA: 0x000362FC File Offset: 0x000344FC
	// (set) Token: 0x06000988 RID: 2440 RVA: 0x0003630C File Offset: 0x0003450C
	public bool UsedDoubleNOS
	{
		get
		{
			return this._usedDoubleNOS;
		}
		set
		{
			this._usedDoubleNOS = value;
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x06000989 RID: 2441 RVA: 0x0003631C File Offset: 0x0003451C
	// (set) Token: 0x0600098A RID: 2442 RVA: 0x0003632C File Offset: 0x0003452C
	public bool UsedSuperNOS
	{
		get
		{
			return this._usedSuperNOS;
		}
		set
		{
			this._usedSuperNOS = value;
		}
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0003633C File Offset: 0x0003453C
	private void Awake()
	{
		RaceManager.Instance = this;
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x00036344 File Offset: 0x00034544
	private IEnumerator Start()
	{
		if (Setup.Instance == null)
		{
			yield return 1;
		}
		while (!Setup.Instance._isReady)
		{
			yield return 1;
		}
		yield break;
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x00036358 File Offset: 0x00034558
	public void StartRace()
	{
		global::EB.Debug.Log("START RACE CALLED FROM RACEMANAGER", new object[0]);
		UserGuideManager.Instance.CanDisplay = true;
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType != RaceDB.RACE_TYPE.DRAG)
		{
			int num = 1 << LayerMask.NameToLayer("blur");
			GameObject.Find("DC").camera.cullingMask &= ~num;
		}
		base.StartCoroutine("PreloadScreen");
		this._raceStarted = true;
		this._playerWon = false;
		PlayerController.START_SHIFT_QUALITY start_SHIFT_QUALITY;
		if (this._aiPlayerController != null)
		{
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
			this._aiLaunchController.StartRace();
			start_SHIFT_QUALITY = this._aiPlayerController.StartShiftQuality;
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
			{
				if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
				{
					this._aiCarEngine.StartRace(2f);
				}
			}
			else
			{
				this._aiCarEngine.StartRace(2f, this._aiCarEngine.PerfectShiftRPM);
			}
		}
		this._localPlayerController.RaceState = PlayerController.RACE_STATE.STARTED;
		this._localPlayerLaunchController.StartRace();
		start_SHIFT_QUALITY = this._localPlayerController.StartShiftQuality;
		if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.PERFECT)
		{
			if (start_SHIFT_QUALITY != PlayerController.START_SHIFT_QUALITY.LATE)
			{
				this._localPlayerCarEngine.StartRace(2f);
			}
		}
		else
		{
			this._localPlayerCarEngine.StartRace(2f, this._localPlayerCarEngine.PerfectShiftRPM);
		}
		if (this._raceTrackInfo != null)
		{
			this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed];
			this._localPlayerController.TotalHeistGates = this._raceTrackInfo._heistGateTimeList.Count;
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00036528 File Offset: 0x00034728
	private IEnumerator PreloadScreen()
	{
		GameObject screen = null;
		global::EB.Debug.Log("LOADING PRERESULTSUI ASYNC", new object[0]);
		yield return Assets.LoadAsync("UI/PreResultsUI", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			screen = (GameObject)asset;
		});
		if (screen == null)
		{
			global::EB.Debug.Log("PRERESULTSUI DID NOT PRELOAD PROPERLY", new object[0]);
		}
		else
		{
			global::EB.Debug.Log("PRERESULTSUI PRELOADED SUCCESSFULLY", new object[0]);
		}
		yield break;
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x0600098F RID: 2447 RVA: 0x0003653C File Offset: 0x0003473C
	public bool RaceStarted
	{
		get
		{
			return this._raceStarted;
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06000990 RID: 2448 RVA: 0x00036544 File Offset: 0x00034744
	public bool RaceEnded
	{
		get
		{
			return this._raceEnded;
		}
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x0003654C File Offset: 0x0003474C
	public void ForceEndRace()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER").GetComponentInChildren<CarEngine>().gameObject;
		gameObject.GetComponent<PlayerController>().RaceState = PlayerController.RACE_STATE.FINISHED;
		gameObject.GetComponent<CarEngine>().Brake(false);
		this.EndRace(gameObject);
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x00036590 File Offset: 0x00034790
	public void EndRace(GameObject carFinishingRace)
	{
		bool flag = carFinishingRace.transform.root.tag == "AI";
		this._raceEnded = true;
		DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
		global::EB.Debug.Log(carFinishingRace.transform.root.name, new object[0]);
		global::EB.Debug.Log(carFinishingRace.name, new object[0]);
		if (DebugSettings.InSimulation)
		{
			global::EB.Debug.Log("Gate Times: " + DebugSettings.GateTimeString, new object[0]);
			DebugSettings.GateTimeString = string.Empty;
			DebugSettings.InSimulation = false;
		}
		this.EnableDoubleNOS = false;
		this.EnableAiDoubleNOS = false;
		if (!flag)
		{
			FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
			this._localPlayerDriftCarController.ResetDriftState();
			this._localPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			if (this._raceData.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				bool flag2 = this._raceData.raceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP && this._localPlayerController.SuperNosUsed;
				this._localPlayerCarEngine.Brake(flag2);
			}
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED);
			StatManager.Instance.IncrementStatByValue(StatManager.STAT_TYPE.TOTAL_DISTANCE_DRIVEN, this.LocalCarController.DistanceTravelled);
			switch (this._raceData.raceClass)
			{
			case MapManager.Class.ONE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE);
				break;
			case MapManager.Class.TWO:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO);
				break;
			case MapManager.Class.THREE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE);
				break;
			case MapManager.Class.FOUR:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR);
				break;
			case MapManager.Class.FIVE:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE);
				break;
			case MapManager.Class.SIX:
				StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX);
				break;
			}
			if (this._raceData.RaceType == RaceDB.RACE_TYPE.DRAG || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT || this._raceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				global::EB.Debug.Log("Player Finish Time: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("AI Finish Time: " + this._aiPlayerController.FinishTime, new object[0]);
				float finishTime = this._localPlayerController.FinishTime;
				float finishTime2 = this._aiPlayerController.FinishTime;
				if (finishTime > finishTime2 && !Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					global::EB.Debug.Log("PLAYER LOST!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime < finishTime2 || Mathf.Approximately(this._aiPlayerController.FinishTime, 0f))
				{
					this._playerWon = true;
					global::EB.Debug.Log("PLAYER WON!", new object[0]);
					if (float.Parse(this._localPlayerController.FinishTime.ToString("0.000")).Equals(float.Parse(this._aiPlayerController.FinishTime.ToString("0.000"))))
					{
						this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
					}
				}
				else if (finishTime == finishTime2)
				{
					global::EB.Debug.Log("FINISHED AT SAME TIME! CHECKING BASED ON DISTANCE!", new object[0]);
					GameObject objectExactMatch = Util.GetObjectExactMatch(this._localCarController.transform.root.gameObject, "Collider");
					if (this._aiPlayerController != null)
					{
						GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._aiCarController.transform.root.gameObject, "Collider");
						if (objectExactMatch != null && objectExactMatch2 != null)
						{
							global::EB.Debug.Log("AI COLLIDER POSITION RELATIVE TO PLAYER: " + objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z, new object[0]);
							global::EB.Debug.Log("AI COLLIDER LENGTH (/2): " + objectExactMatch2.transform.localScale.z * 0.5f, new object[0]);
							global::EB.Debug.Log("AI POSITION TOTAL: " + (objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + objectExactMatch2.transform.localScale.z * 0.5f), new object[0]);
							global::EB.Debug.Log("PLAYER COLLIDER LENGTH (/2): " + objectExactMatch.transform.localScale.z * 0.5f, new object[0]);
							float num = objectExactMatch.transform.InverseTransformPoint(objectExactMatch2.transform.position).z + (objectExactMatch2.transform.localScale.z * 0.5f - objectExactMatch.transform.localScale.z * 0.5f);
							global::EB.Debug.Log("AI POSITION RELATIVE TO PLAYER: " + num, new object[0]);
							if (num < 0f)
							{
								global::EB.Debug.Log("PLAYER LOST!", new object[0]);
								this._localPlayerController.FinishTime = this._aiPlayerController.FinishTime + 0.001f;
							}
							else if (num > 0f)
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
							else
							{
								this._playerWon = true;
								global::EB.Debug.Log("PLAYER WON!", new object[0]);
								this._aiPlayerController.FinishTime = this._localPlayerController.FinishTime + 0.001f;
							}
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
			{
				global::EB.Debug.Log("_localPlayerController.FinishTime: " + this._localPlayerController.FinishTime, new object[0]);
				global::EB.Debug.Log("RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0]: " + RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0], new object[0]);
				if (this._localPlayerController.FinishTime <= RaceManager.Instance.RaceTrackInfo._heistGateTimeList[0])
				{
					this._playerWon = true;
					global::EB.Debug.Log("TARGET TIME BEAT!", new object[0]);
				}
				else
				{
					global::EB.Debug.Log("TARGET TIME MISSED!", new object[0]);
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.HEIST)
			{
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"GATE WITH TIME: ",
					RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
					" --- PASSED AT TIME: ",
					this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
				}), new object[0]);
				if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1] && this._localPlayerController.TotalHeistGates == this._localPlayerController.TotalHeistGatesPassed)
				{
					global::EB.Debug.Log("JOB SUCCESSFUL!", new object[0]);
					this._playerWon = true;
					for (int i = 0; i < this._localPlayerController.HeistGateTimes.Count; i++)
					{
						if (this._localPlayerController.HeistGateTimes[i] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i])
						{
							float num2 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[i],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[i],
								" - SETTING NEW GATE TIME: ",
								num2
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[i] = num2;
						}
					}
				}
				else
				{
					global::EB.Debug.Log("JOB FAILED!", new object[0]);
					for (int j = 0; j < this._localPlayerController.HeistGateTimes.Count - 1; j++)
					{
						if (this._localPlayerController.HeistGateTimes[j + 1] == 0f)
						{
							break;
						}
						if (this._localPlayerController.HeistGateTimes[j] > RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j])
						{
							float num3 = RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j] - global::UnityEngine.Random.Range(0f, 0.01f);
							global::EB.Debug.Log(string.Concat(new object[]
							{
								"FIXING GATE TIME - Target Time: ",
								RaceManager.Instance.RaceTrackInfo._heistGateTimeList[j],
								" - Player Time: ",
								this._localPlayerController.HeistGateTimes[j],
								" - SETTING NEW GATE TIME: ",
								num3
							}), new object[0]);
							this._localPlayerController.HeistGateTimes[j] = num3;
						}
					}
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.LAP)
			{
				if (this._localPlayerController.CurrentLap == RaceManager.Instance._raceData.heistGateTimes.Length && this._localPlayerController.TotalRaceTime <= RaceManager.Instance._raceData.heistGateTimes[RaceManager.Instance._raceData.heistGateTimes.Length - 1])
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			else if (this._raceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
			{
				float num4 = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeed);
				float num5 = (float)GameHud.GetTargetSpeedInPreferredUnits();
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Player finished race with speed: ",
					num4,
					(!Options.UseImperial) ? " KMH" : " MPH",
					" vs Target speed: ",
					num5,
					(!Options.UseImperial) ? " KMH" : " MPH"
				}), new object[0]);
				if (num4 >= num5)
				{
					global::EB.Debug.Log("Player wins!", new object[0]);
					this._playerWon = true;
				}
				else
				{
					global::EB.Debug.Log("Player loses", new object[0]);
					this._playerWon = false;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.ONLINE)
			{
				if (this._playerWon)
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.WON;
					OnlineRaceManager.Instance.AddOnlineRaceStreak(RaceDB.GetClass(this._raceData.raceID));
				}
				else
				{
					OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
				}
			}
			if (this._raceData.raceMode == RaceDB.RACE_MODE.RACE_WARS)
			{
				if (this._playerWon)
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
				}
				else
				{
					RaceWarsManager.Instance.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
				}
			}
			if (this.RaceData.raceID != "tutorial_02")
			{
				ScreenManager.Instance.OpenScreen("PreResultsUI", false);
			}
		}
		else
		{
			this._aiDriftCarController.ResetDriftState();
			this._aiPlayerController.RaceState = PlayerController.RACE_STATE.FINISHED;
			this._aiCarEngine.Brake(false);
			this._aiPlayerController.SetFinishTime();
		}
		if (this._playerWon && !flag)
		{
			ObjectivesManager.Instance.LogObjectiveAction(ObjectivesManager.ObjectiveRequirementType.RACE_WON, true, this._playerCarRecipe);
		}
		ObjectivesManager.Instance.Report();
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06000993 RID: 2451 RVA: 0x0003726C File Offset: 0x0003546C
	// (set) Token: 0x06000994 RID: 2452 RVA: 0x00037274 File Offset: 0x00035474
	public bool FlipCarFail
	{
		get
		{
			return this._flipCarFail;
		}
		set
		{
			this._flipCarFail = value;
		}
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x00037280 File Offset: 0x00035480
	public bool HasPlayerWon()
	{
		return this._playerWon;
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x00037288 File Offset: 0x00035488
	public void ResetRace()
	{
		this._raceStarted = false;
		this._raceEnded = false;
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x00037298 File Offset: 0x00035498
	public void IncrementTotalGatesPassed()
	{
		if (this._raceTrackInfo == null || this._localPlayerController == null)
		{
			return;
		}
		this._localPlayerController.IncrementTotalHeistGatesPassed();
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"GATE WITH TIME: ",
			RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1],
			" --- PASSED AT TIME: ",
			this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1]
		}), new object[0]);
		if (this._localPlayerController.TotalHeistGatesPassed > this._raceTrackInfo._heistGateTimeList.Count - 1)
		{
			global::EB.Debug.Log("RACE ENDED", new object[0]);
			if (this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1] < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed - 1])
			{
				this._playerWon = true;
			}
			else
			{
				this._playerWon = false;
			}
			return;
		}
		this._localPlayerController.CurHeistGateTotalTime = this._raceTrackInfo._heistGateTimeList[this._localPlayerController.TotalHeistGatesPassed] - this._localPlayerController.HeistGateTimes[this._localPlayerController.TotalHeistGatesPassed - 1];
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x06000999 RID: 2457 RVA: 0x0003741C File Offset: 0x0003561C
	// (set) Token: 0x06000998 RID: 2456 RVA: 0x00037410 File Offset: 0x00035610
	public List<GateHeist> GateHeistList
	{
		get
		{
			return this._gateHeistList;
		}
		set
		{
			this._gateHeistList = value;
		}
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00037424 File Offset: 0x00035624
	public static void EnablePlayerEngine(bool enable)
	{
		GameObject playerCarGameObject = RaceManager.Instance.PlayerCarGameObject;
		RaceManager.EnableEngine(playerCarGameObject, enable);
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x00037444 File Offset: 0x00035644
	public static void EnableAIEngine(bool enable)
	{
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		RaceManager.EnableEngine(aiCarGameObject, enable);
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x00037464 File Offset: 0x00035664
	private static void EnableEngine(GameObject engineObject, bool enable)
	{
		if (engineObject != null)
		{
			CarEngine component = engineObject.GetComponent<CarEngine>();
			if (component != null)
			{
				component.ToggleEngineOn(enable);
			}
		}
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x00037498 File Offset: 0x00035698
	public string GetRaceManagerDebugString()
	{
		AiDragDriver component = this._aiCarGameObj.GetComponent<AiDragDriver>();
		AiDriftDriver component2 = this._aiCarGameObj.GetComponent<AiDriftDriver>();
		return string.Concat(new object[]
		{
			" \n AI DoubleNos Enabled:\t\t\t",
			this.EnableAiDoubleNOS,
			" \n DoubleNos Enabled:\t\t",
			this.EnableDoubleNOS,
			" \n Used DoubleNos: \t\t",
			this.UsedDoubleNOS,
			" \n Used SuperNos: \t\t",
			this.UsedSuperNOS,
			" \n Launch Difficulty:\t\t\t\t",
			this._aiLaunchController.Difficulty,
			" \n Shift Difficulty:\t\t\t\t",
			component.Difficulty,
			" \n Drift Difficulty:\t\t\t\t",
			component2.Difficulty
		});
	}

	// Token: 0x040008D7 RID: 2263
	private bool _playerWon;

	// Token: 0x040008D8 RID: 2264
	private PlayerController _aiPlayerController;

	// Token: 0x040008D9 RID: 2265
	private PlayerController _localPlayerController;

	// Token: 0x040008DA RID: 2266
	private GameObject _aiCarGameObj;

	// Token: 0x040008DB RID: 2267
	private GameObject _playerCarGameObj;

	// Token: 0x040008DC RID: 2268
	private CarEngine _aiCarEngine;

	// Token: 0x040008DD RID: 2269
	private CarEngine _localPlayerCarEngine;

	// Token: 0x040008DE RID: 2270
	private CarController _aiCarController;

	// Token: 0x040008DF RID: 2271
	private CarController _localCarController;

	// Token: 0x040008E0 RID: 2272
	private SequenceAction_HudManager _hudManager;

	// Token: 0x040008E1 RID: 2273
	private TrackGenerator _trackGenerator;

	// Token: 0x040008E2 RID: 2274
	private CarDB.Recipe _aiCarRecipe;

	// Token: 0x040008E3 RID: 2275
	private CarDB.Recipe _playerCarRecipe;

	// Token: 0x040008E4 RID: 2276
	private bool _raceStarted;

	// Token: 0x040008E5 RID: 2277
	private bool _raceEnded;

	// Token: 0x040008E6 RID: 2278
	private bool _flipCarFail;

	// Token: 0x040008E7 RID: 2279
	private RaceDB.RaceData _raceData;

	// Token: 0x040008E8 RID: 2280
	private SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x040008E9 RID: 2281
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x040008EA RID: 2282
	private LaunchController _localPlayerLaunchController;

	// Token: 0x040008EB RID: 2283
	private LaunchController _aiLaunchController;

	// Token: 0x040008EC RID: 2284
	private DriftCarController _localPlayerDriftCarController;

	// Token: 0x040008ED RID: 2285
	private DriftCarController _aiDriftCarController;

	// Token: 0x040008EE RID: 2286
	private string _aiName;

	// Token: 0x040008EF RID: 2287
	private SafeBool _enableDoubleNos;

	// Token: 0x040008F0 RID: 2288
	private SafeBool _enableAiDoubleNos;

	// Token: 0x040008F1 RID: 2289
	private SafeBool _usedDoubleNOS = false;

	// Token: 0x040008F2 RID: 2290
	private SafeBool _usedSuperNOS = false;

	// Token: 0x040008F3 RID: 2291
	private bool _isOnlineOpponent;
}
