using System;
using System.Collections.Generic;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200027D RID: 637
public class GameCenterChallengeSelectFriendsUI : MonoBehaviour
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06001176 RID: 4470 RVA: 0x0006A9D4 File Offset: 0x00068BD4
	// (set) Token: 0x06001177 RID: 4471 RVA: 0x0006A9DC File Offset: 0x00068BDC
	private bool ChallengeAllowed
	{
		get
		{
			return this._challengeAllowed;
		}
		set
		{
			this._challengeAllowed = value;
			float num = ((!this._challengeAllowed) ? 0.1f : 1f);
			if (this._challengeButtonBg != null)
			{
				this._challengeButtonBg.alpha = num;
			}
			if (this._challengeButtonLbl != null)
			{
				this._challengeButtonLbl.alpha = num;
			}
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0006AA48 File Offset: 0x00068C48
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._friends = new List<GameCenterChallengeFriendItem>();
		this._processingInput = false;
		this._challengeAllowed = false;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch != null)
		{
			this._challengeButtonBg = Util.GetObjectExactMatch(objectExactMatch, "Background").GetComponent<UIWidget>();
			this._challengeButtonLbl = Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>();
		}
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0006AAD4 File Offset: 0x00068CD4
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonCancel");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineToChallenge;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnChallenge;
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x0006AB50 File Offset: 0x00068D50
	public void Init(bool isAchievement, List<IUserProfile> challengeableFriends, global::EB.Action<List<IUserProfile>, string> callback)
	{
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.message = objectExactMatch.GetComponent<UIInput>();
		string text = ((!isAchievement) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]) : Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]));
		this.message.text = text;
		this.message.defaultText = text;
		foreach (IUserProfile userProfile in challengeableFriends)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.friendPrefab);
			GameCenterChallengeFriendItem component = gameObject.GetComponent<GameCenterChallengeFriendItem>();
			component.Initialize(userProfile, new global::EB.Action(this.UpdateSelectedCount));
			this._friends.Add(component);
		}
		this._grid.repositionNow = true;
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x0006AC60 File Offset: 0x00068E60
	private void OnDeclineToChallenge(GameObject caller)
	{
		if (!this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			this._callback(null, null);
		}
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0006AC98 File Offset: 0x00068E98
	private void UpdateSelectedCount()
	{
		List<IUserProfile> list = new List<IUserProfile>();
		foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
		{
			if (gameCenterChallengeFriendItem.Selected)
			{
				this.ChallengeAllowed = true;
				return;
			}
		}
		this.ChallengeAllowed = false;
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0006AD1C File Offset: 0x00068F1C
	private void OnChallenge(GameObject caller)
	{
		if (this.ChallengeAllowed && !this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			List<IUserProfile> list = new List<IUserProfile>();
			foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
			{
				if (gameCenterChallengeFriendItem.Selected)
				{
					list.Add(gameCenterChallengeFriendItem.UserProfile);
				}
			}
			this._callback(list, this.message.text);
		}
	}

	// Token: 0x04001177 RID: 4471
	public GameObject friendPrefab;

	// Token: 0x04001178 RID: 4472
	private UIGrid _grid;

	// Token: 0x04001179 RID: 4473
	private List<GameCenterChallengeFriendItem> _friends;

	// Token: 0x0400117A RID: 4474
	private UIWidget _challengeButtonBg;

	// Token: 0x0400117B RID: 4475
	private UILabel _challengeButtonLbl;

	// Token: 0x0400117C RID: 4476
	private bool _processingInput;

	// Token: 0x0400117D RID: 4477
	private bool _challengeAllowed;

	// Token: 0x0400117E RID: 4478
	private global::EB.Action<List<IUserProfile>, string> _callback;

	// Token: 0x0400117F RID: 4479
	private UIInput message;
}
