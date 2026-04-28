using System;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000004 RID: 4
	public interface IPlayGamesClient
	{
		// Token: 0x0600001B RID: 27
		void Authenticate(Action<bool> callback, bool silent);

		// Token: 0x0600001C RID: 28
		bool IsAuthenticated();

		// Token: 0x0600001D RID: 29
		void SignOut();

		// Token: 0x0600001E RID: 30
		string GetUserId();

		// Token: 0x0600001F RID: 31
		string GetUserDisplayName();

		// Token: 0x06000020 RID: 32
		Achievement GetAchievement(string achId);

		// Token: 0x06000021 RID: 33
		void UnlockAchievement(string achId, Action<bool> callback);

		// Token: 0x06000022 RID: 34
		void RevealAchievement(string achId, Action<bool> callback);

		// Token: 0x06000023 RID: 35
		void IncrementAchievement(string achId, int steps, Action<bool> callback);

		// Token: 0x06000024 RID: 36
		void ShowAchievementsUI();

		// Token: 0x06000025 RID: 37
		void ShowLeaderboardUI(string lbId);

		// Token: 0x06000026 RID: 38
		void SubmitScore(string lbId, long score, Action<bool> callback);

		// Token: 0x06000027 RID: 39
		void SetCloudCacheEncrypter(BufferEncrypter encrypter);

		// Token: 0x06000028 RID: 40
		void LoadState(int slot, OnStateLoadedListener listener);

		// Token: 0x06000029 RID: 41
		void UpdateState(int slot, byte[] data, OnStateLoadedListener listener);

		// Token: 0x0600002A RID: 42
		IRealTimeMultiplayerClient GetRtmpClient();

		// Token: 0x0600002B RID: 43
		ITurnBasedMultiplayerClient GetTbmpClient();

		// Token: 0x0600002C RID: 44
		void RegisterInvitationDelegate(InvitationReceivedDelegate deleg);

		// Token: 0x0600002D RID: 45
		void RegisterRevokeCallback(Action callback);

		// Token: 0x0600002E RID: 46
		void UnregisterRevokeCallback();
	}
}
