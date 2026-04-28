using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000015 RID: 21
	public class PlayGamesPlatform : ISocialPlatform
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00002A18 File Offset: 0x00000C18
		private PlayGamesPlatform()
		{
			this.mLocalUser = new PlayGamesLocalUser(this);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002A3C File Offset: 0x00000C3C
		public static PlayGamesPlatform Instance
		{
			get
			{
				if (PlayGamesPlatform.sInstance == null)
				{
					PlayGamesPlatform.sInstance = new PlayGamesPlatform();
				}
				return PlayGamesPlatform.sInstance;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002A58 File Offset: 0x00000C58
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002A60 File Offset: 0x00000C60
		public static bool DebugLogEnabled
		{
			get
			{
				return Logger.DebugLogEnabled;
			}
			set
			{
				Logger.DebugLogEnabled = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002A68 File Offset: 0x00000C68
		public IRealTimeMultiplayerClient RealTime
		{
			get
			{
				return this.mClient.GetRtmpClient();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002A78 File Offset: 0x00000C78
		public ITurnBasedMultiplayerClient TurnBased
		{
			get
			{
				return this.mClient.GetTbmpClient();
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002A88 File Offset: 0x00000C88
		public static PlayGamesPlatform Activate()
		{
			Logger.d("Activating PlayGamesPlatform.");
			Social.Active = PlayGamesPlatform.Instance;
			Logger.d("PlayGamesPlatform activated: " + Social.Active);
			return PlayGamesPlatform.Instance;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public void AddIdMapping(string fromId, string toId)
		{
			this.mIdMap[fromId] = toId;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public void Authenticate(Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002AD4 File Offset: 0x00000CD4
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (this.mClient == null)
			{
				Logger.d("Creating platform-specific Play Games client.");
				this.mClient = PlayGamesClientFactory.GetPlatformPlayGamesClient();
			}
			this.mClient.Authenticate(callback, silent);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002B04 File Offset: 0x00000D04
		public void Authenticate(ILocalUser unused, Action<bool> callback)
		{
			this.Authenticate(callback, false);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00002B10 File Offset: 0x00000D10
		public bool IsAuthenticated()
		{
			return this.mClient != null && this.mClient.IsAuthenticated();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002B2C File Offset: 0x00000D2C
		public void SignOut()
		{
			if (this.mClient != null)
			{
				this.mClient.SignOut();
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002B44 File Offset: 0x00000D44
		public void LoadUsers(string[] userIDs, Action<IUserProfile[]> callback)
		{
			Logger.w("PlayGamesPlatform.LoadUsers is not implemented.");
			if (callback != null)
			{
				callback(new IUserProfile[0]);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002B64 File Offset: 0x00000D64
		public string GetUserId()
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("GetUserId() can only be called after authentication.");
				return "0";
			}
			return this.mClient.GetUserId();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002B98 File Offset: 0x00000D98
		public string GetUserDisplayName()
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("GetUserDisplayName can only be called after authentication.");
				return string.Empty;
			}
			return this.mClient.GetUserDisplayName();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002BCC File Offset: 0x00000DCC
		public void ReportProgress(string achievementID, double progress, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("ReportProgress can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			Logger.d(string.Concat(new object[] { "ReportProgress, ", achievementID, ", ", progress }));
			achievementID = this.MapId(achievementID);
			if (progress < 1E-06)
			{
				Logger.d("Progress 0.00 interpreted as request to reveal.");
				this.mClient.RevealAchievement(achievementID, callback);
				return;
			}
			int num = 0;
			int num2 = 0;
			Achievement achievement = this.mClient.GetAchievement(achievementID);
			bool flag;
			if (achievement == null)
			{
				Logger.w("Unable to locate achievement " + achievementID);
				Logger.w("As a quick fix, assuming it's standard.");
				flag = false;
			}
			else
			{
				flag = achievement.IsIncremental;
				num = achievement.CurrentSteps;
				num2 = achievement.TotalSteps;
				Logger.d("Achievement is " + ((!flag) ? "STANDARD" : "INCREMENTAL"));
				if (flag)
				{
					Logger.d(string.Concat(new object[] { "Current steps: ", num, "/", num2 }));
				}
			}
			if (flag)
			{
				Logger.d("Progress " + progress + " interpreted as incremental target (approximate).");
				int num3 = (int)(progress * (double)num2);
				int num4 = num3 - num;
				Logger.d(string.Concat(new object[] { "Target steps: ", num3, ", cur steps:", num }));
				Logger.d("Steps to increment: " + num4);
				if (num4 > 0)
				{
					this.mClient.IncrementAchievement(achievementID, num4, callback);
				}
			}
			else
			{
				Logger.d("Progress " + progress + " interpreted as UNLOCK.");
				this.mClient.UnlockAchievement(achievementID, callback);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002DC0 File Offset: 0x00000FC0
		public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("IncrementAchievement can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			Logger.d(string.Concat(new object[] { "IncrementAchievement: ", achievementID, ", steps ", steps }));
			achievementID = this.MapId(achievementID);
			this.mClient.IncrementAchievement(achievementID, steps, callback);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002E34 File Offset: 0x00001034
		public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
		{
			Logger.w("PlayGamesPlatform.LoadAchievementDescriptions is not implemented.");
			if (callback != null)
			{
				callback(new IAchievementDescription[0]);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002E54 File Offset: 0x00001054
		public void LoadAchievements(Action<IAchievement[]> callback)
		{
			Logger.w("PlayGamesPlatform.LoadAchievements is not implemented.");
			if (callback != null)
			{
				callback(new IAchievement[0]);
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002E74 File Offset: 0x00001074
		public IAchievement CreateAchievement()
		{
			return new PlayGamesAchievement();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002E7C File Offset: 0x0000107C
		public void ReportScore(long score, string board, Action<bool> callback)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("ReportScore can only be called after authentication.");
				if (callback != null)
				{
					callback(false);
				}
				return;
			}
			Logger.d(string.Concat(new object[] { "ReportScore: score=", score, ", board=", board }));
			string text = this.MapId(board);
			this.mClient.SubmitScore(text, score, callback);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00002EF0 File Offset: 0x000010F0
		public void LoadScores(string leaderboardID, Action<IScore[]> callback)
		{
			Logger.w("PlayGamesPlatform.LoadScores not implemented.");
			if (callback != null)
			{
				callback(new IScore[0]);
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002F10 File Offset: 0x00001110
		public ILeaderboard CreateLeaderboard()
		{
			Logger.w("PlayGamesPlatform.CreateLeaderboard not implemented. Returning null.");
			return null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002F20 File Offset: 0x00001120
		public void ShowAchievementsUI()
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("ShowAchievementsUI can only be called after authentication.");
				return;
			}
			Logger.d("ShowAchievementsUI");
			this.mClient.ShowAchievementsUI();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002F50 File Offset: 0x00001150
		public void ShowLeaderboardUI()
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("ShowLeaderboardUI can only be called after authentication.");
				return;
			}
			Logger.d("ShowLeaderboardUI");
			this.mClient.ShowLeaderboardUI(this.MapId(this.mDefaultLbUi));
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002F94 File Offset: 0x00001194
		public void ShowLeaderboardUI(string lbId)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("ShowLeaderboardUI can only be called after authentication.");
				return;
			}
			Logger.d("ShowLeaderboardUI, lbId=" + lbId);
			if (lbId != null)
			{
				lbId = this.MapId(lbId);
			}
			this.mClient.ShowLeaderboardUI(lbId);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002FE4 File Offset: 0x000011E4
		public void SetDefaultLeaderboardForUI(string lbid)
		{
			Logger.d("SetDefaultLeaderboardForUI: " + lbid);
			if (lbid != null)
			{
				lbid = this.MapId(lbid);
			}
			this.mDefaultLbUi = lbid;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003018 File Offset: 0x00001218
		public void LoadFriends(ILocalUser user, Action<bool> callback)
		{
			Logger.w("PlayGamesPlatform.LoadFriends not implemented.");
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003034 File Offset: 0x00001234
		public void LoadScores(ILeaderboard board, Action<bool> callback)
		{
			Logger.w("PlayGamesPlatform.LoadScores not implemented.");
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003050 File Offset: 0x00001250
		public bool GetLoading(ILeaderboard board)
		{
			return false;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003054 File Offset: 0x00001254
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
			this.mClient.SetCloudCacheEncrypter(encrypter);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00003064 File Offset: 0x00001264
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("LoadState can only be called after authentication.");
				if (listener != null)
				{
					listener.OnStateLoaded(false, slot, null);
				}
				return;
			}
			this.mClient.LoadState(slot, listener);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000030A4 File Offset: 0x000012A4
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
			if (!this.IsAuthenticated())
			{
				Logger.e("UpdateState can only be called after authentication.");
				if (listener != null)
				{
					listener.OnStateSaved(false, slot);
				}
				return;
			}
			this.mClient.UpdateState(slot, data, listener);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000030E4 File Offset: 0x000012E4
		public ILocalUser localUser
		{
			get
			{
				return this.mLocalUser;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000030EC File Offset: 0x000012EC
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			this.mClient.RegisterInvitationDelegate(deleg);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000030FC File Offset: 0x000012FC
		private string MapId(string id)
		{
			if (id == null)
			{
				return null;
			}
			if (this.mIdMap.ContainsKey(id))
			{
				string text = this.mIdMap[id];
				Logger.d("Mapping alias " + id + " to ID " + text);
				return text;
			}
			return id;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003148 File Offset: 0x00001348
		public void RegisterRevokeCallback(Action callback)
		{
			this.mClient.RegisterRevokeCallback(callback);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00003158 File Offset: 0x00001358
		public void UnregisterRevokeCallback()
		{
			this.mClient.UnregisterRevokeCallback();
		}

		// Token: 0x04000047 RID: 71
		private static PlayGamesPlatform sInstance;

		// Token: 0x04000048 RID: 72
		private PlayGamesLocalUser mLocalUser;

		// Token: 0x04000049 RID: 73
		private IPlayGamesClient mClient;

		// Token: 0x0400004A RID: 74
		private string mDefaultLbUi;

		// Token: 0x0400004B RID: 75
		private Dictionary<string, string> mIdMap = new Dictionary<string, string>();
	}
}
