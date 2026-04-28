using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class LevelUpUI : MonoBehaviour
{
	// Token: 0x060011FE RID: 4606 RVA: 0x0006E968 File Offset: 0x0006CB68
	private void Awake()
	{
		this._title = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		this._subtitle = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		this._bg = Util.GetObjectExactMatch(base.gameObject, "bg_front");
		this._whiteBar = Util.GetObjectExactMatch(base.gameObject, "bg_strip");
		this._levelCircleContainer = Util.GetObjectExactMatch(base.gameObject, "LevelCircle");
		this._levelLabel = this._levelCircleContainer.GetComponentInChildren<UILabel>();
		this._levelBGGradient = Util.GetObjectExactMatch(base.gameObject, "Gradient");
		this._levelBG = Util.GetObjectExactMatch(base.gameObject, "levelBG");
		this._levelBGStrips = Util.GetObjects(Util.GetObjectExactMatch(base.gameObject, "levelBGStrips"), "strip");
		Array.Sort<GameObject>(this._levelBGStrips, (GameObject go1, GameObject go2) => go1.name.CompareTo(go2.name));
		this._rewardInfo = Util.GetObjectExactMatch(base.gameObject, "RewardInfo");
		this._rewardValueLabel = Util.GetObjectExactMatch(this._rewardInfo, "LabelRewardVal").GetComponent<UILabel>();
		this._tokenRewardValueLabel = Util.GetObjectExactMatch(this._rewardInfo, "LabelTokenRewardVal").GetComponent<UILabel>();
		this._buttonShare = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
		this._buttonClaim = Util.GetObjectExactMatch(base.gameObject, "ButtonClaim");
		this.InitButtons();
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x0006EAF0 File Offset: 0x0006CCF0
	private void InitButtons()
	{
		NGUITools.SetActive(this._buttonShare, true);
		NGUITools.SetActive(this._buttonClaim, true);
		this._buttonShare.transform.localPosition = new Vector3(-237f, -170f, -1f);
		this._buttonClaim.transform.localPosition = new Vector3(237f, -170f, -1f);
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._buttonClaim, "Background");
		objectExactMatch.transform.localScale = new Vector3(490f, 95f, 1f);
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x0006EB90 File Offset: 0x0006CD90
	private void Start()
	{
		UIUtils.ResizeLabelForText(this._title);
		int num = Profile.Instance.Level;
		this.numOfLevels = Profile.Instance.NumOfLevelUpPopups;
		this.numOfLevels--;
		num -= this.numOfLevels;
		this._levelLabel.text = num.ToString();
		if (num >= 1000)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale4Digit, this.fontScale4Digit, 1f);
		}
		else if (num >= 100)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale3Digit, this.fontScale3Digit, 1f);
		}
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		int num2 = num - 1;
		if (num2 >= 0 && num2 < levels.Length)
		{
			this._rewardValue = levels[num2].Reward;
			this._rewardValueLabel.text = this._rewardValue.ToString();
			this._tokenRewardValue = levels[num2].CarTokenReward;
			this._tokenRewardValueLabel.text = this._tokenRewardValue.ToString();
		}
		Hub.Instance.LeaderboardManager.ReportScore(1, string.Empty, string.Empty, LeaderboardManager.UpdateType.Set, num, new string[0]);
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["reward"] = this._rewardValue;
		hashtable["tokenReward"] = this._tokenRewardValue;
		Telemetry.UserLevel = num;
		Telemetry.Event("levelup", 1, hashtable);
		Telemetry.Flush();
		this.SetupAnimations();
		this.GrantReward();
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x0006ED64 File Offset: 0x0006CF64
	private void GrantReward()
	{
		string text = "lvl" + this._levelLabel.text;
		if (!UnlocksManager.Instance.IsUnlocked(text))
		{
			UnlocksManager.Instance.Unlock(text);
			Hub.Instance.WalletManager.Credit(this._rewardValue, "reward_level_" + this._levelLabel.text);
			Hashtable hashtable = new Hashtable();
			hashtable["value"] = this._rewardValue;
			hashtable["source"] = "levelup";
			Telemetry.Event("grant_hard", this._rewardValue, hashtable);
			Hub.Instance.InventoryManager.AddItem("ct", this._tokenRewardValue);
			hashtable = new Hashtable();
			hashtable["value"] = this._tokenRewardValue;
			hashtable["source"] = "levelup";
			Telemetry.Event("grant_tokens", this._tokenRewardValue, hashtable);
			Profile.Instance.RefillEnergy();
		}
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x0006EE70 File Offset: 0x0006D070
	private void SetupAnimations()
	{
		this._originalTransformVectors.Add(this._bg, new LevelUpUI.AnimTargetState
		{
			scale = this._bg.transform.localScale
		});
		this._bg.transform.localScale = new Vector3(this._bg.transform.localScale.x, 0f, this._bg.transform.localScale.z);
		this._originalTransformVectors.Add(this._title.gameObject, new LevelUpUI.AnimTargetState
		{
			alpha = this._title.alpha
		});
		this._title.alpha = 0f;
		this._originalTransformVectors.Add(this._levelCircleContainer, new LevelUpUI.AnimTargetState
		{
			rotation = this._levelCircleContainer.transform.localRotation
		});
		this._levelCircleContainer.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		this._originalTransformVectors.Add(this._levelBG, new LevelUpUI.AnimTargetState
		{
			scale = this._levelBG.transform.localScale
		});
		this._levelBG.transform.localScale = new Vector3(0f, this._levelBG.transform.localScale.y, this._levelBG.transform.localScale.z);
		this._originalTransformVectors.Add(this._levelBGStrips[0], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[0].transform.localPosition
		});
		this._levelBGStrips[0].transform.localPosition = Vector3.zero;
		this._levelBGStrips[0].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[1], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[1].transform.localPosition
		});
		this._levelBGStrips[1].transform.localPosition = Vector3.zero;
		this._levelBGStrips[1].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[2], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[2].transform.localPosition
		});
		this._levelBGStrips[2].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[0]].position;
		this._levelBGStrips[2].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[3], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[3].transform.localPosition
		});
		this._levelBGStrips[3].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[1]].position;
		this._levelBGStrips[3].SetActive(false);
		this._originalTransformVectors.Add(this._whiteBar, new LevelUpUI.AnimTargetState
		{
			position = this._whiteBar.transform.localPosition
		});
		this._whiteBar.transform.localPosition = this._whiteBar.transform.localPosition + new Vector3(-3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._levelBGGradient, new LevelUpUI.AnimTargetState
		{
			alpha = this._levelBGGradient.GetComponent<UISlicedSprite>().alpha
		});
		this._levelBGGradient.GetComponent<UISlicedSprite>().alpha = 0f;
		this._subtitle.gameObject.SetActive(false);
		this.CaptureOriginalAndSetAlpha(this._rewardInfo, 0f);
		this._originalTransformVectors.Add(this._buttonShare, new LevelUpUI.AnimTargetState
		{
			position = this._buttonShare.transform.localPosition
		});
		this._buttonShare.transform.localPosition = this._buttonShare.transform.localPosition + new Vector3(3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._buttonClaim, new LevelUpUI.AnimTargetState
		{
			position = this._buttonClaim.transform.localPosition
		});
		this._buttonClaim.transform.localPosition = this._buttonClaim.transform.localPosition + new Vector3(3000f, 0f, 0f);
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x0006F360 File Offset: 0x0006D560
	private IEnumerator AnimateIn()
	{
		yield return new WaitForFixedUpdate();
		float curDelay = this.BGAnimDelay;
		this._screenAnims.Add(AnimateScale.Do(this._bg, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._bg].scale, new EZAnimation.Interpolator(EZAnimation.linear), this.BGAnimDuration, curDelay, null, null));
		curDelay += this.BGAnimDuration;
		foreach (TweenAlpha a in this.DoAlphaAnimation(this._title.gameObject, this.TitleAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a);
		}
		this._screenAnims.Add(AnimateRotation.Do(this._levelCircleContainer, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelCircleContainer].rotation.eulerAngles, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelCircleAnimDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[0].SetActive(true);
			this._levelBGStrips[1].SetActive(true);
		})));
		curDelay += Mathf.Max(this.BGAnimDuration, this.LevelCircleAnimDuration + this.LevelCircleAnimDelay);
		this._screenAnims.Add(AnimateScale.Do(this._levelBG, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBG].scale, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGAnimDuration, curDelay, null, null));
		curDelay += this.LevelBGAnimDuration;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[0], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[0]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[1], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[1]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[2].SetActive(true);
			this._levelBGStrips[3].SetActive(true);
		})));
		float staggeredDelay = curDelay + this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[2], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[2]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[3], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[3]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._whiteBar, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._whiteBar].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.WhiteBarAnimDuration, curDelay, null, null));
		curDelay += Mathf.Max(this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime, this.WhiteBarAnimDuration);
		foreach (TweenAlpha a2 in this.DoAlphaAnimation(this._levelBGGradient, this.LevelBGGradientAnimation, curDelay))
		{
			this._alphaTweens.Add(a2);
		}
		base.StartCoroutine("DoSubtitleTypewriteEffect", curDelay);
		foreach (TweenAlpha a3 in this.DoAlphaAnimation(this._rewardInfo, this.MessageTextAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a3);
		}
		this._screenAnims.Add(AnimatePosition.Do(this._buttonShare, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._buttonShare].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.ButtonAnimDuration, curDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._buttonClaim, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._buttonClaim].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.ButtonAnimDuration, curDelay, null, null));
		yield return new WaitForFixedUpdate();
		this._animsRegistered = true;
		yield return null;
		yield break;
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x0006F37C File Offset: 0x0006D57C
	private void OnOpenScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnOpenLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x0006F390 File Offset: 0x0006D590
	private void OnCloseScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnCloseLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x0006F3A4 File Offset: 0x0006D5A4
	private void Update()
	{
		if (this._animsRegistered && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
		{
			this.FinishAnimations();
		}
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x0006F3D0 File Offset: 0x0006D5D0
	private void FinishAnimations()
	{
		base.StopCoroutine("DoSubtitleTypewriteEffect");
		TypewriterEffect component = this._subtitle.gameObject.GetComponent<TypewriterEffect>();
		if (null != component)
		{
			component.Complete();
		}
		else
		{
			this._subtitle.gameObject.SetActive(true);
		}
		foreach (EZAnimation ezanimation in this._screenAnims)
		{
			ezanimation.End();
		}
		foreach (TweenAlpha tweenAlpha in this._alphaTweens)
		{
			tweenAlpha.enabled = false;
			tweenAlpha.alpha = this._originalTransformVectors[tweenAlpha.gameObject].alpha;
		}
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x0006F4F0 File Offset: 0x0006D6F0
	private IEnumerator DoSubtitleTypewriteEffect(float delay)
	{
		yield return new WaitForSeconds(delay);
		GameObject go = this._subtitle.gameObject;
		go.SetActive(true);
		TypewriterEffect te = go.AddComponent<TypewriterEffect>();
		te.charsPerSecond = this.SubtitleTextTypingSpeed;
		te.enabled = true;
		yield break;
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0006F51C File Offset: 0x0006D71C
	private void CaptureOriginalAndSetAlpha(GameObject obj, float newAlpha)
	{
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			this._originalTransformVectors.Add(uiwidget.gameObject, new LevelUpUI.AnimTargetState
			{
				alpha = uiwidget.alpha
			});
			uiwidget.alpha = newAlpha;
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x0006F578 File Offset: 0x0006D778
	private List<TweenAlpha> DoAlphaAnimation(GameObject obj, float duration, float delay)
	{
		List<TweenAlpha> list = new List<TweenAlpha>();
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			TweenAlpha tweenAlpha = uiwidget.gameObject.AddComponent<TweenAlpha>();
			tweenAlpha.duration = duration;
			tweenAlpha.delay = delay;
			tweenAlpha.from = 0f;
			tweenAlpha.to = this._originalTransformVectors[uiwidget.gameObject].alpha;
			tweenAlpha.enabled = true;
			tweenAlpha.onFinished = delegate(UITweener tween)
			{
				global::UnityEngine.Object.Destroy(tween);
				this._alphaTweens.Remove(tween as TweenAlpha);
			};
			list.Add(tweenAlpha);
		}
		return list;
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x0006F618 File Offset: 0x0006D818
	private void Claim(GameObject caller)
	{
		global::EB.Debug.Log("LevelUpUI: Claim " + this._rewardValue, new object[0]);
		if (this._doShare)
		{
			return;
		}
		if (!this._claimed)
		{
			this._claimed = true;
			Profile.Instance.StartCoroutine(Profile.Instance.TimesLeveledUp());
		}
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x0006F678 File Offset: 0x0006D878
	private void Share(GameObject caller)
	{
		if (this._claimed)
		{
			return;
		}
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			string[] array = new string[] { "publish_actions" };
			Hub.Instance.FacebookManager.SDK.CheckPermissions(array, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					this._doShare = true;
					base.StartCoroutine(this.DoShare());
				}
				else
				{
					ScreenManager.Instance.HideBlockingOperationUI();
					GameObject gameObject2 = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject2 != null)
					{
						ConfirmationUI component2 = gameObject2.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParametersFB("ID_UI_FB_PERMISSION_TITLE", "ID_UI_FB_PERMISSION_WARNING_SHORT", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
						}
					}
				}
			}));
		}
		else
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			if (gameObject != null)
			{
				ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
				if (component != null)
				{
					component.SetParametersFB("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
				}
			}
		}
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x0006F744 File Offset: 0x0006D944
	private void ComingSoon(GameObject caller)
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x0006F754 File Offset: 0x0006D954
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		this._doShare = false;
		string title = Localizer.Format("ID_UI_LEVELUP_SHARE_TITLE", new object[0]);
		string subtitle = Localizer.Format("ID_UI_LEVELUP_SHARE_SUB", new object[0]);
		string desc = Localizer.Format("ID_UI_LEVELUP_SHARE_DESC", new object[]
		{
			Hub.Instance.FacebookManager.LocalUser.FirstName,
			this._levelLabel.text
		});
		string imageUrl = "https://s3-us-west-2.amazonaws.com/ffsix/fb_levelup_" + Misc.GetLocaleSuffix() + ".jpg";
		string linkUrl = "https://www.facebook.com/appcenter/ff-six-the-game";
		Hub.Instance.FacebookManager.SDK.StreamPost(title, subtitle, desc, imageUrl, linkUrl);
		ScreenManager.Instance.HideBlockingOperationUI();
		yield break;
	}

	// Token: 0x040011F7 RID: 4599
	public float fontScale3Digit = 50f;

	// Token: 0x040011F8 RID: 4600
	public float fontScale4Digit = 35f;

	// Token: 0x040011F9 RID: 4601
	public float BGAnimDuration = 0.3f;

	// Token: 0x040011FA RID: 4602
	public float BGAnimDelay;

	// Token: 0x040011FB RID: 4603
	public float TitleAnimDuration = 0.5f;

	// Token: 0x040011FC RID: 4604
	public float LevelCircleAnimDuration = 0.5f;

	// Token: 0x040011FD RID: 4605
	public float LevelCircleAnimDelay;

	// Token: 0x040011FE RID: 4606
	public float LevelBGGradientAnimation = 0.5f;

	// Token: 0x040011FF RID: 4607
	public float LevelBGAnimDuration = 0.5f;

	// Token: 0x04001200 RID: 4608
	public float LevelBGStripAnimationDuration = 0.5f;

	// Token: 0x04001201 RID: 4609
	public float LevelBGStripStaggerTime = 0.2f;

	// Token: 0x04001202 RID: 4610
	public int SubtitleTextTypingSpeed = 40;

	// Token: 0x04001203 RID: 4611
	public float WhiteBarAnimDuration = 0.5f;

	// Token: 0x04001204 RID: 4612
	public float WhiteBarTextAnimDuration = 0.5f;

	// Token: 0x04001205 RID: 4613
	public float MessageTextAnimDuration = 0.5f;

	// Token: 0x04001206 RID: 4614
	public float ButtonAnimDuration = 0.5f;

	// Token: 0x04001207 RID: 4615
	public float ButtonAnimStaggerTime = 0.25f;

	// Token: 0x04001208 RID: 4616
	private int _rewardValue;

	// Token: 0x04001209 RID: 4617
	private int _tokenRewardValue;

	// Token: 0x0400120A RID: 4618
	private bool _doShare;

	// Token: 0x0400120B RID: 4619
	private bool _animsRegistered;

	// Token: 0x0400120C RID: 4620
	public int numOfLevels;

	// Token: 0x0400120D RID: 4621
	private UILabel _title;

	// Token: 0x0400120E RID: 4622
	private UILabel _subtitle;

	// Token: 0x0400120F RID: 4623
	private GameObject _bg;

	// Token: 0x04001210 RID: 4624
	private GameObject _whiteBar;

	// Token: 0x04001211 RID: 4625
	private GameObject _levelCircleContainer;

	// Token: 0x04001212 RID: 4626
	private UILabel _levelLabel;

	// Token: 0x04001213 RID: 4627
	private GameObject _levelBGGradient;

	// Token: 0x04001214 RID: 4628
	private GameObject _levelBG;

	// Token: 0x04001215 RID: 4629
	private GameObject[] _levelBGStrips;

	// Token: 0x04001216 RID: 4630
	private GameObject _rewardInfo;

	// Token: 0x04001217 RID: 4631
	private UILabel _rewardValueLabel;

	// Token: 0x04001218 RID: 4632
	private UILabel _tokenRewardValueLabel;

	// Token: 0x04001219 RID: 4633
	private GameObject _buttonShare;

	// Token: 0x0400121A RID: 4634
	private GameObject _buttonClaim;

	// Token: 0x0400121B RID: 4635
	private Dictionary<GameObject, LevelUpUI.AnimTargetState> _originalTransformVectors = new Dictionary<GameObject, LevelUpUI.AnimTargetState>();

	// Token: 0x0400121C RID: 4636
	private List<EZAnimation> _screenAnims = new List<EZAnimation>();

	// Token: 0x0400121D RID: 4637
	private List<TweenAlpha> _alphaTweens = new List<TweenAlpha>();

	// Token: 0x0400121E RID: 4638
	private bool _claimed;

	// Token: 0x0200028E RID: 654
	private struct AnimTargetState
	{
		// Token: 0x04001220 RID: 4640
		public Vector3 position;

		// Token: 0x04001221 RID: 4641
		public Vector3 scale;

		// Token: 0x04001222 RID: 4642
		public Quaternion rotation;

		// Token: 0x04001223 RID: 4643
		public float alpha;
	}
}
