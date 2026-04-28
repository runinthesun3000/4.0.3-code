using System;
using EB;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class GameCenterChallengeChallengerItem : MonoBehaviour
{
	// Token: 0x06001164 RID: 4452 RVA: 0x0006A448 File Offset: 0x00068648
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonDecline");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineChallenge;
		}
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0006A48C File Offset: 0x0006868C
	public void Initialize(GameCenterChallengeManager.Challenge challenge, global::EB.Action<GameObject> callback)
	{
		this._updateCallback = callback;
		this._challengeData = challenge;
		if (this._challengeData != null)
		{
			global::EB.Debug.Log("Initialize friend item", new object[0]);
			if (this._challengeData.challengerProfile != null)
			{
				UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
				component.mainTexture = this._challengeData.challengerProfile.image;
				if (component.mainTexture == null)
				{
					global::EB.Debug.Log("texture is null for " + this._challengeData.challengerProfile.userName, new object[0]);
				}
				string text = ((!string.IsNullOrEmpty(this._challengeData.message)) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_DESC", new object[]
				{
					this._challengeData.challengerProfile.userName,
					this._challengeData.message
				}) : this._challengeData.challengerProfile.userName);
				UIUtils.SetLabelContents(base.gameObject, "LabelDesc", text);
			}
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", this._challengeData.title);
		}
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0006A5BC File Offset: 0x000687BC
	private void OnDeclineChallenge(GameObject caller)
	{
		GameCenterChallengeManager.Instance.DeclineChallenge(this._challengeData);
		if (this._updateCallback != null)
		{
			this._updateCallback(base.gameObject);
		}
	}

	// Token: 0x0400116D RID: 4461
	private GameCenterChallengeManager.Challenge _challengeData;

	// Token: 0x0400116E RID: 4462
	private global::EB.Action<GameObject> _updateCallback;
}
