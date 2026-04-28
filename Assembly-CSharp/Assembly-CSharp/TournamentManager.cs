using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D7 RID: 471
public class TournamentManager : SubSystem, IRaceReporingClient
{
	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00045FC8 File Offset: 0x000441C8
	// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00045FD0 File Offset: 0x000441D0
	public static TournamentManager Instance { get; private set; }

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00045FE4 File Offset: 0x000441E4
	// (set) Token: 0x06000B95 RID: 2965 RVA: 0x00045FD8 File Offset: 0x000441D8
	public TournamentManager.TournamentInfo Latest { get; private set; }

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00045FF8 File Offset: 0x000441F8
	// (set) Token: 0x06000B97 RID: 2967 RVA: 0x00045FEC File Offset: 0x000441EC
	public int PrizeCount { get; private set; }

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0004600C File Offset: 0x0004420C
	// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00046000 File Offset: 0x00044200
	public int MessageCount { get; private set; }

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00046020 File Offset: 0x00044220
	// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00046014 File Offset: 0x00044214
	public TournamentManager.RestXp RestXpInfo { get; private set; }

	// Token: 0x06000B9D RID: 2973 RVA: 0x00046028 File Offset: 0x00044228
	public override void Initialize(Config config)
	{
		TournamentManager.Instance = this;
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00046030 File Offset: 0x00044230
	public override void Connect()
	{
		if (base.Hub.LoginManager.LoginData != null)
		{
			this.OnFetch(string.Empty, Dot.Object("tournaments", base.Hub.LoginManager.LoginData, null));
		}
		else
		{
			this.Fetch();
		}
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x0004608C File Offset: 0x0004428C
	public override void Disconnect(bool isLogout)
	{
		this.Latest = null;
		this.RestXpInfo = new TournamentManager.RestXp(null);
		this.lastFetch = 0;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x000460A8 File Offset: 0x000442A8
	private void OnFetch(string err, object data)
	{
		this.Latest = null;
		if (data != null)
		{
			this.Latest = new TournamentManager.TournamentInfo(data);
			global::EB.Debug.Log("There is a latest tournament: " + this.Latest.name, new object[0]);
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
			this.MessageCount = Dot.Integer("messages", data, this.MessageCount);
			this.RestXpInfo = new TournamentManager.RestXp(Dot.Object("restXp", data, null));
		}
		else
		{
			this.RestXpInfo = new TournamentManager.RestXp(null);
		}
		this.lastFetch = global::EB.Time.Now;
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00046150 File Offset: 0x00044350
	public void Fetch()
	{
		this.Fetch(false, null);
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x0004615C File Offset: 0x0004435C
	public void Fetch(bool force, global::EB.Action cb)
	{
		if (global::EB.Time.Now - this.lastFetch < 900)
		{
			if (cb != null)
			{
				cb();
			}
			return;
		}
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/latest");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetch(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x000461E0 File Offset: 0x000443E0
	private void OnFetchPrizes(string err, object data)
	{
		if (data != null)
		{
			this.PrizeCount = Dot.Integer("prizes", data, this.PrizeCount);
		}
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00046200 File Offset: 0x00044400
	public void FetchPrizes(bool force = false, global::EB.Action cb = null)
	{
		Request request = base.Hub.ApiEndPoint.Get("/tournaments/prizecount");
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnFetchPrizes(string.Empty, res.result);
			}
			if (cb != null)
			{
				cb();
			}
		});
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x00046258 File Offset: 0x00044458
	public int GetLastFetchTime()
	{
		return this.lastFetch;
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00046260 File Offset: 0x00044460
	public string DataLookup
	{
		get
		{
			return "tournament";
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00046268 File Offset: 0x00044468
	public bool IsReportingComplete
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x0004626C File Offset: 0x0004446C
	public void OnReportingData(string error, Hashtable data)
	{
		if (data != null)
		{
			Hashtable hashtable = Dot.Object("restXp", data, null);
			this.RestXpInfo = new TournamentManager.RestXp(hashtable);
		}
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x00046298 File Offset: 0x00044498
	public override void Async(string message, object payload)
	{
		base.Async(message, payload);
		string text = message.ToLower();
		switch (text)
		{
		case "addsoft":
		{
			int num2 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddSoftCurrency(num2);
			break;
		}
		case "addxp":
		{
			int num3 = Dot.Integer("value", payload, 0);
			Profile.Instance.AddXP(num3);
			break;
		}
		case "fetch":
		{
			int num4 = Dot.Integer("value", payload, 0);
			Coroutines.SetTimeout(new global::EB.Action(this.Fetch), num4);
			break;
		}
		case "prizecount":
			this.PrizeCount = Dot.Integer("value", payload, this.PrizeCount);
			break;
		case "messagecount":
			this.MessageCount = Dot.Integer("value", payload, this.MessageCount);
			break;
		case "xpscore":
		{
			int num5 = Dot.Integer("value", payload, 0);
			ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num5, SendMessageOptions.DontRequireReceiver);
			break;
		}
		}
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x0004641C File Offset: 0x0004461C
	public void Report(Hashtable scores, Hashtable actionAttributes, Hashtable playerAttributes)
	{
		playerAttributes["level"] = Profile.Instance.Level;
		playerAttributes["name"] = Hub.Instance.LoginManager.LocalUser.Name;
		playerAttributes["tutorial"] = !TutorialManager.Instance.IsTutorialCompleted();
		playerAttributes["totalXp"] = Profile.Instance.XP;
		playerAttributes["totalCoins"] = Profile.Instance.SoftCurrency;
		if (!playerAttributes.ContainsKey("recipe"))
		{
			playerAttributes["recipe"] = Profile.Instance.Recipe.ToHashtable();
		}
		Request request = base.Hub.ApiEndPoint.Post("/tournaments/report");
		request.AddData("api", this.TournamentAPIVersion);
		request.AddData("scores", scores);
		request.AddData("attributes", actionAttributes);
		request.AddData("player", playerAttributes);
		request.AddData("nonce", Nonce.Generate());
		base.Hub.ApiEndPoint.Service(request, delegate(Response res)
		{
			Hashtable hashtable = res.hashtable;
			if (hashtable != null)
			{
				ArrayList arrayList = Dot.Array("reports", hashtable, new ArrayList());
				if (arrayList != null && arrayList.Count > 0)
				{
					Hashtable hashtable2 = arrayList[0] as Hashtable;
					string text = Dot.String("type", hashtable2, string.Empty);
					if (text.ToLower().Equals("xp"))
					{
						int num = Dot.Integer("score", hashtable2, 0);
						ScreenManager.Instance.BroadcastMessage("OnTournamentXPScore", num, SendMessageOptions.DontRequireReceiver);
					}
				}
				Hashtable hashtable3 = Dot.Object("restXp", hashtable, null);
				this.RestXpInfo = new TournamentManager.RestXp(hashtable3);
			}
		});
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0004655C File Offset: 0x0004475C
	public void ReportXPFromSpend(int xp, int spentAmount, bool spentHard, string spentOn)
	{
		if (spentOn == "debug")
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		hashtable["xp"] = xp;
		hashtable["coins"] = 0;
		hashtable2["purchase"] = true;
		hashtable2["amount"] = spentAmount;
		hashtable2["hard"] = spentHard;
		hashtable2["bought"] = spentOn;
		this.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x000465F8 File Offset: 0x000447F8
	public bool ShowTestTrack()
	{
		return this.Latest != null && this.Latest.IsActive() && this.Latest.isTestTrackEvent;
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00046630 File Offset: 0x00044830
	public int GetEPForTestTrack(MapManager.Class tier, int raceIndex)
	{
		raceIndex = Mathf.Max(0, raceIndex);
		raceIndex = Mathf.Min(Tuning.Instance.EventPointsPerTrack.Length - 1, raceIndex);
		int num = Tuning.Instance.EventPointsPerTrack[raceIndex];
		float num2 = Tuning.Instance.EventPointsMultipliers[tier - MapManager.Class.ONE];
		return Mathf.RoundToInt((float)num * num2);
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x00046684 File Offset: 0x00044884
	public int GetTestEventTotalEP()
	{
		return (this.Latest == null) ? 0 : this.Latest.score;
	}

	// Token: 0x04000B20 RID: 2848
	public const int TEST_TRACK_RACES_TOTAL = 6;

	// Token: 0x04000B21 RID: 2849
	private const int kFetchSeconds = 900;

	// Token: 0x04000B22 RID: 2850
	private readonly int TournamentAPIVersion = 2;

	// Token: 0x04000B23 RID: 2851
	private int lastFetch;

	// Token: 0x020001D8 RID: 472
	public class RestXp
	{
		// Token: 0x06000BB0 RID: 2992 RVA: 0x00046754 File Offset: 0x00044954
		public RestXp(Hashtable data = null)
		{
			this.Current = 0;
			this.Enabled = false;
			if (data != null)
			{
				this.Current = Dot.Integer("current", data, -1);
				this.Enabled = Dot.Bool("enabled", data, false);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000467A0 File Offset: 0x000449A0
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x000467A8 File Offset: 0x000449A8
		public int Current { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x000467B4 File Offset: 0x000449B4
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x000467BC File Offset: 0x000449BC
		public bool Enabled { get; private set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x000467C8 File Offset: 0x000449C8
		public bool Active
		{
			get
			{
				return this.Current >= 0 && this.Enabled;
			}
		}
	}

	// Token: 0x020001D9 RID: 473
	public class TournamentInfo
	{
		// Token: 0x06000BB6 RID: 2998 RVA: 0x000467E4 File Offset: 0x000449E4
		public TournamentInfo(object data)
		{
			this.id = Dot.String("id", data, string.Empty);
			this.name = Dot.String("name", data, string.Empty);
			this.message = Dot.String("message", data, string.Empty);
			this.starts = Dot.Integer("starts", data, 0);
			this.ends = Dot.Integer("ends", data, 0);
			this.rank = Dot.Integer("rank", data, -1);
			this.ended = Dot.Bool("ended", data, false);
			this.score = Dot.Integer("score", data, 0);
			this.isTestTrackEvent = Dot.Bool("isTestTrackEvent", data, false);
			ArrayList arrayList = Dot.Array("racemodes", data, new ArrayList());
			foreach (object obj in arrayList)
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						RaceDB.RACE_MODE race_MODE = (RaceDB.RACE_MODE)((int)Enum.Parse(typeof(RaceDB.RACE_MODE), text, true));
						this.raceModes.Add(race_MODE);
					}
					catch
					{
					}
				}
			}
			ArrayList arrayList2 = Dot.Array("racetypes", data, new ArrayList());
			foreach (object obj2 in arrayList2)
			{
				string text2 = obj2 as string;
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						RaceDB.RACE_TYPE race_TYPE = (RaceDB.RACE_TYPE)((int)Enum.Parse(typeof(RaceDB.RACE_TYPE), text2, true));
						this.raceTypes.Add(race_TYPE);
					}
					catch
					{
					}
				}
			}
			int num = Dot.Integer("min", data, 0);
			int num2 = Dot.Integer("max", data, 0);
			if (this.ended && num != 0 && num2 != 0)
			{
				this.prize = this.rank >= num && this.rank <= num2;
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00046A98 File Offset: 0x00044C98
		public bool IsRaceModeIncluded(RaceDB.RACE_MODE mode)
		{
			return this.raceModes.Contains(mode);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00046AA8 File Offset: 0x00044CA8
		public bool IsRaceTypeIncluded(RaceDB.RACE_TYPE type)
		{
			return this.raceTypes.Contains(type);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00046AB8 File Offset: 0x00044CB8
		public bool IsRaceIncluded(RaceDB.RACE_MODE mode, RaceDB.RACE_TYPE type)
		{
			return this.IsRaceModeIncluded(mode) && this.IsRaceTypeIncluded(type);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00046AD0 File Offset: 0x00044CD0
		public bool IsActive()
		{
			return this.ends > global::EB.Time.Now;
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00046AE0 File Offset: 0x00044CE0
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00046AF0 File Offset: 0x00044CF0
		public TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS SeenStatus
		{
			get
			{
				return (TournamentManager.TournamentInfo.TOURNAMENT_SEEN_STATUS)SecurePrefs.GetInt(this.id, 0);
			}
			set
			{
				SecurePrefs.SetInt(this.id, (int)value);
			}
		}

		// Token: 0x04000B2C RID: 2860
		public string id;

		// Token: 0x04000B2D RID: 2861
		public string name;

		// Token: 0x04000B2E RID: 2862
		public string message;

		// Token: 0x04000B2F RID: 2863
		public int starts;

		// Token: 0x04000B30 RID: 2864
		public int ends;

		// Token: 0x04000B31 RID: 2865
		public int rank;

		// Token: 0x04000B32 RID: 2866
		public int score;

		// Token: 0x04000B33 RID: 2867
		public bool ended;

		// Token: 0x04000B34 RID: 2868
		public bool isTestTrackEvent;

		// Token: 0x04000B35 RID: 2869
		public bool prize;

		// Token: 0x04000B36 RID: 2870
		private List<RaceDB.RACE_TYPE> raceTypes = new List<RaceDB.RACE_TYPE>();

		// Token: 0x04000B37 RID: 2871
		private List<RaceDB.RACE_MODE> raceModes = new List<RaceDB.RACE_MODE>();

		// Token: 0x020001DA RID: 474
		public enum TOURNAMENT_SEEN_STATUS
		{
			// Token: 0x04000B39 RID: 2873
			NOT_SEEN,
			// Token: 0x04000B3A RID: 2874
			SEEN_NEW_TOURNAMENT,
			// Token: 0x04000B3B RID: 2875
			SEEN_RESULTS
		}
	}
}
