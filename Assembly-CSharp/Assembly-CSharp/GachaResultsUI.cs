using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000273 RID: 627
public class GachaResultsUI : MonoBehaviour
{
	// Token: 0x06001102 RID: 4354 RVA: 0x00067538 File Offset: 0x00065738
	public void SetResult(FastGachaManager.GachaResult result)
	{
		this.canClose = true;
		this.gachaResult = result;
		string text = result.rewardName;
		if (result.rewardType == "hc" || result.rewardType == "lc")
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "GachaSpinnerHolder");
			Animation animation = Util.FindComponent<Animation>(objectExactMatch);
			animation.Play();
		}
		else if (result.rewardType.StartsWith("all_"))
		{
			string text2 = result.rewardType.Substring(4);
			int num = 0;
			int.TryParse(text2, out num);
			CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num);
			if (visualUpgradeMetaData != null)
			{
				text = "ID_VISUAL_UPGRADE_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString();
			}
		}
		else if (result.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Description");
		this.descriptionLabel = Util.FindComponent<UILabel>(objectExactMatch2);
		string text3;
		if (result.rewardCount > 1)
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[] { result.rewardCount, text });
		}
		else
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this.descriptionLabel.text = text3;
		this.popupAnim.Play();
		this.checkingForPopupAnimEnd = true;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x000676BC File Offset: 0x000658BC
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DoneButton");
		UIEventListener.Get(objectExactMatch).onClick = new UIEventListener.VoidDelegate(this.OnDoneClicked);
		this.vipStampContainer = Util.GetObjectExactMatch(base.gameObject, "VipStampContainer");
		this.vipStampContainer.SetActive(false);
		this.popupAnim = Util.FindComponent<Animation>(base.gameObject);
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x00067724 File Offset: 0x00065924
	private void Start()
	{
		base.StartCoroutine(this.DoFlareAnimation());
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x00067734 File Offset: 0x00065934
	private IEnumerator DoFlareAnimation()
	{
		yield return new WaitForSeconds(1f);
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		yield break;
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x00067750 File Offset: 0x00065950
	private void Update()
	{
		if (this.checkingForPopupAnimEnd && !this.popupAnim.isPlaying)
		{
			this.checkingForPopupAnimEnd = false;
			if (this.gachaResult.rewardType == "sc" && PremiumAccountManager.Instance.IsMember() && Tuning.Instance.ShowGachaVIPBonus)
			{
				this.vipStampContainer.SetActive(true);
				string text = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { Tuning.Instance.PremiumAccountCoinsBonus * 100f });
				UIUtils.SetLabelContents(this.vipStampContainer, "Label", text);
				StampAnimation stampAnimation = Util.FindComponent<StampAnimation>(this.vipStampContainer);
				stampAnimation.OnAnimationFinishedDelegate = new global::EB.Action<EZAnimation>(this.StampAnimComplete);
				stampAnimation.Begin(1f, false);
			}
		}
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x00067828 File Offset: 0x00065A28
	private void OnDoneClicked(GameObject caller)
	{
		if (this.canClose)
		{
			this.canClose = false;
			if (this.closeCallback != null)
			{
				this.closeCallback();
			}
			Coroutines.Run(this.AnimateOut());
		}
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x0006786C File Offset: 0x00065A6C
	private IEnumerator AnimateOut()
	{
		this.popupAnim.Play("GachaResultsAnimOut");
		this.vipStampContainer.SetActive(false);
		while (this.popupAnim.isPlaying)
		{
			yield return null;
		}
		GameObject parentScreen = ScreenManager.Instance.GetScreen("GachaUI");
		GachaUI gachaUi = Util.FindComponent<GachaUI>(parentScreen);
		if (gachaUi != null)
		{
			gachaUi.OnClosingResultsUi();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "GachaResultsClosed", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup();
		yield break;
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00067888 File Offset: 0x00065A88
	private void StampAnimComplete(EZAnimation eza)
	{
		int rewardCount = this.gachaResult.rewardCount;
		int num = Mathf.RoundToInt((float)this.gachaResult.rewardCount * (1f + Tuning.Instance.PremiumAccountCoinsBonus));
		string text = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
		{
			"{0:F0}",
			this.gachaResult.rewardName
		});
		AnimateText.Do(this.descriptionLabel, (float)rewardCount, (float)num, text, null, AnimateText.Formatting.CustomFormat, 0.4f, 0f, null, null);
	}

	// Token: 0x04001103 RID: 4355
	public global::EB.Action closeCallback;

	// Token: 0x04001104 RID: 4356
	private Animation popupAnim;

	// Token: 0x04001105 RID: 4357
	private bool canClose;

	// Token: 0x04001106 RID: 4358
	private bool checkingForPopupAnimEnd;

	// Token: 0x04001107 RID: 4359
	private FastGachaManager.GachaResult gachaResult;

	// Token: 0x04001108 RID: 4360
	private GameObject vipStampContainer;

	// Token: 0x04001109 RID: 4361
	private UILabel descriptionLabel;
}
