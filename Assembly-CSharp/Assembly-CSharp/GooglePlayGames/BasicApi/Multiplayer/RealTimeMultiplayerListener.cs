using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200000E RID: 14
	public interface RealTimeMultiplayerListener
	{
		// Token: 0x0600006A RID: 106
		void OnRoomSetupProgress(float percent);

		// Token: 0x0600006B RID: 107
		void OnRoomConnected(bool success);

		// Token: 0x0600006C RID: 108
		void OnLeftRoom();

		// Token: 0x0600006D RID: 109
		void OnPeersConnected(string[] participantIds);

		// Token: 0x0600006E RID: 110
		void OnPeersDisconnected(string[] participantIds);

		// Token: 0x0600006F RID: 111
		void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
	}
}
