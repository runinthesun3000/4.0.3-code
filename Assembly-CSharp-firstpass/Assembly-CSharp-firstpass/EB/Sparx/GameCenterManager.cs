using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace EB.Sparx
{
	// Token: 0x02000154 RID: 340
	public class GameCenterManager : SubSystem
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x0002DE94 File Offset: 0x0002C094
		public GameCenterManager()
		{
			GameObject gameObject = new GameObject("gc_callbacks", new Type[] { typeof(SparxGameCenterManager) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._callbacks = gameObject.GetComponent<SparxGameCenterManager>();
			if (this._callbacks == null)
			{
				Debug.LogError("Callbacks is null !!!", new object[0]);
			}
			this._callbacks.emitter.On<object>("leaderboardTitle", new Action<object>(this.OnLeaderboardTitle));
			this._callbacks.emitter.On<object>("achievementChallengePlayers", new Action<object>(this.OnAchievementChallengePlayers));
			this._callbacks.emitter.On<object>("scoreChallengePlayers", new Action<object>(this.OnScoreChallengePlayers));
			this._callbacks.emitter.On<object>("activeChallenges", new Action<object>(this.OnActiveChallenges));
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002DF80 File Offset: 0x0002C180
		public override void Initialize(Config config)
		{
			this._config = config.GameCenterConfig;
			this._api = new GameCenterAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002DFB0 File Offset: 0x0002C1B0
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this.ConnectToGameCenter();
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002DFC0 File Offset: 0x0002C1C0
		public void ReportScore(string platformLeaderboardId, int score)
		{
			if (!string.IsNullOrEmpty(this._config.LeaderboardPrefix))
			{
				Debug.Log(string.Concat(new object[] { "Report score: ", platformLeaderboardId, " ", score }), new object[0]);
				Social.ReportScore((long)score, platformLeaderboardId, new Action<bool>(this.OnReportScore));
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002E02C File Offset: 0x0002C22C
		private void OnReportScore(bool success)
		{
			Debug.Log("OnReportScore: " + success, new object[0]);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002E04C File Offset: 0x0002C24C
		public void ReportProgress(string achievementId, double progress)
		{
			if (!string.IsNullOrEmpty(this._config.AchievementPrefix))
			{
				if (progress > 100.0)
				{
					progress = 100.0;
				}
				if (progress < 0.0)
				{
					progress = 0.0;
				}
				Debug.Log(string.Concat(new object[] { "Report progress: ", achievementId, " ", progress }), new object[0]);
				Social.ReportProgress(this._config.AchievementPrefix + achievementId, progress, new Action<bool>(this.OnReportProgress));
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002E0F8 File Offset: 0x0002C2F8
		private void OnReportProgress(bool success)
		{
			Debug.Log("OnReportProgress: " + success, new object[0]);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002E118 File Offset: 0x0002C318
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002E124 File Offset: 0x0002C324
		public void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI", new object[0]);
			Social.ShowLeaderboardUI();
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0002E13C File Offset: 0x0002C33C
		public void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI", new object[0]);
			Social.ShowAchievementsUI();
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002E154 File Offset: 0x0002C354
		public void IssueChallengeAchievement(string achievementName, string players, string message)
		{
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002E158 File Offset: 0x0002C358
		public void StartAchievementChallengeFlow(string achievementName, string message, Action<object> callback)
		{
			this._achievementPlayersCallback = callback;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002E164 File Offset: 0x0002C364
		public void IssueChallengeScore(string leaderboardId, string players, string message)
		{
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002E168 File Offset: 0x0002C368
		public void StartScoreChallengeFlow(int leaderboardId, int playerScore, string message, Action<object> callback)
		{
			this._scorePlayersCallback = callback;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002E174 File Offset: 0x0002C374
		public void GetLeaderboardTitle(int leaderboardId, Action<string, string> callback)
		{
			this._leaderboardTitleCallback = callback;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002E180 File Offset: 0x0002C380
		private void OnLeaderboardTitle(object result)
		{
			string text = Dot.String("data", result, string.Empty);
			char[] array = new char[] { ';' };
			string[] array2 = text.Split(array, StringSplitOptions.RemoveEmptyEntries);
			if (this._leaderboardTitleCallback != null && array2.Length == 2)
			{
				this._leaderboardTitleCallback(array2[0], array2[1]);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0002E1D8 File Offset: 0x0002C3D8
		private void OnAchievementChallengePlayers(object result)
		{
			if (this._achievementPlayersCallback != null)
			{
				this._achievementPlayersCallback(result);
			}
			else
			{
				Debug.LogError("_achievementPlayersCallback is null!!!!", new object[0]);
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0002E214 File Offset: 0x0002C414
		private void OnScoreChallengePlayers(object result)
		{
			if (this._scorePlayersCallback != null)
			{
				this._scorePlayersCallback(result);
			}
			else
			{
				Debug.LogError("_scorePlayersCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0002E250 File Offset: 0x0002C450
		private void OnActiveChallenges(object result)
		{
			if (this._challengeListCallback != null)
			{
				this._challengeListCallback(result);
			}
			else
			{
				Debug.LogError("_challengeListCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0002E28C File Offset: 0x0002C48C
		public void GetActiveChallenges(Action<object> callback)
		{
			this._challengeListCallback = callback;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002E298 File Offset: 0x0002C498
		public void DeclineChallenge(string challengerId, string challengeId)
		{
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002E29C File Offset: 0x0002C49C
		public void DisplayGcChallengeUI()
		{
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002E2A0 File Offset: 0x0002C4A0
		private void ConnectToGameCenter()
		{
			if (Device.MobilePlatform != "amazonapp")
			{
				ILocalUser localUser = Social.localUser;
				if (localUser != null)
				{
					if (localUser.authenticated)
					{
						this.OnAuthenticate(true);
					}
					else if (!this._isAuthenticating)
					{
						this._isAuthenticating = true;
						localUser.Authenticate(new Action<bool>(this.OnAuthenticate));
					}
				}
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002E308 File Offset: 0x0002C508
		private void OnSetGameCenterId(string error)
		{
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002E30C File Offset: 0x0002C50C
		private void OnAuthenticate(bool success)
		{
			this._isAuthenticating = false;
			Debug.Log("On Gamecenter auth " + success, new object[0]);
			if (success && base.State == SubSystemState.Connected)
			{
				User localUser = base.Hub.LoginManager.LocalUser;
				if (localUser != null)
				{
					string gameCenterId = localUser.GameCenterId;
					if (gameCenterId != Social.localUser.id)
					{
						this._api.SetGameCenterId(Social.localUser.id, Social.localUser.userName, new Action<string>(this.OnSetGameCenterId));
					}
				}
			}
		}

		// Token: 0x040005D3 RID: 1491
		private SparxGameCenterManager _callbacks;

		// Token: 0x040005D4 RID: 1492
		private GameCenterAPI _api;

		// Token: 0x040005D5 RID: 1493
		private GameCenterConfig _config;

		// Token: 0x040005D6 RID: 1494
		private bool _isAuthenticating;

		// Token: 0x040005D7 RID: 1495
		private Action<string, string> _leaderboardTitleCallback;

		// Token: 0x040005D8 RID: 1496
		private Action<object> _achievementPlayersCallback;

		// Token: 0x040005D9 RID: 1497
		private Action<object> _scorePlayersCallback;

		// Token: 0x040005DA RID: 1498
		private Action<object> _challengeListCallback;
	}
}
