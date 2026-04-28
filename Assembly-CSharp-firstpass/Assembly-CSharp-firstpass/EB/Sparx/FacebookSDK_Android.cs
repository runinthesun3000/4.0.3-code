using System;
using System.Collections;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000133 RID: 307
	public class FacebookSDK_Android : FacebookSDK
	{
		// Token: 0x060008A6 RID: 2214 RVA: 0x0002A758 File Offset: 0x00028958
		public FacebookSDK_Android()
		{
			Debug.Log("!*!*!*Facebook ctr", new object[0]);
			GameObject gameObject = new GameObject(this.kMessageHandlerName, new Type[] { typeof(SparxFacebookSDK_Android) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this.Callbacks = gameObject.GetComponent<SparxFacebookSDK_Android>();
			if (this.Callbacks != null)
			{
				Debug.Log("!*!*!*Facebook ctr: Success", new object[0]);
			}
			else
			{
				Debug.LogError("!*!*!*Facebook ctr: Failed - Couldn't construct callback object", new object[0]);
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0002A804 File Offset: 0x00028A04
		public void Init(string appId, Action callback)
		{
			Debug.Log("!*!*!*Facebook Init: appId = " + appId, new object[0]);
			if (!string.IsNullOrEmpty(appId))
			{
				if (string.IsNullOrEmpty(this.AppId))
				{
					this.AppId = appId;
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					if (androidJavaClass != null)
					{
						this.CurrentActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
						if (this.CurrentActivity != null)
						{
							bool flag = this.CurrentActivity.Call<bool>("FacebookInit", new object[] { this.AppId });
							if (flag)
							{
								Debug.Log("!*!*!*Facebook Init: Success", new object[0]);
							}
							else
							{
								Debug.LogError("!*!*!*Facebook Init: Failed - FacebookInit returned false. Check FacebookIAP stream for more info", new object[0]);
							}
						}
						else
						{
							Debug.LogError("!*!*!*Facebook Init: Failed - Could not get the currentActivity", new object[0]);
						}
					}
					else
					{
						Debug.LogError("!*!*!*Facebook Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
					}
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Init: Failed - Duplicate initialization", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Init: Failed - appId is empty or null", new object[0]);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002A918 File Offset: 0x00028B18
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			string text = string.Join(",", scope);
			Debug.Log("!*!*!*Facebook Authorize: silent = " + silent.ToString() + " scope = " + text, new object[0]);
			if (this.CurrentActivity != null)
			{
				this.Callbacks.Emitter.Once<object>("authorize", delegate(object result)
				{
					string text2 = Dot.String("err", result, null);
					string text3 = Dot.String("access_token", result, null);
					this._accessToken = text3;
					callback(text2, text3);
				});
				bool flag = !silent;
				bool flag2 = this.CurrentActivity.Call<bool>("FacebookLogin", new object[] { text, flag, this.kMessageHandlerName, "OnAuthorize", "OnAuthorizeFailed" });
				if (flag2)
				{
					Debug.Log("!*!*!*Facebook Authorize: Pending - Login request is pending completion. Waiting for Callback", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Authorize: Failed - FacebookLogin returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Authorize: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002AA18 File Offset: 0x00028C18
		public bool IsLoggedIn()
		{
			return !string.IsNullOrEmpty(this._accessToken);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0002AA28 File Offset: 0x00028C28
		public void Logout()
		{
			Debug.Log("!*!*!*Facebook Logout", new object[0]);
			if (this.CurrentActivity != null)
			{
				bool flag = this.CurrentActivity.Call<bool>("FacebookLogout", new object[0]);
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Logout: Success", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Logout: Failed - FacebookLogout returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Logout: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0002AAA8 File Offset: 0x00028CA8
		public void Invite(string message)
		{
			Debug.Log("!*!*!*Facebook Invite: message = " + message, new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["message"] = message;
				hashtable["data"] = JSON.Stringify(new Hashtable { { "type", "invite" } });
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnInviteSuccess",
					"OnInviteFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Invite: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Invite: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Invite: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002AB90 File Offset: 0x00028D90
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook Request: to = ", to, " message = ", message, " dataStr = ", dataStr }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "apprequests";
				hashtable["message"] = message;
				hashtable["to"] = to;
				hashtable["data"] = dataStr;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"apprequests",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnRequestSuccess",
					"OnRequestFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook Request: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook Request: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook Request: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0002ACA0 File Offset: 0x00028EA0
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
			Debug.Log(string.Concat(new string[] { "!*!*!*Facebook StreamPost: title = ", title, " subTitle = ", subTitle, " desc = ", desc, " ImageURL = ", ImageURL, " LinkURL = ", LinkURL }), new object[0]);
			if (this.CurrentActivity != null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["method"] = "feed";
				hashtable["name"] = title;
				hashtable["link"] = LinkURL;
				hashtable["caption"] = subTitle;
				hashtable["picture"] = ImageURL;
				hashtable["description"] = desc;
				bool flag = this.CurrentActivity.Call<bool>("FacebookUI", new object[]
				{
					"feed",
					JSON.Stringify(hashtable),
					this.kMessageHandlerName,
					"OnStreamPostSuccess",
					"OnStreamPostFailed"
				});
				if (flag)
				{
					Debug.Log("!*!*!*Facebook StreamPost: Pending", new object[0]);
				}
				else
				{
					Debug.LogError("!*!*!*Facebook StreamPost: Failed - FacebookUI returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*Facebook StreamPost: Failed - CurrentActivity was null. Either Init was not called or it failed", new object[0]);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002ADE4 File Offset: 0x00028FE4
		public void Buy(string itemId)
		{
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0002ADE8 File Offset: 0x00028FE8
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0002ADEC File Offset: 0x00028FEC
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
		}

		// Token: 0x0400056D RID: 1389
		private readonly string kMessageHandlerName = "FacebookSDK_Android_Callbacks";

		// Token: 0x0400056E RID: 1390
		private SparxFacebookSDK_Android Callbacks;

		// Token: 0x0400056F RID: 1391
		private string AppId = string.Empty;

		// Token: 0x04000570 RID: 1392
		private AndroidJavaObject CurrentActivity;

		// Token: 0x04000571 RID: 1393
		private string _accessToken = string.Empty;
	}
}
