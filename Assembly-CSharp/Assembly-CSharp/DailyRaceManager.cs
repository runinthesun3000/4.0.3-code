using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000177 RID: 375
public class DailyRaceManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002C5DC File Offset: 0x0002A7DC
	// (set) Token: 0x06000797 RID: 1943 RVA: 0x0002C5E4 File Offset: 0x0002A7E4
	public static DailyRaceManager Instance { get; private set; }

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06000798 RID: 1944 RVA: 0x0002C5EC File Offset: 0x0002A7EC
	// (set) Token: 0x06000799 RID: 1945 RVA: 0x0002C5FC File Offset: 0x0002A7FC
	public int DailyRacesStartTime
	{
		get
		{
			return this._dailyRacesStartTime;
		}
		set
		{
			this._dailyRacesStartTime = value;
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x0600079A RID: 1946 RVA: 0x0002C60C File Offset: 0x0002A80C
	public int ConsecutiveDays
	{
		get
		{
			return this._consecutiveDays;
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x0600079B RID: 1947 RVA: 0x0002C61C File Offset: 0x0002A81C
	public int TotalRacesWonToday
	{
		get
		{
			return this._racesWonToday;
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002C62C File Offset: 0x0002A82C
	public int TotalConsecutiveJackpotWon
	{
		get
		{
			return this._totalConsecutiveJackpotWon;
		}
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0002C63C File Offset: 0x0002A83C
	private void Awake()
	{
		DailyRaceManager.Instance = this;
		this._racesDone = new List<string>();
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0002C650 File Offset: 0x0002A850
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0002C664 File Offset: 0x0002A864
	public void CheckRaces()
	{
		int num = global::EB.Time.Now / DailyRaceManager.DailyRacesPeriod;
		if (num != this._lastDay)
		{
			if (num - this._lastWonJackpotDay > 1)
			{
				this._lastWonJackpotDay = num;
				this._totalConsecutiveJackpotWon = 0;
			}
			this._lastDay = num;
			this.ResetRaces();
		}
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x0002C6D4 File Offset: 0x0002A8D4
	public void ResetRaces()
	{
		this._racesDone.Clear();
		this._racesWonToday = 0;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x0002C714 File Offset: 0x0002A914
	public void RaceComplete(string raceId, bool raceWon)
	{
		if (!this._racesDone.Contains(raceId))
		{
			if (this._racesWonToday == 0)
			{
				this._dailyRacesStartTime = global::EB.Time.Now;
			}
			if (raceWon)
			{
				this._racesWonToday = SafeInt.op_Increment(this._racesWonToday);
			}
			this._racesDone.Add(raceId);
			if (this.TodaysRacesComplete())
			{
				if (this.JackpotWon())
				{
					if (this._lastDay - this._lastWonJackpotDay <= 1)
					{
						this._totalConsecutiveJackpotWon = SafeInt.op_Increment(this._totalConsecutiveJackpotWon);
					}
					else
					{
						this._totalConsecutiveJackpotWon = 0;
					}
					this._lastWonJackpotDay = this._lastDay;
				}
				AchievementManager.AddDailyRaceWon();
			}
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
		}
		else
		{
			global::EB.Debug.LogError("User shouldn't be able to play the same daily race on the same day. Duplicate daily raceID: " + raceId, new object[0]);
		}
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0002C810 File Offset: 0x0002AA10
	public string GetNextDailyRace()
	{
		int count = this._racesDone.Count;
		if (count >= 3)
		{
			return string.Empty;
		}
		MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
		string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
		string text = classPrefix + "_daily_race_0" + (count + 1).ToString();
		global::EB.Debug.Log("next daily race is " + text, new object[0]);
		return text;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0002C878 File Offset: 0x0002AA78
	public int GetNextDailyRaceIndex()
	{
		return this._racesDone.Count;
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0002C888 File Offset: 0x0002AA88
	public bool ShowDailyRaceIcon(string mapID)
	{
		if (!this.TodaysRacesComplete() && Profile.Instance.LastCompletedTutorialId >= 17)
		{
			MapManager.Class highestUnlockedClass = Profile.Instance.GetHighestUnlockedClass();
			string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
			return mapID.StartsWith(classPrefix);
		}
		return false;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0002C8CC File Offset: 0x0002AACC
	public bool JackpotWon()
	{
		return this._racesWonToday >= 3;
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0002C8E0 File Offset: 0x0002AAE0
	public bool TodaysRacesComplete()
	{
		return this._racesDone.Count >= 3;
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0002C8F4 File Offset: 0x0002AAF4
	public int GetJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					num2 = Mathf.Clamp(num2, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num2];
				}
			}
		}
		return 0;
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0002C99C File Offset: 0x0002AB9C
	public int GetNextJackpotSize(bool postResults)
	{
		if (RaceManager.Instance.RaceData != null)
		{
			MapManager.Class raceClass = RaceManager.Instance.RaceData.raceClass;
			int num = raceClass - MapManager.Class.ONE;
			if (num >= 0 && num < Tuning.Instance.DailyRewards.Length)
			{
				Tuning.DailyRewardInfo dailyRewardInfo = Tuning.Instance.DailyRewards[num];
				if (dailyRewardInfo.Reward.Length > 0)
				{
					int num2 = ((!postResults) ? this._consecutiveDays : (this._consecutiveDays - 1));
					int num3 = Mathf.Clamp(num2 + 1, 0, dailyRewardInfo.Reward.Length - 1);
					return dailyRewardInfo.Reward[num3];
				}
			}
		}
		return 0;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0002CA48 File Offset: 0x0002AC48
	public void CheckConsecutiveDaysProgress()
	{
		int num = 2 * DailyRaceManager.DailyRacesPeriod - (global::EB.Time.Now - this.DailyRacesStartTime);
		if (num <= 0)
		{
			this.ResetConsecutiveDaysProgress();
		}
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0002CA78 File Offset: 0x0002AC78
	public void IncrementConsecutiveDays()
	{
		this._consecutiveDays += 1;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0002CAC8 File Offset: 0x0002ACC8
	public void ResetConsecutiveDaysProgress()
	{
		this._consecutiveDays = 0;
		this._dailyRacesStartTime = global::EB.Time.Now;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0002CB0C File Offset: 0x0002AD0C
	public void DebugSetConsecutiveDays(int days)
	{
		this._consecutiveDays = days;
		Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x0002CB40 File Offset: 0x0002AD40
	public void DebugSetDailyRacesPeriod(int seconds)
	{
		DailyRaceManager.DailyRacesPeriod = seconds;
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0002CB48 File Offset: 0x0002AD48
	private void DefaultData()
	{
		this._lastDay = 0;
		this._lastWonJackpotDay = 0;
		this._totalConsecutiveJackpotWon = 0;
		this._dailyRacesStartTime = 0;
		this._consecutiveDays = 0;
		this._racesWonToday = 0;
		this._racesDone.Clear();
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0002CBA8 File Offset: 0x0002ADA8
	public IEnumerator Save(Id userId, Hashtable data)
	{
		global::EB.Debug.Log(">>>>> Saving DailyRace data.", new object[0]);
		data["races"] = this._racesDone.ToArray();
		data["lastDay"] = this._lastDay;
		data["racesWonToday"] = this._racesWonToday;
		data["consecDays"] = this._consecutiveDays;
		data["lastWonJackpotDay"] = this._lastWonJackpotDay;
		data["totalConsecJackpotWon"] = this._totalConsecutiveJackpotWon;
		data["startTime"] = this._dailyRacesStartTime;
		yield break;
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.DefaultData();
		ArrayList tmpArray = Dot.Array("races", data, new ArrayList());
		foreach (object item in tmpArray)
		{
			this._racesDone.Add(item.ToString());
		}
		this._lastDay = Dot.Integer("lastDay", data, 0);
		this._racesWonToday = Dot.Integer("racesWonToday", data, 0);
		this._consecutiveDays = Dot.Integer("consecDays", data, 0);
		this._lastWonJackpotDay = Dot.Integer("lastWonJackpotDay", data, 0);
		this._totalConsecutiveJackpotWon = Dot.Integer("totalConsecJackpotWon", data, 0);
		this._dailyRacesStartTime = Dot.Integer("startTime", data, 0);
		this.CheckRaces();
		this.CheckConsecutiveDaysProgress();
		yield break;
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0002CC00 File Offset: 0x0002AE00
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002CC14 File Offset: 0x0002AE14
	public string Key
	{
		get
		{
			return "dailyraces";
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0002CC1C File Offset: 0x0002AE1C
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0400076B RID: 1899
	private const int NUM_DAILY_RACES = 3;

	// Token: 0x0400076C RID: 1900
	private SafeInt _lastDay = 0;

	// Token: 0x0400076D RID: 1901
	private SafeInt _lastWonJackpotDay = 0;

	// Token: 0x0400076E RID: 1902
	private SafeInt _totalConsecutiveJackpotWon = 0;

	// Token: 0x0400076F RID: 1903
	private SafeInt _dailyRacesStartTime = 0;

	// Token: 0x04000770 RID: 1904
	private SafeInt _consecutiveDays = 0;

	// Token: 0x04000771 RID: 1905
	private SafeInt _racesWonToday = 0;

	// Token: 0x04000772 RID: 1906
	private List<string> _racesDone;

	// Token: 0x04000773 RID: 1907
	public static int DailyRacesPeriod = 86400;
}
