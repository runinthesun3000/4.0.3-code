using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public class RaceWarsGachaRewardUI : MonoBehaviour
{
	// Token: 0x060014CB RID: 5323 RVA: 0x00088464 File Offset: 0x00086664
	private void Awake()
	{
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		switch (num)
		{
		case 18:
			this.GachaBoxTextureName = "Gacha_Box_2";
			break;
		default:
			if (num != 6)
			{
				if (num != 12)
				{
					this.GachaBoxTextureName = "Gacha_Box_0";
				}
				else
				{
					this.GachaBoxTextureName = "Gacha_Box_1";
				}
			}
			else
			{
				this.GachaBoxTextureName = "Gacha_Box_0";
			}
			break;
		case 21:
			this.GachaBoxTextureName = "Gacha_Box_3";
			break;
		}
		this._middleBox = Util.GetObjectExactMatch(base.gameObject, "MiddleBox");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._wonLabel = Util.GetObjectExactMatch(this._middleBox, "WonLabel").GetComponent<UILabel>();
		this._wonGlow = Util.GetObjectExactMatch(base.gameObject, "WonGlow");
		this._wonLabel.text = string.Empty;
		this._gachaIcon = Util.GetObjectExactMatch(base.gameObject, "GachaIcon").GetComponentInChildren<GachaIcon>();
		this._topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this._gachaBoxTexture = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<UITexture>();
		this._gachaBoxAnim = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<Animation>();
		this._gachaBoxAnim.Stop();
		NGUITools.SetActive(this._wonGlow, false);
		this._questionTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "QuestionTexture"));
		this._questionTexturePath = "ui_misc/question_mark_glow";
		this._openBoxHolder = Util.GetObjectExactMatch(base.gameObject, "BoxHolder");
		this._boxTopTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxTopTexture"));
		this._boxBottomTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxBottomTexture"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._middleBox, "RewardIcon");
		TexturePoolManager.Instance.LoadTexture("ui_gacha/" + this.GachaBoxTextureName, this, delegate(Texture2D t)
		{
			this._gachaBoxTexture.mainTexture = t;
		});
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS", true, true);
		ScreenManager.Instance.EnableQueue = false;
		FastGachaManager.Instance.DoGachaPick("racewars", this.GetCurrentPayoutBox(), 0, "token", SafeAction.Wrap<FastGachaManager.GachaResult>(this, new global::EB.Action<FastGachaManager.GachaResult>(this.GachaResultCallback)));
		this._middleBox.SetActive(false);
		this._nextButton.SetActive(false);
		this._topBarUi.checkSoftCurrency = false;
		this._topBarUi.checkCarTokenCurrency = false;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00088718 File Offset: 0x00086918
	private void GachaResultCallback(FastGachaManager.GachaResult result)
	{
		if (result == null)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
			global::EB.Debug.LogError("Error did not get a result", new object[0]);
			base.StartCoroutine("AnimateOut");
			return;
		}
		this._reward = result;
		ScreenManager.Instance.EnableQueue = true;
		ScreenManager.Instance.HideBlockingOperationUI();
		this._middleBox.SetActive(true);
		this._nextButton.SetActive(true);
		global::EB.Debug.Log("My result is: " + result.rewardName + "; And my path is: " + result.GetGachaIconPath(), new object[0]);
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x000887C8 File Offset: 0x000869C8
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && this._reward != null)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x000887F4 File Offset: 0x000869F4
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		this._animFinished = true;
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x00088818 File Offset: 0x00086A18
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		this.SetBoxTextures();
		base.StartCoroutine("AnimateIn");
		yield return null;
		yield break;
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x00088834 File Offset: 0x00086A34
	private IEnumerator AnimateOut()
	{
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
		{
			global::EB.Action<EZAnimation> cb;
			if (obj == this._nextButton)
			{
				cb = new global::EB.Action<EZAnimation>(this.OnAnimOutComplete);
			}
			else
			{
				cb = null;
			}
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 newPos = currentPos + Vector3.right * 4000f;
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, newPos, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.4f, curDelay, null, cb);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x00088850 File Offset: 0x00086A50
	private IEnumerator AnimateIn()
	{
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
		{
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 startPos = currentPos + Vector3.right * 4000f;
			obj.transform.localPosition = startPos;
			if (!(obj == this._nextButton))
			{
				global::EB.Action<EZAnimation> cb = ((!(obj == this._middleBox)) ? null : SafeAction.Wrap<EZAnimation>(this, new global::EB.Action<EZAnimation>(this.OnAnimInComplete)));
				AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, startPos, currentPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, cb);
				curDelay += delaySpacer;
			}
		}
		yield return new WaitForSeconds(curDelay);
		this._gachaBoxAnim.Play();
		yield return new WaitForSeconds(this._gachaBoxAnim.clip.length);
		while (this._gachaBoxAnim.isPlaying)
		{
			yield return null;
		}
		NGUITools.SetActive(this._gachaBoxTexture.gameObject, false);
		GameObject iconTextureHolder = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		Coroutines.Run(this.AnimateFlare());
		this._openBoxHolder.transform.localPosition = new Vector3(0f, 0f, -3f);
		NGUITools.SetActive(iconTextureHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, true);
		this._questionTexture.transform.localPosition = this._questionTextureOriginalPosition;
		LerpAnimation questionAnim = Util.FindComponent<LerpAnimation>(this._questionTexture.gameObject);
		LerpScaleAnimation questionScaleAnim = Util.FindComponent<LerpScaleAnimation>(this._questionTexture.gameObject);
		questionAnim.BeginAnimation();
		questionScaleAnim.BeginAnimation();
		while (questionAnim.IsAnimating())
		{
			yield return null;
		}
		Coroutines.Run(this.AnimateFlare());
		NGUITools.SetActive(this._openBoxHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, false);
		yield return new WaitForSeconds(0.5f);
		this.SpinToResult(Tuning.Instance.GachaSpinAnimFastTickIcons, SafeAction.Wrap(this, new global::EB.Action(this.OnGachaSpinComplete)));
		yield break;
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x0008886C File Offset: 0x00086A6C
	private IEnumerator AnimateNextBtnIn()
	{
		Vector3 startPos = this._nextButton.transform.localPosition;
		Vector3 nextPos = startPos - Vector3.right * 4000f;
		AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, startPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, null);
		yield break;
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00088888 File Offset: 0x00086A88
	private IEnumerator AnimateFlare()
	{
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Vector3 flareOriginalScale = flare.transform.localScale;
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		while (flareAnim.isPlaying)
		{
			yield return null;
		}
		flare.transform.localScale = flareOriginalScale;
		yield break;
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x000888A4 File Offset: 0x00086AA4
	private void OnAnimInComplete(EZAnimation a)
	{
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x000888A8 File Offset: 0x00086AA8
	private void OnGachaSpinComplete()
	{
		string text = this._reward.rewardName;
		if (this._reward.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		string text2;
		if (this._reward.rewardCount > 1)
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
			{
				this._reward.rewardCount,
				text
			});
		}
		else
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this._wonLabel.text = text2;
		NGUITools.SetActive(this._wonGlow, true);
		base.StartCoroutine("AnimateNextBtnIn");
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x00088958 File Offset: 0x00086B58
	private void OnAnimOutComplete(EZAnimation anim)
	{
		ScreenManager.Instance.CloseScreen("RaceWarsGachaRewardUI");
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x0008896C File Offset: 0x00086B6C
	private void OnNextClicked()
	{
		this._topBarUi.checkSoftCurrency = true;
		this._topBarUi.checkCarTokenCurrency = true;
		if (!this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x000889A0 File Offset: 0x00086BA0
	private string GetCurrentPayoutBox()
	{
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		switch (num)
		{
		case 18:
			return "racewars_streak18";
		default:
			if (num == 6)
			{
				return "racewars_streak06";
			}
			if (num != 12)
			{
				return "racewars_streak6";
			}
			return "racewars_streak12";
		case 21:
			return "racewars_streak21";
		}
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00088A10 File Offset: 0x00086C10
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<string> list = GachaSpinner.GenerateAllIconPaths("racewars");
		List<GachaIcon.Icon> list2 = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float gachaSpinFastTickTime = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		List<string> list3 = GachaSpinner.RandomizeIcons(list, gachaSpinAnimFastTickIcons + gachaSpinAnimSlowingTickIcons);
		string gachaIconPath = this._reward.GetGachaIconPath();
		string carName = GachaSpinner.GetCarName(gachaIconPath, false);
		list2.Add(new GachaIcon.Icon(gachaIconPath, gachaSpinFastTickTime, gachaSpinFastTickTime * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
		this._gachaIcon.DisplayIcons("racewars", list2, GachaIcon.Type.Spinner);
		this._gachaIcon.fadeOutLast = false;
		this._gachaIcon.playTickSounds = true;
		this._gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00088AE8 File Offset: 0x00086CE8
	private void SetBoxTextures()
	{
		string text = "ui_gacha/";
		NGUITools.SetActive(this._openBoxHolder, true);
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		float num2;
		float num3;
		switch (num)
		{
		case 18:
			num2 = 18f;
			num3 = 42f;
			this._boxTopTexturePath = text + "Gacha_Box_2_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_2_Bottom";
			goto IL_0133;
		default:
			if (num == 6)
			{
				num2 = 0f;
				num3 = 44f;
				this._boxTopTexturePath = text + "Gacha_Box_0_Top";
				this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
				goto IL_0133;
			}
			if (num == 12)
			{
				num2 = 0f;
				num3 = 54f;
				this._boxTopTexturePath = text + "Gacha_Box_1_Top";
				this._boxBottomTexturePath = text + "Gacha_Box_1_Bottom";
				goto IL_0133;
			}
			break;
		case 21:
			break;
		}
		num2 = 8f;
		num3 = 75f;
		this._boxTopTexturePath = text + "Gacha_Box_3_Top";
		this._boxBottomTexturePath = text + "Gacha_Box_3_Bottom";
		IL_0133:
		this._boxTopTexture.alpha = 1f;
		this._boxBottomTexture.alpha = 1f;
		this._boxTopTexture.transform.localPosition = new Vector3(num2, num3, this._boxTopTexture.transform.localPosition.z);
		if (this._questionTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture(this._questionTexturePath, this, new global::EB.Action<Texture2D>(this.OnQuestionTextureLoaded));
		}
		TexturePoolManager.Instance.LoadTexture(this._boxTopTexturePath, this, new global::EB.Action<Texture2D>(this.OnBoxTopTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(this._boxBottomTexturePath, this, new global::EB.Action<Texture2D>(this.OnBottomTextureLoaded));
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00088CE0 File Offset: 0x00086EE0
	private void OnBoxTopTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxTopTexture.mainTexture = texture;
		}
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00088CFC File Offset: 0x00086EFC
	private void OnBottomTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxBottomTexture.mainTexture = texture;
		}
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x00088D18 File Offset: 0x00086F18
	private void OnQuestionTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._questionTexture.mainTexture = texture;
		}
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x00088D34 File Offset: 0x00086F34
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._boxTopTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._boxBottomTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._questionTexturePath);
	}

	// Token: 0x0400149B RID: 5275
	private GameObject _middleBox;

	// Token: 0x0400149C RID: 5276
	private GameObject _nextButton;

	// Token: 0x0400149D RID: 5277
	private GameObject _wonGlow;

	// Token: 0x0400149E RID: 5278
	public string GachaBoxTextureName;

	// Token: 0x0400149F RID: 5279
	public float flareAnimDelay = 0.8f;

	// Token: 0x040014A0 RID: 5280
	public float resultsPopUpDelay = 0.5f;

	// Token: 0x040014A1 RID: 5281
	private UILabel _wonLabel;

	// Token: 0x040014A2 RID: 5282
	private GachaIcon _gachaIcon;

	// Token: 0x040014A3 RID: 5283
	private UITexture _gachaBoxTexture;

	// Token: 0x040014A4 RID: 5284
	private FastGachaManager.GachaResult _reward;

	// Token: 0x040014A5 RID: 5285
	private Animation _gachaBoxAnim;

	// Token: 0x040014A6 RID: 5286
	private Vector3 _questionTextureOriginalPosition = new Vector3(0f, -128f, 0f);

	// Token: 0x040014A7 RID: 5287
	private UITexture _questionTexture;

	// Token: 0x040014A8 RID: 5288
	private string _questionTexturePath = string.Empty;

	// Token: 0x040014A9 RID: 5289
	private GameObject _openBoxHolder;

	// Token: 0x040014AA RID: 5290
	private UITexture _boxTopTexture;

	// Token: 0x040014AB RID: 5291
	private UITexture _boxBottomTexture;

	// Token: 0x040014AC RID: 5292
	private bool _isHeroReward;

	// Token: 0x040014AD RID: 5293
	private string _boxTopTexturePath = string.Empty;

	// Token: 0x040014AE RID: 5294
	private string _boxBottomTexturePath = string.Empty;

	// Token: 0x040014AF RID: 5295
	private TopBarUI _topBarUi;

	// Token: 0x040014B0 RID: 5296
	private bool _animationStarted;

	// Token: 0x040014B1 RID: 5297
	private bool _animFinished;

	// Token: 0x040014B2 RID: 5298
	private bool _animateTransitionStarted;
}
