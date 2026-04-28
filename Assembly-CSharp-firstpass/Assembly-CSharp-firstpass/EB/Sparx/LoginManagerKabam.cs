using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000141 RID: 321
	public class LoginManagerKabam : LoginManager
	{
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0002B34C File Offset: 0x0002954C
		public string Country
		{
			get
			{
				return this._country;
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0002B354 File Offset: 0x00029554
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._api = new KabamAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002B380 File Offset: 0x00029580
		private void OnSilentRegister(string error, Hashtable data)
		{
			this._naid = Dot.String("naid", data, string.Empty);
			this._country = Dot.String("country", data, string.Empty);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0002B3BC File Offset: 0x000295BC
		public void GetSupportUrl(Action<string, string> callback)
		{
			this._api.GetSupportUrl(delegate(string err, object res)
			{
				callback(err, Dot.String("url", res, null));
			});
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0002B3F0 File Offset: 0x000295F0
		public override void Login(bool silent)
		{
			Debug.Log("Login: " + silent, new object[0]);
			base.IsSilentLoginFlow = silent;
			Coroutines.Run(Protect.CalculateSha1(delegate(string sha1)
			{
				this._api._sha1 = sha1;
				this._api.Register(new Action<string, Hashtable>(this.OnRegister));
			}));
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002B42C File Offset: 0x0002962C
		public override void LoginFacebook()
		{
			base.IsSilentLoginFlow = false;
			this._config.Listener.EnableInput(false);
			base.Hub.FacebookManager.Authorize(base.IsSilentLoginFlow, new Action<string>(this.OnFacebookAuthorize));
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0002B474 File Offset: 0x00029674
		public override void MergeAccount(string email, string password, Hashtable data)
		{
			this._config.Listener.EnableInput(false);
			this._api.Login(this._naid, email, password, data, base.GetLoginHandler());
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0002B4AC File Offset: 0x000296AC
		public override void ForgotPassword(string email)
		{
			this._config.Listener.EnableInput(false);
			this._api.ForgotPassword(email, delegate(string err, object obj1)
			{
				this._config.Listener.EnableInput(true);
				if (!string.IsNullOrEmpty(err))
				{
					this._config.Listener.OnLoginFailed(err, this.IsSilentLoginFlow, false);
				}
				else
				{
					this._config.Listener.OnLoginFailed(Localizer.Format("ID_SPARX_ERROR_EMAIL_RESET", new object[] { email }), this.IsSilentLoginFlow, false);
				}
			});
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002B4FC File Offset: 0x000296FC
		public override void LoginEmail(string email, string password)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this.SaveCredentials(email, password);
			this._api.Login(this._naid, email, password, null, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0002B548 File Offset: 0x00029748
		public override void CreateAccount(string email, string password, string password2, Hashtable data)
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this.SaveCredentials(email, password);
			this._api.Upgrade(this._naid, email, password, password2, data, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0002B598 File Offset: 0x00029798
		public override void LoginGuest()
		{
			base.ClearLoginData();
			this._config.Listener.EnableInput(false);
			this._api.LoginGuest(this._naid, new Action<string, Hashtable>(base.OnLoginResult));
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002B5DC File Offset: 0x000297DC
		public override void SelectName(string name, Action<string> callback)
		{
			this._config.Listener.EnableInput(false);
			if (!ProfanityFilter.IsOk(name))
			{
				Coroutines.NextFrame(delegate
				{
					callback("ID_SPARX_ERROR_PROFANITY");
				});
			}
			else
			{
				this._api.SelectName(name, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						callback(err);
						return;
					}
					Hashtable hashtable = Dot.Object("user", data, null);
					if (hashtable != null && this._onlineUser != null)
					{
						this._onlineUser.Update(hashtable);
					}
					callback(string.Empty);
				});
			}
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0002B648 File Offset: 0x00029848
		private void SaveCredentials(string email, string password)
		{
			Hashtable hashtable = new Hashtable
			{
				{ "email", email },
				{ "password", password }
			};
			SecurePrefs.SetJSON("credentials", hashtable);
			SecurePrefs.Save();
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0002B688 File Offset: 0x00029888
		private void OnFBInit()
		{
			this._fbInitialized = true;
			int @int = SecurePrefs.GetInt("facebooklogin", 0);
			if (@int != 0)
			{
				this.LoginFacebook();
				return;
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002B6B8 File Offset: 0x000298B8
		private void OnRegister(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				string text = Dot.String("url", data, null);
				if (text != null && !base.IsSilentLoginFlow)
				{
					this._config.Listener.OnNewVersionRequired(text);
				}
				else
				{
					this._config.Listener.OnLoginFailed(error, base.IsSilentLoginFlow, Dot.Bool("fatal", data, false));
				}
				return;
			}
			NewRelicPlugin.Init(Dot.String("newrelic", data, string.Empty));
			this._naid = Dot.String("naid", data, this._naid);
			this._country = Dot.String("country", data, this._country);
			this._loginData = new Hashtable();
			if (string.IsNullOrEmpty(this._naid))
			{
				this._config.Listener.OnLoginFailed(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), base.IsSilentLoginFlow, true);
				return;
			}
			string text2 = Dot.String("fbAppId", data, this._naid);
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = "352930141483598";
				base.Hub.FacebookManager.SDK.Init(text2, new Action(this.OnFBInit));
			}
			MobileAppTrackerPlugin.SetUserId(this._naid);
			Hashtable hashtable = Dot.Object("adx", data, null);
			if (hashtable != null)
			{
				AdXTracking.reportAppOpen(Dot.String("client_id", hashtable, string.Empty), Dot.String("store_id", hashtable, string.Empty));
			}
			string salt = Dot.String("salt", data, string.Empty);
			Coroutines.Run(Protect.CalculateHmac(salt, delegate(string challenge)
			{
				this._api._salt = salt;
				this._api._chal = challenge;
				object json = SecurePrefs.GetJSON("credentials");
				string text3 = Dot.String("email", json, string.Empty);
				string text4 = Dot.String("password", json, string.Empty);
				if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
				{
					this._api.Login(this._naid, text3, text4, null, this.GetLoginHandler());
				}
				else if (this.IsSilentLoginFlow)
				{
					this._api.LoginGuest(this._naid, this.GetLoginHandler());
				}
				else
				{
					this.ShowLoginScreen();
				}
			}));
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0002B870 File Offset: 0x00029A70
		public override void Disconnect(bool isLogout)
		{
			base.Disconnect(isLogout);
			this._naid = string.Empty;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0002B884 File Offset: 0x00029A84
		public override void Logout()
		{
			this._naid = string.Empty;
			SecurePrefs.DeleteKey(new string[] { "credentials" });
			SecurePrefs.DeleteKey(new string[] { "user" });
			SecurePrefs.DeleteKey(new string[] { "guestlogin" });
			SecurePrefs.DeleteKey(new string[] { "facebooklogin" });
			base.Hub.Disconnect(true);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002B8F4 File Offset: 0x00029AF4
		private void OnFacebookAuthorize(string err)
		{
			Debug.Log("Kabam:OnFacebookAuthorize {0}", new object[] { err });
			if (!string.IsNullOrEmpty(err))
			{
				this._config.Listener.EnableInput(true);
				this._config.Listener.OnLoginFailed(err, base.IsSilentLoginFlow, false);
				return;
			}
			this._config.Listener.EnableInput(false);
			object json = SecurePrefs.GetJSON("credentials");
			string text = null;
			if (json != null)
			{
				text = Dot.String("email", json, string.Empty);
				Debug.Log("Have email! " + text, new object[0]);
			}
			this._api.LoginFacebook(this._naid, base.Hub.FacebookManager.AccessToken, text, base.GetLoginHandler());
		}

		// Token: 0x0400057F RID: 1407
		private KabamAPI _api;

		// Token: 0x04000580 RID: 1408
		private string _naid = string.Empty;

		// Token: 0x04000581 RID: 1409
		private string _country = string.Empty;
	}
}
