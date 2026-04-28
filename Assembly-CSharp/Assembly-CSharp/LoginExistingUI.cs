using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000293 RID: 659
public class LoginExistingUI : MonoBehaviour
{
	// Token: 0x06001237 RID: 4663 RVA: 0x000705AC File Offset: 0x0006E7AC
	public void SetEmail(string email)
	{
		this.email = email;
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x000705B8 File Offset: 0x0006E7B8
	public void SetPassword(string password)
	{
		this.password = password;
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x000705C4 File Offset: 0x0006E7C4
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginExistingUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x000705E4 File Offset: 0x0006E7E4
	public void ShowGuestLoginButton()
	{
		NGUITools.SetActive(this._buttonPlayAsGuest, true);
		NGUITools.SetActive(this._noAccountLabel, true);
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x00070600 File Offset: 0x0006E800
	private void Awake()
	{
		this._buttonPlayAsGuest = Util.GetObjectExactMatch(base.gameObject, "ButtonPlayAsGuest");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(this._buttonPlayAsGuest);
		buttonScript.onButtonClick += this.OnPlayAsGuest;
		NGUITools.SetActive(this._buttonPlayAsGuest, false);
		this._buttonCreateNew = Util.GetObjectExactMatch(base.gameObject, "ButtonCreateNew");
		ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(this._buttonCreateNew);
		buttonScript2.onButtonClick += this.OnCreateNew;
		this._noAccountLabel = Util.GetObjectExactMatch(base.gameObject, "NoAccountLabel");
		this._buttonFacebook = Util.GetObjectExactMatch(base.gameObject, "ButtonFacebook");
		if (this._buttonFacebook != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(this._buttonFacebook);
			buttonScript3.onButtonClick += this.OnLoginFacebook;
		}
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x000706DC File Offset: 0x0006E8DC
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		this._sliderButton = Util.GetObjectExactMatch(base.gameObject, "SliderButtons");
		this._initialButtonPos = this._sliderButton.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		GameObject gameObject2 = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(gameObject2);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonForgotPassword");
		gameObject2 = Util.GetObjectExactMatch(gameObject, "Background");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		this.pwdButtonBackground = Util.FindComponent<UISlicedSprite>(gameObject2);
		this.pwdButtonQuestionMark = Util.GetObjectExactMatch(gameObject, "Label").GetComponent<UILabel>();
		buttonScript.onButtonClick += this.OnForgotPassword;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject gameObject3 = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(gameObject3);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitEmail));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForEmail);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject3 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		uiinput = Util.FindComponent<UIInput>(gameObject3);
		UIInput uiinput4 = uiinput;
		uiinput4.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput4.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput5 = uiinput;
		uiinput5.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput5.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this._closing = false;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x00070910 File Offset: 0x0006EB10
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		global::EB.Debug.Log("> LoginExistingUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.LoginEmail(this.email, this.password);
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00070960 File Offset: 0x0006EB60
	private void OnLoginFacebook(GameObject caller)
	{
		Hub.Instance.LoginManager.LoginFacebook();
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00070974 File Offset: 0x0006EB74
	private void OnForgotPassword(GameObject caller)
	{
		if (!string.IsNullOrEmpty(this.email))
		{
			Hub.Instance.LoginManager.ForgotPassword(this.email);
		}
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x0007099C File Offset: 0x0006EB9C
	private void OnPlayAsGuest(GameObject caller)
	{
		Setup.Instance.introDone = true;
		Setup.Instance.LoadMainSceneOnLogin = true;
		Setup.Instance.CarLoadComplete();
		Setup.Instance.LoadMainScene();
		Hub.Instance.LoginManager.Logout();
		Hub.Instance.LoginManager.LoginGuest();
		if (this.PlayAsGuestCallback != null)
		{
			this.PlayAsGuestCallback();
		}
		this.Close(base.gameObject);
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x00070A14 File Offset: 0x0006EC14
	private void OnCreateNew(GameObject caller)
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Create;
		Hub.Instance.LoginManager.UpgradeWithBackout();
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00070A44 File Offset: 0x0006EC44
	private void Close(GameObject go)
	{
		if (this._closing)
		{
			return;
		}
		global::EB.Debug.Log("> LoginExistingUI > OnBack", new object[0]);
		this._closing = true;
		ScreenManager.Instance.ClosePopup("LoginExistingUI");
		if (this.onCloseCallback != null)
		{
			this.onCloseCallback();
		}
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00070A9C File Offset: 0x0006EC9C
	private void OnSubmitEmail(string text)
	{
		global::EB.Debug.Log("submitting email", new object[0]);
		this.email = text;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00070AC4 File Offset: 0x0006ECC4
	private void OnSubmitPassword(string text)
	{
		global::EB.Debug.Log("submitting password", new object[0]);
		this.password = text;
		this.UpdateLoginButton();
		this.UpdatePasswordResetButton();
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00070AEC File Offset: 0x0006ECEC
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || this.password != this.enteredPassword) && !string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password);
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00070B48 File Offset: 0x0006ED48
	private bool HasEmailData()
	{
		return this.enteredEmail != this.email && !string.IsNullOrEmpty(this.email);
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00070B7C File Offset: 0x0006ED7C
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || this.loginButtonEnabled)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00070BEC File Offset: 0x0006EDEC
	private void UpdatePasswordResetButton()
	{
		bool flag = this.HasEmailData() || this.HasValidData();
		if (flag != this.pwdResetButtonEnabled || this.pwdResetButtonEnabled)
		{
			this.pwdResetButtonEnabled = flag;
			this.pwdButtonBackground.color = ((!this.pwdResetButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.pwdButtonQuestionMark.color = ((!this.pwdResetButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.pwdButtonBackground.collider.enabled = this.pwdResetButtonEnabled;
		}
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00070C90 File Offset: 0x0006EE90
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x00070CA0 File Offset: 0x0006EEA0
	private void OnLoggedIn()
	{
		User localUser = Hub.Instance.LoginManager.LocalUser;
		bool hasEmail = localUser.HasEmail;
		if (this._closing || hasEmail)
		{
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00070CE0 File Offset: 0x0006EEE0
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

	// Token: 0x0400124B RID: 4683
	public Color disabledButtonTint;

	// Token: 0x0400124C RID: 4684
	private string email = string.Empty;

	// Token: 0x0400124D RID: 4685
	private string password = string.Empty;

	// Token: 0x0400124E RID: 4686
	private string enteredEmail = string.Empty;

	// Token: 0x0400124F RID: 4687
	private string enteredPassword = string.Empty;

	// Token: 0x04001250 RID: 4688
	private Color defaultLoginButtonTint;

	// Token: 0x04001251 RID: 4689
	private UISlicedSprite loginButtonBackground;

	// Token: 0x04001252 RID: 4690
	private UISlicedSprite pwdButtonBackground;

	// Token: 0x04001253 RID: 4691
	private UILabel pwdButtonQuestionMark;

	// Token: 0x04001254 RID: 4692
	private bool loginButtonEnabled = true;

	// Token: 0x04001255 RID: 4693
	private bool pwdResetButtonEnabled = true;

	// Token: 0x04001256 RID: 4694
	private GameObject _slider;

	// Token: 0x04001257 RID: 4695
	private GameObject _sliderButton;

	// Token: 0x04001258 RID: 4696
	private GameObject _buttonPlayAsGuest;

	// Token: 0x04001259 RID: 4697
	private GameObject _noAccountLabel;

	// Token: 0x0400125A RID: 4698
	private GameObject _buttonFacebook;

	// Token: 0x0400125B RID: 4699
	private GameObject _buttonCreateNew;

	// Token: 0x0400125C RID: 4700
	public float keyboardSlideValue = 155f;

	// Token: 0x0400125D RID: 4701
	public float buttonSlideValue = 45f;

	// Token: 0x0400125E RID: 4702
	private Vector3 _initialSliderPos;

	// Token: 0x0400125F RID: 4703
	private Vector3 _initialButtonPos;

	// Token: 0x04001260 RID: 4704
	private bool _closing;

	// Token: 0x04001261 RID: 4705
	public global::EB.Action onCloseCallback;

	// Token: 0x04001262 RID: 4706
	public global::EB.Action PlayAsGuestCallback;

	// Token: 0x04001263 RID: 4707
	public bool ShouldShowGuestButton;
}
