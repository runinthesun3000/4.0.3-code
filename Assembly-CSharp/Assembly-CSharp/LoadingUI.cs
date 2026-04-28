using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200028F RID: 655
public class LoadingUI : MonoBehaviour
{
	// Token: 0x06001213 RID: 4627 RVA: 0x0006F860 File Offset: 0x0006DA60
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label_Loading");
		this._loadingLabel = objectExactMatch.GetComponent<UILabel>();
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Label_Tip");
		this._tipLabel = objectExactMatch2.GetComponent<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this._tipBG = Util.GetObjectExactMatch(base.gameObject, "tip_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x0006F920 File Offset: 0x0006DB20
	public void Show(bool show)
	{
		if (show)
		{
			this._loadingLabel.text = "ID_UI_LOADING";
			this._loadingLabel.MarkAsChanged();
			this.ToggleLoadingScreenGameObjs();
			this.startTime = global::UnityEngine.Time.time;
			NGUITools.SetActive(base.gameObject, show);
			this.doClose = false;
			string randomLocalizedTip = LoadingTipDB.GetRandomLocalizedTip();
			bool flag = !string.IsNullOrEmpty(randomLocalizedTip) && Setup.Instance.FirstLoadingScreenDisplayed;
			this._tipLabel.text = ((!flag) ? string.Empty : randomLocalizedTip);
			this._tipBG.SetActive(flag);
			Setup.Instance.FirstLoadingScreenDisplayed = true;
		}
		else
		{
			this.doClose = true;
		}
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x0006F9D0 File Offset: 0x0006DBD0
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x0006F9E0 File Offset: 0x0006DBE0
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		this.SetAlphaBack();
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0006F9F4 File Offset: 0x0006DBF4
	private void SetAlphaBack()
	{
		foreach (TweenColor tweenColor in this.tweenColorItems)
		{
			tweenColor.enabled = false;
			if (tweenColor.gameObject != null)
			{
				UISprite uisprite = Util.FindComponent<UISprite>(tweenColor.gameObject);
				if (uisprite != null)
				{
					Color color = uisprite.color;
					color.a = 0f;
					uisprite.color = color;
				}
			}
		}
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x0006FA6C File Offset: 0x0006DC6C
	private IEnumerator GlowAnimation()
	{
		for (;;)
		{
			foreach (TweenColor tween in this.tweenColorItems)
			{
				if (!tween.enabled)
				{
					tween.enabled = true;
				}
				tween.Play(true);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
			foreach (TweenColor tween2 in this.tweenColorItems)
			{
				tween2.Play(false);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
		}
		yield break;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x0006FA88 File Offset: 0x0006DC88
	private void ToggleLoadingScreenGameObjs()
	{
		if (!Setup.Instance.FirstLoadingScreenDisplayed)
		{
			this._loadingBar.GetComponent<UIAnchor>().enabled = true;
			this._loadingBar.GetComponent<UIAnchor>().relativeOffset = new Vector2(-75f, 75f);
			this._loadingBar.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			NGUITools.SetActive(this._loadingLabel.gameObject, false);
			NGUITools.SetActive(this._kabamLogo, true);
		}
		else
		{
			this._loadingBar.transform.localScale = Vector3.one;
			this._loadingBar.GetComponent<UIAnchor>().enabled = false;
			this._loadingBar.transform.localPosition = this._loadingBarMiddleLocation;
			NGUITools.SetActive(this._loadingLabel.gameObject, true);
			NGUITools.SetActive(this._kabamLogo, false);
		}
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x0006FB74 File Offset: 0x0006DD74
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x04001224 RID: 4644
	private float startTime;

	// Token: 0x04001225 RID: 4645
	private bool doClose;

	// Token: 0x04001226 RID: 4646
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x04001227 RID: 4647
	private UILabel _loadingLabel;

	// Token: 0x04001228 RID: 4648
	private UILabel _tipLabel;

	// Token: 0x04001229 RID: 4649
	private GameObject _loadingBar;

	// Token: 0x0400122A RID: 4650
	private GameObject _kabamLogo;

	// Token: 0x0400122B RID: 4651
	private GameObject _bg;

	// Token: 0x0400122C RID: 4652
	private GameObject _tipBG;

	// Token: 0x0400122D RID: 4653
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x0400122E RID: 4654
	public float TimeBetweenAnimation = 0.3f;
}
