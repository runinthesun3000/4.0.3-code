using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000006 RID: 6
	public interface ITurnBasedMultiplayerClient
	{
		// Token: 0x0600003D RID: 61
		void CreateQuickMatch(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x0600003E RID: 62
		void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x0600003F RID: 63
		void AcceptFromInbox(Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000040 RID: 64
		void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06000041 RID: 65
		void RegisterMatchDelegate(MatchDelegate del);

		// Token: 0x06000042 RID: 66
		void TakeTurn(string matchId, byte[] data, string pendingParticipantId, Action<bool> callback);

		// Token: 0x06000043 RID: 67
		int GetMaxMatchDataSize();

		// Token: 0x06000044 RID: 68
		void Finish(string matchId, byte[] data, MatchOutcome outcome, Action<bool> callback);

		// Token: 0x06000045 RID: 69
		void AcknowledgeFinished(string matchId, Action<bool> callback);

		// Token: 0x06000046 RID: 70
		void Leave(string matchId, Action<bool> callback);

		// Token: 0x06000047 RID: 71
		void LeaveDuringTurn(string matchId, string pendingParticipantId, Action<bool> callback);

		// Token: 0x06000048 RID: 72
		void Cancel(string matchId, Action<bool> callback);

		// Token: 0x06000049 RID: 73
		void Rematch(string matchId, Action<bool, TurnBasedMatch> callback);

		// Token: 0x0600004A RID: 74
		void DeclineInvitation(string invitationId);
	}
}
