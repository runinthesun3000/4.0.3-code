using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000292 RID: 658
public class LoginCreateUI : MonoBehaviour
{
	// Token: 0x06001226 RID: 4646 RVA: 0x0006FF3C File Offset: 0x0006E13C
	public void SetEmail(string email)
	{
		this.email = email;
		global::EB.Debug.LogWarning("Why is the server trying to set the user's email on a screen where we're asking the user for their input?", new object[0]);
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x0006FF58 File Offset: 0x0006E158
	public void SetPassword(string password)
	{
		this.password = password;
		global::EB.Debug.LogWarning("Why is the server trying to set the user's password on a screen where we're asking the user for their input?", new object[0]);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x0006FF74 File Offset: 0x0006E174
	public void SetCanSkip(bool canSkip)
	{
		global::EB.Debug.Log("> LoginCreateUI > canSkip > " + canSkip, new object[0]);
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x0006FF94 File Offset: 0x0006E194
	public void SetAllowBackout(bool allow)
	{
		this._canBackout = allow;
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x0006FFA0 File Offset: 0x0006E1A0
	public void SetData(Hashtable data)
	{
		this._loginData = data;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		string text = Dot.String("email", this._loginData, string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			this.email = text;
			uiinput.text = text;
			uiinput.enabled = false;
		}
		else
		{
			this.email = string.Empty;
			uiinput.text = this.email;
			uiinput.enabled = true;
		}
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00070028 File Offset: 0x0006E228
	private void Start()
	{
		this._slider = Util.GetObjectExactMatch(base.gameObject, "Slider");
		this._initialSliderPos = this._slider.transform.localPosition;
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonLogin");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.OnLogin;
		this._loginButton = gameObject;
		this._initialLoginButtonPos = this._loginButton.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Background");
		this.loginButtonBackground = Util.FindComponent<UISlicedSprite>(objectExactMatch);
		this.defaultLoginButtonTint = this.loginButtonBackground.color;
		gameObject = Util.GetObjectExactMatch(base.gameObject, "ButtonClose");
		buttonScript = Util.FindComponent<ButtonScript>(gameObject);
		buttonScript.onButtonClick += this.Close;
		GameObject gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Email");
		UIInput uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput2 = uiinput;
		uiinput2.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput2.onSubmit, new UIInput.OnSubmit(this.OnSubmitEmail));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForEmail);
		UIInput uiinput3 = uiinput;
		uiinput3.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput3.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_Password");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput4 = uiinput;
		uiinput4.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput4.onSubmit, new UIInput.OnSubmit(this.OnSubmitPassword));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput5 = uiinput;
		uiinput5.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput5.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		gameObject2 = Util.GetObjectExactMatch(base.gameObject, "Input_PasswordRepeat");
		uiinput = Util.FindComponent<UIInput>(gameObject2);
		UIInput uiinput6 = uiinput;
		uiinput6.onSubmit = (UIInput.OnSubmit)Delegate.Combine(uiinput6.onSubmit, new UIInput.OnSubmit(this.OnSubmitPasswordRepeat));
		uiinput.validator = new UIInput.Validator(UIUtils.TextValidatorForPassword);
		UIInput uiinput7 = uiinput;
		uiinput7.onKeyboardDisplay = (UIInput.OnKeyboardDisplay)Delegate.Combine(uiinput7.onKeyboardDisplay, new UIInput.OnKeyboardDisplay(this.OnKeyboardDisplay));
		this.UpdateLoginButton();
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00070258 File Offset: 0x0006E458
	private void OnLogin(GameObject caller)
	{
		this.enteredEmail = this.email;
		this.enteredPassword = this.password;
		this.enteredPasswordRepeat = this.passwordRepeat;
		global::EB.Debug.Log("> LoginCreateUI > OnLogin > sending info to server ...", new object[0]);
		Hub.Instance.LoginManager.CreateAccount(this.email, this.password, this.passwordRepeat, this._loginData);
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x000702C0 File Offset: 0x0006E4C0
	private void Close(GameObject go)
	{
		global::EB.Debug.Log("> LoginCreateUI > OnBack", new object[0]);
		if (!this._canBackout)
		{
			Hub.Instance.LoginManager.LoginGuest();
		}
		else
		{
			ScreenManager.Instance.ClosePopup("LoginCreateUI");
		}
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x0007030C File Offset: 0x0006E50C
	private bool HasValidData()
	{
		return (this.enteredEmail != this.email || (this.enteredPassword != this.password && this.passwordRepeat == this.password)) && (!string.IsNullOrEmpty(this.email) && !string.IsNullOrEmpty(this.password)) && !string.IsNullOrEmpty(this.passwordRepeat);
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x00070390 File Offset: 0x0006E590
	private void ReportLoginError(string msg)
	{
		ScreenManager.Instance.ShowError(msg, null);
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x000703A0 File Offset: 0x0006E5A0
	private void OnSubmitEmail(string text)
	{
		this.email = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x000703B0 File Offset: 0x0006E5B0
	private void OnSubmitPassword(string text)
	{
		this.password = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x000703C0 File Offset: 0x0006E5C0
	private void OnSubmitPasswordRepeat(string text)
	{
		this.passwordRepeat = text;
		this.UpdateLoginButton();
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x000703D0 File Offset: 0x0006E5D0
	private void OnKeyboardDisplay(bool show)
	{
		if (this._slider == null)
		{
			return;
		}
		if (show)
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos + Vector3.up * this.keyboardSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos + Vector3.up * this.buttonSlideValue, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._slider, EZAnimation.ANIM_MODE.To, this._initialSliderPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
			AnimatePosition.Do(this._loginButton, EZAnimation.ANIM_MODE.To, this._initialLoginButtonPos, new EZAnimation.Interpolator(EZAnimation.linear), 0.1f, 0f, null, null);
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x000704D0 File Offset: 0x0006E6D0
	private void UpdateLoginButton()
	{
		bool flag = this.HasValidData();
		if (flag != this.loginButtonEnabled || flag)
		{
			this.loginButtonEnabled = flag;
			this.loginButtonBackground.color = ((!this.loginButtonEnabled) ? this.disabledButtonTint : this.defaultLoginButtonTint);
			this.loginButtonBackground.collider.enabled = this.loginButtonEnabled;
		}
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0007053C File Offset: 0x0006E73C
	private void OnLoggedIn()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x04001239 RID: 4665
	public Color disabledButtonTint;

	// Token: 0x0400123A RID: 4666
	private Color defaultLoginButtonTint;

	// Token: 0x0400123B RID: 4667
	private UISlicedSprite loginButtonBackground;

	// Token: 0x0400123C RID: 4668
	private bool loginButtonEnabled = true;

	// Token: 0x0400123D RID: 4669
	private string email = string.Empty;

	// Token: 0x0400123E RID: 4670
	private string password = string.Empty;

	// Token: 0x0400123F RID: 4671
	private string passwordRepeat = string.Empty;

	// Token: 0x04001240 RID: 4672
	private string enteredEmail = string.Empty;

	// Token: 0x04001241 RID: 4673
	private string enteredPassword = string.Empty;

	// Token: 0x04001242 RID: 4674
	private string enteredPasswordRepeat = string.Empty;

	// Token: 0x04001243 RID: 4675
	private Hashtable _loginData;

	// Token: 0x04001244 RID: 4676
	private bool _canBackout;

	// Token: 0x04001245 RID: 4677
	private GameObject _slider;

	// Token: 0x04001246 RID: 4678
	private GameObject _loginButton;

	// Token: 0x04001247 RID: 4679
	public float keyboardSlideValue = 155f;

	// Token: 0x04001248 RID: 4680
	public float buttonSlideValue = 45f;

	// Token: 0x04001249 RID: 4681
	private Vector3 _initialSliderPos;

	// Token: 0x0400124A RID: 4682
	private Vector3 _initialLoginButtonPos;
}
