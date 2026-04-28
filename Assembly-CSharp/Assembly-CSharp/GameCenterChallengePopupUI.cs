using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200027C RID: 636
public class GameCenterChallengePopupUI : PopupScript
{
	// Token: 0x0600116E RID: 4462 RVA: 0x0006A798 File Offset: 0x00068998
	public void SetAchievementData(IAchievementDescription achievementData)
	{
		this._achievementData = achievementData;
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0006A7A4 File Offset: 0x000689A4
	public void SetScoreData(GameCenterChallengeManager.Leaderboard lb, int score)
	{
		this._leaderboard = lb;
		this._score = score;
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x0006A7B4 File Offset: 0x000689B4
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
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
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc").GetComponent<UILabel>();
		if (this._achievementData != null)
		{
			component.mainTexture = this._achievementData.image;
			component2.text = "ID_UI_GAMECENTERCHALLENGE_ACHIEVEMENT";
			component3.text = this._achievementData.title;
			component4.text = this._achievementData.achievedDescription;
		}
		else if (this._leaderboard != null)
		{
			component2.text = "ID_UI_GAMECENTERCHALLENGE_SCORE";
			component3.text = this._leaderboard.title;
			component4.text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_DESC", new object[] { Localizer.FormatTimeHundredthsSeconds(this._score) });
			TexturePoolManager.Instance.LoadTexture("ui_misc/leaderboard_challenge", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			global::EB.Debug.LogError("Neither achievement nor score? What kind of challenge is this?", new object[0]);
		}
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0006A95C File Offset: 0x00068B5C
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x0006A998 File Offset: 0x00068B98
	private void OnDeclineToChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x0006A9A8 File Offset: 0x00068BA8
	private void OnChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x0006A9B8 File Offset: 0x00068BB8
	private new void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/leaderboard_challenge");
	}

	// Token: 0x04001174 RID: 4468
	private IAchievementDescription _achievementData;

	// Token: 0x04001175 RID: 4469
	private GameCenterChallengeManager.Leaderboard _leaderboard;

	// Token: 0x04001176 RID: 4470
	private int _score;
}
