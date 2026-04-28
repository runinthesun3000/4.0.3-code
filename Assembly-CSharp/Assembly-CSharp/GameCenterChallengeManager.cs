using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020001EB RID: 491
public class GameCenterChallengeManager : MonoBehaviour
{
	// Token: 0x170001FC RID: 508
	// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00049234 File Offset: 0x00047434
	// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0004923C File Offset: 0x0004743C
	public static GameCenterChallengeManager Instance { get; private set; }

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00049244 File Offset: 0x00047444
	public List<GameCenterChallengeManager.Challenge> ActiveChallengeData
	{
		get
		{
			return this.activeChallengeData;
		}
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x0004924C File Offset: 0x0004744C
	public void Awake()
	{
		GameCenterChallengeManager.Instance = this;
		this.friendProfilesForChallenge = new Dictionary<string, List<IUserProfile>>();
		this.scoresToChallenge = new Dictionary<string, int>();
		this.activeChallengeData = new List<GameCenterChallengeManager.Challenge>();
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x00049278 File Offset: 0x00047478
	public void Start()
	{
		this._config = Hub.Instance.Config.GameCenterConfig;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x00049290 File Offset: 0x00047490
	private void Update()
	{
		if (this.achievementData == null && !this._initializingAchievements && Social.localUser.authenticated)
		{
			this.InitializeAchievements();
		}
		if (this.leaderboardData == null && !this._initializingLeaderboards && Social.localUser.authenticated)
		{
			this.InitializeLeaderboards();
		}
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x000492F4 File Offset: 0x000474F4
	public void RefreshReceivedChallenges()
	{
		if (Social.localUser.authenticated && this.achievementData != null && this.leaderboardData != null)
		{
			Hub.Instance.GameCenterManager.GetActiveChallenges(new global::EB.Action<object>(this.OnActiveChallenges));
		}
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00049344 File Offset: 0x00047544
	private void OnActiveChallenges(object res)
	{
		ArrayList arrayList = Dot.Array("challenges", res, null);
		if (arrayList != null)
		{
			List<string> list = new List<string>();
			this.activeChallengeData.Clear();
			foreach (object obj in arrayList)
			{
				GameCenterChallengeManager.Challenge challenge = new GameCenterChallengeManager.Challenge();
				challenge.challengerId = Dot.String("issuer", obj, string.Empty);
				double.TryParse(Dot.String("time", obj, string.Empty), out challenge.time);
				challenge.id = Dot.String("identifier", obj, string.Empty);
				challenge.message = Dot.String("message", obj, string.Empty);
				ulong.TryParse(Dot.String("score", obj, string.Empty), out challenge.targetValue);
				string text = Dot.String("type", obj, string.Empty);
				if (text.ToLower().Equals("achievement"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Achievement;
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						if (achievementDescription.id.Equals(challenge.id))
						{
							challenge.title = achievementDescription.title;
							break;
						}
					}
					global::EB.Debug.Log(string.Concat(new object[] { "Retrieved achievement challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for achievement ", challenge.id }), new object[0]);
				}
				else if (text.ToLower().Equals("score"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Score;
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(challenge.id))
						{
							string text2 = Localizer.FormatTimeHundredthsSeconds((int)challenge.targetValue);
							challenge.title = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_TITLE", new object[] { text2, leaderboard.title });
							break;
						}
					}
					global::EB.Debug.Log(string.Concat(new object[] { "Retrieved score challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for leaderboard ", challenge.id, ", with score ", challenge.targetValue }), new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("Unknown challenge type: " + text, new object[0]);
				}
				this.activeChallengeData.Add(challenge);
				list.Add(challenge.challengerId);
			}
			string[] array = list.ToArray();
			Social.LoadUsers(array, delegate(IUserProfile[] profiles)
			{
				foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
				{
					foreach (IUserProfile userProfile in profiles)
					{
						if (challenge2.challengerId.Equals(userProfile.id))
						{
							challenge2.challengerProfile = userProfile;
							break;
						}
					}
				}
			});
			ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
		}
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x000496DC File Offset: 0x000478DC
	public void DeclineChallenge(GameCenterChallengeManager.Challenge challenge)
	{
		foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
		{
			if (challenge.id.Equals(challenge2.id) && challenge.challengerId.Equals(challenge2.challengerId))
			{
				this.activeChallengeData.Remove(challenge2);
				break;
			}
		}
		Hub.Instance.GameCenterManager.DeclineChallenge(challenge.challengerId, challenge.id);
		ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x000497A4 File Offset: 0x000479A4
	private void InitializeAchievements()
	{
		this._initializingAchievements = true;
		Social.LoadAchievementDescriptions(delegate(IAchievementDescription[] achievements)
		{
			global::EB.Debug.Log("achievements loaded", new object[0]);
			this.achievementData = new List<IAchievementDescription>(achievements);
		});
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x000497C0 File Offset: 0x000479C0
	private void InitializeLeaderboards()
	{
		this._initializingLeaderboards = true;
		this.leaderboardData = new List<GameCenterChallengeManager.Leaderboard>();
		foreach (object obj in Enum.GetValues(typeof(Leaderboards.LeaderboardIndex)))
		{
			Leaderboards.LeaderboardIndex leaderboardIndex = (Leaderboards.LeaderboardIndex)((int)obj);
			this.InitLeaderboard(leaderboardIndex);
		}
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x0004984C File Offset: 0x00047A4C
	private void InitLeaderboard(Leaderboards.LeaderboardIndex leaderboardIndex)
	{
		if (this.leaderboardData != null)
		{
			GameCenterChallengeManager.Leaderboard leaderboard = new GameCenterChallengeManager.Leaderboard();
			leaderboard.id = this._config.LeaderboardPrefix + (int)leaderboardIndex;
			leaderboard.title = string.Empty;
			Hub.Instance.GameCenterManager.GetLeaderboardTitle((int)leaderboardIndex, new global::EB.Action<string, string>(this.OnLeaderboardTitle));
			this.leaderboardData.Add(leaderboard);
		}
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x000498BC File Offset: 0x00047ABC
	private void OnLeaderboardTitle(string categoryId, string title)
	{
		foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
		{
			if (leaderboard.id.Equals(categoryId))
			{
				leaderboard.title = title;
				break;
			}
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00049938 File Offset: 0x00047B38
	public void OnScoreReported(int leaderboardId, int score)
	{
		global::EB.Debug.Log("on score reported: " + this._config.LeaderboardPrefix + leaderboardId, new object[0]);
		this.scoresToChallenge[this._config.LeaderboardPrefix + leaderboardId] = score;
		string text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]);
		Hub.Instance.GameCenterManager.StartScoreChallengeFlow(leaderboardId, score, text, new global::EB.Action<object>(this.OnScoreChallengeablePlayers));
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x000499BC File Offset: 0x00047BBC
	private void OnScoreChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string categoryId = Dot.String("lbCategory", res, string.Empty);
			global::EB.Debug.Log("OnScoreChallengeablePlayers for: " + categoryId, new object[0]);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[categoryId] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::EB.Debug.Log("found player " + text, new object[0]);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::EB.Debug.Log("Loaded users from Social API! Adding to friendProfilesForChallenge[" + categoryId + "]", new object[0]);
					foreach (IUserProfile userProfile in profiles)
					{
						global::EB.Debug.Log(userProfile.userName, new object[0]);
						this.friendProfilesForChallenge[categoryId].Add(userProfile);
					}
				});
			}
		}
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x00049A9C File Offset: 0x00047C9C
	public void OnAchievementPosted(string achievementId)
	{
		global::EB.Debug.Log("OnAchievementPosted: " + achievementId, new object[0]);
		char[] array = new char[] { '&' };
		string[] array2 = Tuning.Instance.achievementsToChallenge.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array2)
		{
			if (text.Equals(achievementId))
			{
				string text2 = this._config.AchievementPrefix + achievementId;
				global::EB.Debug.Log("Checking for challengeable friends for achievement: " + text2, new object[0]);
				string text3 = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]);
				Hub.Instance.GameCenterManager.StartAchievementChallengeFlow(text2, text3, new global::EB.Action<object>(this.OnAchievementChallengeablePlayers));
				break;
			}
		}
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00049B68 File Offset: 0x00047D68
	private void OnAchievementChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string reportedAchievement = Dot.String("achievementName", res, string.Empty);
			global::EB.Debug.Log("OnAchievementChallengeablePlayers for: " + reportedAchievement, new object[0]);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[reportedAchievement] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::EB.Debug.Log("found player " + text, new object[0]);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::EB.Debug.Log("Loaded users from Social API for achievement " + reportedAchievement, new object[0]);
					foreach (IUserProfile userProfile in profiles)
					{
						global::EB.Debug.Log(userProfile.userName, new object[0]);
						this.friendProfilesForChallenge[reportedAchievement].Add(userProfile);
					}
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						this.GameCenterChallengeDisplayUI();
					}
				});
			}
		}
		else
		{
			global::EB.Debug.Log("res is null!!!!", new object[0]);
		}
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x00049C5C File Offset: 0x00047E5C
	public void IssueChallengeAchievement(string reportedAchievement, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(reportedAchievement))
		{
			this.friendProfilesForChallenge.Remove(reportedAchievement);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::EB.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text, new object[0]);
			Hub.Instance.GameCenterManager.IssueChallengeAchievement(reportedAchievement, text, message);
		}
		else
		{
			global::EB.Debug.LogError("Attempted to issue a challenge for an achievement that we don't about! " + reportedAchievement, new object[0]);
		}
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00049D10 File Offset: 0x00047F10
	public void IssueChallengeScore(string categoryId, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(categoryId))
		{
			this.friendProfilesForChallenge.Remove(categoryId);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::EB.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text, new object[0]);
			Hub.Instance.GameCenterManager.IssueChallengeScore(categoryId, text, message);
		}
		else
		{
			global::EB.Debug.LogError("Attempted to issue a challenge for a leaderboard that we don't about! " + categoryId, new object[0]);
		}
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00049DC4 File Offset: 0x00047FC4
	private void DeclineToChallenge(string id)
	{
		if (this.friendProfilesForChallenge.ContainsKey(id))
		{
			this.friendProfilesForChallenge.Remove(id);
		}
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x00049DE4 File Offset: 0x00047FE4
	private bool ShouldDisplayChallenge()
	{
		return !this._uiDisplayed && this.friendProfilesForChallenge.Count > 0;
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x00049E04 File Offset: 0x00048004
	private IAchievementDescription GetAchievementToChallenge()
	{
		if (this.achievementData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::EB.Debug.Log("key is " + text, new object[0]);
				if (text.StartsWith(this._config.AchievementPrefix))
				{
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						global::EB.Debug.Log("achievement is " + achievementDescription.id, new object[0]);
						if (achievementDescription.id.Equals(text))
						{
							return achievementDescription;
						}
					}
					break;
				}
			}
		}
		return null;
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x00049F2C File Offset: 0x0004812C
	private GameCenterChallengeManager.Leaderboard GetLeaderboardToChallenge()
	{
		if (this.leaderboardData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::EB.Debug.Log("key is " + text, new object[0]);
				if (this.scoresToChallenge.ContainsKey(text))
				{
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(text))
						{
							return leaderboard;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x0004A030 File Offset: 0x00048230
	public void GameCenterChallengeDisplayUI()
	{
		if (this.ShouldDisplayChallenge())
		{
			IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
			if (achievementToChallenge != null)
			{
				GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject != null)
				{
					GameCenterChallengePopupUI component = gameObject.GetComponent<GameCenterChallengePopupUI>();
					component.SetAchievementData(achievementToChallenge);
					component._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsAchievement);
					this._uiDisplayed = true;
					return;
				}
			}
			GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
			if (leaderboardToChallenge != null)
			{
				GameObject gameObject2 = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject2 != null)
				{
					GameCenterChallengePopupUI component2 = gameObject2.GetComponent<GameCenterChallengePopupUI>();
					component2.SetScoreData(leaderboardToChallenge, this.scoresToChallenge[leaderboardToChallenge.id]);
					component2._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsScore);
					this._uiDisplayed = true;
					return;
				}
			}
		}
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0004A104 File Offset: 0x00048304
	private void OnChallengeFriendsAchievement(PopupScript.CALLBACK_BUTTON button)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(true, this.friendProfilesForChallenge[achievementToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedAchievement));
			}
		}
		else
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x0004A184 File Offset: 0x00048384
	private void OnChallengeFriendsSelectedAchievement(List<IUserProfile> challengedFriends, string message)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeAchievement(achievementToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x0004A208 File Offset: 0x00048408
	private void OnChallengeFriendsScore(PopupScript.CALLBACK_BUTTON button)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(false, this.friendProfilesForChallenge[leaderboardToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedScore));
			}
		}
		else
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x0004A288 File Offset: 0x00048488
	private void OnChallengeFriendsSelectedScore(List<IUserProfile> challengedFriends, string message)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeScore(leaderboardToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		this.scoresToChallenge.Remove(leaderboardToChallenge.id);
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x0004A31C File Offset: 0x0004851C
	private IEnumerator MarkScreenClosed()
	{
		yield return new WaitForSeconds(0.5f);
		this._uiDisplayed = false;
		yield break;
	}

	// Token: 0x04000B6C RID: 2924
	private GameCenterConfig _config;

	// Token: 0x04000B6D RID: 2925
	private Dictionary<string, List<IUserProfile>> friendProfilesForChallenge;

	// Token: 0x04000B6E RID: 2926
	private List<IAchievementDescription> achievementData;

	// Token: 0x04000B6F RID: 2927
	private List<GameCenterChallengeManager.Leaderboard> leaderboardData;

	// Token: 0x04000B70 RID: 2928
	private Dictionary<string, int> scoresToChallenge;

	// Token: 0x04000B71 RID: 2929
	private List<GameCenterChallengeManager.Challenge> activeChallengeData;

	// Token: 0x04000B72 RID: 2930
	private bool _initializingAchievements;

	// Token: 0x04000B73 RID: 2931
	private bool _initializingLeaderboards;

	// Token: 0x04000B74 RID: 2932
	private bool _challengesChecked;

	// Token: 0x04000B75 RID: 2933
	private bool _uiDisplayed;

	// Token: 0x020001EC RID: 492
	public class Leaderboard
	{
		// Token: 0x04000B77 RID: 2935
		public string id = string.Empty;

		// Token: 0x04000B78 RID: 2936
		public string title = string.Empty;
	}

	// Token: 0x020001ED RID: 493
	public class Challenge
	{
		// Token: 0x04000B79 RID: 2937
		public string challengerId;

		// Token: 0x04000B7A RID: 2938
		public IUserProfile challengerProfile;

		// Token: 0x04000B7B RID: 2939
		public GameCenterChallengeManager.Challenge.ChallengeType challengeType;

		// Token: 0x04000B7C RID: 2940
		public string id;

		// Token: 0x04000B7D RID: 2941
		public ulong targetValue;

		// Token: 0x04000B7E RID: 2942
		public string message;

		// Token: 0x04000B7F RID: 2943
		public double time;

		// Token: 0x04000B80 RID: 2944
		public string title;

		// Token: 0x020001EE RID: 494
		public enum ChallengeType
		{
			// Token: 0x04000B82 RID: 2946
			Achievement,
			// Token: 0x04000B83 RID: 2947
			Score
		}
	}
}
