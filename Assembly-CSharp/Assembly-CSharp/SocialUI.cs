using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002DE RID: 734
public class SocialUI : MonoBehaviour
{
	// Token: 0x060015CC RID: 5580 RVA: 0x0009446C File Offset: 0x0009266C
	private void Start()
	{
		this._sliderGameObj = Util.GetObjectExactMatch(base.gameObject, "Content");
		base.gameObject.GetComponent<UIAnchor>().uiCamera = base.transform.root.GetComponentInChildren<Camera>();
		this._sliderGameObj.transform.localPosition = new Vector3(-87f, 0f, 0f);
		UIEventListener uieventListener = UIEventListener.Get(this._button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnTabClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this._button.gameObject);
		uieventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener2.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
		UIEventListener uieventListener3 = UIEventListener.Get(this._button.gameObject);
		uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.OnPress));
		this.cameraRotation = (CameraRotation)global::UnityEngine.Object.FindObjectOfType(typeof(CameraRotation));
		this._button.isEnabled = true;
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x0009458C File Offset: 0x0009278C
	private void Update()
	{
		if (this._totalTimeSinceOpened > this._autoCloseTime)
		{
			if (this._sliderOpen)
			{
				this.ToggleSlider();
			}
		}
		else
		{
			this._totalTimeSinceOpened += global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x000945C8 File Offset: 0x000927C8
	private void OnDrag(GameObject caller, Vector2 dir)
	{
		this.cameraRotation.DisableInput();
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this.ToggleSlider();
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
		}
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x0009461C File Offset: 0x0009281C
	private IEnumerator EnableSwipe()
	{
		yield return new WaitForSeconds(0.3f);
		this._hasMoved = false;
		yield break;
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x00094638 File Offset: 0x00092838
	private void OnTabClicked(GameObject caller)
	{
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
			this.ToggleSlider();
			this._totalTimeSinceOpened = 0f;
		}
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00094678 File Offset: 0x00092878
	private void OnPress(GameObject caller, bool isPressed)
	{
		if (!isPressed)
		{
			this.cameraRotation.EnableInput();
			this._hasStoppedDragging = true;
		}
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x00094694 File Offset: 0x00092894
	private void ToggleSlider()
	{
		if (this._sliderOpen)
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(-87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.1f, 0f, null, null);
		}
		this._hasStoppedDragging = false;
		this._sliderOpen = !this._sliderOpen;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x0009473C File Offset: 0x0009293C
	private void OnFriendsClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x00094750 File Offset: 0x00092950
	private void OnLeaderboardClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x00094764 File Offset: 0x00092964
	private void OnMessagesClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00094778 File Offset: 0x00092978
	private void OnTournamentClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x0009478C File Offset: 0x0009298C
	private void ShowComingSoon()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
		}
		ScreenManager.Instance.ShowComingSoon(true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableInput");
			}
		});
	}

	// Token: 0x04001607 RID: 5639
	public float _autoCloseTime = 5f;

	// Token: 0x04001608 RID: 5640
	private GameObject _sliderGameObj;

	// Token: 0x04001609 RID: 5641
	private bool _sliderOpen;

	// Token: 0x0400160A RID: 5642
	private string _currentSocialTabScreen = string.Empty;

	// Token: 0x0400160B RID: 5643
	private float _totalTimeSinceOpened;

	// Token: 0x0400160C RID: 5644
	public UIButton _button;

	// Token: 0x0400160D RID: 5645
	private bool _hasMoved;

	// Token: 0x0400160E RID: 5646
	private bool _hasStoppedDragging = true;

	// Token: 0x0400160F RID: 5647
	private CameraRotation cameraRotation;
}
