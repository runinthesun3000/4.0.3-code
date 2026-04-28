using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000230 RID: 560
public class LoginListener : MonoBehaviour, global::EB.Sparx.LoginListener
{
	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00058114 File Offset: 0x00056314
	// (set) Token: 0x06000ECF RID: 3791 RVA: 0x0005811C File Offset: 0x0005631C
	public global::LoginListener.LoginSelect LoginType { get; set; }

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00058128 File Offset: 0x00056328
	public bool IsLoggedIn
	{
		get
		{
			return Hub.Instance.State == HubState.Connected;
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00058138 File Offset: 0x00056338
	// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00058140 File Offset: 0x00056340
	public bool IsLoggingIn
	{
		get
		{
			return this._isLoggingIn;
		}
		set
		{
			if (this._isLoggingIn != value)
			{
				this._isLoggingIn = value;
				ScreenManager.Instance.DisplayLoadingScreen(value, "Login");
			}
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00058168 File Offset: 0x00056368
	// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x00058184 File Offset: 0x00056384
	public bool JustLoggedIn
	{
		get
		{
			bool justLoggedIn = this._justLoggedIn;
			this._justLoggedIn = false;
			return justLoggedIn;
		}
		private set
		{
			this._justLoggedIn = value;
		}
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00058190 File Offset: 0x00056390
	private void Awake()
	{
		this.LoginType = global::LoginListener.LoginSelect.Existing;
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x0005819C File Offset: 0x0005639C
	public void Login(bool silent)
	{
		this.IsLoggingIn = true;
		Hub.Instance.LoginManager.Login(false);
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x000581B8 File Offset: 0x000563B8
	public void Logout()
	{
		this.IsLoggingIn = true;
		Hub.Instance.LoginManager.Logout();
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x000581D0 File Offset: 0x000563D0
	public void ShowLoginScreen(LoginScreenFlags flags, Hashtable data, string error)
	{
		global::EB.Debug.Log("Show LoginScreen with flags: " + flags.ToString(), new object[0]);
		this._flags = flags;
		this._data = data;
		switch (flags)
		{
		case LoginScreenFlags.NameSelect:
			ScreenManager.Instance.OpenScreen("LoginNameUI", false);
			break;
		default:
			if (flags != LoginScreenFlags.CreateAccount)
			{
				if (flags != LoginScreenFlags.InvalidCredential)
				{
					if (flags == LoginScreenFlags.AllowSkip)
					{
						Hub.Instance.LoginManager.LoginGuest();
					}
					else
					{
						global::EB.Debug.Log("Showing login screen for type: " + this.LoginType.ToString(), new object[0]);
						global::LoginListener.LoginSelect loginType = this.LoginType;
						if (loginType != global::LoginListener.LoginSelect.Create)
						{
							if (loginType != global::LoginListener.LoginSelect.Existing)
							{
								global::EB.Debug.LogWarning("NOT IMPLEMENTED", new object[0]);
								Hub.Instance.LoginManager.LoginGuest();
							}
							else
							{
								LoginExistingUI component = ScreenManager.Instance.OpenPopup("LoginExistingUI", true).GetComponent<LoginExistingUI>();
								if ((flags & LoginScreenFlags.ShowGuestSignin) != LoginScreenFlags.None)
								{
									component.ShowGuestLoginButton();
								}
							}
						}
						else
						{
							LoginCreateUI component2 = ScreenManager.Instance.OpenPopup("LoginCreateUI", true).GetComponent<LoginCreateUI>();
							if ((flags & LoginScreenFlags.AllowBackout) != LoginScreenFlags.None)
							{
								component2.SetAllowBackout(true);
							}
						}
						List<GameObject> loginScreens = this.GetLoginScreens();
						foreach (GameObject gameObject in loginScreens)
						{
							gameObject.SendMessage("SetEmail", PlayerPrefs.GetString("sparx-email", string.Empty));
							gameObject.SendMessage("SetPassword", PlayerPrefs.GetString("sparx-password", string.Empty));
						}
					}
				}
				else if (!string.IsNullOrEmpty(error))
				{
					ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
					{
						this.InvalidCredentialLogin();
					}), true, 1f);
				}
				else
				{
					this.InvalidCredentialLogin();
				}
			}
			else
			{
				GameObject gameObject2 = ScreenManager.Instance.GetPopup("LoginCreateUI");
				if (gameObject2 == null)
				{
					gameObject2 = ScreenManager.Instance.OpenPopup("LoginCreateUI", true);
				}
				LoginCreateUI component3 = gameObject2.GetComponent<LoginCreateUI>();
				component3.SetData(data);
			}
			break;
		case LoginScreenFlags.AccountMerge:
			if (ScreenManager.Instance.GetPopup("LoginMergeUI") == null)
			{
				GameObject gameObject3 = ScreenManager.Instance.OpenPopup("LoginMergeUI", true);
				gameObject3.GetComponent<LoginMergeUI>().SetData(data);
			}
			break;
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00058474 File Offset: 0x00056674
	private void InvalidCredentialLogin()
	{
		if (ScreenManager.Instance.FindScreen("LoginMergeUI", false) == null && !ScreenManager.Instance.IsPopupOpen("LoginExistingUI"))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("LoginExistingUI", true);
			LoginExistingUI component = gameObject.GetComponent<LoginExistingUI>();
			component.onCloseCallback = SafeAction.Wrap(this, delegate
			{
				Hub.Instance.LoginManager.LoginGuest();
			});
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x000584F4 File Offset: 0x000566F4
	public void CloseLoginScreen()
	{
		global::EB.Debug.Log("CloseLoginScreen", new object[0]);
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x00058508 File Offset: 0x00056708
	public void EnableInput(bool enabled)
	{
		if (!enabled)
		{
			List<GameObject> loginScreens = this.GetLoginScreens();
			if (loginScreens.Count > 0)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			}
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
		}
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x00058554 File Offset: 0x00056754
	public void OnLoggedIn()
	{
		global::EB.Debug.Log("Logged In", new object[0]);
		Setup.Instance.LoadTuningData();
		ScreenManager.Instance.gameObject.BroadcastMessage("OnLoggedIn", SendMessageOptions.DontRequireReceiver);
		AchievementManager.OnLoggedInToKabam();
		this.IsLoggingIn = false;
		this.JustLoggedIn = true;
		Setup.Instance.OnLoggedIn();
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x000585B0 File Offset: 0x000567B0
	private IEnumerator HandleNameError()
	{
		if (ScreenManager.Instance.GetScreen("LoginNameUI") != null)
		{
			ScreenManager.Instance.CloseScreen("LoginNameUI");
		}
		yield return new WaitForFixedUpdate();
		Hub.Instance.LoginManager.ChangeName();
		yield break;
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x000585C4 File Offset: 0x000567C4
	public void OnLoginFailed(string error, bool silent, bool fatal)
	{
		this.IsLoggingIn = false;
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"[",
			global::UnityEngine.Time.frameCount,
			"] Login failed ",
			error,
			" flags is ",
			this._flags.ToString()
		}), new object[0]);
		if (global::UnityEngine.Time.timeScale == 0f)
		{
			global::UnityEngine.Time.timeScale = 1f;
		}
		ScreenManager.Instance.DisplayLoadingScreen(true, "LoginFail");
		base.StartCoroutine("HandleLoginFailed", error);
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x00058660 File Offset: 0x00056860
	private IEnumerator HandleLoginFailed(string error)
	{
		yield return new WaitForFixedUpdate();
		if (string.IsNullOrEmpty(error))
		{
			global::EB.Debug.Log("Login as guest", new object[0]);
			this.IsLoggingIn = true;
			Hub.Instance.LoginManager.LoginGuest();
		}
		else
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			bool showOops = !error.Contains("email");
			ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (Hub.Instance.LoginManager.LoginState == LoginState.Disconnected)
				{
					global::EB.Debug.Log("Attempt to relogin", new object[0]);
					this.Login(false);
				}
			}), showOops, 1f);
		}
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoginFail");
		yield break;
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0005868C File Offset: 0x0005688C
	public void OnDisconnected(string error)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "OnDisconnected: ", error, ", IsLoggingIn = ", this.IsLoggingIn }), new object[0]);
		if (!this.IsLoggingIn)
		{
			if (!string.IsNullOrEmpty(error))
			{
				if (global::UnityEngine.Time.timeScale == 0f)
				{
					global::UnityEngine.Time.timeScale = 1f;
				}
				ScreenManager.Instance.ShowError(error, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
				{
					base.StartCoroutine(this.HandleDisconnect());
				}));
			}
		}
		else
		{
			ScreenManager.Instance.BroadcastMessage("OnLoggedOut", SendMessageOptions.DontRequireReceiver);
		}
		this.IsLoggingIn = false;
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0005873C File Offset: 0x0005693C
	private IEnumerator HandleDisconnect()
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_ERROR_DISCONNECT_TITLE", "ID_UI_ERROR_DISCONNECT_DESC", true, true);
		ScreenManager.Instance.DisplayLoadingScreen(true, "Disconnect");
		ScreenManager.Instance.BroadcastMessage("OnDisconnect", SendMessageOptions.DontRequireReceiver);
		Setup.Instance.DestroyAllSequences();
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		yield return new WaitForFixedUpdate();
		Setup.Instance.LoadMainSceneOnLogin = true;
		this.Login(false);
		ScreenManager.Instance.DisplayLoadingScreen(false, "Disconnect");
		yield break;
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00058758 File Offset: 0x00056958
	public void OnOfflineDataLoaded()
	{
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x0005875C File Offset: 0x0005695C
	public void OnNewVersionRequired(string storeUrl)
	{
		ScreenManager.Instance.ShowConfirmation("ID_UI_NEW_BUILD_TITLE", "ID_UI_NEW_BUILD_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			Application.OpenURL(storeUrl);
			this.Login(false);
		});
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x000587A0 File Offset: 0x000569A0
	private List<GameObject> GetLoginScreens()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (string text in this.loginScreenNames)
		{
			GameObject popup = ScreenManager.Instance.GetPopup(text);
			if (popup != null)
			{
				list.Add(popup);
			}
		}
		return list;
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x000587F8 File Offset: 0x000569F8
	private GameObject GetTopLoginScreen()
	{
		foreach (string text in this.loginScreenNames)
		{
			GameObject popup = ScreenManager.Instance.GetPopup(text);
			if (popup != null)
			{
				return popup;
			}
		}
		return null;
	}

	// Token: 0x04000DD1 RID: 3537
	private LoginScreenFlags _flags;

	// Token: 0x04000DD2 RID: 3538
	private Hashtable _data;

	// Token: 0x04000DD3 RID: 3539
	private string[] loginScreenNames = new string[] { "ChangeNameUI", "LoginCreateUI", "LoginExistingUI", "LoginMergeUI", "LoginSelectUI", "ConfirmationUI", "OptionsUI", "MotdPopupUI" };

	// Token: 0x04000DD4 RID: 3540
	private bool _isLoggingIn;

	// Token: 0x04000DD5 RID: 3541
	private bool _justLoggedIn;

	// Token: 0x02000231 RID: 561
	public enum LoginSelect
	{
		// Token: 0x04000DD9 RID: 3545
		Create,
		// Token: 0x04000DDA RID: 3546
		Existing,
		// Token: 0x04000DDB RID: 3547
		Facebook
	}
}
