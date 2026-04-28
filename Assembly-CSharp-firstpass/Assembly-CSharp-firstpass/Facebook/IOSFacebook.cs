using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook
{
	// Token: 0x020001C6 RID: 454
	internal class IOSFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x06000DDA RID: 3546 RVA: 0x0003967C File Offset: 0x0003787C
		private void iosInit(bool cookie, bool logging, bool status, bool frictionlessRequests, string urlSuffix)
		{
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00039680 File Offset: 0x00037880
		private void iosLogin(string scope)
		{
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00039684 File Offset: 0x00037884
		private void iosLogout()
		{
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00039688 File Offset: 0x00037888
		private void iosSetShareDialogMode(int mode)
		{
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0003968C File Offset: 0x0003788C
		private void iosFeedRequest(int requestId, string toId, string link, string linkName, string linkCaption, string linkDescription, string picture, string mediaSource, string actionName, string actionLink, string reference)
		{
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x00039690 File Offset: 0x00037890
		private void iosAppRequest(int requestId, string message, string actionType, string objectId, string[] to = null, int toLength = 0, string filters = "", string[] excludeIds = null, int excludeIdsLength = 0, bool hasMaxRecipients = false, int maxRecipients = 0, string data = "", string title = "")
		{
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00039694 File Offset: 0x00037894
		private void iosFBSettingsPublishInstall(int requestId, string appId)
		{
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00039698 File Offset: 0x00037898
		private void iosFBAppEventsLogEvent(string logEvent, double valueToSum, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003969C File Offset: 0x0003789C
		private void iosFBAppEventsLogPurchase(double logPurchase, string currency, int numParams, string[] paramKeys, string[] paramVals)
		{
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x000396A0 File Offset: 0x000378A0
		private void iosFBAppEventsSetLimitEventUsage(bool limitEventUsage)
		{
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x000396A4 File Offset: 0x000378A4
		private void iosGetDeepLink()
		{
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x000396A8 File Offset: 0x000378A8
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x000396B0 File Offset: 0x000378B0
		public override int DialogMode
		{
			get
			{
				return this.dialogMode;
			}
			set
			{
				this.dialogMode = value;
				this.iosSetShareDialogMode(this.dialogMode);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x000396C8 File Offset: 0x000378C8
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000396D0 File Offset: 0x000378D0
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
				this.iosFBAppEventsSetLimitEventUsage(value);
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x000396E0 File Offset: 0x000378E0
		protected override void OnAwake()
		{
			this.accessToken = "NOT_USED_ON_IOS_FACEBOOK";
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000396F0 File Offset: 0x000378F0
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			this.iosInit(cookie, logging, status, frictionlessRequests, FBSettings.IosURLSuffix);
			this.externalInitDelegate = onInitComplete;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0003970C File Offset: 0x0003790C
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			this.iosLogin(scope);
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0003971C File Offset: 0x0003791C
		public override void Logout()
		{
			this.iosLogout();
			this.isLoggedIn = false;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0003972C File Offset: 0x0003792C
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
			this.iosAppRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), message, (actionType == null) ? null : actionType.ToString(), objectId, to, (to == null) ? 0 : to.Length, filters, excludeIds, (excludeIds == null) ? 0 : excludeIds.Length, maxRecipients != null, (maxRecipients == null) ? 0 : maxRecipients.Value, data, title);
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0003980C File Offset: 0x00037A0C
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.iosFeedRequest(Convert.ToInt32(base.AddFacebookDelegate(callback)), toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00039840 File Offset: 0x00037A40
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			throw new PlatformNotSupportedException("There is no Facebook Pay Dialog on iOS");
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003984C File Offset: 0x00037A4C
		public override void GetDeepLink(FacebookDelegate callback)
		{
			if (callback == null)
			{
				return;
			}
			this.deepLinkDelegate = callback;
			this.iosGetDeepLink();
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00039864 File Offset: 0x00037A64
		public void OnGetDeepLinkComplete(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			if (this.deepLinkDelegate == null)
			{
				return;
			}
			object empty = string.Empty;
			dictionary.TryGetValue("deep_link", out empty);
			this.deepLinkDelegate(new FBResult(empty.ToString(), null));
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000398B4 File Offset: 0x00037AB4
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (valueToSum != null)
			{
				this.iosFBAppEventsLogEvent(logEvent, (double)valueToSum.Value, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
			else
			{
				this.iosFBAppEventsLogEvent(logEvent, 0.0, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
			}
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00039920 File Offset: 0x00037B20
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			IOSFacebook.NativeDict nativeDict = this.MarshallDict(parameters);
			if (string.IsNullOrEmpty(currency))
			{
				currency = "USD";
			}
			this.iosFBAppEventsLogPurchase((double)logPurchase, currency, nativeDict.numEntries, nativeDict.keys, nativeDict.vals);
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00039964 File Offset: 0x00037B64
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
			this.iosFBSettingsPublishInstall(Convert.ToInt32(base.AddFacebookDelegate(callback)), appId);
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003997C File Offset: 0x00037B7C
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, object> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, object> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value.ToString();
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00039A54 File Offset: 0x00037C54
		private IOSFacebook.NativeDict MarshallDict(Dictionary<string, string> dict)
		{
			IOSFacebook.NativeDict nativeDict = new IOSFacebook.NativeDict();
			if (dict != null && dict.Count > 0)
			{
				nativeDict.keys = new string[dict.Count];
				nativeDict.vals = new string[dict.Count];
				nativeDict.numEntries = 0;
				foreach (KeyValuePair<string, string> keyValuePair in dict)
				{
					nativeDict.keys[nativeDict.numEntries] = keyValuePair.Key;
					nativeDict.vals[nativeDict.numEntries] = keyValuePair.Value;
					nativeDict.numEntries++;
				}
			}
			return nativeDict;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00039B28 File Offset: 0x00037D28
		private void OnInitComplete(string msg)
		{
			if (!string.IsNullOrEmpty(msg))
			{
				this.OnLogin(msg);
			}
			this.externalInitDelegate();
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x00039B48 File Offset: 0x00037D48
		public void OnLogin(string msg)
		{
			if (string.IsNullOrEmpty(msg))
			{
				base.OnAuthResponse(new FBResult("{\"cancelled\":true}", null));
				return;
			}
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(msg);
			if (dictionary.ContainsKey("user_id"))
			{
				this.isLoggedIn = true;
			}
			this.ParseLoginDict(dictionary);
			base.OnAuthResponse(new FBResult(msg, null));
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00039BAC File Offset: 0x00037DAC
		public void ParseLoginDict(Dictionary<string, object> parameters)
		{
			if (parameters.ContainsKey("user_id"))
			{
				this.userId = (string)parameters["user_id"];
			}
			if (parameters.ContainsKey("access_token"))
			{
				this.accessToken = (string)parameters["access_token"];
			}
			if (parameters.ContainsKey("expiration_timestamp"))
			{
				this.accessTokenExpiresAt = this.FromTimestamp(int.Parse((string)parameters["expiration_timestamp"]));
			}
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x00039C38 File Offset: 0x00037E38
		public void OnAccessTokenRefresh(string message)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)Json.Deserialize(message);
			this.ParseLoginDict(dictionary);
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00039C58 File Offset: 0x00037E58
		private DateTime FromTimestamp(int timestamp)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
			return dateTime.AddSeconds((double)timestamp);
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00039C80 File Offset: 0x00037E80
		public void OnLogout(string msg)
		{
			this.isLoggedIn = false;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x00039C8C File Offset: 0x00037E8C
		public void OnRequestComplete(string msg)
		{
			int num = msg.IndexOf(":");
			if (num <= 0)
			{
				FbDebug.Error("Malformed callback from ios.  I expected the form id:message but couldn't find either the ':' character or the id.");
				FbDebug.Error("Here's the message that errored: " + msg);
				return;
			}
			string text = msg.Substring(0, num);
			string text2 = msg.Substring(num + 1);
			FbDebug.Info("id:" + text + " msg:" + text2);
			base.OnFacebookResponse(text, new FBResult(text2, null));
		}

		// Token: 0x0400079A RID: 1946
		private const string CancelledResponse = "{\"cancelled\":true}";

		// Token: 0x0400079B RID: 1947
		private int dialogMode = 1;

		// Token: 0x0400079C RID: 1948
		private InitDelegate externalInitDelegate;

		// Token: 0x0400079D RID: 1949
		private FacebookDelegate deepLinkDelegate;

		// Token: 0x020001C7 RID: 455
		private class NativeDict
		{
			// Token: 0x06000DFE RID: 3582 RVA: 0x00039D00 File Offset: 0x00037F00
			public NativeDict()
			{
				this.numEntries = 0;
				this.keys = null;
				this.vals = null;
			}

			// Token: 0x0400079E RID: 1950
			public int numEntries;

			// Token: 0x0400079F RID: 1951
			public string[] keys;

			// Token: 0x040007A0 RID: 1952
			public string[] vals;
		}

		// Token: 0x020001C8 RID: 456
		public enum FBInsightsFlushBehavior
		{
			// Token: 0x040007A2 RID: 1954
			FBInsightsFlushBehaviorAuto,
			// Token: 0x040007A3 RID: 1955
			FBInsightsFlushBehaviorExplicitOnly
		}
	}
}
