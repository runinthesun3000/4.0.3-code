using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000155 RID: 341
public class SparxGameCenterManager : MonoBehaviour
{
	// Token: 0x060009DC RID: 2524 RVA: 0x0002E3C0 File Offset: 0x0002C5C0
	private void OnAchievementChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnAchievementChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("achievementChallengePlayers", obj);
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0002E3FC File Offset: 0x0002C5FC
	private void OnScoreChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnScoreChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("scoreChallengePlayers", obj);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x0002E438 File Offset: 0x0002C638
	private void OnActiveChallengeList(string challengeString)
	{
		global::EB.Debug.Log("OnActiveChallengeList: " + challengeString, new object[0]);
		object obj = JSON.Parse(challengeString);
		this.emitter.Emit<object>("activeChallenges", obj);
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x0002E474 File Offset: 0x0002C674
	private void OnLeaderboardTitle(string dataString)
	{
		global::EB.Debug.Log("OnLeaderboardTitle: " + dataString, new object[0]);
		object obj = new Hashtable { { "data", dataString } };
		this.emitter.Emit<object>("leaderboardTitle", obj);
	}

	// Token: 0x040005DB RID: 1499
	public EventEmitter emitter = new EventEmitter();
}
