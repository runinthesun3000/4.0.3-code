using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Facebook;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public sealed class FB : ScriptableObject
{
	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00038DEC File Offset: 0x00036FEC
	private static IFacebook FacebookImpl
	{
		get
		{
			if (FB.facebook == null)
			{
				throw new NullReferenceException("Facebook object is not yet loaded.  Did you call FB.Init()?");
			}
			return FB.facebook;
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00038E08 File Offset: 0x00037008
	public static string AppId
	{
		get
		{
			return FB.appId;
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00038E10 File Offset: 0x00037010
	public static string UserId
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.UserId;
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00038E30 File Offset: 0x00037030
	public static string AccessToken
	{
		get
		{
			return (FB.facebook == null) ? string.Empty : FB.facebook.AccessToken;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00038E50 File Offset: 0x00037050
	public static DateTime AccessTokenExpiresAt
	{
		get
		{
			return (FB.facebook == null) ? DateTime.MinValue : FB.facebook.AccessTokenExpiresAt;
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00038E70 File Offset: 0x00037070
	public static bool IsLoggedIn
	{
		get
		{
			return FB.facebook != null && FB.facebook.IsLoggedIn;
		}
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x00038E8C File Offset: 0x0003708C
	public static void Init(InitDelegate onInitComplete, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.Init(onInitComplete, FBSettings.AppId, FBSettings.Cookie, FBSettings.Logging, FBSettings.Status, FBSettings.Xfbml, FBSettings.FrictionlessRequests, onHideUnity, authResponse);
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x00038EC0 File Offset: 0x000370C0
	public static void Init(InitDelegate onInitComplete, string appId, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
		FB.appId = appId;
		FB.cookie = cookie;
		FB.logging = logging;
		FB.status = status;
		FB.xfbml = xfbml;
		FB.frictionlessRequests = frictionlessRequests;
		FB.authResponse = authResponse;
		FB.OnInitComplete = onInitComplete;
		FB.OnHideUnity = onHideUnity;
		if (!FB.isInitCalled)
		{
			FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(typeof(IFacebook));
			if (versionAttributeOfType == null)
			{
				FbDebug.Warn("Cannot find Facebook SDK Version");
			}
			else
			{
				FbDebug.Info(string.Format("Using SDK {0}, Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
			}
			FBComponentFactory.GetComponent<AndroidFacebookLoader>(IfNotExist.AddNew);
			FB.isInitCalled = true;
			return;
		}
		FbDebug.Warn("FB.Init() has already been called.  You only need to call this once and only once.");
		if (FB.FacebookImpl != null)
		{
			FB.OnDllLoaded();
		}
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x00038F7C File Offset: 0x0003717C
	private static void OnDllLoaded()
	{
		FBBuildVersionAttribute versionAttributeOfType = FBBuildVersionAttribute.GetVersionAttributeOfType(FB.FacebookImpl.GetType());
		if (versionAttributeOfType != null)
		{
			FbDebug.Log(string.Format("Finished loading Facebook dll. Version {0} Build {1}", versionAttributeOfType.SdkVersion, versionAttributeOfType.BuildVersion));
		}
		FB.FacebookImpl.Init(FB.OnInitComplete, FB.appId, FB.cookie, FB.logging, FB.status, FB.xfbml, FBSettings.ChannelUrl, FB.authResponse, FB.frictionlessRequests, FB.OnHideUnity);
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x00038FF8 File Offset: 0x000371F8
	public static void Login(string scope = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.Login(scope, callback);
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x00039008 File Offset: 0x00037208
	public static void Logout()
	{
		FB.FacebookImpl.Logout();
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x00039014 File Offset: 0x00037214
	public static void AppRequest(string message, OGActionType actionType, string objectId, string[] to, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, to, null, null, null, data, title, callback);
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x00039040 File Offset: 0x00037240
	public static void AppRequest(string message, OGActionType actionType, string objectId, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, actionType, objectId, null, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x00039068 File Offset: 0x00037268
	public static void AppRequest(string message, string[] to = null, string filters = "", string[] excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate callback = null)
	{
		FB.FacebookImpl.AppRequest(message, null, null, to, filters, excludeIds, maxRecipients, data, title, callback);
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x00039090 File Offset: 0x00037290
	public static void Feed(string toId = "", string link = "", string linkName = "", string linkCaption = "", string linkDescription = "", string picture = "", string mediaSource = "", string actionName = "", string actionLink = "", string reference = "", Dictionary<string, string[]> properties = null, FacebookDelegate callback = null)
	{
		FB.FacebookImpl.FeedRequest(toId, link, linkName, linkCaption, linkDescription, picture, mediaSource, actionName, actionLink, reference, properties, callback);
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x000390BC File Offset: 0x000372BC
	public static void API(string query, HttpMethod method, FacebookDelegate callback = null, Dictionary<string, string> formData = null)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x000390CC File Offset: 0x000372CC
	public static void API(string query, HttpMethod method, FacebookDelegate callback, WWWForm formData)
	{
		FB.FacebookImpl.API(query, method, formData, callback);
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x000390DC File Offset: 0x000372DC
	public static void PublishInstall(FacebookDelegate callback = null)
	{
		FB.FacebookImpl.PublishInstall(FB.AppId, callback);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x000390F0 File Offset: 0x000372F0
	public static void GetDeepLink(FacebookDelegate callback)
	{
		FB.FacebookImpl.GetDeepLink(callback);
	}

	// Token: 0x0400077C RID: 1916
	public static InitDelegate OnInitComplete;

	// Token: 0x0400077D RID: 1917
	public static HideUnityDelegate OnHideUnity;

	// Token: 0x0400077E RID: 1918
	private static IFacebook facebook;

	// Token: 0x0400077F RID: 1919
	private static string authResponse;

	// Token: 0x04000780 RID: 1920
	private static bool isInitCalled;

	// Token: 0x04000781 RID: 1921
	private static string appId;

	// Token: 0x04000782 RID: 1922
	private static bool cookie;

	// Token: 0x04000783 RID: 1923
	private static bool logging;

	// Token: 0x04000784 RID: 1924
	private static bool status;

	// Token: 0x04000785 RID: 1925
	private static bool xfbml;

	// Token: 0x04000786 RID: 1926
	private static bool frictionlessRequests;

	// Token: 0x020001BA RID: 442
	public sealed class AppEvents
	{
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00039108 File Offset: 0x00037308
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00039124 File Offset: 0x00037324
		public static bool LimitEventUsage
		{
			get
			{
				return FB.facebook != null && FB.facebook.LimitEventUsage;
			}
			set
			{
				FB.facebook.LimitEventUsage = value;
			}
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00039134 File Offset: 0x00037334
		public static void LogEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogEvent(logEvent, valueToSum, parameters);
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00039144 File Offset: 0x00037344
		public static void LogPurchase(float logPurchase, string currency = "USD", Dictionary<string, object> parameters = null)
		{
			FB.FacebookImpl.AppEventsLogPurchase(logPurchase, currency, parameters);
		}
	}

	// Token: 0x020001BB RID: 443
	public sealed class Canvas
	{
		// Token: 0x06000D9D RID: 3485 RVA: 0x0003915C File Offset: 0x0003735C
		public static void Pay(string product, string action = "purchaseitem", int quantity = 1, int? quantityMin = null, int? quantityMax = null, string requestId = null, string pricepointId = null, string testCurrency = null, FacebookDelegate callback = null)
		{
			FB.FacebookImpl.Pay(product, action, quantity, quantityMin, quantityMax, requestId, pricepointId, testCurrency, callback);
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00039184 File Offset: 0x00037384
		public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetResolution(width, height, fullscreen, preferredRefreshRate, layoutParams);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00039194 File Offset: 0x00037394
		public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
		{
			FBScreen.SetAspectRatio(width, height, layoutParams);
		}
	}

	// Token: 0x020001BC RID: 444
	public sealed class Android
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x000391A8 File Offset: 0x000373A8
		public static string KeyHash
		{
			get
			{
				AndroidFacebook androidFacebook = FB.facebook as AndroidFacebook;
				return (!(androidFacebook != null)) ? string.Empty : androidFacebook.KeyHash;
			}
		}
	}

	// Token: 0x020001BD RID: 445
	public abstract class RemoteFacebookLoader : MonoBehaviour
	{
		// Token: 0x06000DA4 RID: 3492 RVA: 0x000391E8 File Offset: 0x000373E8
		public static IEnumerator LoadFacebookClass(string className, FB.RemoteFacebookLoader.LoadedDllCallback callback)
		{
			string url = string.Format(IntegratedPluginCanvasLocation.DllUrl, className);
			WWW www = new WWW(url);
			FbDebug.Log("loading dll: " + url);
			yield return www;
			if (www.error != null)
			{
				FbDebug.Error(www.error);
				if (FB.RemoteFacebookLoader.retryLoadCount < 3)
				{
					FB.RemoteFacebookLoader.retryLoadCount++;
				}
				www.Dispose();
				yield break;
			}
			Assembly assembly = Security.LoadAndVerifyAssembly(www.bytes);
			if (assembly == null)
			{
				FbDebug.Error("Could not securely load assembly from " + url);
				www.Dispose();
				yield break;
			}
			Type facebookClass = assembly.GetType("Facebook." + className);
			if (facebookClass == null)
			{
				FbDebug.Error(className + " not found in assembly!");
				www.Dispose();
				yield break;
			}
			IFacebook fb = typeof(FBComponentFactory).GetMethod("GetComponent").MakeGenericMethod(new Type[] { facebookClass }).Invoke(null, new object[] { IfNotExist.AddNew }) as IFacebook;
			if (fb == null)
			{
				FbDebug.Error(className + " couldn't be created.");
				www.Dispose();
				yield break;
			}
			callback(fb);
			www.Dispose();
			yield break;
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000DA5 RID: 3493
		protected abstract string className { get; }

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00039218 File Offset: 0x00037418
		private IEnumerator Start()
		{
			IEnumerator loader = FB.RemoteFacebookLoader.LoadFacebookClass(this.className, new FB.RemoteFacebookLoader.LoadedDllCallback(this.OnDllLoaded));
			while (loader.MoveNext())
			{
				object obj = loader.Current;
				yield return obj;
			}
			global::UnityEngine.Object.Destroy(this);
			yield break;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00039234 File Offset: 0x00037434
		private void OnDllLoaded(IFacebook fb)
		{
			FB.facebook = fb;
			FB.OnDllLoaded();
		}

		// Token: 0x04000787 RID: 1927
		private const string facebookNamespace = "Facebook.";

		// Token: 0x04000788 RID: 1928
		private const int maxRetryLoadCount = 3;

		// Token: 0x04000789 RID: 1929
		private static int retryLoadCount;

		// Token: 0x02000305 RID: 773
		// (Invoke) Token: 0x060015F2 RID: 5618
		public delegate void LoadedDllCallback(IFacebook fb);
	}

	// Token: 0x020001BE RID: 446
	public abstract class CompiledFacebookLoader : MonoBehaviour
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000DA9 RID: 3497
		protected abstract IFacebook fb { get; }

		// Token: 0x06000DAA RID: 3498 RVA: 0x0003924C File Offset: 0x0003744C
		private void Start()
		{
			FB.facebook = this.fb;
			FB.OnDllLoaded();
			global::UnityEngine.Object.Destroy(this);
		}
	}
}
