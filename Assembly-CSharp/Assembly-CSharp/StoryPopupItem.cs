using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002E4 RID: 740
public class StoryPopupItem : MonoBehaviour
{
	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06001603 RID: 5635 RVA: 0x00095E2C File Offset: 0x0009402C
	// (set) Token: 0x06001604 RID: 5636 RVA: 0x00095E34 File Offset: 0x00094034
	public Vector3 CurrentPosition
	{
		get
		{
			return this._currentPosition;
		}
		set
		{
			this._currentPosition = value;
		}
	}

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06001605 RID: 5637 RVA: 0x00095E40 File Offset: 0x00094040
	// (set) Token: 0x06001606 RID: 5638 RVA: 0x00095E48 File Offset: 0x00094048
	public StoryPopupItem.STORY_POPUP_ANCHOR_TYPE CurrentAnchorType
	{
		get
		{
			return this._currentAnchor;
		}
		set
		{
			this._currentAnchor = value;
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06001607 RID: 5639 RVA: 0x00095E54 File Offset: 0x00094054
	public StoryPopupItem.StoryPopupInfo ScreenInfo
	{
		get
		{
			return this._storyPopupInfo;
		}
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x00095E5C File Offset: 0x0009405C
	public void Init(StoryPopupItem.StoryPopupInfo info)
	{
		this._isAnimating = false;
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._storyPopupInfo = info;
		this._dialogue.text = info._text;
		this.LoadPortraitTexture();
		this._callbackScreen = info._callBackGameObj.GetComponent<StoryPopupUI>();
		this._uiAnchor = base.gameObject.GetComponent<UIAnchor>();
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			this._portrait.transform.localScale = new Vector3(256f, 256f, 1f);
		}
		else
		{
			this._CurrentRide.text = Localizer.GetString("ID_UI_STORY_INTRO_CURRENT_RIDE");
			this.LoadThumbnailTexture();
		}
		this._name.text = info._name.ToUpper();
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00095F38 File Offset: 0x00094138
	public void SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor, float relativeYOffset)
	{
		if (this._uiAnchor == null)
		{
			return;
		}
		this._currentAnchor = anchor;
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopLeft;
				this._uiAnchor.relativeOffset = new Vector2(0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopLeft;
				this._name.pivot = UIWidget.Pivot.TopLeft;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			else
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopRight;
				this._uiAnchor.relativeOffset = new Vector2(-0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopRight;
				this._name.pivot = UIWidget.Pivot.TopRight;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			this._portrait.color = new Color(1f, 1f, 1f, 0f);
			this._portraitOutline.color = new Color(1f, 1f, 1f, 0f);
		}
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x000960F8 File Offset: 0x000942F8
	public void SetYOffset(float offset)
	{
		this._uiAnchor.relativeOffset = new Vector2(this._uiAnchor.relativeOffset.x, offset);
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x0009611C File Offset: 0x0009431C
	private void SetNewScaleAndPosition(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor)
	{
		if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
			this._portraitObject.transform.parent = this._portraitAnchorLeft.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorLeft, "DialogueAnchor").transform;
		}
		else
		{
			this._portraitObject.transform.parent = this._portraitAnchorRight.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorRight, "DialogueAnchor").transform;
		}
		this._portraitObject.transform.localPosition = Vector3.zero;
		this._dialogueObject.transform.localPosition = Vector3.zero;
		float y = this._dialogue.relativeSize.y;
		global::EB.Debug.Log(y, new object[0]);
		bool flag = anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT;
		float num = 5.7f;
		if (y > num)
		{
			float num2 = y - num;
			float num3 = 300f + num2 * 30f;
			float num4 = -30f * num2;
			this._FrontBG.transform.localScale = new Vector3(1368f, num3, 0f);
			this._FrontBG.transform.localPosition = new Vector3(0f, num4, 1f);
			return;
		}
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x0009627C File Offset: 0x0009447C
	public void ToggleVisible(bool visible)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._callbackScreen.ActivePopups.Add(this);
			this._isAnimating = true;
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine("AnimateInSmall", 0f);
			}
		}
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00096304 File Offset: 0x00094504
	public void ToggleVisible(bool visible, float delay)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._isAnimating = true;
			this._callbackScreen.ActivePopups.Add(this);
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine(this.AnimateInSmall(delay));
			}
		}
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00096384 File Offset: 0x00094584
	private void OnSlideBg(EZAnimation anim)
	{
		if (this._flareObject == null)
		{
			global::EB.Debug.LogWarning("StoryPopupUI.OnSlideBg : aborting on null reference detection", new object[0]);
			return;
		}
		NGUITools.SetActive(this._flareObject, true);
		AnimateScale.Do(this._flareObject, EZAnimation.ANIM_MODE.To, new Vector3(this._flareObject.transform.localScale.x * 100f, 0f, this._flareObject.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, new global::EB.Action<EZAnimation>(this.OnFlare));
		LerpAlphaAnimation component = this._flareObject.GetComponent<LerpAlphaAnimation>();
		component.animationDuration = this._flareDuration;
		component.BeginAnimation();
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x00096450 File Offset: 0x00094650
	private void OnFlare(EZAnimation anim)
	{
		if (this._animSmall)
		{
			if (this._FrontBG)
			{
				AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleSmallBg));
			}
		}
		else
		{
			this._portrait.gameObject.SetActive(true);
			UIPanel component = this._portraitObject.GetComponent<UIPanel>();
			if (component != null)
			{
				base.StartCoroutine(this.AnimateMask(component, new Vector4(0f, 0f, 0f, 20f), new Vector4(0f, 0f, 0f, 520f), this._scaleUpDuraton, this._scaleUpDelay));
			}
			AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleBigBg));
		}
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x00096578 File Offset: 0x00094778
	private IEnumerator AnimateMask(UIPanel panel, Vector4 startClip, Vector4 endClip, float duration, float delay)
	{
		yield return new WaitForSeconds(delay);
		float time = 0f;
		while (time < duration)
		{
			panel.clipRange = Vector4.Lerp(startClip, endClip, time / duration);
			time += global::UnityEngine.Time.fixedDeltaTime;
			yield return new WaitForFixedUpdate();
		}
		panel.clipRange = endClip;
		yield break;
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x000965D8 File Offset: 0x000947D8
	private void OnScaleSmallBg(EZAnimation anim)
	{
		if (this._StripBG != null)
		{
			Vector3 localPosition = this._StripBG.transform.localPosition;
			this._StripBG.transform.localPosition += Vector3.right * (float)Screen.width;
			NGUITools.SetActive(this._StripBG.gameObject, true);
			AnimatePosition.Do(this._StripBG.gameObject, EZAnimation.ANIM_MODE.FromTo, localPosition + new Vector3(1368f, 0f, 0f), localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, null);
		}
		if (this._portraitObject != null)
		{
			StampAnimation component = this._portraitObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
		this._isAnimating = false;
		if (this._name != null && this._dialogue != null)
		{
			TypewriterEffect typewriterEffect = this._name.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			typewriterEffect = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			if (this._dialogueObject != null)
			{
				NGUITools.SetActive(this._dialogueObject, true);
			}
		}
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00096738 File Offset: 0x00094938
	private void OnScaleBigBg(EZAnimation anim)
	{
		if (this._thumbnailObject != null && !string.IsNullOrEmpty(this._storyPopupInfo._thumbnailName))
		{
			StampAnimation component = this._thumbnailObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				global::EB.Debug.LogWarning("Start car thumbnail stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component, this._thumbnailStampDelay, this._portraitAudio));
			}
		}
		if (this._name != null)
		{
			StampAnimation component2 = this._name.gameObject.GetComponent<StampAnimation>();
			if (component2 != null)
			{
				global::EB.Debug.LogWarning("Start name stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component2, this._nameStampDelay, this._portraitAudio));
			}
		}
		base.StartCoroutine(this.StartDialogTyping());
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00096814 File Offset: 0x00094A14
	private IEnumerator StartStamping(StampAnimation stampAnim, float delay, AudioEvent e)
	{
		yield return new WaitForSeconds(delay);
		this._audioEmitter.Play(e);
		stampAnim.Begin(1f, false);
		yield break;
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x0009685C File Offset: 0x00094A5C
	private IEnumerator StartDialogTyping()
	{
		this._isAnimating = false;
		yield return new WaitForSeconds(this._dialogueTypingDelay);
		if (this._CurrentRide != null)
		{
			NGUITools.SetActive(this._CurrentRide.gameObject, true);
			TypewriterEffect typewriter = this._CurrentRide.gameObject.AddComponent<TypewriterEffect>();
			typewriter.charsPerSecond = 125;
			yield return new WaitForSeconds(0.1f);
		}
		if (this._dialogue != null)
		{
			NGUITools.SetActive(this._dialogue.gameObject, true);
			TypewriterEffect typewriter2 = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriter2.charsPerSecond = 125;
			global::EB.Debug.LogWarning("Start typewriter effect", new object[0]);
		}
		yield break;
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x00096878 File Offset: 0x00094A78
	private IEnumerator AnimateInSmall(float delay)
	{
		global::EB.Debug.LogWarning("Start AnimateInSmall", new object[0]);
		this._audioEmitter.Play(this._in);
		this._animSmall = true;
		NGUITools.SetActive(this._dialogueObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._StripBG.gameObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._portraitOutline.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		yield return new WaitForSeconds(0.2f + delay);
		if (this._uiAnchor.enabled)
		{
			this._uiAnchor.enabled = false;
		}
		this._portraitAnchorLeft.GetComponent<UIAnchor>().enabled = false;
		this._portraitAnchorRight.GetComponent<UIAnchor>().enabled = false;
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.2f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
		this._portraitOrigPosition = this._portraitObject.transform.localPosition;
		if (this._currentAnchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
		}
		this._portrait.color = new Color(1f, 1f, 1f, 1f);
		this._portraitOutline.color = new Color(1f, 1f, 1f, 1f);
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(0.2f);
		global::EB.Debug.LogWarning("End AnimateInSmall", new object[0]);
		yield break;
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x000968A4 File Offset: 0x00094AA4
	private void AnimateInBig()
	{
		this._audioEmitter.Play(this._in);
		global::EB.Debug.LogWarning("AnimateInBig", new object[0]);
		this._animSmall = false;
		NGUITools.SetActive(this._dialogue.gameObject, false);
		NGUITools.SetActive(this._CurrentRide.gameObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._name.gameObject, false);
		NGUITools.SetActive(this._thumbnailObject, false);
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.1f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x00096A4C File Offset: 0x00094C4C
	public void AnimateOutBig()
	{
		this._audioEmitter.Play(this._out);
		AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(base.transform.localScale.x, 0f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x00096AB4 File Offset: 0x00094CB4
	private void LoadPortraitTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x00096AE0 File Offset: 0x00094CE0
	private void LoadThumbnailTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x00096B0C File Offset: 0x00094D0C
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupThumbnailTexturePath);
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x00096B3C File Offset: 0x00094D3C
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x00096B58 File Offset: 0x00094D58
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._portrait.mainTexture = texture;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x0600161D RID: 5661 RVA: 0x00096B74 File Offset: 0x00094D74
	private string StoryPopupTexturePath
	{
		get
		{
			return "ui_portraits/" + this._storyPopupInfo._spriteName;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x0600161E RID: 5662 RVA: 0x00096B8C File Offset: 0x00094D8C
	private string StoryPopupThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this._storyPopupInfo._thumbnailName;
		}
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00096BA4 File Offset: 0x00094DA4
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x04001635 RID: 5685
	private StoryPopupItem.STORY_POPUP_ANCHOR_TYPE _currentAnchor;

	// Token: 0x04001636 RID: 5686
	public UILabel _name;

	// Token: 0x04001637 RID: 5687
	public UILabel _dialogue;

	// Token: 0x04001638 RID: 5688
	public UILabel _CurrentRide;

	// Token: 0x04001639 RID: 5689
	public UITexture _portrait;

	// Token: 0x0400163A RID: 5690
	public UISprite _portraitOutline;

	// Token: 0x0400163B RID: 5691
	public GameObject _portraitObject;

	// Token: 0x0400163C RID: 5692
	public GameObject _dialogueObject;

	// Token: 0x0400163D RID: 5693
	public UISprite _FrontBG;

	// Token: 0x0400163E RID: 5694
	public UISprite _StripBG;

	// Token: 0x0400163F RID: 5695
	public GameObject _fader;

	// Token: 0x04001640 RID: 5696
	public UITexture _thumbnail;

	// Token: 0x04001641 RID: 5697
	public GameObject _thumbnailObject;

	// Token: 0x04001642 RID: 5698
	public GameObject _flareObject;

	// Token: 0x04001643 RID: 5699
	public GameObject _portraitAnchorLeft;

	// Token: 0x04001644 RID: 5700
	public GameObject _portraitAnchorRight;

	// Token: 0x04001645 RID: 5701
	private StoryPopupUI _callbackScreen;

	// Token: 0x04001646 RID: 5702
	private StoryPopupItem.StoryPopupInfo _storyPopupInfo;

	// Token: 0x04001647 RID: 5703
	private UIAnchor _uiAnchor;

	// Token: 0x04001648 RID: 5704
	private Vector2 _originalAnchorOffset;

	// Token: 0x04001649 RID: 5705
	private Vector3 _dialogueBGOrigScale;

	// Token: 0x0400164A RID: 5706
	private Vector3 _portraitOrigPosition;

	// Token: 0x0400164B RID: 5707
	private Vector3 _bgOrigPosition;

	// Token: 0x0400164C RID: 5708
	private Vector3 _currentPosition;

	// Token: 0x0400164D RID: 5709
	public bool HasMovedToPosition;

	// Token: 0x0400164E RID: 5710
	public bool AfterBigItem;

	// Token: 0x0400164F RID: 5711
	private Vector3 _origBgScale;

	// Token: 0x04001650 RID: 5712
	private Vector3 _startingBgScale;

	// Token: 0x04001651 RID: 5713
	private bool _animSmall;

	// Token: 0x04001652 RID: 5714
	public float _slideInDuration = 0.3f;

	// Token: 0x04001653 RID: 5715
	public float _slideInDelay;

	// Token: 0x04001654 RID: 5716
	public float _flareDuration = 0.75f;

	// Token: 0x04001655 RID: 5717
	public float _flareDelay;

	// Token: 0x04001656 RID: 5718
	public float _scaleUpDuraton = 0.3f;

	// Token: 0x04001657 RID: 5719
	public float _scaleUpDelay;

	// Token: 0x04001658 RID: 5720
	public float _thumbnailStampDelay = 1f;

	// Token: 0x04001659 RID: 5721
	public float _nameStampDelay;

	// Token: 0x0400165A RID: 5722
	public float _dialogueTypingDelay = 1.5f;

	// Token: 0x0400165B RID: 5723
	public AudioEvent _in;

	// Token: 0x0400165C RID: 5724
	public AudioEvent _whooshIn;

	// Token: 0x0400165D RID: 5725
	public AudioEvent _out;

	// Token: 0x0400165E RID: 5726
	public AudioEvent _portraitAudio;

	// Token: 0x0400165F RID: 5727
	public AudioEvent _nameAudio;

	// Token: 0x04001660 RID: 5728
	private AudioEmitter _audioEmitter;

	// Token: 0x04001661 RID: 5729
	public bool _isAnimating;

	// Token: 0x020002E5 RID: 741
	public struct StoryPopupInfo
	{
		// Token: 0x04001662 RID: 5730
		public string _spriteName;

		// Token: 0x04001663 RID: 5731
		public string _text;

		// Token: 0x04001664 RID: 5732
		public string _size;

		// Token: 0x04001665 RID: 5733
		public string _name;

		// Token: 0x04001666 RID: 5734
		public string _thumbnailName;

		// Token: 0x04001667 RID: 5735
		public GameObject _callBackGameObj;
	}

	// Token: 0x020002E6 RID: 742
	public enum STORY_POPUP_ANCHOR_TYPE
	{
		// Token: 0x04001669 RID: 5737
		LEFT,
		// Token: 0x0400166A RID: 5738
		RIGHT
	}
}
