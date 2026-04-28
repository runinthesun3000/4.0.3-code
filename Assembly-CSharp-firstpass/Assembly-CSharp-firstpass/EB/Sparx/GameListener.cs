using System;

namespace EB.Sparx
{
	// Token: 0x0200013C RID: 316
	public interface GameListener
	{
		// Token: 0x060008F1 RID: 2289
		void OnJoinedGame(Game game);

		// Token: 0x060008F2 RID: 2290
		void OnLeaveGame(Game game, string reason);

		// Token: 0x060008F3 RID: 2291
		void OnPlayerJoined(Game game, Player player);

		// Token: 0x060008F4 RID: 2292
		void OnPlayerLeft(Game game, Player player);

		// Token: 0x060008F5 RID: 2293
		void OnAttributesUpdated(Game game);

		// Token: 0x060008F6 RID: 2294
		void OnReceive(Game game, Player player, Packet packet);

		// Token: 0x060008F7 RID: 2295
		void OnGameStarted(Game game);

		// Token: 0x060008F8 RID: 2296
		void OnGameEnded(Game game);

		// Token: 0x060008F9 RID: 2297
		void OnJoinGameFailed(string err);

		// Token: 0x060008FA RID: 2298
		void OnUpdate(Game game);
	}
}
