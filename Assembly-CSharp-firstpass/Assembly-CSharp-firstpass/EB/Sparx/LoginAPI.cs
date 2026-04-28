using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000126 RID: 294
	public class LoginAPI
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x00028D04 File Offset: 0x00026F04
		public LoginAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00028D14 File Offset: 0x00026F14
		private void HandleLoginResult(Response result, Action<string, Hashtable> callback)
		{
			if (result.sucessful)
			{
				string text = Dot.String("stoken", result.hashtable, null);
				if (!string.IsNullOrEmpty(text))
				{
					this._endPoint.AddData("stoken", text);
					BugReport.AddData("stoken", text);
				}
				callback(null, result.hashtable);
			}
			else
			{
				callback(result.localizedError, null);
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00028D84 File Offset: 0x00026F84
		public void LoginEmail(string email, string password, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginEmail " + email, new object[0]);
			Request request = this._endPoint.Post("/login/email");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00028E10 File Offset: 0x00027010
		public void CreateAccount(string email, string password, string password2, Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: Create Account" + email, new object[0]);
			Request request = this._endPoint.Post("/login/new");
			request.AddData("email", email);
			request.AddData("password", password);
			request.AddData("password2", password2);
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00028EA8 File Offset: 0x000270A8
		public void CreateTempAccount(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: CreateTempAccount ", new object[0]);
			Request request = this._endPoint.Post("/login/temp");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00028F14 File Offset: 0x00027114
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00028F6C File Offset: 0x0002716C
		public void LoginUDID(Action<string, Hashtable> callback)
		{
			Debug.Log("LoginAPI: LoginUDID ", new object[0]);
			Request request = this._endPoint.Post("/login/udid");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00028FD8 File Offset: 0x000271D8
		public void LoginFacebook(string access_token, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/login/facebook");
			request.AddData("udid", Device.UniqueIdentifier);
			request.AddData("access_token", access_token);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00029040 File Offset: 0x00027240
		public void LoginFacebookEditor(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0002909C File Offset: 0x0002729C
		public void GetFacebookAccessToken(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Get("/facebook/editor");
			request.AddData("udid", Device.UniqueIdentifier);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x04000528 RID: 1320
		private EndPoint _endPoint;
	}
}
