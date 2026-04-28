using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200017B RID: 379
public class RaceWarsManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060007DD RID: 2013 RVA: 0x0002DBB4 File Offset: 0x0002BDB4
	// (set) Token: 0x060007DE RID: 2014 RVA: 0x0002DBBC File Offset: 0x0002BDBC
	public static RaceWarsManager Instance { get; private set; }

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060007DF RID: 2015 RVA: 0x0002DBC4 File Offset: 0x0002BDC4
	public float EliteCarMulti
	{
		get
		{
			return this._eliteCarMulti;
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0002DBD4 File Offset: 0x0002BDD4
	// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
	public bool CompletedFTE
	{
		get
		{
			return this._RaceWarsFTE;
		}
		set
		{
			this._RaceWarsFTE = value;
			this.Save();
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0002DBFC File Offset: 0x0002BDFC
	// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0002DC0C File Offset: 0x0002BE0C
	public bool RuningLastTutorial
	{
		get
		{
			return this._RuningLastTutorial;
		}
		set
		{
			this._RuningLastTutorial = value;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0002DC1C File Offset: 0x0002BE1C
	public bool Reporting
	{
		get
		{
			return this._reporting;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0002DC24 File Offset: 0x0002BE24
	public bool ErrorReporting
	{
		get
		{
			return this._errorReporting;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0002DC2C File Offset: 0x0002BE2C
	// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0002DC34 File Offset: 0x0002BE34
	public RaceWarsManager.RaceWarsOpponent CurrentOpponent
	{
		get
		{
			return this._raceWarsOpponent;
		}
		set
		{
			this._raceWarsOpponent = value;
			RaceManager.Instance.AiCarRecipe = this._raceWarsOpponent.carRecord.recipe;
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0002DC58 File Offset: 0x0002BE58
	public List<CarManager.CarRecord> Opponents
	{
		get
		{
			return this._opponentRecords;
		}
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x0002DC60 File Offset: 0x0002BE60
	private void Awake()
	{
		RaceWarsManager.Instance = this;
		this._challengeInfo = new RaceWarsManager.ChallengeInfo(Tuning.Instance.RaceWarsOpponentsPerChallenge, Profile.Instance.Recipe.CarClass);
		global::EB.Debug.Log(this._challengeInfo.carClass, new object[0]);
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x0002DCC4 File Offset: 0x0002BEC4
	private void Start()
	{
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			this._cachedFoundRecords[car_CLASS] = new List<CarManager.CarRecord>();
		}
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"Displayed Time = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			"  Challenge class = ",
			this.RWChallengeInfo.carClass
		}), new object[0]);
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0002DD94 File Offset: 0x0002BF94
	public void Initialize()
	{
		global::EB.Debug.Log("Initializing", new object[0]);
		this.RaceWars();
		this.MyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::EB.Debug.Log("raceStarted", new object[0]);
			this.ReportReset();
		}
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0002DE20 File Offset: 0x0002C020
	public void Refresh()
	{
		this.RefreshRaceWars();
		this.RefreshMyRaceWarsInfo();
		this.SetupPlayerAttributes();
		CarManager.Instance.UpdateEliteTuningData();
		if (this.RaceWarsOn && (this._challengeInfo.raceStarted || this._raceWarsPlayerInfo.currentStreak >= Tuning.Instance.RaceWarsStreakCap))
		{
			global::EB.Debug.Log("raceStarted", new object[0]);
			this.ReportReset();
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0002DE9C File Offset: 0x0002C09C
	private void RaceWars()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("racewars", this._hub.LoginManager.LoginData, null);
		this.BuildRaceWarsData(hashtable);
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0002DED4 File Offset: 0x0002C0D4
	private void RefreshRaceWars()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/latest");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildRaceWarsData(response.hashtable);
			}
		}));
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0002DF1C File Offset: 0x0002C11C
	private void BuildRaceWarsData(Hashtable racewars)
	{
		if (racewars == null)
		{
			return;
		}
		this._eventId = Dot.String("id", racewars, string.Empty);
		this._eventName = Dot.String("name", racewars, string.Empty);
		this._ended = Dot.Bool("ended", racewars, true);
		this._eventStartTime = Dot.Integer("starts", racewars, 0);
		this._eventEndTime = Dot.Integer("ends", racewars, 0);
		this._streakMStonesInfo = Dot.Array("streak_milestones", racewars, new ArrayList());
		this._pointMStonesInfo = Dot.Array("point_milestones", racewars, new ArrayList());
		this._eliteCarMulti = Dot.Single("eliteCarMulti", racewars, 0f);
		RaceWarsManager.CompareMilestones compareMilestones = new RaceWarsManager.CompareMilestones("streak");
		this._streakMStonesInfo.Sort(compareMilestones);
		compareMilestones = new RaceWarsManager.CompareMilestones("point");
		this._pointMStonesInfo.Sort(compareMilestones);
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0002E018 File Offset: 0x0002C218
	private void MyRaceWarsInfo()
	{
		Hashtable hashtable = new Hashtable();
		hashtable = Dot.Object("myRacewarInfo", this._hub.LoginManager.LoginData, null);
		this.BuildMyRaceWarsInfo(hashtable);
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x0002E050 File Offset: 0x0002C250
	private void RefreshMyRaceWarsInfo()
	{
		Request request = this._hub.ApiEndPoint.Get("/racewars/myInfo");
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.BuildMyRaceWarsInfo(response.hashtable);
			}
		}));
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x0002E098 File Offset: 0x0002C298
	private void BuildMyRaceWarsInfo(Hashtable myRaceWarsInfo)
	{
		if (myRaceWarsInfo == null)
		{
			return;
		}
		int num = Dot.Integer("bestStreak", myRaceWarsInfo, 0);
		int num2 = Dot.Integer("currentStreak", myRaceWarsInfo, 0);
		int num3 = Dot.Integer("score", myRaceWarsInfo, 0);
		int num4 = Dot.Integer("rank", myRaceWarsInfo, 0);
		Hashtable hashtable = Dot.Object("nextpm", myRaceWarsInfo, new Hashtable());
		int num5 = Dot.Integer("point", hashtable, 0);
		ArrayList arrayList = Dot.Array("items", hashtable, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num6 = Dot.Integer("q", obj, 0);
			int num7 = Dot.Integer("t", obj, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Point reward ", text, " x ", num6, "; Type = ", num7 }), new object[0]);
			list.Add(new RaceWarsManager.MileStoneReward(text, num6, num7));
		}
		Hashtable hashtable2 = Dot.Object("nextsm", myRaceWarsInfo, new Hashtable());
		int num8 = Dot.Integer("streak", hashtable2, 0);
		ArrayList arrayList2 = Dot.Array("items", hashtable2, new ArrayList());
		List<RaceWarsManager.MileStoneReward> list2 = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj2 in arrayList2)
		{
			string text2 = Dot.String("n", obj2, string.Empty);
			int num9 = Dot.Integer("q", obj2, 0);
			int num10 = Dot.Integer("t", obj2, 0);
			global::EB.Debug.Log(string.Concat(new object[] { "Streak reward ", text2, " x ", num9, "; Type = ", num10 }), new object[0]);
			list2.Add(new RaceWarsManager.MileStoneReward(text2, num9, num10));
		}
		this._raceWarsPlayerInfo = new RaceWarsManager.RaceWarsPlayerInfo(num, num2, num3, num5, num8, list, list2, num4);
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x0002E334 File Offset: 0x0002C534
	private void SetupPlayerAttributes()
	{
		this._playerAttributes = new Hashtable();
		this._playerAttributes["level"] = Profile.Instance.Level;
		this._playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		this._playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		this._playerAttributes["totalXp"] = Profile.Instance.XP;
		this._playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		this._playerAttributes["carTID"] = Profile.Instance.Recipe.TournamentID;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x0002E410 File Offset: 0x0002C610
	public void ReportResult(bool won)
	{
		this.SetupPlayerAttributes();
		this._reporting = true;
		this._errorReporting = false;
		this._challengeInfo.eventPointReward = ((!won) ? 0 : this._challengeInfo.eventPointReward);
		if (!this._playerAttributes.ContainsKey("recipe"))
		{
			this._playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = this._hub.ApiEndPoint.Post("/racewars/report");
		request.AddData("api", RaceWarsManager.ApiVersion);
		request.AddData("id", this._eventId);
		request.AddData("win", won);
		request.AddData("player", this._playerAttributes);
		request.AddData("opponent", this.CurrentOpponent.OpponentAttributes);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				this._raceWarsPlayerInfo.eventPoints = Dot.Integer("s", hashtable, 0);
				this._raceWarsPlayerInfo.rank = Dot.Integer("r", hashtable, 0);
				this.UpdateMileStones();
				global::EB.Debug.Log("My next streak mStone is " + this._raceWarsPlayerInfo.nextStkMStone, new object[0]);
				global::EB.Debug.Log("My Streak is " + this._raceWarsPlayerInfo.currentStreak, new object[0]);
				global::EB.Debug.Log("My rank is " + this._raceWarsPlayerInfo.rank, new object[0]);
				global::EB.Debug.Log("I have " + this._raceWarsPlayerInfo.eventPoints + " points", new object[0]);
				global::EB.Debug.Log("My next point mStone is " + this._raceWarsPlayerInfo.nextPtsMStone, new object[0]);
				if (won)
				{
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
					global::EB.Debug.Log("Got a server response - ReportWin " + response.sucessful, new object[0]);
					if (this._raceWarsPlayerInfo.currentStreak % 3 == 0)
					{
						this.RWChallengeInfo.ResetChallenge();
					}
					else
					{
						this.RWChallengeInfo.SetRaceCompleted();
					}
				}
				else
				{
					this.RWChallengeInfo.ResetChallenge();
					this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.LOST;
					global::EB.Debug.Log("Got a server response - ReportLoss " + response.sucessful, new object[0]);
				}
				this.UpdateMileStones();
				this.Save();
			}
			else
			{
				this._errorReporting = true;
				global::EB.Debug.Log("Error No response on Reporting Race Wars result", new object[0]);
			}
			this._reporting = false;
		}));
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x0002E550 File Offset: 0x0002C750
	public void ReportTimeOut()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/timeout");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::EB.Debug.Log(Dot.Integer("streak", hashtable, 0), new object[0]);
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::EB.Debug.Log("Error No response on Reporting Race Wars timeout", new object[0]);
			}
		}));
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x0002E5C0 File Offset: 0x0002C7C0
	public void ReportReset()
	{
		this.SetupPlayerAttributes();
		Request request = this._hub.ApiEndPoint.Post("/racewars/reset");
		request.AddData("id", this._eventId);
		request.AddData("nonce", Nonce.Generate());
		this._hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hashtable hashtable = response.hashtable;
				this._raceWarsPlayerInfo.currentStreak = Dot.Integer("streak", hashtable, 0);
				global::EB.Debug.Log(Dot.Integer("streak", hashtable, 0), new object[0]);
				this.UpdateMileStones();
				this.RWChallengeInfo.ResetChallenge();
				this.Save();
			}
			else
			{
				global::EB.Debug.Log("Error No response on Reporting Race Wars reset", new object[0]);
			}
		}));
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0002E630 File Offset: 0x0002C830
	public string EventID
	{
		get
		{
			return this._eventId;
		}
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0002E638 File Offset: 0x0002C838
	public string RaceWarsEventName
	{
		get
		{
			return this._eventName;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0002E640 File Offset: 0x0002C840
	public bool RaceWarsOn
	{
		get
		{
			this._ended = global::EB.Time.Now > this._eventEndTime;
			return !this._ended;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x060007FA RID: 2042 RVA: 0x0002E670 File Offset: 0x0002C870
	public int RaceWarsEventStartTime
	{
		get
		{
			return this._eventStartTime;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002E680 File Offset: 0x0002C880
	public int RaceWarsEventEndTime
	{
		get
		{
			return this._eventEndTime;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x060007FC RID: 2044 RVA: 0x0002E690 File Offset: 0x0002C890
	public RaceWarsManager.RaceWarsPlayerInfo PlayerInfo
	{
		get
		{
			return this._raceWarsPlayerInfo;
		}
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x0002E698 File Offset: 0x0002C898
	public bool ShouldDisplayInfoTab()
	{
		return RaceWarsManager.Instance.RaceWarsOn && Tuning.Instance.RaceWarsToggle && TutorialManager.Instance.IsTutorialCompleted() && Profile.Instance.IsRaceWon("e_story_06");
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x0002E6E4 File Offset: 0x0002C8E4
	private void UpdateMileStones()
	{
		if (!this.RaceWarsOn)
		{
			return;
		}
		this._raceWarsPlayerInfo.nextPtsMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.POINT);
		this._raceWarsPlayerInfo.nextStkMStone = this.GetNextMileStone(RaceWarsManager.REWARD_TYPE.STREAK);
		this._raceWarsPlayerInfo.nextStkRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.STREAK, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.STREAK));
		this._raceWarsPlayerInfo.nextPtsRewards = this.GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE.POINT, this.GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE.POINT));
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x0002E760 File Offset: 0x0002C960
	public int GetCurrentMileStoneIndex(RaceWarsManager.REWARD_TYPE rewardType)
	{
		int num = 0;
		string text = string.Empty;
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			num = this._raceWarsPlayerInfo.nextStkMStone;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			num = this._raceWarsPlayerInfo.nextPtsMStone;
			text = "point";
		}
		int i = 0;
		if (arrayList != null && arrayList.Count > 0)
		{
			while (i < arrayList.Count)
			{
				Hashtable hashtable = (Hashtable)arrayList[i];
				global::EB.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0), new object[0]);
				if (Dot.Integer(text, hashtable, 0) == num)
				{
					global::EB.Debug.Log("Found My Index", new object[0]);
					return i;
				}
				i++;
			}
			return arrayList.Count - 1;
		}
		return -1;
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x0002E854 File Offset: 0x0002CA54
	public int GetNextMileStone(RaceWarsManager.REWARD_TYPE rewardType)
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		string text = string.Empty;
		if (rewardType != RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
			{
				text = "point";
				arrayList = this._pointMStonesInfo;
				num = this._raceWarsPlayerInfo.eventPoints;
			}
		}
		else
		{
			num = this._raceWarsPlayerInfo.currentStreak;
			arrayList = this._streakMStonesInfo;
			text = "streak";
		}
		if (arrayList != null && arrayList.Count > 0)
		{
			foreach (object obj in arrayList)
			{
				Hashtable hashtable = (Hashtable)obj;
				global::EB.Debug.Log("EB.Dot.Integer(key, milestone, 0)  is " + Dot.Integer(text, hashtable, 0), new object[0]);
				if (Dot.Integer(text, hashtable, 0) > num)
				{
					return Dot.Integer(text, hashtable, 0);
				}
			}
			return Dot.Integer(text, arrayList[arrayList.Count - 1], 0);
		}
		return -1;
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x0002E99C File Offset: 0x0002CB9C
	public int GetMileStoneAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		string text = string.Empty;
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
			text = "streak";
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
			text = "point";
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return 0;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		Hashtable hashtable = (Hashtable)arrayList[index];
		return Dot.Integer(text, hashtable, 0);
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x0002EA30 File Offset: 0x0002CC30
	public List<RaceWarsManager.MileStoneReward> GetRewardListAtIndex(RaceWarsManager.REWARD_TYPE rewardType, int index)
	{
		ArrayList arrayList = new ArrayList();
		if (rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			arrayList = this.StreakMilestones;
		}
		else if (rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			arrayList = this.PointMilestones;
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			return null;
		}
		if (index < 0)
		{
			index = 0;
		}
		else if (index >= arrayList.Count)
		{
			index = arrayList.Count - 1;
		}
		ArrayList arrayList2 = Dot.Array("items", arrayList[index], new ArrayList());
		if (arrayList2.Count == 0)
		{
			arrayList2 = Dot.Array("items", arrayList[0], new ArrayList());
		}
		List<RaceWarsManager.MileStoneReward> list = new List<RaceWarsManager.MileStoneReward>();
		foreach (object obj in arrayList2)
		{
			string text = Dot.String("n", obj, string.Empty);
			int num = Dot.Integer("q", obj, 0);
			int num2 = Dot.Integer("t", obj, 0);
			global::EB.Debug.Log(string.Concat(new object[]
			{
				rewardType.ToString(),
				" reward ",
				text,
				" x ",
				num,
				"; Type = ",
				num2
			}), new object[0]);
			list.Add(new RaceWarsManager.MileStoneReward(text, num, num2));
		}
		return list;
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000803 RID: 2051 RVA: 0x0002EBC8 File Offset: 0x0002CDC8
	public ArrayList StreakMilestones
	{
		get
		{
			return this._streakMStonesInfo;
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000804 RID: 2052 RVA: 0x0002EBD0 File Offset: 0x0002CDD0
	public ArrayList PointMilestones
	{
		get
		{
			return this._pointMStonesInfo;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000805 RID: 2053 RVA: 0x0002EBD8 File Offset: 0x0002CDD8
	public RaceWarsManager.ChallengeInfo RWChallengeInfo
	{
		get
		{
			return this._challengeInfo;
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000806 RID: 2054 RVA: 0x0002EBE0 File Offset: 0x0002CDE0
	// (set) Token: 0x06000807 RID: 2055 RVA: 0x0002EBE8 File Offset: 0x0002CDE8
	public RaceWarsManager.RACEWARS_CHALLENGE_STATE RaceWarsChallengeState
	{
		get
		{
			return this._raceWarsChallengeState;
		}
		set
		{
			this._raceWarsChallengeState = value;
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0002EBF4 File Offset: 0x0002CDF4
	public void ResetRaceState()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x0002EC00 File Offset: 0x0002CE00
	public void ResetAll()
	{
		this.RaceWarsChallengeState = RaceWarsManager.RACEWARS_CHALLENGE_STATE.WON;
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x0002EC0C File Offset: 0x0002CE0C
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, global::EB.Action<List<CarManager.CarRecord>> callback)
	{
		this._opponentRecords = new List<CarManager.CarRecord>();
		if (this._opponentRecords.Count >= challengeInfo.numberOfOpponents)
		{
			global::EB.Debug.Log("Found " + challengeInfo.numberOfOpponents + " records from a chached record list.", new object[0]);
			callback(this._opponentRecords);
			return null;
		}
		this._findCarsCallback = callback;
		return CarManager.Instance.FindOpponents(challengeInfo, Tuning.Instance.OnlineRaceQMileTotalMatch, new Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>>(this.OnMultipleOpponentsFromServer));
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x0002EC98 File Offset: 0x0002CE98
	private void OnMultipleOpponentsFromServer(RaceWarsManager.ChallengeInfo challengeInfo, List<CarManager.CarRecord> records, List<User> users)
	{
		global::EB.Debug.Log("Total qMileTime Matches found: " + records.Count, new object[0]);
		if (this._cachedFoundRecords[challengeInfo.carClass].Count > 15)
		{
			this._cachedFoundRecords[challengeInfo.carClass].Clear();
		}
		foreach (CarManager.CarRecord carRecord in records)
		{
			CarManager.CarRecord carRecord2 = new CarManager.CarRecord(carRecord);
			if (!carRecord2.recipe.ValidateRecipe())
			{
				global::EB.Debug.LogError("Invalid recipe! Creating a random one. Bad recipe is:  " + carRecord2.recipe.ToJson(), new object[0]);
				carRecord2.recipe = CarDB.GetRandomRecipeForQuarterMile(challengeInfo.carClass, (challengeInfo.minQMileTime + challengeInfo.maxQMileTime) / 2f, challengeInfo.minQMileTime, challengeInfo.maxQMileTime, true);
			}
			User user = Hub.Instance.UserManager.GetUser(carRecord2.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"Matched online race qMileTimes: ",
					carRecord2.recipe.Name,
					": ",
					carRecord2.quartermile,
					" ---UserName: ",
					user.Name,
					" ---UserId: ",
					carRecord2.userId
				}), new object[0]);
				this._cachedFoundRecords[challengeInfo.carClass].Add(carRecord2);
			}
		}
		this._opponentRecords = records;
		this._findCarsCallback(records);
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x0002EE68 File Offset: 0x0002D068
	public void SetNextRacewarsTrack()
	{
		MapManager.Class raceClassFromCarClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
		List<string> raceIds = RaceDB.GetRaceIds(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, this.CurrentOpponent.raceType);
		Profile.Instance.CurrentRaceId = raceIds[0];
		Profile.Instance.CurrentMapId = MapManager.GetMapId(raceClassFromCarClass, RaceDB.RACE_MODE.RACE_WARS, RaceDB.RACE_TYPE.DRAG);
		Profile.Instance.Save();
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x0002EECC File Offset: 0x0002D0CC
	public IEnumerator GetOpponentsForRace(string mapId)
	{
		if (this.retryGetOpponents == 0)
		{
			this.searchIcon = MapManager.Instance.FindChild(mapId).GetComponentInChildren<MapIcon>();
			base.StartCoroutine(this.searchIcon.AnimateSearchingOpponents());
		}
		this._challengeInfo.carClass = MapManager.GetCarClassFromRaceClass(RaceDB.GetClass(mapId));
		this.FindOpponents(this._challengeInfo, delegate(List<CarManager.CarRecord> records)
		{
			if (records.Count > 0 || this.retryGetOpponents > 3)
			{
				this.retryGetOpponents = 0;
				base.StartCoroutine(this.TakeOpponentsScreenshots(records));
			}
			else
			{
				this.retryGetOpponents++;
				base.StartCoroutine(this.GetOpponentsForRace(mapId));
			}
		});
		yield return null;
		yield break;
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x0002EEF8 File Offset: 0x0002D0F8
	public IEnumerator TakeOpponentsScreenshots(List<CarManager.CarRecord> opponentsList)
	{
		GameObject playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject playerCar = playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		GameObject screenshotcamera = GameObject.Find("UICarScreenShotCam");
		GameObject garageLocator = GameObject.Find("LOCATOR_GARAGE");
		GameObject garage = Util.GetObjectExactMatch(garageLocator, "GarageEnvironment");
		Vector3 CarRotationForScreenshot = new Vector3(0f, 135f, 0f);
		Vector3 cameraScreenshotPositon = new Vector3(0f, 1.5f, -6f);
		CarCreator carCreator = playerCar.GetComponent<CarCreator>();
		string fileName = string.Empty;
		screenshotcamera.transform.position = cameraScreenshotPositon;
		playerCarLocator.transform.localEulerAngles = CarRotationForScreenshot;
		if (garage != null)
		{
			garage.SetActive(true);
		}
		for (int i = 0; i < opponentsList.Count; i++)
		{
			playerCar.SetActive(false);
			GameObject tempCar = new GameObject();
			global::UnityEngine.Object car = Assets.Load(CarDB.GetPrefabPath(opponentsList[i].recipe.Name));
			tempCar = global::UnityEngine.Object.Instantiate(car, playerCarLocator.transform.position, playerCarLocator.transform.rotation) as GameObject;
			tempCar.transform.parent = playerCarLocator.transform;
			opponentsList[i].recipe.SanitizeRecipe();
			yield return carCreator.BuildVisualUpgrade(opponentsList[i].recipe, tempCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
			yield return new WaitForEndOfFrame();
			Profile.Instance.PrepareCarForScreenShot(tempCar);
			yield return new WaitForEndOfFrame();
			fileName = string.Concat(new string[]
			{
				"CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				opponentsList[i].carId,
				"_",
				opponentsList[i].recipe.GetVisualUpgradeString(),
				".jpg"
			});
			yield return base.StartCoroutine(Profile.Instance.TakeScreenShot(fileName));
			global::UnityEngine.Object.Destroy(tempCar);
			if (i == opponentsList.Count - 1)
			{
				playerCar.SetActive(true);
			}
		}
		if (this.searchIcon != null)
		{
			this.searchIcon.StopSearchingAnimation();
		}
		screenshotcamera.transform.localPosition = cameraScreenshotPositon;
		if (garage != null)
		{
			garage.SetActive(false);
		}
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		if (opponentsList.Count > 0)
		{
			ScreenManager.Instance.OpenScreen("RaceWarsChallengePopupUI", true);
		}
		else
		{
			ScreenManager.Instance.ShowError("ID_UI_ERROR_ONLINE_RECIPE", null);
		}
		yield return null;
		yield break;
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0002EF24 File Offset: 0x0002D124
	public bool EvaluatePinkSlipConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_02"))
		{
			return false;
		}
		if (Profile.Instance.IsRaceWon("b_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("a_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FIVE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FIVE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("c_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("b_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.FOUR) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.FOUR)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("d_story_09"))
		{
			if (!UnlocksManager.Instance.IsUnlocked("c_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.THREE) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.THREE)
			{
				return true;
			}
		}
		else if (Profile.Instance.IsRaceWon("e_story_09") && !UnlocksManager.Instance.IsUnlocked("d_boss_pink_slip_01") && Profile.Instance.GetRacesPlayedByClass(MapManager.Class.TWO) > 2f && Profile.Instance.Recipe.CarClass == CarClass.CAR_CLASS.TWO)
		{
			return true;
		}
		return false;
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x0002F0A8 File Offset: 0x0002D2A8
	private bool EvalutePinkSlipTutorialConditions()
	{
		if (UnlocksManager.Instance.IsUnlocked("tutorial_pinkslip"))
		{
			return false;
		}
		switch (Profile.Instance.Recipe.CarClass)
		{
		case CarClass.CAR_CLASS.TWO:
			if (Profile.Instance.IsRacePlayed("d_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("d_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.TWO))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.THREE:
			if (Profile.Instance.IsRacePlayed("c_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("c_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.THREE))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FOUR:
			if (Profile.Instance.IsRacePlayed("b_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("b_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FOUR))
			{
				return true;
			}
			break;
		case CarClass.CAR_CLASS.FIVE:
			if (!Profile.Instance.IsRaceWon("a_story_09"))
			{
				if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_01") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_01") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
				{
					return true;
				}
			}
			else if (Profile.Instance.IsRacePlayed("a_boss_pink_slip_02") && !Profile.Instance.IsRaceWon("a_boss_pink_slip_02") && !Profile.Instance.IsBossPinkSlipRaceExpired(MapManager.Class.FIVE))
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x0002F248 File Offset: 0x0002D448
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x0002F264 File Offset: 0x0002D464
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}), new object[0]);
		data["lastTutorial"] = this._RuningLastTutorial;
		data["fte"] = this._RaceWarsFTE;
		data["timeDisplayed"] = this.RWChallengeInfo.challengeDisplayedTime;
		data["class"] = (int)this.RWChallengeInfo.carClass;
		data["raceStarted"] = this.RWChallengeInfo.raceStarted;
		data["racesCompleted"] = this.RWChallengeInfo.racesCompleted;
		data["active"] = this.RWChallengeInfo.challengeActive;
		yield break;
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x0002F29C File Offset: 0x0002D49C
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.RWChallengeInfo.ResetChallenge();
		this._RuningLastTutorial = Dot.Bool("lastTutorial", data, false);
		this._RaceWarsFTE = Dot.Bool("fte", data, false);
		this.RWChallengeInfo.challengeDisplayedTime = Dot.Integer("timeDisplayed", data, 0);
		this.RWChallengeInfo.carClass = (CarClass.CAR_CLASS)Dot.Integer("class", data, 0);
		this.RWChallengeInfo.raceStarted = Dot.Bool("raceStarted", data, false);
		this.RWChallengeInfo.racesCompleted = Dot.Integer("racesComplete", data, 0);
		this.RWChallengeInfo.challengeActive = Dot.Bool("active", data, false);
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"UserID = ",
			userId,
			" timeDisplayed = ",
			this.RWChallengeInfo.challengeDisplayedTime,
			" class = ",
			this.RWChallengeInfo.carClass,
			" race started = ",
			this.RWChallengeInfo.raceStarted,
			" races completed = ",
			this.RWChallengeInfo.racesCompleted
		}), new object[0]);
		yield break;
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000814 RID: 2068 RVA: 0x0002F2D4 File Offset: 0x0002D4D4
	public string Key
	{
		get
		{
			return "racewars";
		}
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x0002F2DC File Offset: 0x0002D4DC
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000816 RID: 2070 RVA: 0x0002F2F0 File Offset: 0x0002D4F0
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000785 RID: 1925
	private const int MAX_CACHED_RECORDS_PER_TIER = 15;

	// Token: 0x04000786 RID: 1926
	public static int ApiVersion = 2;

	// Token: 0x04000787 RID: 1927
	private Hub _hub = Hub.Instance;

	// Token: 0x04000788 RID: 1928
	private RaceWarsManager.RACEWARS_CHALLENGE_STATE _raceWarsChallengeState;

	// Token: 0x04000789 RID: 1929
	private SafeInt _eventEndTime = 0;

	// Token: 0x0400078A RID: 1930
	private SafeInt _eventStartTime = 0;

	// Token: 0x0400078B RID: 1931
	private SafeBool _ended = true;

	// Token: 0x0400078C RID: 1932
	private string _eventName = string.Empty;

	// Token: 0x0400078D RID: 1933
	private string _eventId = string.Empty;

	// Token: 0x0400078E RID: 1934
	private SafeBool _RaceWarsFTE = false;

	// Token: 0x0400078F RID: 1935
	private SafeFloat _eliteCarMulti = 0f;

	// Token: 0x04000790 RID: 1936
	private SafeBool _RuningLastTutorial = false;

	// Token: 0x04000791 RID: 1937
	private ArrayList _streakMStonesInfo;

	// Token: 0x04000792 RID: 1938
	private ArrayList _pointMStonesInfo;

	// Token: 0x04000793 RID: 1939
	private bool _reporting;

	// Token: 0x04000794 RID: 1940
	private bool _errorReporting;

	// Token: 0x04000795 RID: 1941
	private RaceWarsManager.RaceWarsPlayerInfo _raceWarsPlayerInfo;

	// Token: 0x04000796 RID: 1942
	private Hashtable _playerAttributes;

	// Token: 0x04000797 RID: 1943
	private RaceWarsManager.RaceWarsOpponent _raceWarsOpponent;

	// Token: 0x04000798 RID: 1944
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04000799 RID: 1945
	private string _nextRace;

	// Token: 0x0400079A RID: 1946
	private Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>> _cachedFoundRecords = new Dictionary<CarClass.CAR_CLASS, List<CarManager.CarRecord>>();

	// Token: 0x0400079B RID: 1947
	private List<CarManager.CarRecord> _opponentRecords = new List<CarManager.CarRecord>();

	// Token: 0x0400079C RID: 1948
	private global::EB.Action<List<CarManager.CarRecord>> _findCarsCallback;

	// Token: 0x0400079D RID: 1949
	private MapIcon searchIcon;

	// Token: 0x0400079E RID: 1950
	private int retryGetOpponents;

	// Token: 0x0200017C RID: 380
	public enum RACEWARS_CHALLENGE_STATE
	{
		// Token: 0x040007A1 RID: 1953
		LOST,
		// Token: 0x040007A2 RID: 1954
		WON
	}

	// Token: 0x0200017D RID: 381
	public struct RaceWarsPlayerInfo
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x0002F434 File Offset: 0x0002D634
		public RaceWarsPlayerInfo(int streakBest, int streak, int eventPts, int nextPtsM, int nextStkM, List<RaceWarsManager.MileStoneReward> pointRewards, List<RaceWarsManager.MileStoneReward> streakRewards, int playerRank)
		{
			this.bestStreak = streakBest;
			this.currentStreak = streak;
			this.eventPoints = eventPts;
			this.nextPtsMStone = nextPtsM;
			this.nextStkMStone = nextStkM;
			this.nextPtsRewards = pointRewards;
			this.nextStkRewards = streakRewards;
			this.rank = playerRank;
		}

		// Token: 0x040007A3 RID: 1955
		public SafeInt bestStreak;

		// Token: 0x040007A4 RID: 1956
		public SafeInt currentStreak;

		// Token: 0x040007A5 RID: 1957
		public SafeInt eventPoints;

		// Token: 0x040007A6 RID: 1958
		public SafeInt nextPtsMStone;

		// Token: 0x040007A7 RID: 1959
		public SafeInt nextStkMStone;

		// Token: 0x040007A8 RID: 1960
		public List<RaceWarsManager.MileStoneReward> nextPtsRewards;

		// Token: 0x040007A9 RID: 1961
		public List<RaceWarsManager.MileStoneReward> nextStkRewards;

		// Token: 0x040007AA RID: 1962
		public SafeInt rank;
	}

	// Token: 0x0200017E RID: 382
	public class RaceWarsOpponent
	{
		// Token: 0x0600081C RID: 2076 RVA: 0x0002F49C File Offset: 0x0002D69C
		public RaceWarsOpponent(Hashtable attributes)
		{
			this.OpponentAttributes = attributes;
			this.carRecord = new CarManager.CarRecord(attributes);
			this.opponentName = this.carRecord.recipe.Name;
			this.opponentPI = CarStatsDisplayHelper.Instance.GetPIFromRecipe(this.carRecord.recipe);
			this.eventPointScore = Dot.Integer("targetScore", attributes, 0);
			this.doubleNOS = Dot.Bool("dblNos", attributes, false);
			this.raceType = ((!(Dot.String("type", attributes, string.Empty) == "drag")) ? RaceDB.RACE_TYPE.DRIFT_LAP : RaceDB.RACE_TYPE.DRAG);
			switch (Dot.Integer("diff", attributes, 0))
			{
			case 0:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			case 1:
				this.opponentDiff = UserSettings.DIFFICULTY.HARD;
				break;
			case 2:
				this.opponentDiff = UserSettings.DIFFICULTY.EXPERT;
				break;
			default:
				this.opponentDiff = UserSettings.DIFFICULTY.MEDIUM;
				break;
			}
			this.adjustedPI = CarStatsDisplayHelper.Instance.GetAdjustedPIFromRecipe(this.carRecord.recipe, this.opponentDiff);
		}

		// Token: 0x040007AB RID: 1963
		public CarManager.CarRecord carRecord;

		// Token: 0x040007AC RID: 1964
		public string opponentName;

		// Token: 0x040007AD RID: 1965
		public int opponentPI;

		// Token: 0x040007AE RID: 1966
		public int adjustedPI;

		// Token: 0x040007AF RID: 1967
		public bool doubleNOS;

		// Token: 0x040007B0 RID: 1968
		public RaceDB.RACE_TYPE raceType;

		// Token: 0x040007B1 RID: 1969
		public UserSettings.DIFFICULTY opponentDiff;

		// Token: 0x040007B2 RID: 1970
		public Hashtable OpponentAttributes;

		// Token: 0x040007B3 RID: 1971
		public int eventPointScore;
	}

	// Token: 0x0200017F RID: 383
	public class CompareMilestones : IComparer
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x0002F5BC File Offset: 0x0002D7BC
		public CompareMilestones(string key)
		{
			this.key = key;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0002F5CC File Offset: 0x0002D7CC
		public int Compare(object x, object y)
		{
			return Dot.Integer(this.key, x, 0).CompareTo(Dot.Integer(this.key, y, 0));
		}

		// Token: 0x040007B4 RID: 1972
		private string key;
	}

	// Token: 0x02000180 RID: 384
	public enum REWARD_TYPE
	{
		// Token: 0x040007B6 RID: 1974
		STREAK,
		// Token: 0x040007B7 RID: 1975
		POINT
	}

	// Token: 0x02000181 RID: 385
	public class MileStoneReward
	{
		// Token: 0x0600081F RID: 2079 RVA: 0x0002F5FC File Offset: 0x0002D7FC
		public MileStoneReward(string rwName, int rwQuantity, int rwType)
		{
			this.name = rwName;
			this.quantity = rwQuantity;
			this.type = rwType;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0002F624 File Offset: 0x0002D824
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x0002F62C File Offset: 0x0002D82C
		public string name { get; private set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0002F638 File Offset: 0x0002D838
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0002F640 File Offset: 0x0002D840
		public int quantity { get; private set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0002F64C File Offset: 0x0002D84C
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0002F654 File Offset: 0x0002D854
		public int type { get; private set; }

		// Token: 0x06000826 RID: 2086 RVA: 0x0002F660 File Offset: 0x0002D860
		public string GetString()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["name"] = this.name;
			hashtable["quantity"] = this.quantity;
			hashtable["type"] = this.type;
			return JSON.Stringify(hashtable);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0002F6B8 File Offset: 0x0002D8B8
		public string GetRewardIconName()
		{
			switch (this.type)
			{
			case 0:
				return "coin_icon";
			case 1:
				return "fast_buck_big";
			case 2:
				return "ui_gacha/Gacha_Icons_Perf";
			case 3:
				return "ui_gacha/Gacha_Icons_Visual";
			case 4:
				return "Token_Icon";
			case 7:
				return "pvp_energy";
			case 8:
				return "pvp_refill";
			}
			string name = this.name;
			switch (name)
			{
			case "bronze":
				return "ui_gacha/free_gagha_spin_black";
			case "silver":
				return "ui_gacha/free_gagha_spin_bronze";
			case "gold":
				return "ui_gacha/free_gagha_spin_silver";
			case "platinum":
				return "ui_gacha/free_gagha_spin_gold";
			}
			return "ui_gacha/free_gagha_spin_black";
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0002F7C8 File Offset: 0x0002D9C8
		public Vector3 GetImgScale()
		{
			switch (this.type)
			{
			case 0:
				return new Vector3(32f, 32f, 1f);
			case 1:
				return new Vector3(32f, 32f, 1f);
			case 2:
				return new Vector3(64f, 64f, 1f);
			case 3:
				return new Vector3(64f, 64f, 1f);
			case 4:
				return new Vector3(32f, 32f, 1f);
			case 7:
				return new Vector3(32f, 32f, 1f);
			case 8:
				return new Vector3(32f, 32f, 1f);
			case 9:
				return new Vector3(48f, 48f, 1f);
			}
			return new Vector3(32f, 32f, 1f);
		}
	}

	// Token: 0x02000182 RID: 386
	public class ChallengeInfo
	{
		// Token: 0x06000829 RID: 2089 RVA: 0x0002F8CC File Offset: 0x0002DACC
		public ChallengeInfo(int nOpponents, CarClass.CAR_CLASS cClass)
		{
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.challengeActive = false;
			this.raceStarted = false;
			this.racesCompleted = 0;
			this.numberOfOpponents = nOpponents;
			this.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
			this.carClass = cClass;
			this.minQMileTime = 8f;
			this.maxQMileTime = 20f;
			this.minEBrake = -1f;
			this.maxEBrake = -1f;
			this.eventPointReward = 0;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002F950 File Offset: 0x0002DB50
		public void SetChallengeDisplayedTimeNow()
		{
			this.challengeDisplayedTime = global::EB.Time.Now;
			RaceWarsManager.Instance.Save();
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Displayed Time = ",
				RaceWarsManager.Instance.RWChallengeInfo.challengeDisplayedTime,
				"  Challenge class = ",
				RaceWarsManager.Instance.RWChallengeInfo.carClass
			}), new object[0]);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0002F9C8 File Offset: 0x0002DBC8
		public int GetChallengeTimeRemaining()
		{
			if (this.challengeDisplayedTime != 0)
			{
				int num = this.challengeDisplayedTime + Tuning.Instance.RaceWarsChallengeTime - global::EB.Time.Now;
				return (num <= 0) ? (-1) : num;
			}
			return Tuning.Instance.RaceWarsChallengeTime;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002FA14 File Offset: 0x0002DC14
		public void SetRaceCompleted()
		{
			global::EB.Debug.Log("RaceCompleted", new object[0]);
			this.racesBeforeChallenge = 0;
			this.raceStarted = false;
			this.racesCompleted++;
			RaceWarsManager.Instance._opponentRecords.Clear();
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0002FA54 File Offset: 0x0002DC54
		public void SetRaceStarted()
		{
			global::EB.Debug.Log("RaceStarted", new object[0]);
			this.racesBeforeChallenge = 0;
			this.challengeActive = true;
			this.raceStarted = true;
			RaceWarsManager.Instance.Save();
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0002FA94 File Offset: 0x0002DC94
		public void ResetChallenge()
		{
			global::EB.Debug.Log("Reset", new object[0]);
			RaceWarsManager.Instance._opponentRecords.Clear();
			this.racesBeforeChallenge = 0;
			this.challengeDisplayedTime = 0;
			this.raceStarted = false;
			this.challengeActive = false;
			this.racesCompleted = 0;
			RaceWarsTimeExpiredPopupUI._timeoutOpen = false;
		}

		// Token: 0x040007BC RID: 1980
		public int racesBeforeChallenge;

		// Token: 0x040007BD RID: 1981
		public int challengeDisplayedTime;

		// Token: 0x040007BE RID: 1982
		public bool challengeActive;

		// Token: 0x040007BF RID: 1983
		public bool raceStarted;

		// Token: 0x040007C0 RID: 1984
		public int racesCompleted;

		// Token: 0x040007C1 RID: 1985
		public int numberOfOpponents;

		// Token: 0x040007C2 RID: 1986
		public List<RaceWarsManager.RaceWarsOpponent> currOpponents;

		// Token: 0x040007C3 RID: 1987
		public CarClass.CAR_CLASS carClass;

		// Token: 0x040007C4 RID: 1988
		public float minQMileTime;

		// Token: 0x040007C5 RID: 1989
		public float maxQMileTime;

		// Token: 0x040007C6 RID: 1990
		public float minEBrake;

		// Token: 0x040007C7 RID: 1991
		public float maxEBrake;

		// Token: 0x040007C8 RID: 1992
		public int eventPointReward;
	}
}
