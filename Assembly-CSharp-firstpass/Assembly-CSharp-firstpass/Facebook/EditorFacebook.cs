using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook
{
	// Token: 0x020001B6 RID: 438
	internal class EditorFacebook : AbstractFacebook, IFacebook
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x000386A4 File Offset: 0x000368A4
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x000386A8 File Offset: 0x000368A8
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

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x000386AC File Offset: 0x000368AC
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x000386B4 File Offset: 0x000368B4
		public override bool LimitEventUsage
		{
			get
			{
				return this.limitEventUsage;
			}
			set
			{
				this.limitEventUsage = value;
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x000386C0 File Offset: 0x000368C0
		protected override void OnAwake()
		{
			base.StartCoroutine(FB.RemoteFacebookLoader.LoadFacebookClass("CanvasFacebook", new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded)));
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x000386E0 File Offset: 0x000368E0
		public override void Init(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			base.StartCoroutine(this.OnInit(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate));
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0003870C File Offset: 0x0003690C
		private IEnumerator OnInit(InitDelegate onInitComplete, string appId, bool cookie = false, bool logging = true, bool status = true, bool xfbml = false, string channelUrl = "", string authResponse = null, bool frictionlessRequests = false, HideUnityDelegate hideUnityDelegate = null)
		{
			while (this.fb == null)
			{
				yield return null;
			}
			this.fb.Init(onInitComplete, appId, cookie, logging, status, xfbml, channelUrl, authResponse, frictionlessRequests, hideUnityDelegate);
			if (onInitComplete != null)
			{
				onInitComplete();
			}
			yield break;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x000387C4 File Offset: 0x000369C4
		private void OnDllLoaded(IFacebook fb)
		{
			this.fb = (AbstractFacebook)fb;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x000387D4 File Offset: 0x000369D4
		public override void Login(string scope = "", FacebookDelegate callback = null)
		{
			base.AddAuthDelegate(callback);
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000387E4 File Offset: 0x000369E4
		public override void Logout()
		{
			this.isLoggedIn = false;
			this.userId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.UserId = string.Empty;
			this.fb.AccessToken = string.Empty;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00038824 File Offset: 0x00036A24
		public override void AppRequest(string message, OGActionType actionType, string objectId, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
		{
			this.fb.AppRequest(message, actionType, objectId, to, filters, excludeIds, maxRecipients, data, title, callback);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00038850 File Offset: 0x00036A50
		public override void FeedRequest(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
		{
			this.fb.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x00038880 File Offset: 0x00036A80
		public override void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FbDebug.Info("Pay method only works with Facebook Canvas.  Does nothing in the Unity Editor, iOS or Android");
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0003888C File Offset: 0x00036A8C
		public override void GetAuthResponse(FacebookDelegate callback = null)
		{
			this.fb.GetAuthResponse(callback);
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0003889C File Offset: 0x00036A9C
		public override void PublishInstall(string appId, FacebookDelegate callback = null)
		{
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000388A0 File Offset: 0x00036AA0
		public override void GetDeepLink(FacebookDelegate callback)
		{
			FbDebug.Info("No Deep Linking in the Editor");
			if (callback != null)
			{
				callback(new FBResult("<platform dependent>", null));
			}
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x000388C4 File Offset: 0x00036AC4
		public override void AppEventsLogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x000388D0 File Offset: 0x00036AD0
		public override void AppEventsLogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FbDebug.Log("Pew! Pretending to send this off.  Doesn't actually work in the editor");
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x000388DC File Offset: 0x00036ADC
		public void MockLoginCallback(FBResult result)
		{
			global::UnityEngine.Object.Destroy(FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew));
			if (result.Error != null)
			{
				this.BadAccessToken(result.Error);
				return;
			}
			try
			{
				List<object> list = (List<object>)Json.Deserialize(result.Text);
				List<string> list2 = new List<string>();
				foreach (object obj in list)
				{
					if (obj is Dictionary<string, object>)
					{
						Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
						if (dictionary.ContainsKey("body"))
						{
							list2.Add((string)dictionary["body"]);
						}
					}
				}
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)Json.Deserialize(list2[0]);
				Dictionary<string, object> dictionary3 = (Dictionary<string, object>)Json.Deserialize(list2[1]);
				if (FB.AppId != (string)dictionary3["id"])
				{
					this.BadAccessToken("Access token is not for current app id: " + FB.AppId);
				}
				else
				{
					this.userId = (string)dictionary2["id"];
					this.fb.UserId = this.userId;
					this.fb.AccessToken = this.accessToken;
					this.isLoggedIn = true;
					base.OnAuthResponse(new FBResult(string.Empty, null));
				}
			}
			catch (Exception ex)
			{
				this.BadAccessToken("Could not get data from access token: " + ex.Message);
			}
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00038AA4 File Offset: 0x00036CA4
		public void MockCancelledLoginCallback()
		{
			base.OnAuthResponse(new FBResult(string.Empty, null));
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00038AB8 File Offset: 0x00036CB8
		private void BadAccessToken(string error)
		{
			FbDebug.Error(error);
			this.userId = string.Empty;
			this.fb.UserId = string.Empty;
			this.accessToken = string.Empty;
			this.fb.AccessToken = string.Empty;
			FBComponentFactory.GetComponent<EditorFacebookAccessToken>(IfNotExist.AddNew);
		}

		// Token: 0x04000774 RID: 1908
		private AbstractFacebook fb;

		// Token: 0x04000775 RID: 1909
		private FacebookDelegate loginCallback;
	}
}
