using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000005 RID: 5
	public interface IRealTimeMultiplayerClient
	{
		// Token: 0x0600002F RID: 47
		void CreateQuickGame(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener);

		// Token: 0x06000030 RID: 48
		void CreateWithInvitationScreen(int minOpponents, int maxOppponents, int variant, RealTimeMultiplayerListener listener);

		// Token: 0x06000031 RID: 49
		void AcceptFromInbox(RealTimeMultiplayerListener listener);

		// Token: 0x06000032 RID: 50
		void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener);

		// Token: 0x06000033 RID: 51
		void SendMessageToAll(bool reliable, byte[] data);

		// Token: 0x06000034 RID: 52
		void SendMessageToAll(bool reliable, byte[] data, int offset, int length);

		// Token: 0x06000035 RID: 53
		void SendMessage(bool reliable, string participantId, byte[] data);

		// Token: 0x06000036 RID: 54
		void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length);

		// Token: 0x06000037 RID: 55
		List<Participant> GetConnectedParticipants();

		// Token: 0x06000038 RID: 56
		Participant GetSelf();

		// Token: 0x06000039 RID: 57
		Participant GetParticipant(string participantId);

		// Token: 0x0600003A RID: 58
		void LeaveRoom();

		// Token: 0x0600003B RID: 59
		bool IsRoomConnected();

		// Token: 0x0600003C RID: 60
		void DeclineInvitation(string invitationId);
	}
}
