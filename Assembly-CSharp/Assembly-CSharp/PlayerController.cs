using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200019A RID: 410
public class PlayerController : MonoBehaviour
{
	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00035154 File Offset: 0x00033354
	// (set) Token: 0x060008DA RID: 2266 RVA: 0x0003515C File Offset: 0x0003335C
	public PlayerController.START_QUALITY StartQuality
	{
		get
		{
			return this._startQuality;
		}
		set
		{
			this._startQuality = value;
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060008DB RID: 2267 RVA: 0x00035168 File Offset: 0x00033368
	// (set) Token: 0x060008DC RID: 2268 RVA: 0x00035170 File Offset: 0x00033370
	public PlayerController.GAME_MODE CurrentGameMode
	{
		get
		{
			return this._curGameMode;
		}
		set
		{
			this._curGameMode = value;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060008DD RID: 2269 RVA: 0x0003517C File Offset: 0x0003337C
	// (set) Token: 0x060008DE RID: 2270 RVA: 0x00035184 File Offset: 0x00033384
	public bool OnLastCorner
	{
		get
		{
			return this._onLastCorner;
		}
		set
		{
			this._onLastCorner = value;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060008DF RID: 2271 RVA: 0x00035190 File Offset: 0x00033390
	public float HalfCarLength
	{
		get
		{
			BoxCollider boxCollider = Util.GetObjectExactMatch(base.gameObject, "Collider").collider as BoxCollider;
			return boxCollider.size.z * boxCollider.transform.localScale.z * 0.5f;
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060008E0 RID: 2272 RVA: 0x000351E0 File Offset: 0x000333E0
	// (set) Token: 0x060008E1 RID: 2273 RVA: 0x000351E8 File Offset: 0x000333E8
	public bool StartedDriftMode
	{
		get
		{
			return this._startedDriftMode;
		}
		set
		{
			this._startedDriftMode = value;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x060008E2 RID: 2274 RVA: 0x000351F4 File Offset: 0x000333F4
	// (set) Token: 0x060008E3 RID: 2275 RVA: 0x000351FC File Offset: 0x000333FC
	public int CurrentLap
	{
		get
		{
			return this._currentLap;
		}
		set
		{
			this._currentLap = value;
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00035208 File Offset: 0x00033408
	// (set) Token: 0x060008E5 RID: 2277 RVA: 0x00035210 File Offset: 0x00033410
	public float CurrentDriftEntryPercent
	{
		get
		{
			return this._currentDriftEntryPercent;
		}
		set
		{
			this._currentDriftEntryPercent = value;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0003521C File Offset: 0x0003341C
	// (set) Token: 0x060008E7 RID: 2279 RVA: 0x00035224 File Offset: 0x00033424
	public GameObject DriftStartTrigger
	{
		get
		{
			return this._driftStartTrigger;
		}
		set
		{
			this._driftStartTrigger = value;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00035230 File Offset: 0x00033430
	// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00035238 File Offset: 0x00033438
	public float DriftStartDistance
	{
		get
		{
			return this._driftStartDistance;
		}
		set
		{
			this._driftStartDistance = value;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060008EA RID: 2282 RVA: 0x00035244 File Offset: 0x00033444
	// (set) Token: 0x060008EB RID: 2283 RVA: 0x0003524C File Offset: 0x0003344C
	public bool CompletedRaceSuccessfully
	{
		get
		{
			return this._completedRaceSuccessfully;
		}
		set
		{
			this._completedRaceSuccessfully = value;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060008EC RID: 2284 RVA: 0x00035258 File Offset: 0x00033458
	// (set) Token: 0x060008ED RID: 2285 RVA: 0x00035260 File Offset: 0x00033460
	public float DriftQuality
	{
		get
		{
			return this._driftQuality;
		}
		set
		{
			this._driftQuality = value;
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x060008EE RID: 2286 RVA: 0x0003526C File Offset: 0x0003346C
	// (set) Token: 0x060008EF RID: 2287 RVA: 0x00035274 File Offset: 0x00033474
	public float DriftTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion;
		}
		set
		{
			this._driftTimeSinceCompletion = value;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00035280 File Offset: 0x00033480
	// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00035288 File Offset: 0x00033488
	public float PreviousDriftTimeSinceCompletion
	{
		get
		{
			return this._previousDriftTimeSinceCompletion;
		}
		set
		{
			this._previousDriftTimeSinceCompletion = value;
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00035294 File Offset: 0x00033494
	// (set) Token: 0x060008F3 RID: 2291 RVA: 0x0003529C File Offset: 0x0003349C
	public float DriftValue
	{
		get
		{
			return this._driftValue;
		}
		set
		{
			this._driftValue = value;
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x060008F4 RID: 2292 RVA: 0x000352A8 File Offset: 0x000334A8
	// (set) Token: 0x060008F5 RID: 2293 RVA: 0x000352B0 File Offset: 0x000334B0
	public AnimationCurve DriftYawCurve
	{
		get
		{
			return this._driftYawCurve;
		}
		set
		{
			this._driftYawCurve = value;
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x060008F6 RID: 2294 RVA: 0x000352BC File Offset: 0x000334BC
	// (set) Token: 0x060008F7 RID: 2295 RVA: 0x000352C4 File Offset: 0x000334C4
	public AnimationCurve DriftWheelCurve
	{
		get
		{
			return this._driftWheelCurve;
		}
		set
		{
			this._driftWheelCurve = value;
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x060008F8 RID: 2296 RVA: 0x000352D0 File Offset: 0x000334D0
	// (set) Token: 0x060008F9 RID: 2297 RVA: 0x000352D8 File Offset: 0x000334D8
	public PlayerController.START_SHIFT_QUALITY StartShiftQuality
	{
		get
		{
			return this._startShiftQuality;
		}
		set
		{
			this._startShiftQuality = value;
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x060008FA RID: 2298 RVA: 0x000352E4 File Offset: 0x000334E4
	public bool IsAI
	{
		get
		{
			return this._isAI;
		}
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x000352EC File Offset: 0x000334EC
	public float AvgCornerSpeed()
	{
		float num = 0f;
		foreach (object obj in this.AverageDriftSpeeds)
		{
			float num2 = (float)obj;
			num += num2;
		}
		if (num <= 0f)
		{
			return 0f;
		}
		if (Options.UseImperial)
		{
			return num / (float)this.AverageDriftSpeeds.Count * 2.23694f;
		}
		return num / (float)this.AverageDriftSpeeds.Count * 3.6f;
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x060008FC RID: 2300 RVA: 0x000353A4 File Offset: 0x000335A4
	// (set) Token: 0x060008FD RID: 2301 RVA: 0x000353AC File Offset: 0x000335AC
	public ArrayList AverageDriftSpeeds
	{
		get
		{
			return this._averageDriftSpeeds;
		}
		set
		{
			this._averageDriftSpeeds = value;
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060008FE RID: 2302 RVA: 0x000353B8 File Offset: 0x000335B8
	// (set) Token: 0x060008FF RID: 2303 RVA: 0x000353C0 File Offset: 0x000335C0
	public TaxiCarController.COLLISION_TYPE CollisionType
	{
		get
		{
			return this._collisionType;
		}
		set
		{
			this._collisionType = value;
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000900 RID: 2304 RVA: 0x000353CC File Offset: 0x000335CC
	// (set) Token: 0x06000901 RID: 2305 RVA: 0x000353D4 File Offset: 0x000335D4
	public bool DriftThrottleInGreenZone
	{
		get
		{
			return this._driftThrottleInGreenZone;
		}
		set
		{
			this._driftThrottleInGreenZone = value;
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000902 RID: 2306 RVA: 0x000353E0 File Offset: 0x000335E0
	public List<float> HeistGateTimes
	{
		get
		{
			return this._playerHeistGateTimeList;
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000903 RID: 2307 RVA: 0x000353E8 File Offset: 0x000335E8
	// (set) Token: 0x06000904 RID: 2308 RVA: 0x000353F0 File Offset: 0x000335F0
	public int NumShiftPerfect
	{
		get
		{
			return this._numShiftPerfect;
		}
		set
		{
			this._numShiftPerfect = value;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000905 RID: 2309 RVA: 0x000353FC File Offset: 0x000335FC
	// (set) Token: 0x06000906 RID: 2310 RVA: 0x00035404 File Offset: 0x00033604
	public int NumShiftGreat
	{
		get
		{
			return this._numShiftGreat;
		}
		set
		{
			this._numShiftGreat = value;
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000907 RID: 2311 RVA: 0x00035410 File Offset: 0x00033610
	// (set) Token: 0x06000908 RID: 2312 RVA: 0x00035418 File Offset: 0x00033618
	public int NumDriftPerfect
	{
		get
		{
			return this._numDriftPerfect;
		}
		set
		{
			this._numDriftPerfect = value;
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000909 RID: 2313 RVA: 0x00035424 File Offset: 0x00033624
	// (set) Token: 0x0600090A RID: 2314 RVA: 0x0003542C File Offset: 0x0003362C
	public int NumDriftGreat
	{
		get
		{
			return this._numDriftGreat;
		}
		set
		{
			this._numDriftGreat = value;
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x0600090B RID: 2315 RVA: 0x00035438 File Offset: 0x00033638
	// (set) Token: 0x0600090C RID: 2316 RVA: 0x00035440 File Offset: 0x00033640
	public int NumShiftLate
	{
		get
		{
			return this._numShiftLate;
		}
		set
		{
			this._numShiftLate = value;
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x0600090D RID: 2317 RVA: 0x0003544C File Offset: 0x0003364C
	// (set) Token: 0x0600090E RID: 2318 RVA: 0x00035454 File Offset: 0x00033654
	public int NumShiftGood
	{
		get
		{
			return this._numShiftGood;
		}
		set
		{
			this._numShiftGood = value;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x0600090F RID: 2319 RVA: 0x00035460 File Offset: 0x00033660
	// (set) Token: 0x06000910 RID: 2320 RVA: 0x00035468 File Offset: 0x00033668
	public int NumShiftEarly
	{
		get
		{
			return this._numShiftEarly;
		}
		set
		{
			this._numShiftEarly = value;
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000911 RID: 2321 RVA: 0x00035474 File Offset: 0x00033674
	// (set) Token: 0x06000912 RID: 2322 RVA: 0x0003547C File Offset: 0x0003367C
	public int NumDriftMissed
	{
		get
		{
			return this._numDriftMissed;
		}
		set
		{
			this._numDriftMissed = value;
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000913 RID: 2323 RVA: 0x00035488 File Offset: 0x00033688
	// (set) Token: 0x06000914 RID: 2324 RVA: 0x00035490 File Offset: 0x00033690
	public int NumDriftGood
	{
		get
		{
			return this._numDriftGood;
		}
		set
		{
			this._numDriftGood = value;
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000915 RID: 2325 RVA: 0x0003549C File Offset: 0x0003369C
	// (set) Token: 0x06000916 RID: 2326 RVA: 0x000354A4 File Offset: 0x000336A4
	public int NumDriftEarly
	{
		get
		{
			return this._numDriftEarly;
		}
		set
		{
			this._numDriftEarly = value;
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000917 RID: 2327 RVA: 0x000354B0 File Offset: 0x000336B0
	// (set) Token: 0x06000918 RID: 2328 RVA: 0x000354B8 File Offset: 0x000336B8
	public int NumDriftBoost
	{
		get
		{
			return this._numDriftBoost;
		}
		set
		{
			this._numDriftBoost = value;
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000919 RID: 2329 RVA: 0x000354C4 File Offset: 0x000336C4
	// (set) Token: 0x0600091A RID: 2330 RVA: 0x000354CC File Offset: 0x000336CC
	public int NosGear
	{
		get
		{
			return this._nosGear;
		}
		set
		{
			this._nosGear = value;
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x0600091B RID: 2331 RVA: 0x000354D8 File Offset: 0x000336D8
	// (set) Token: 0x0600091C RID: 2332 RVA: 0x000354E0 File Offset: 0x000336E0
	public int DoubleNosGear
	{
		get
		{
			return this._doubleNosGear;
		}
		set
		{
			this._doubleNosGear = value;
		}
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x000354EC File Offset: 0x000336EC
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this.TimeAtDistance = new Dictionary<float, float>();
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x00035558 File Offset: 0x00033758
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (this._raceState == PlayerController.RACE_STATE.STARTED && this._carEngine.EngineOn)
		{
			this._totalRaceTime += global::UnityEngine.Time.deltaTime;
		}
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.AverageDriftSpeeds.Add(this._carEngine.Speed);
		}
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.UpdateTimeAtDistance();
		}
		this.SetInitialYawAmountIfNeeded();
		this.CheckSixtyTime();
		this.CheckOneHundredTime();
		this.CheckTopSpeed();
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x00035600 File Offset: 0x00033800
	private void UpdateTimeAtDistance()
	{
		if (this.TimeAtDistance.Count > 0)
		{
			if (this.IsAI)
			{
				if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI > this.LastDistanceMeasured + 0.02f)
				{
					this.LastDistanceMeasured += 0.02f;
					this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
				}
			}
			else if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLength > this.LastDistanceMeasured + 0.02f)
			{
				this.LastDistanceMeasured += 0.02f;
				this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
			}
		}
		else
		{
			this.LastDistanceMeasured = 0f;
			this.TimeAtDistance.Add(this.LastDistanceMeasured, 0f);
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x00035700 File Offset: 0x00033900
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x00035708 File Offset: 0x00033908
	public ArrayList DriftBonuses
	{
		get
		{
			return this._driftBonuses;
		}
		set
		{
			this._driftBonuses = value;
		}
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x00035714 File Offset: 0x00033914
	private void SetInitialYawAmountIfNeeded()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.ENTERING_DRIFT_ZONE)
		{
			this._initialYawAmount = this._carEngine.YawExaggerationAmount;
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000923 RID: 2339 RVA: 0x00035734 File Offset: 0x00033934
	// (set) Token: 0x06000924 RID: 2340 RVA: 0x0003573C File Offset: 0x0003393C
	public float ZeroToSixtyTimeMPH
	{
		get
		{
			return this._zeroToSixtyTimeMPH;
		}
		set
		{
			this._zeroToSixtyTimeMPH = value;
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000925 RID: 2341 RVA: 0x00035748 File Offset: 0x00033948
	// (set) Token: 0x06000926 RID: 2342 RVA: 0x00035750 File Offset: 0x00033950
	public float ZeroToOneHundredTimeKMH
	{
		get
		{
			return this._zeroToOneHundredTimeKMH;
		}
		set
		{
			this._zeroToOneHundredTimeKMH = value;
		}
	}

	// Token: 0x06000927 RID: 2343 RVA: 0x0003575C File Offset: 0x0003395C
	public void CheckSixtyTime()
	{
		if (this.ZeroToSixtyTimeMPH == 0f && this._carEngine.Speed > 26.8223572f)
		{
			this.ZeroToSixtyTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneHundredTimeKMH == 0f && this._carEngine.Speed > 27.7777786f)
		{
			this.ZeroToOneHundredTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000928 RID: 2344 RVA: 0x000357CC File Offset: 0x000339CC
	// (set) Token: 0x06000929 RID: 2345 RVA: 0x000357D4 File Offset: 0x000339D4
	public float ZeroToOneHundredTimeMPH
	{
		get
		{
			return this._zeroToOneHundredTimeMPH;
		}
		set
		{
			this._zeroToOneHundredTimeMPH = value;
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600092A RID: 2346 RVA: 0x000357E0 File Offset: 0x000339E0
	// (set) Token: 0x0600092B RID: 2347 RVA: 0x000357E8 File Offset: 0x000339E8
	public float ZeroToOneSixtyTimeKMH
	{
		get
		{
			return this._zeroToOneSixtyTimeKMH;
		}
		set
		{
			this._zeroToOneSixtyTimeKMH = value;
		}
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x000357F4 File Offset: 0x000339F4
	public void CheckOneHundredTime()
	{
		if (this.ZeroToOneHundredTimeMPH == 0f && this._carEngine.Speed > 44.7039261f)
		{
			this.ZeroToOneHundredTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneSixtyTimeKMH == 0f && this._carEngine.Speed > 44.4444466f)
		{
			this.ZeroToOneSixtyTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x0600092D RID: 2349 RVA: 0x00035864 File Offset: 0x00033A64
	// (set) Token: 0x0600092E RID: 2350 RVA: 0x0003586C File Offset: 0x00033A6C
	public float FinishTime
	{
		get
		{
			return this._finishTime;
		}
		set
		{
			this._finishTime = value;
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x0600092F RID: 2351 RVA: 0x00035878 File Offset: 0x00033A78
	public float NosTime
	{
		get
		{
			return this._nosTime;
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000930 RID: 2352 RVA: 0x00035880 File Offset: 0x00033A80
	public float DoubleNosTime
	{
		get
		{
			return this._doubleNosTime;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000931 RID: 2353 RVA: 0x00035888 File Offset: 0x00033A88
	public float NosDuration
	{
		get
		{
			return this._nosDuration;
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x06000932 RID: 2354 RVA: 0x00035890 File Offset: 0x00033A90
	public float Speed
	{
		get
		{
			return (!Options.UseImperial) ? (this._carEngine.Speed * 3.6f) : (this._carEngine.Speed * 2.23694f);
		}
	}

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000933 RID: 2355 RVA: 0x000358D0 File Offset: 0x00033AD0
	public float CurrentSpeedInMilesPerHour
	{
		get
		{
			return this._carEngine.Speed * 2.23694f;
		}
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000934 RID: 2356 RVA: 0x000358E4 File Offset: 0x00033AE4
	public float CurrentSpeedInKilometersPerHour
	{
		get
		{
			return this._carEngine.Speed * 3.6f;
		}
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x000358F8 File Offset: 0x00033AF8
	public void CheckTopSpeed()
	{
		if (this._carEngine.Speed > this._topSpeed)
		{
			this._topSpeed = this._carEngine.Speed;
		}
	}

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000936 RID: 2358 RVA: 0x00035924 File Offset: 0x00033B24
	// (set) Token: 0x06000937 RID: 2359 RVA: 0x0003592C File Offset: 0x00033B2C
	public float[] LapTimes
	{
		get
		{
			return this._lapTimes;
		}
		set
		{
			this._lapTimes = value;
		}
	}

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000938 RID: 2360 RVA: 0x00035938 File Offset: 0x00033B38
	public float TopSpeedInMetersPerSecond
	{
		get
		{
			return this._topSpeed;
		}
	}

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000939 RID: 2361 RVA: 0x00035940 File Offset: 0x00033B40
	public float TopSpeedInMilesPerHour
	{
		get
		{
			return this._topSpeed * 2.23694f;
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x0600093A RID: 2362 RVA: 0x00035950 File Offset: 0x00033B50
	public float TopSpeedInUserSettingScale
	{
		get
		{
			return (!Options.UseImperial) ? (this._topSpeed * 3.6f) : (this._topSpeed * 2.23694f);
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x0600093C RID: 2364 RVA: 0x00035988 File Offset: 0x00033B88
	// (set) Token: 0x0600093B RID: 2363 RVA: 0x0003597C File Offset: 0x00033B7C
	public PlayerController.RACE_STATE RaceState
	{
		get
		{
			return this._raceState;
		}
		set
		{
			this._raceState = value;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x0600093E RID: 2366 RVA: 0x0003599C File Offset: 0x00033B9C
	// (set) Token: 0x0600093D RID: 2365 RVA: 0x00035990 File Offset: 0x00033B90
	public float CurHeistGateTotalTime
	{
		get
		{
			return this._curHeistGateTotalTime;
		}
		set
		{
			this._curHeistGateTotalTime = value;
		}
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x0600093F RID: 2367 RVA: 0x000359A4 File Offset: 0x00033BA4
	public float CurPlayerHeistGateTime
	{
		get
		{
			if (this._totalHeistGatesPassed == 0)
			{
				return this.TotalRaceTime;
			}
			return this.TotalRaceTime - this._playerHeistGateTimeList[this._totalHeistGatesPassed - 1];
		}
	}

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06000941 RID: 2369 RVA: 0x000359EC File Offset: 0x00033BEC
	// (set) Token: 0x06000940 RID: 2368 RVA: 0x000359E0 File Offset: 0x00033BE0
	public bool DriftBtnPressed
	{
		get
		{
			return this._driftBtnPressed;
		}
		set
		{
			this._driftBtnPressed = value;
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x00035A14 File Offset: 0x00033C14
	// (set) Token: 0x06000942 RID: 2370 RVA: 0x000359F4 File Offset: 0x00033BF4
	public PlayerController.DRIFT_STATE DriftState
	{
		get
		{
			return this._driftState;
		}
		set
		{
			this._driftState = value;
			this._carEngine.AllowRevLimiter(this._driftState != PlayerController.DRIFT_STATE.DRIFTING);
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x06000945 RID: 2373 RVA: 0x00035A28 File Offset: 0x00033C28
	// (set) Token: 0x06000944 RID: 2372 RVA: 0x00035A1C File Offset: 0x00033C1C
	public PlayerController.SWERVE_TYPE CurrentSwerveType
	{
		get
		{
			return this._curSwerveType;
		}
		set
		{
			this._curSwerveType = value;
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x06000946 RID: 2374 RVA: 0x00035A30 File Offset: 0x00033C30
	public int TotalHeistGatesPassed
	{
		get
		{
			return this._totalHeistGatesPassed;
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000948 RID: 2376 RVA: 0x00035A44 File Offset: 0x00033C44
	// (set) Token: 0x06000947 RID: 2375 RVA: 0x00035A38 File Offset: 0x00033C38
	public PlayerController.DRIFT_TYPE PressedDriftType
	{
		get
		{
			return this._pressedDriftType;
		}
		set
		{
			this._pressedDriftType = value;
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x0600094A RID: 2378 RVA: 0x00035A58 File Offset: 0x00033C58
	// (set) Token: 0x06000949 RID: 2377 RVA: 0x00035A4C File Offset: 0x00033C4C
	public PlayerController.TURN_TYPE TurnType
	{
		get
		{
			return this._curTurnType;
		}
		set
		{
			this._curTurnType = value;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x0600094B RID: 2379 RVA: 0x00035A60 File Offset: 0x00033C60
	public float PressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(this.PressedDriftType);
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x0600094C RID: 2380 RVA: 0x00035A70 File Offset: 0x00033C70
	public float PerfectDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.PERFECT);
		}
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x0600094D RID: 2381 RVA: 0x00035A7C File Offset: 0x00033C7C
	public float NoBtnPressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS);
		}
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x0600094F RID: 2383 RVA: 0x00035A94 File Offset: 0x00033C94
	// (set) Token: 0x0600094E RID: 2382 RVA: 0x00035A88 File Offset: 0x00033C88
	public float TotalRaceTime
	{
		get
		{
			return this._totalRaceTime;
		}
		set
		{
			this._totalRaceTime = value;
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000951 RID: 2385 RVA: 0x00035AC4 File Offset: 0x00033CC4
	// (set) Token: 0x06000950 RID: 2384 RVA: 0x00035A9C File Offset: 0x00033C9C
	public bool NosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			if (this._carEngine.CarNOS.CanUseSuperNOS())
			{
				this._superNOSUsed = value;
			}
			this._nosUsed = value;
		}
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000953 RID: 2387 RVA: 0x00035AD8 File Offset: 0x00033CD8
	// (set) Token: 0x06000952 RID: 2386 RVA: 0x00035ACC File Offset: 0x00033CCC
	public bool DoubleNosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			this._doubleNosUsed = value;
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000954 RID: 2388 RVA: 0x00035AE0 File Offset: 0x00033CE0
	public bool SuperNosUsed
	{
		get
		{
			return this._superNOSUsed;
		}
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00035AE8 File Offset: 0x00033CE8
	public void SetFinishTime()
	{
		this._finishTime = this._totalRaceTime;
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._completedRaceSuccessfully = true;
		}
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x00035BE0 File Offset: 0x00033DE0
	public void SetNosTime()
	{
		this._nosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x00035C10 File Offset: 0x00033E10
	public void SetDoubleNosTime()
	{
		this._doubleNosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x00035C40 File Offset: 0x00033E40
	public void Turn()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			switch (this._curTurnType)
			{
			case PlayerController.TURN_TYPE.R90:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.L90:
				this._carEngine.TurnLeft(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.R180:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_180);
				this.DriftBtnPressed = false;
				break;
			}
			if (!this._isAI)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftStart", typeof(SequenceEvent_GameEvent));
			}
			this.SetDriftStart(this._curTurnType);
		}
		else if (!this._isAI)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "DriftExit", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00035D20 File Offset: 0x00033F20
	private void SetDriftStart(PlayerController.TURN_TYPE theTurn)
	{
		this._driftStartTime = global::UnityEngine.Time.time;
		this._lastTurnType = theTurn;
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x0600095B RID: 2395 RVA: 0x00035D70 File Offset: 0x00033F70
	// (set) Token: 0x0600095A RID: 2394 RVA: 0x00035D34 File Offset: 0x00033F34
	public int TotalHeistGates
	{
		get
		{
			return this._playerHeistGateTimeList.Count;
		}
		set
		{
			this._playerHeistGateTimeList = new List<float>();
			for (int i = 0; i < value; i++)
			{
				this._playerHeistGateTimeList.Add(0f);
			}
		}
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x00035D80 File Offset: 0x00033F80
	public void IncrementTotalHeistGatesPassed()
	{
		this._playerHeistGateTimeList[this._totalHeistGatesPassed] = this._totalRaceTime;
		this._totalHeistGatesPassed++;
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x0600095D RID: 2397 RVA: 0x00035DA8 File Offset: 0x00033FA8
	public bool BrakeVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x0600095E RID: 2398 RVA: 0x00035DBC File Offset: 0x00033FBC
	public bool GasPedalForDriftVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x00035DD0 File Offset: 0x00033FD0
	public float GetDriftMissCornerPercentToBrake()
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DriftMissCornerPercentToBrake180;
		}
		return Tuning.Instance.DriftMissCornerPercentToBrake;
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x00035DF4 File Offset: 0x00033FF4
	public float GetDriftMultiplier(PlayerController.DRIFT_TYPE driftType)
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DRIFT_180_MULTIPLIER[(int)driftType];
		}
		return Tuning.Instance.DRIFT_90_MULTIPLIER[(int)driftType];
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x00035E1C File Offset: 0x0003401C
	public static float GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.START_SHIFT_TIME_CONSTANTS[(int)startShiftQuality];
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x00035E2C File Offset: 0x0003402C
	public static float GetTotalSkiddingTime(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.TOTAL_SKIDDING_TIME[(int)startShiftQuality];
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000963 RID: 2403 RVA: 0x00035E3C File Offset: 0x0003403C
	public float DriftTotalTurnProgress
	{
		get
		{
			if (this._carEngine == null)
			{
				return 0f;
			}
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return 100f * (this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle);
		}
	}

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000964 RID: 2404 RVA: 0x00035EB8 File Offset: 0x000340B8
	public float DriftDeltaTurnProgress
	{
		get
		{
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return Mathf.Abs(100f * (this._carEngine.CarAngle - this._carEngine.PrevCarAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle));
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000965 RID: 2405 RVA: 0x00035F24 File Offset: 0x00034124
	public float DriftDeltaTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion - this._previousDriftTimeSinceCompletion;
		}
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x00035F40 File Offset: 0x00034140
	public void ResetDriftValues()
	{
		this._driftQuality = 0f;
		this._driftTimeSinceCompletion = 0f;
		this._previousDriftTimeSinceCompletion = 0f;
	}

	// Token: 0x04000867 RID: 2151
	private const float METER_PER_SEC_TO_MPH = 2.23694f;

	// Token: 0x04000868 RID: 2152
	private const float METER_PER_SEC_TO_KMH = 3.6f;

	// Token: 0x04000869 RID: 2153
	public int _driftLight;

	// Token: 0x0400086A RID: 2154
	public bool _updateDriftLights = true;

	// Token: 0x0400086B RID: 2155
	public float _timeSinceDriftCorrectionCompletion;

	// Token: 0x0400086C RID: 2156
	[NonSerialized]
	public float SpeedTrapTopSpeed;

	// Token: 0x0400086D RID: 2157
	[NonSerialized]
	public float SpeedTrapTopSpeedMph;

	// Token: 0x0400086E RID: 2158
	[NonSerialized]
	public float SpeedTrapTopSpeedKph;

	// Token: 0x0400086F RID: 2159
	public Dictionary<float, float> TimeAtDistance;

	// Token: 0x04000870 RID: 2160
	public float LastDistanceMeasured;

	// Token: 0x04000871 RID: 2161
	private PlayerController.DRIFT_STATE _driftState;

	// Token: 0x04000872 RID: 2162
	private PlayerController.DRIFT_TYPE _pressedDriftType;

	// Token: 0x04000873 RID: 2163
	private PlayerController.RACE_STATE _raceState;

	// Token: 0x04000874 RID: 2164
	private CarEngine _carEngine;

	// Token: 0x04000875 RID: 2165
	private CarController _carController;

	// Token: 0x04000876 RID: 2166
	private PlayerController.TURN_TYPE _curTurnType;

	// Token: 0x04000877 RID: 2167
	private PlayerController.SWERVE_TYPE _curSwerveType;

	// Token: 0x04000878 RID: 2168
	private PlayerController.GAME_MODE _curGameMode;

	// Token: 0x04000879 RID: 2169
	private bool _completedRaceSuccessfully;

	// Token: 0x0400087A RID: 2170
	private bool _onLastCorner;

	// Token: 0x0400087B RID: 2171
	private float _initialYawAmount;

	// Token: 0x0400087C RID: 2172
	private PlayerController.START_QUALITY _startQuality;

	// Token: 0x0400087D RID: 2173
	private float _driftStartTime;

	// Token: 0x0400087E RID: 2174
	private float _driftEndTime;

	// Token: 0x0400087F RID: 2175
	private PlayerController.TURN_TYPE _lastTurnType;

	// Token: 0x04000880 RID: 2176
	private int _numShiftPerfect;

	// Token: 0x04000881 RID: 2177
	private int _numShiftGreat;

	// Token: 0x04000882 RID: 2178
	private int _numDriftPerfect;

	// Token: 0x04000883 RID: 2179
	private int _numDriftGreat;

	// Token: 0x04000884 RID: 2180
	private int _numShiftLate;

	// Token: 0x04000885 RID: 2181
	private int _numShiftGood;

	// Token: 0x04000886 RID: 2182
	private int _numShiftEarly;

	// Token: 0x04000887 RID: 2183
	private int _numDriftMissed;

	// Token: 0x04000888 RID: 2184
	private int _numDriftGood;

	// Token: 0x04000889 RID: 2185
	private int _numDriftEarly;

	// Token: 0x0400088A RID: 2186
	private int _numDriftBoost;

	// Token: 0x0400088B RID: 2187
	private int _nosGear = -1;

	// Token: 0x0400088C RID: 2188
	private int _doubleNosGear = -1;

	// Token: 0x0400088D RID: 2189
	private float _nosTime = -1f;

	// Token: 0x0400088E RID: 2190
	private float _doubleNosTime = -1f;

	// Token: 0x0400088F RID: 2191
	private float _nosDuration;

	// Token: 0x04000890 RID: 2192
	private float _zeroToSixtyTimeMPH;

	// Token: 0x04000891 RID: 2193
	private float _zeroToOneHundredTimeMPH;

	// Token: 0x04000892 RID: 2194
	private float _zeroToOneHundredTimeKMH;

	// Token: 0x04000893 RID: 2195
	private float _zeroToOneSixtyTimeKMH;

	// Token: 0x04000894 RID: 2196
	private float _finishTime;

	// Token: 0x04000895 RID: 2197
	private float _topSpeed;

	// Token: 0x04000896 RID: 2198
	private float[] _lapTimes;

	// Token: 0x04000897 RID: 2199
	private ArrayList _driftBonuses = new ArrayList();

	// Token: 0x04000898 RID: 2200
	private ArrayList _averageDriftSpeeds = new ArrayList();

	// Token: 0x04000899 RID: 2201
	private TaxiCarController.COLLISION_TYPE _collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;

	// Token: 0x0400089A RID: 2202
	private int _totalHeistGatesPassed;

	// Token: 0x0400089B RID: 2203
	private float _curHeistGateTotalTime;

	// Token: 0x0400089C RID: 2204
	private List<float> _playerHeistGateTimeList = new List<float>();

	// Token: 0x0400089D RID: 2205
	private float _totalRaceTime;

	// Token: 0x0400089E RID: 2206
	private bool _driftBtnPressed;

	// Token: 0x0400089F RID: 2207
	private bool _driftThrottleInGreenZone;

	// Token: 0x040008A0 RID: 2208
	private float _currentDriftEntryPercent;

	// Token: 0x040008A1 RID: 2209
	private GameObject _driftStartTrigger;

	// Token: 0x040008A2 RID: 2210
	private float _driftStartDistance;

	// Token: 0x040008A3 RID: 2211
	private AnimationCurve _driftYawCurve;

	// Token: 0x040008A4 RID: 2212
	private AnimationCurve _driftWheelCurve;

	// Token: 0x040008A5 RID: 2213
	private float _driftValue;

	// Token: 0x040008A6 RID: 2214
	private float _driftQuality;

	// Token: 0x040008A7 RID: 2215
	private float _driftTimeSinceCompletion;

	// Token: 0x040008A8 RID: 2216
	private float _previousDriftTimeSinceCompletion;

	// Token: 0x040008A9 RID: 2217
	private bool _startedDriftMode;

	// Token: 0x040008AA RID: 2218
	private int _currentLap;

	// Token: 0x040008AB RID: 2219
	private bool _nosUsed;

	// Token: 0x040008AC RID: 2220
	private bool _doubleNosUsed;

	// Token: 0x040008AD RID: 2221
	private bool _superNOSUsed;

	// Token: 0x040008AE RID: 2222
	private bool _isAI;

	// Token: 0x040008AF RID: 2223
	private PlayerController.START_SHIFT_QUALITY _startShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;

	// Token: 0x0200019B RID: 411
	public enum RACE_STATE
	{
		// Token: 0x040008B1 RID: 2225
		NOT_STARTED,
		// Token: 0x040008B2 RID: 2226
		STARTED,
		// Token: 0x040008B3 RID: 2227
		FINISHED
	}

	// Token: 0x0200019C RID: 412
	public enum GAME_MODE
	{
		// Token: 0x040008B5 RID: 2229
		SHIFTING,
		// Token: 0x040008B6 RID: 2230
		DRIFTING
	}

	// Token: 0x0200019D RID: 413
	public enum DRIFT_STATE
	{
		// Token: 0x040008B8 RID: 2232
		NONE,
		// Token: 0x040008B9 RID: 2233
		ENTERING_DRIFT_ZONE,
		// Token: 0x040008BA RID: 2234
		ENTERING_HIGHLIGHTED_ZONE,
		// Token: 0x040008BB RID: 2235
		EXITING_HIGHLIGHTED_ZONE,
		// Token: 0x040008BC RID: 2236
		DRIFTING
	}

	// Token: 0x0200019E RID: 414
	public enum DRIFT_TYPE
	{
		// Token: 0x040008BE RID: 2238
		POOR,
		// Token: 0x040008BF RID: 2239
		GOOD,
		// Token: 0x040008C0 RID: 2240
		GREAT,
		// Token: 0x040008C1 RID: 2241
		PERFECT,
		// Token: 0x040008C2 RID: 2242
		MISS,
		// Token: 0x040008C3 RID: 2243
		NO_BUTTON_PRESS,
		// Token: 0x040008C4 RID: 2244
		NONE
	}

	// Token: 0x0200019F RID: 415
	public enum TURN_TYPE
	{
		// Token: 0x040008C6 RID: 2246
		R90,
		// Token: 0x040008C7 RID: 2247
		L90,
		// Token: 0x040008C8 RID: 2248
		R180
	}

	// Token: 0x020001A0 RID: 416
	public enum SWERVE_TYPE
	{
		// Token: 0x040008CA RID: 2250
		NONE,
		// Token: 0x040008CB RID: 2251
		LEFT,
		// Token: 0x040008CC RID: 2252
		RIGHT
	}

	// Token: 0x020001A1 RID: 417
	public enum START_SHIFT_QUALITY
	{
		// Token: 0x040008CE RID: 2254
		EARLY,
		// Token: 0x040008CF RID: 2255
		GOOD,
		// Token: 0x040008D0 RID: 2256
		GREAT,
		// Token: 0x040008D1 RID: 2257
		PERFECT,
		// Token: 0x040008D2 RID: 2258
		LATE
	}

	// Token: 0x020001A2 RID: 418
	public enum START_QUALITY
	{
		// Token: 0x040008D4 RID: 2260
		POOR,
		// Token: 0x040008D5 RID: 2261
		GREAT,
		// Token: 0x040008D6 RID: 2262
		PERFECT
	}
}
