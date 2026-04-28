using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200026B RID: 619
public class DownloadingUI : MonoBehaviour
{
	// Token: 0x17000295 RID: 661
	// (get) Token: 0x060010C2 RID: 4290 RVA: 0x00065DC4 File Offset: 0x00063FC4
	// (set) Token: 0x060010C3 RID: 4291 RVA: 0x00065DCC File Offset: 0x00063FCC
	public bool DisableSetAlphaBackOnDisable { get; set; }

	// Token: 0x060010C4 RID: 4292 RVA: 0x00065DD8 File Offset: 0x00063FD8
	private void Awake()
	{
		this.DisableSetAlphaBackOnDisable = false;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00065DE4 File Offset: 0x00063FE4
	private void Start()
	{
		this._loadingLabel = base.gameObject.GetComponentInChildren<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x00065E58 File Offset: 0x00064058
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x00065E68 File Offset: 0x00064068
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		if (!this.DisableSetAlphaBackOnDisable)
		{
			this.SetAlphaBack();
		}
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00065E88 File Offset: 0x00064088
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

	// Token: 0x060010C9 RID: 4297 RVA: 0x00065F00 File Offset: 0x00064100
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

	// Token: 0x060010CA RID: 4298 RVA: 0x00065F1C File Offset: 0x0006411C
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

	// Token: 0x060010CB RID: 4299 RVA: 0x00066008 File Offset: 0x00064208
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x040010B9 RID: 4281
	private float startTime;

	// Token: 0x040010BA RID: 4282
	private bool doClose;

	// Token: 0x040010BB RID: 4283
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x040010BC RID: 4284
	private UILabel _loadingLabel;

	// Token: 0x040010BD RID: 4285
	private GameObject _loadingBar;

	// Token: 0x040010BE RID: 4286
	private GameObject _kabamLogo;

	// Token: 0x040010BF RID: 4287
	private GameObject _bg;

	// Token: 0x040010C0 RID: 4288
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x040010C1 RID: 4289
	public float TimeBetweenAnimation = 0.3f;
}
