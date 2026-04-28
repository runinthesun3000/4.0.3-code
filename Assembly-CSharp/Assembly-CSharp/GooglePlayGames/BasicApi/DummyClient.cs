using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000003 RID: 3
	public class DummyClient : IPlayGamesClient
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000021B0 File Offset: 0x000003B0
		public void Authenticate(Action<bool> callback, bool silent)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021C0 File Offset: 0x000003C0
		public bool IsAuthenticated()
		{
			return false;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021C4 File Offset: 0x000003C4
		public void SignOut()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021C8 File Offset: 0x000003C8
		public string GetUserId()
		{
			return "DummyID";
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021D0 File Offset: 0x000003D0
		public string GetUserDisplayName()
		{
			return "Player";
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021D8 File Offset: 0x000003D8
		public List<Achievement> GetAchievements()
		{
			return new List<Achievement>();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021E0 File Offset: 0x000003E0
		public Achievement GetAchievement(string achId)
		{
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021E4 File Offset: 0x000003E4
		public void UnlockAchievement(string achId, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021F4 File Offset: 0x000003F4
		public void RevealAchievement(string achId, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002204 File Offset: 0x00000404
		public void IncrementAchievement(string achId, int steps, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002214 File Offset: 0x00000414
		public void ShowAchievementsUI()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002218 File Offset: 0x00000418
		public void ShowLeaderboardUI(string lbId)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000221C File Offset: 0x0000041C
		public void SubmitScore(string lbId, long score, Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000222C File Offset: 0x0000042C
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			if (listener != null)
			{
				listener.OnStateLoaded(false, slot, null);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002240 File Offset: 0x00000440
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002244 File Offset: 0x00000444
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002248 File Offset: 0x00000448
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000224C File Offset: 0x0000044C
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			return null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002250 File Offset: 0x00000450
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002254 File Offset: 0x00000454
		public Invitation GetInvitationFromNotification()
		{
			return null;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002258 File Offset: 0x00000458
		public bool HasInvitationFromNotification()
		{
			return false;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000225C File Offset: 0x0000045C
		public void RegisterRevokeCallback(Action callback)
		{
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002260 File Offset: 0x00000460
		public void UnregisterRevokeCallback()
		{
		}
	}
}
