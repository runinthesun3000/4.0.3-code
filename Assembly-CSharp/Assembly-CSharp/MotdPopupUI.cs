using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200029D RID: 669
public class MotdPopupUI : PopupScript
{
	// Token: 0x060012E8 RID: 4840 RVA: 0x00077D54 File Offset: 0x00075F54
	private void Start()
	{
		base.OnStart();
		this._messages = new List<GameObject>();
		this._tabs = new List<MotdPopupTab>();
		this.InitButtons();
		this._messageContainer = Util.GetObjectExactMatch(base.gameObject, "Messages");
		string text = this.InitMessages();
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		this.InitTabs();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = text.ToUpper();
			uilabel.enabled = true;
		}
		this._animatingOut = false;
		this._animatingIn = false;
		this._lastScrollTime = global::UnityEngine.Time.time;
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x00077E0C File Offset: 0x0007600C
	private string InitMessages()
	{
		List<MOTDTemplate> templates = Hub.Instance.MOTDManager.Templates;
		int num = 0;
		foreach (MOTDTemplate motdtemplate in templates)
		{
			GameObject gameObject = null;
			foreach (GameObject gameObject2 in this._motdItemPrefabs)
			{
				if (gameObject2.name.ToLower() == motdtemplate.Name.ToLower())
				{
					gameObject = gameObject2;
					break;
				}
			}
			if (gameObject != null)
			{
				GameObject gameObject3 = NGUITools.AddChild(this._messageContainer, gameObject);
				gameObject3.name = string.Format("motd_item_[{0}]", num++);
				gameObject3.transform.localPosition = Vector3.back * 5f + Vector3.right * 2000f;
				MotdPopupItem component = gameObject3.GetComponent<MotdPopupItem>();
				if (component != null)
				{
					component.Init(motdtemplate, this);
				}
				this._messages.Add(gameObject3);
			}
		}
		if (this._messages.Count > 0)
		{
			this._messages[0].transform.localPosition = Vector3.back * 5f;
			MotdPopupItem component2 = this._messages[0].GetComponent<MotdPopupItem>();
			if (component2 != null)
			{
				component2.OnDisplay();
			}
		}
		this._messageIndex = 0;
		return (templates.Count <= 0) ? string.Empty : templates[0].Title;
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x00077FE8 File Offset: 0x000761E8
	private void InitTabs()
	{
		if (this._messages.Count > 1)
		{
			int num = 0;
			float num2 = -1f * this._tabSpace * (float)(this._messages.Count - 1) / 2f;
			foreach (GameObject gameObject in this._messages)
			{
				GameObject gameObject2 = NGUITools.AddChild(this._tabContainer, this._tabPrefab);
				gameObject2.name = string.Format("motd_tab_[{0}]", num);
				gameObject2.transform.localPosition = new Vector3(num2 + (float)num * this._tabSpace, 0f, 0f);
				MotdPopupTab component = gameObject2.GetComponent<MotdPopupTab>();
				component.Disable();
				this._tabs.Add(component);
				num++;
			}
			this._tabs[0].Enable();
		}
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00078100 File Offset: 0x00076300
	private void InitButtons()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnButtonPress;
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = "ID_UI_COMMON_OK";
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnButtonPress;
			UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel2.text = "ID_UI_CONFIRMATION_CANCEL";
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000781A4 File Offset: 0x000763A4
	protected override void OnClose()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["title"] = this.InitMessages();
		Telemetry.Event("custom/motd_dismiss", 1, hashtable);
		base.OnClose();
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x000781DC File Offset: 0x000763DC
	private void OnButtonPress(GameObject caller)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["title"] = this.InitMessages();
		Telemetry.Event("custom/motd_action", 1, hashtable);
		base.ClosePopup();
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00078214 File Offset: 0x00076414
	private void OnDrag(Vector2 delta)
	{
		if (delta.x > this._deadzone)
		{
			if (this.CanAnimate())
			{
				this.AnimateRight();
			}
		}
		else if (delta.x < -this._deadzone && this.CanAnimate())
		{
			this.AnimateLeft();
		}
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x00078270 File Offset: 0x00076470
	private bool CanAnimate()
	{
		bool flag = this._animatingIn || this._animatingOut;
		return this._messages.Count > 1 && !flag;
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x000782AC File Offset: 0x000764AC
	private void AnimateLeft()
	{
		int messageIndex = this._messageIndex;
		this._messageIndex = ((this._messageIndex != this._messages.Count - 1) ? (this._messageIndex + 1) : 0);
		Vector3 vector = new Vector3(-2000f, 0f, 0f);
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(2000f, 0f, 0f);
		this.Animate(messageIndex, this._messageIndex, vector, zero, vector2);
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x00078330 File Offset: 0x00076530
	private void AnimateRight()
	{
		int messageIndex = this._messageIndex;
		this._messageIndex = ((this._messageIndex != 0) ? (this._messageIndex - 1) : (this._messages.Count - 1));
		Vector3 vector = new Vector3(2000f, 0f, 0f);
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(-2000f, 0f, 0f);
		this.Animate(messageIndex, this._messageIndex, vector, zero, vector2);
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x000783B4 File Offset: 0x000765B4
	private void Animate(int currentIndex, int newIndex, Vector3 scrollOffLoc, Vector3 visibleLoc, Vector3 scrollOnLoc)
	{
		this._lastScrollTime = global::UnityEngine.Time.time;
		this._animatingOut = true;
		AnimatePosition.Do(this._messages[currentIndex], EZAnimation.ANIM_MODE.FromTo, visibleLoc, scrollOffLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
		{
			this._animatingOut = false;
			this._lastScrollTime = global::UnityEngine.Time.time;
		}));
		this._animatingIn = true;
		AnimatePosition.Do(this._messages[newIndex], EZAnimation.ANIM_MODE.FromTo, scrollOnLoc, visibleLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
		{
			this._animatingIn = false;
			this._lastScrollTime = global::UnityEngine.Time.time;
			this._tabs[currentIndex].Disable();
			this._tabs[newIndex].Enable();
			MotdPopupItem component = this._messages[newIndex].GetComponent<MotdPopupItem>();
			if (component != null)
			{
				component.OnDisplay();
			}
		}));
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x00078480 File Offset: 0x00076680
	private void Update()
	{
		if (this.CanAnimate() && global::UnityEngine.Time.time - this._lastScrollTime > this._autoScrollInterval)
		{
			this.AnimateLeft();
		}
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x000784B8 File Offset: 0x000766B8
	protected override void OnDestroy()
	{
		WebViewCallbacks.ExecuteOnURL = null;
	}

	// Token: 0x040012FB RID: 4859
	private GameObject _messageContainer;

	// Token: 0x040012FC RID: 4860
	private GameObject _tabContainer;

	// Token: 0x040012FD RID: 4861
	public GameObject[] _motdItemPrefabs;

	// Token: 0x040012FE RID: 4862
	public GameObject _tabPrefab;

	// Token: 0x040012FF RID: 4863
	public float _deadzone = 10f;

	// Token: 0x04001300 RID: 4864
	public float _tabSpace = 30f;

	// Token: 0x04001301 RID: 4865
	private List<GameObject> _messages;

	// Token: 0x04001302 RID: 4866
	private List<MotdPopupTab> _tabs;

	// Token: 0x04001303 RID: 4867
	private int _messageIndex;

	// Token: 0x04001304 RID: 4868
	private bool _animatingOut;

	// Token: 0x04001305 RID: 4869
	private bool _animatingIn;

	// Token: 0x04001306 RID: 4870
	public float _autoScrollInterval = 5f;

	// Token: 0x04001307 RID: 4871
	private float _lastScrollTime;
}
