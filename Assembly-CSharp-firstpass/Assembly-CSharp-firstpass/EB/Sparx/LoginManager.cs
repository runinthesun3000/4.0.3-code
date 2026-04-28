using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000164 RID: 356
	public abstract class LoginManager : SubSystem
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x0002F89C File Offset: 0x0002DA9C
		public User LocalUser
		{
			get
			{
				return this._onlineUser ?? this._offlineUser;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0002F8B4 File Offset: 0x0002DAB4
		public Id LocalUserId
		{
			get
			{
				if (this.LocalUser != null)
				{
					return this.LocalUser.Id;
				}
				return Id.Null;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0002F8D4 File Offset: 0x0002DAD4
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0002F8DC File Offset: 0x0002DADC
		public LoginState LoginState { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0002F8E8 File Offset: 0x0002DAE8
		public Hashtable LoginData
		{
			get
			{
				return this._loginData;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0002F8F0 File Offset: 0x0002DAF0
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x0002F8F8 File Offset: 0x0002DAF8
		public bool IsSilentLoginFlow { get; protected set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0002F904 File Offset: 0x0002DB04
		public bool IsGuestAccount
		{
			get
			{
				return this._onlineUser == null || !this._onlineUser.HasEmail;
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0002F924 File Offset: 0x0002DB24
		public override void Initialize(Config config)
		{
			this._config = config.LoginConfig;
			this.LoginState = LoginState.Disconnected;
			if (this._config.Listener == null)
			{
				throw new ApplicationException("Missing Login Listener");
			}
			this._offlineUser = base.Hub.UserManager.GetUser(new Hashtable { 
			{
				"uid",
				Id.Offline
			} });
			this._loginData = new Hashtable();
		}

		// Token: 0x06000A32 RID: 2610
		public abstract void Login(bool silent);

		// Token: 0x06000A33 RID: 2611
		public abstract void LoginEmail(string email, string password);

		// Token: 0x06000A34 RID: 2612
		public abstract void LoginGuest();

		// Token: 0x06000A35 RID: 2613
		public abstract void LoginFacebook();

		// Token: 0x06000A36 RID: 2614
		public abstract void Logout();

		// Token: 0x06000A37 RID: 2615
		public abstract void ForgotPassword(string email);

		// Token: 0x06000A38 RID: 2616
		public abstract void MergeAccount(string email, string password, Hashtable data);

		// Token: 0x06000A39 RID: 2617
		public abstract void CreateAccount(string email, string password, string password2, Hashtable data);

		// Token: 0x06000A3A RID: 2618
		public abstract void SelectName(string name, Action<string> callback);

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002F998 File Offset: 0x0002DB98
		public virtual void ChangeName()
		{
			this._loginData = null;
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002F9C8 File Offset: 0x0002DBC8
		public virtual void Upgrade()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.None, null, string.Empty);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002F9E8 File Offset: 0x0002DBE8
		public virtual void UpgradeWithGuestBtn()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.ShowGuestSignin, null, string.Empty);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0002FA0C File Offset: 0x0002DC0C
		public virtual void UpgradeWithBackout()
		{
			this.IsSilentLoginFlow = false;
			this._config.Listener.ShowLoginScreen(LoginScreenFlags.AllowBackout, null, string.Empty);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002FA30 File Offset: 0x0002DC30
		protected Action<string, Hashtable> GetLoginHandler()
		{
			if (this.IsSilentLoginFlow)
			{
				return new Action<string, Hashtable>(this.OnSilentLoginResult);
			}
			return new Action<string, Hashtable>(this.OnLoginResult);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0002FA64 File Offset: 0x0002DC64
		protected void ClearLoginData()
		{
			this._loginData = new Hashtable();
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002FA74 File Offset: 0x0002DC74
		protected void SetState(LoginState state)
		{
			LoginState loginState = this.LoginState;
			this.LoginState = state;
			if (loginState != state || state == LoginState.LoggedIn)
			{
				base.Hub.SendMessage("OnLoginStateChanged", state);
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002FAB4 File Offset: 0x0002DCB4
		protected void ShowLoginScreen()
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AllowSkip;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002FAE4 File Offset: 0x0002DCE4
		protected void ShowNameSelect()
		{
			this.SetState(LoginState.NameSelect);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.NameSelect;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, null, string.Empty);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002FB14 File Offset: 0x0002DD14
		protected void ShowAccountMerge(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.AccountMerge;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0002FB44 File Offset: 0x0002DD44
		protected void ShowCreateAccount(Hashtable data)
		{
			this.SetState(LoginState.Authenticating);
			LoginScreenFlags loginScreenFlags = LoginScreenFlags.CreateAccount;
			this._config.Listener.ShowLoginScreen(loginScreenFlags, data, string.Empty);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002FB74 File Offset: 0x0002DD74
		protected void OnSilentLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			Hashtable hashtable = Dot.Object("user", data, null);
			if (!string.IsNullOrEmpty(error) || hashtable == null)
			{
				this._config.Listener.OnLoginFailed(string.Empty, true, false);
			}
			else
			{
				this.OnLoginResult(null, data);
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0002FBD4 File Offset: 0x0002DDD4
		protected void OnLoginResult(string error, Hashtable data)
		{
			this._config.Listener.EnableInput(true);
			if (string.IsNullOrEmpty(error))
			{
				Hashtable hashtable = Dot.Object("user", data, null);
				this._onlineUser = base.Hub.UserManager.GetUser(hashtable);
				this._loginData = Dot.Object("data", data, this._loginData);
				string text = string.Empty;
				text = Dot.String("naid", data, text);
				OtherLevelsPlugin.Instance.naid = text;
				this._offlineUser.Update(hashtable);
				this._offlineUser.Save("user");
				BugReport.AddData("uid", this._onlineUser.Id.ToString());
				if (this._config.RequireName && (!this.LocalUser.HasName || !ProfanityFilter.IsOk(this.LocalUser.Name)) && !this.IsSilentLoginFlow)
				{
					this.SetState(LoginState.NameSelect);
					this.ShowNameSelect();
				}
				else
				{
					SecurePrefs.SetInt("guestlogin", (!this.LocalUser.IsGuest) ? 0 : 1);
					if (this._fbInitialized)
					{
						SecurePrefs.SetInt("facebooklogin", (!this.LocalUser.HasFacebookId || !base.Hub.FacebookManager.IsLoggedIn) ? 0 : 1);
					}
					this.SetState(LoginState.LoggedIn);
				}
				return;
			}
			if (Dot.Bool("merge", data, false))
			{
				this.ShowAccountMerge(data);
				return;
			}
			if (Dot.Bool("create", data, false))
			{
				this.ShowCreateAccount(data);
				return;
			}
			if (Dot.Bool("invalid_credentials", data, false))
			{
				LoginScreenFlags loginScreenFlags = LoginScreenFlags.InvalidCredential;
				this._config.Listener.ShowLoginScreen(loginScreenFlags, data, error);
				return;
			}
			string text2 = Dot.String("url", data, null);
			if (!string.IsNullOrEmpty(text2))
			{
				if (this.IsSilentLoginFlow)
				{
					this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				else
				{
					this._config.Listener.OnNewVersionRequired(text2);
				}
				return;
			}
			bool flag = Dot.Bool("fatal", data, false);
			if (flag || this._onlineUser == null)
			{
				SecurePrefs.DeleteKey(new string[] { "credentials" });
				SecurePrefs.DeleteKey(new string[] { "guestlogin" });
				SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			}
			if (this._onlineUser != null && flag)
			{
				base.FatalError(error);
			}
			else
			{
				this._config.Listener.OnLoginFailed(error, this.IsSilentLoginFlow, flag);
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002FE90 File Offset: 0x0002E090
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginManager.<>f__switch$map4 == null)
				{
					LoginManager.<>f__switch$map4 = new Dictionary<string, int>(1) { { "logout", 0 } };
				}
				int num;
				if (LoginManager.<>f__switch$map4.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.LogError("Got forced logout from the server {0}", new object[] { payload });
						string text2 = "ID_SPARX_ERROR_UNKNOWN";
						if (payload != null)
						{
							string text3 = payload.ToString();
							if (Localizer.HasString(text3))
							{
								text2 = text3;
							}
						}
						base.FatalError(Localizer.GetString(text2));
					}
				}
			}
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0002FF30 File Offset: 0x0002E130
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0002FF3C File Offset: 0x0002E13C
		public override void Disconnect(bool isLogout)
		{
			this._onlineUser = null;
			this.LoginState = LoginState.Disconnected;
		}

		// Token: 0x04000613 RID: 1555
		public const string kCachedUserKey = "user";

		// Token: 0x04000614 RID: 1556
		public const string kIsGuestLogin = "guestlogin";

		// Token: 0x04000615 RID: 1557
		public const string kUserCredentials = "credentials";

		// Token: 0x04000616 RID: 1558
		public const string kIsFacebookLogin = "facebooklogin";

		// Token: 0x04000617 RID: 1559
		protected LoginConfig _config;

		// Token: 0x04000618 RID: 1560
		protected User _offlineUser;

		// Token: 0x04000619 RID: 1561
		protected User _onlineUser;

		// Token: 0x0400061A RID: 1562
		protected Hashtable _loginData;

		// Token: 0x0400061B RID: 1563
		protected bool _fbInitialized;
	}
}
