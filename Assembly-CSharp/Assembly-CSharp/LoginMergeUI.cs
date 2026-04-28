using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000294 RID: 660
public class LoginMergeUI : MonoBehaviour
{
	// Token: 0x0600124D RID: 4685 RVA: 0x00070E1C File Offset: 0x0006F01C
	public void SetData(Hashtable data)
	{
		this._data = data;
		this._email = Dot.String("email", data, string.Empty);
		UIUtils.SetLabelContents(base.gameObject, "LabelEmail", this._email);
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00070E54 File Offset: 0x0006F054
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		this._sliderButton = Util.GetObjectExactMatch(base.gameObject, "SliderButtons");
		this._initialButtonPos = this._sliderButton.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonForgotPassword");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnForgotPassword;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch2);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00070FD8 File Offset: 0x0006F1D8
	private void OnLogin(GameObject caller)
	{
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.MergeAccount(this._email, this.password, this._data);
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00071018 File Offset: 0x0006F218
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this._email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this._email);
		}
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x00071040 File Offset: 0x0006F240
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginMergeUI > OnBack", new object[0]);
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x0007105C File Offset: 0x0006F25C
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x0007106C File Offset: 0x0006F26C
	private bool HasValidData()
	{
		return !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x0007107C File Offset: 0x0006F27C
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x000710E0 File Offset: 0x0006F2E0
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x000710F0 File Offset: 0x0006F2F0
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x000710FC File Offset: 0x0006F2FC
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._sliderButton, EZAnimation.ANIM_MODE.To, this._initialButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x04001264 RID: 4708
	public Color disabledButtonTint;

	// Token: 0x04001265 RID: 4709
	private string password = string.Empty;

	// Token: 0x04001266 RID: 4710
	private Color defaultLoginButtonTint;

	// Token: 0x04001267 RID: 4711
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001268 RID: 4712
	private bool loginButtonEnabled = true;

	// Token: 0x04001269 RID: 4713
	private string _email = string.Empty;

	// Token: 0x0400126A RID: 4714
	private Hashtable _data;

	// Token: 0x0400126B RID: 4715
	private GameObject _slider;

	// Token: 0x0400126C RID: 4716
	private GameObject _sliderButton;

	// Token: 0x0400126D RID: 4717
	public float keyboardSlideValue = 155f;

	// Token: 0x0400126E RID: 4718
	public float buttonSlideValue = 45f;

	// Token: 0x0400126F RID: 4719
	private Vector3 _initialSliderPos;

	// Token: 0x04001270 RID: 4720
	private Vector3 _initialButtonPos;
}
