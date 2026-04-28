using System;
using GooglePlayGames.Android;
using GooglePlayGames.BasicApi;
using UnityEngine;

namespace GooglePlayGames
{
	// Token: 0x02000031 RID: 49
	internal class PlayGamesClientFactory
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x00008644 File Offset: 0x00006844
		internal static IPlayGamesClient GetPlatformPlayGamesClient()
		{
			if (Application.isEditor)
			{
				return new DummyClient();
			}
			return new AndroidClient();
		}
	}
}
