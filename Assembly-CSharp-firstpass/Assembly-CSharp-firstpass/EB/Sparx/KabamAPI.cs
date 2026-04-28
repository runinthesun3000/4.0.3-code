using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000125 RID: 293
	public class KabamAPI
	{
		// Token: 0x06000823 RID: 2083 RVA: 0x000286CC File Offset: 0x000268CC
		public KabamAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
			this._deviceInfo = Version.GetDeviceInfo();
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00028708 File Offset: 0x00026908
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
				callback(result.localizedError, result.hashtable);
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00028780 File Offset: 0x00026980
		private void AddData(Request request)
		{
			request.AddData("platform", Device.MobilePlatform);
			request.AddData("device", Device.DeviceModel);
			request.AddData("version", Version.GetVersion());
			request.AddData("locale", Version.GetLocale());
			request.AddData("lang", Localizer.GetSparxLanguageCode(Hub.Instance.Config.Locale));
			request.AddData("udid", Device.UniqueIdentifier);
			request.AddData("info", this._deviceInfo);
			request.AddData("width", Screen.width);
			request.AddData("height", Screen.height);
			request.AddData("cellular", (Application.internetReachability != NetworkReachability.ReachableViaCarrierDataNetwork) ? 0 : 1);
			request.AddData("tz", Version.GetTimeZoneOffset());
			if (!string.IsNullOrEmpty(this._sha1))
			{
				request.AddData("sha1", this._sha1);
			}
			if (!string.IsNullOrEmpty(this._salt))
			{
				request.AddData("salt", this._salt);
			}
			if (!string.IsNullOrEmpty(this._chal))
			{
				request.AddData("chal", this._chal);
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000288D4 File Offset: 0x00026AD4
		public void GetSupportUrl(Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/support");
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00028920 File Offset: 0x00026B20
		public void ForgotPassword(string email, Action<string, object> callback)
		{
			Request request = this._endPoint.Post("/kabam/forgot");
			request.AddData("email", email);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.result);
				}
				else
				{
					callback(result.localizedError, result.result);
				}
			});
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00028978 File Offset: 0x00026B78
		public void Login(string naid, string email, string password, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/login");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00028A6C File Offset: 0x00026C6C
		public void LoginGuest(string naid, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/guest");
			request.AddData("naid", naid);
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00028ACC File Offset: 0x00026CCC
		public void Upgrade(string naid, string email, string password, string password2, Hashtable data, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/upgrade");
			request.AddData("email", email);
			request.AddData("naid", naid);
			request.AddData("password", password);
			request.AddData("password2", password2);
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
				}
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00028BCC File Offset: 0x00026DCC
		public void Register(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/register");
			request.numRetries = 2;
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00028C28 File Offset: 0x00026E28
		public void LoginFacebook(string naid, string accessToken, string email, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/facebook");
			request.AddData("naid", naid);
			request.AddData("access_token", accessToken);
			if (!string.IsNullOrEmpty(email))
			{
				request.AddData("email", email);
			}
			this.AddData(request);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00028CAC File Offset: 0x00026EAC
		public void SelectName(string name, Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Post("/kabam/name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response result)
			{
				this.HandleLoginResult(result, callback);
			});
		}

		// Token: 0x04000523 RID: 1315
		private EndPoint _endPoint;

		// Token: 0x04000524 RID: 1316
		private Hashtable _deviceInfo;

		// Token: 0x04000525 RID: 1317
		public string _sha1 = string.Empty;

		// Token: 0x04000526 RID: 1318
		public string _salt = string.Empty;

		// Token: 0x04000527 RID: 1319
		public string _chal = string.Empty;
	}
}
