using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200014A RID: 330
	public class FacebookManager : SubSystem
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0002C8C0 File Offset: 0x0002AAC0
		public string AccessToken
		{
			get
			{
				return this._accessToken;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0002C8C8 File Offset: 0x0002AAC8
		public bool IsLoggedIn
		{
			get
			{
				return this.SDK != null && this.SDK.IsLoggedIn() && !string.IsNullOrEmpty(this._accessToken);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0002C908 File Offset: 0x0002AB08
		public FacebookUser[] Friends
		{
			get
			{
				return this._friends.ToArray();
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0002C918 File Offset: 0x0002AB18
		public FacebookUser[] AppFriends
		{
			get
			{
				return this._appFriends.ToArray();
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0002C928 File Offset: 0x0002AB28
		public FacebookUser LocalUser
		{
			get
			{
				return this._me;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0002C930 File Offset: 0x0002AB30
		public FacebookAPI API
		{
			get
			{
				return this._api;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0002C938 File Offset: 0x0002AB38
		public FacebookSDK SDK
		{
			get
			{
				return this._sdk;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002C940 File Offset: 0x0002AB40
		public override void Initialize(Config config)
		{
			this._config = config.FacebookConfig;
			this._sdk = new FacebookSDK_UnityPlugin();
			this._users = new Dictionary<string, FacebookUser>();
			this._friends = new List<FacebookUser>();
			this._appFriends = new List<FacebookUser>();
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002C988 File Offset: 0x0002AB88
		public FacebookUser GetUser(Id id)
		{
			foreach (FacebookUser facebookUser in this._users.Values)
			{
				if (facebookUser.UserId == id)
				{
					return facebookUser;
				}
			}
			return null;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002CA08 File Offset: 0x0002AC08
		public void Invite(string message)
		{
			this._sdk.Invite(message);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002CA18 File Offset: 0x0002AC18
		public void Authorize(bool silent, Action<string> callback)
		{
			this._sdk.Authorize(silent, this._config.Scope, delegate(string err, string access_token)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err);
					return;
				}
				if (string.IsNullOrEmpty(access_token) || !this._sdk.IsLoggedIn())
				{
					callback("ID_SPARX_ERROR_FACEBOOK");
					return;
				}
				Debug.LogWarning("AccessToken: " + access_token, new object[0]);
				this._accessToken = access_token;
				this._api = new FacebookAPI(access_token);
				callback(null);
			});
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002CA5C File Offset: 0x0002AC5C
		public void FetchUsers(List<string> fbIds, Action<List<FacebookUser>> cb)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds);
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					List<FacebookUser> list = new List<FacebookUser>();
					foreach (object obj in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						FacebookUser facebookUser = this.LoadUser(hashtable);
						if (facebookUser.UserId.Valid)
						{
							list.Add(facebookUser);
						}
					}
					cb(list);
				}
			});
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002CAC0 File Offset: 0x0002ACC0
		public override void Connect()
		{
			if (this._api == null)
			{
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.FetchMe();
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002CAE0 File Offset: 0x0002ACE0
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this._sdk.Logout();
				this._accessToken = string.Empty;
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002CB00 File Offset: 0x0002AD00
		private void FetchMe()
		{
			if (this._api != null && this._config.FetchMe)
			{
				this._api.Get("/me", null, new Action<string, object>(this.OnFetchMe));
			}
			else
			{
				this.FetchFriends();
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002CB54 File Offset: 0x0002AD54
		private void OnFetchMe(string err, object result)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			if (result == null)
			{
				base.Hub.FatalError("Failed to fetch user");
				return;
			}
			Hashtable hashtable = (Hashtable)result;
			hashtable["fbid"] = hashtable["id"];
			hashtable["uid"] = base.Hub.LoginManager.LocalUserId;
			this._me = this.LoadUser(hashtable);
			this.FetchFriends();
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002CBDC File Offset: 0x0002ADDC
		private FacebookUser LoadUser(Hashtable data)
		{
			string text = Dot.String("fbid", data, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			FacebookUser facebookUser;
			if (!this._users.TryGetValue(text, out facebookUser))
			{
				facebookUser = new FacebookUser(text);
				this._users.Add(text, facebookUser);
			}
			facebookUser.Update(data);
			return facebookUser;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002CC38 File Offset: 0x0002AE38
		private void FetchFriends()
		{
			if (this._api != null && this._config.FetchFriends)
			{
				string text = "SELECT uid,first_name,last_name,is_app_user from user where uid in (select uid2 from friend where uid1=me())";
				this._api.Get("/fql", new Hashtable { { "q", text } }, new Action<string, object>(this.OnFetchFriends));
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002CCA4 File Offset: 0x0002AEA4
		private void DoLookup(List<string> fbIds)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds.ToArray());
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					foreach (object obj2 in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj2;
						this.LoadUser(hashtable);
					}
				}
				this._appFriends.RemoveAll((FacebookUser obj) => !obj.UserId.Valid);
				base.State = SubSystemState.Connected;
			});
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002CCF8 File Offset: 0x0002AEF8
		private void OnFetchFriends(string err, object results)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			this._friends.Clear();
			this._appFriends.Clear();
			List<string> list = new List<string>();
			ArrayList arrayList = Dot.Array("data", results, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					hashtable["fbid"] = hashtable["uid"];
					hashtable.Remove("uid");
					FacebookUser facebookUser = this.LoadUser(hashtable);
					if (facebookUser.IsAppUser)
					{
						this._appFriends.Add(facebookUser);
						if (!facebookUser.UserId.Valid)
						{
							list.Add(facebookUser.FacebookId);
						}
					}
					this._friends.Add(facebookUser);
				}
			}
			if (list.Count > 0)
			{
				this.DoLookup(list);
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x040005A6 RID: 1446
		private FacebookAPI _api;

		// Token: 0x040005A7 RID: 1447
		private FacebookSDK _sdk;

		// Token: 0x040005A8 RID: 1448
		private FacebookConfig _config;

		// Token: 0x040005A9 RID: 1449
		private Dictionary<string, FacebookUser> _users;

		// Token: 0x040005AA RID: 1450
		private string _accessToken = string.Empty;

		// Token: 0x040005AB RID: 1451
		private List<FacebookUser> _friends;

		// Token: 0x040005AC RID: 1452
		private List<FacebookUser> _appFriends;

		// Token: 0x040005AD RID: 1453
		private FacebookUser _me;
	}
}
