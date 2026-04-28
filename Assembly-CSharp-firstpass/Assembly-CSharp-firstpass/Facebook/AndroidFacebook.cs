using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x020001B3 RID: 435
	internal sealed class AndroidFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00037AD0 File Offset: 0x00035CD0
		public string KeyHash
		{
			get
			{
				return this.keyHash;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00037AD8 File Offset: 0x00035CD8
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00037ADC File Offset: 0x00035CDC
		public override int DialogMode
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00037AE0 File Offset: 0x00035CE0
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00037AE8 File Offset: 0x00035CE8
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.CallFB("SetLimitEventUsage", value.ToString());
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00037B04 File Offset: 0x00035D04
		private AndroidJavaClass FB
		{
			get
			{
				if (this.fbJava == null)
				{
					this.fbJava = new AndroidJavaClass("com.facebook.unity.FB");
					if (this.fbJava == null)
					{
						throw new MissingReferenceException(string.Format("AndroidFacebook failed to load {0} class", "com.facebook.unity.FB"));
					}
				}
				return this.fbJava;
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00037B54 File Offset: 0x00035D54
		private void CallFB(string method, string args)
		{
			this.FB.CallStatic(method, new object[] { args });
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00037B6C File Offset: 0x00035D6C
		protected override void OnAwake()
		{
			this.keyHash = string.Empty;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00037B7C File Offset: 0x00035D7C
		private bool IsErrorResponse(string response)
		{
			return false;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00037B80 File Offset: 0x00035D80
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentException("appId cannot be null or empty!");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("appId", appId);
			if (cookie)
			{
				dictionary.Add("cookie", true);
			}
			if (!logging)
			{
				dictionary.Add("logging", false);
			}
			if (!status)
			{
				dictionary.Add("status", false);
			}
			if (xfbml)
			{
				dictionary.Add("xfbml", true);
			}
			if (!string.IsNullOrEmpty(channelUrl))
			{
				dictionary.Add("channelUrl", channelUrl);
			}
			if (!string.IsNullOrEmpty(authResponse))
			{
				dictionary.Add("authResponse", authResponse);
			}
			if (frictionlessRequests)
			{
				dictionary.Add("frictionlessRequests", true);
			}
			string text = Json.Serialize(dictionary);
			this.onInitComplete = onInitComplete;
			this.CallFB("Init", text.ToString());
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00037C80 File Offset: 0x00035E80
		public void OnInitComplete(string message)
		{
			this.OnLoginComplete(message);
			if (this.onInitComplete != null)
			{
				this.onInitComplete();
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00037CA0 File Offset: 0x00035EA0
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			string text = Json.Serialize(new Dictionary<string, object> { { "scope", scope } });
			base.AddAuthDelegate(callback);
			this.CallFB("Login", text);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00037CDC File Offset: 0x00035EDC
		public void OnLoginComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
				this.userId = (string)dictionary["user_id"];
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
			if (dictionary.ContainsKey("key_hash"))
			{
				this.keyHash = (string)dictionary["key_hash"];
			}
			base.OnAuthResponse(new FBResult(message, null));
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00037D8C File Offset: 0x00035F8C
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("access_token"))
			{
				this.accessToken = (string)dictionary["access_token"];
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)dictionary["expiration_timestamp"]));
			}
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00037DEC File Offset: 0x00035FEC
		public override void Logout()
		{
			this.CallFB("Logout", string.Empty);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00037E00 File Offset: 0x00036000
		public void OnLogoutComplete(string message)
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00037E20 File Offset: 0x00036020
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentNullException("message", "message cannot be null or empty!");
			}
			if (actionType != null && string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId", "You cannot provide an actionType without an objectId");
			}
			if (actionType == null && !string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("actionType", "You cannot provide an objectId without an actionType");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["message"] = message;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (actionType != null && !string.IsNullOrEmpty(objectId))
			{
				dictionary["action_type"] = actionType.ToString();
				dictionary["object_id"] = objectId;
			}
			if (to != null)
			{
				dictionary["to"] = string.Join(",", to);
			}
			if (!string.IsNullOrEmpty(filters))
			{
				dictionary["filters"] = filters;
			}
			if (maxRecipients != null)
			{
				dictionary["max_recipients"] = maxRecipients.Value;
			}
			if (!string.IsNullOrEmpty(data))
			{
				dictionary["data"] = data;
			}
			if (!string.IsNullOrEmpty(title))
			{
				dictionary["title"] = title;
			}
			this.CallFB("AppRequest", Json.Serialize(dictionary));
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00037F84 File Offset: 0x00036184
		public void OnAppRequestsComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string text = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					List<string> list = new List<string>(dictionary.Count - 1);
					foreach (string text2 in dictionary.Keys)
					{
						if (!text2.StartsWith("to"))
						{
							dictionary2[text2] = dictionary[text2];
						}
						else
						{
							list.Add((string)dictionary[text2]);
						}
					}
					dictionary2.Add("to", list);
					dictionary.Clear();
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000380BC File Offset: 0x000362BC
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			if (!string.IsNullOrEmpty(toId))
			{
				dictionary.Add("to", toId);
			}
			if (!string.IsNullOrEmpty(link))
			{
				dictionary.Add("link", link);
			}
			if (!string.IsNullOrEmpty(linkName))
			{
				dictionary.Add("name", linkName);
			}
			if (!string.IsNullOrEmpty(linkCaption))
			{
				dictionary.Add("caption", linkCaption);
			}
			if (!string.IsNullOrEmpty(linkDescription))
			{
				dictionary.Add("description", linkDescription);
			}
			if (!string.IsNullOrEmpty(picture))
			{
				dictionary.Add("picture", picture);
			}
			if (!string.IsNullOrEmpty(mediaSource))
			{
				dictionary.Add("source", mediaSource);
			}
			if (!string.IsNullOrEmpty(actionName) && !string.IsNullOrEmpty(actionLink))
			{
				dictionary.Add("actions", new Dictionary<string, object>[]
				{
					new Dictionary<string, object>
					{
						{ "name", actionName },
						{ "link", actionLink }
					}
				});
			}
			if (!string.IsNullOrEmpty(reference))
			{
				dictionary.Add("ref", reference);
			}
			if (properties != null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				foreach (KeyValuePair<string, string[]> keyValuePair in properties)
				{
					if (keyValuePair.Value.Length >= 1)
					{
						if (keyValuePair.Value.Length == 1)
						{
							dictionary2.Add(keyValuePair.Key, keyValuePair.Value[0]);
						}
						else
						{
							Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
							dictionary3.Add("text", keyValuePair.Value[0]);
							dictionary3.Add("href", keyValuePair.Value[1]);
							dictionary2.Add(keyValuePair.Key, dictionary3);
						}
					}
				}
				dictionary.Add("properties", dictionary2);
			}
			this.CallFB("FeedRequest", Json.Serialize(dictionary));
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000382F0 File Offset: 0x000364F0
		public void OnFeedRequestComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				string text = (string)dictionary["callback_id"];
				dictionary.Remove("callback_id");
				if (dictionary.Count > 0)
				{
					foreach (string text2 in dictionary.Keys)
					{
						dictionary2[text2] = dictionary[text2];
					}
					dictionary.Clear();
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), null));
				}
				else
				{
					base.OnFacebookResponse(text, new FBResult(Json.Serialize(dictionary2), "Malformed request response.  Please file a bug with facebook here: https://developers.facebook.com/bugs/create"));
				}
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000383E0 File Offset: 0x000365E0
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on Android");
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000383EC File Offset: 0x000365EC
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback != null)
			{
				this.deepLinkDelegate = callback;
				this.CallFB("GetDeepLink", string.Empty);
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0003840C File Offset: 0x0003660C
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate != null)
			{
				object empty = string.Empty;
				dictionary.TryGetValue("deep_link", out empty);
				this.deepLinkDelegate(new FBResult(empty.ToString(), null));
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0003845C File Offset: 0x0003665C
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logEvent"] = logEvent;
			if (valueToSum != null)
			{
				dictionary["valueToSum"] = valueToSum.Value;
			}
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000384C8 File Offset: 0x000366C8
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["logPurchase"] = logPurchase;
			dictionary["currency"] = (string.IsNullOrEmpty(currency) ? "USD" : currency);
			if (parameters != null)
			{
				dictionary["parameters"] = this.ToStringDict(parameters);
			}
			this.CallFB("AppEvents", Json.Serialize(dictionary));
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00038538 File Offset: 0x00036738
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
			dictionary["app_id"] = appId;
			if (callback != null)
			{
				dictionary["callback_id"] = base.AddFacebookDelegate(callback);
			}
			this.CallFB("PublishInstall", Json.Serialize(dictionary));
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00038584 File Offset: 0x00036784
		public void OnPublishInstallComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (dictionary.ContainsKey("callback_id"))
			{
				base.OnFacebookResponse((string)dictionary["callback_id"], new FBResult(string.Empty, null));
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000385D0 File Offset: 0x000367D0
		private Dictionary<string, string> ToStringDict(Dictionary<string, object> dict)
		{
			if (dict == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, object> keyValuePair in dict)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value.ToString();
			}
			return dictionary;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00038654 File Offset: 0x00036854
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x0400076D RID: 1901
		public const int BrowserDialogMode = 0;

		// Token: 0x0400076E RID: 1902
		private const string AndroidJavaFacebookClass = "com.facebook.unity.FB";

		// Token: 0x0400076F RID: 1903
		private const string CallbackIdKey = "callback_id";

		// Token: 0x04000770 RID: 1904
		private string keyHash;

		// Token: 0x04000771 RID: 1905
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x04000772 RID: 1906
		private AndroidJavaClass fbJava;

		// Token: 0x04000773 RID: 1907
		private InitDelegate onInitComplete;
	}
}
