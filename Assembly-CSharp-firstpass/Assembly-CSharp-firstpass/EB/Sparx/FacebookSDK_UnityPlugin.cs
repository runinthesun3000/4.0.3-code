using System;
using Facebook;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000136 RID: 310
	public class FacebookSDK_UnityPlugin : FacebookSDK
	{
		// Token: 0x060008C7 RID: 2247 RVA: 0x0002AFAC File Offset: 0x000291AC
		public void Init(string appId, Action callback)
		{
			this.initCallback = callback;
			FB.Init(new InitDelegate(this.OnInit), appId, FBSettings.Cookie, FBSettings.Logging, FBSettings.Status, FBSettings.Xfbml, FBSettings.FrictionlessRequests, new HideUnityDelegate(this.OnHideUnity), null);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0002AFF8 File Offset: 0x000291F8
		public void Authorize(bool silent, string[] scope, Action<string, string> callback)
		{
			string text = string.Join(",", scope);
			Debug.LogWarning("FB scope is " + text, new object[0]);
			this.authCallback = callback;
			FB.Login(text, new FacebookDelegate(this.AuthCallback));
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002B040 File Offset: 0x00029240
		public void Logout()
		{
			if (FB.IsLoggedIn)
			{
				FB.Logout();
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002B054 File Offset: 0x00029254
		public void Invite(string message)
		{
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002B058 File Offset: 0x00029258
		public void Request(string to, string message, string dataStr, Action<string, object> callback)
		{
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002B05C File Offset: 0x0002925C
		public void StreamPost(string title, string subTitle, string desc, string ImageURL, string LinkURL)
		{
			FB.Feed(string.Empty, LinkURL, title, subTitle, desc, ImageURL, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002B090 File Offset: 0x00029290
		public void Buy(string itemId)
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002B094 File Offset: 0x00029294
		public void API(string endpoint, HttpMethod method, WWWForm formData, Action<FBResult> callback)
		{
			FB.API(endpoint, method, delegate(FBResult result)
			{
				callback(result);
			}, formData);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002B0C4 File Offset: 0x000292C4
		private void OnInit()
		{
			Debug.Log("FB initialized", new object[0]);
			this.initCallback();
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002B0E4 File Offset: 0x000292E4
		private void OnHideUnity(bool isGameShown)
		{
			Debug.Log("OnHideUnity: " + isGameShown, new object[0]);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002B104 File Offset: 0x00029304
		private void AuthCallback(FBResult result)
		{
			Debug.LogWarning("authcallback! result.error = " + result.Error + ", accesstoken = " + FB.AccessToken, new object[0]);
			if (this.authCallback != null)
			{
				this.authCallback(result.Error, FB.AccessToken);
			}
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0002B158 File Offset: 0x00029358
		public bool IsLoggedIn()
		{
			return FB.IsLoggedIn;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002B160 File Offset: 0x00029360
		public void CheckPermissions(string[] scope, Action<bool> callback)
		{
			FB.API("/me/permissions", HttpMethod.GET, delegate(FBResult response)
			{
				Debug.LogWarning("permissions response - error is " + response.Error + ", text is " + response.Text, new object[0]);
				if (string.IsNullOrEmpty(response.Error))
				{
					bool flag = true;
					foreach (string text in scope)
					{
						string text2 = "\"" + text + "\":1";
						bool flag2 = response.Text.Contains(text2);
						Debug.LogWarning(string.Concat(new object[] { "permission ", text, " = ", flag2 }), new object[0]);
						flag = flag && flag2;
					}
					if (callback != null)
					{
						callback(flag);
					}
				}
				else if (callback != null)
				{
					callback(false);
				}
			}, null);
		}

		// Token: 0x04000573 RID: 1395
		private Action<string, string> authCallback;

		// Token: 0x04000574 RID: 1396
		private Action initCallback;
	}
}
