using System;
using EB;
using UnityEngine;

// Token: 0x020001D8 RID: 472
public class MobileAppTrackerPlugin : MonoBehaviour
{
	// Token: 0x06000E81 RID: 3713 RVA: 0x0003CA1C File Offset: 0x0003AC1C
	private void Start()
	{
		if (!MobileAppTrackerPlugin._initialized && !string.IsNullOrEmpty(this.AdvertiserId) && !string.IsNullOrEmpty(this.AppKey))
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				global::EB.Debug.LogError("No com.unity3d.player.UnityPlayer", new object[0]);
				return;
			}
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static == null)
			{
				global::EB.Debug.LogError("No playerActivityContext", new object[0]);
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker = new AndroidJavaObject("com.mobileapptracker.MobileAppTracker", new object[]
			{
				@static,
				this.AdvertiserId.Trim(),
				this.AppKey.Trim()
			});
			if (MobileAppTrackerPlugin._mobileAppTracker == null)
			{
				global::EB.Debug.LogError("Couldn't create MobileAppTrackerPlugin", new object[0]);
				return;
			}
			MobileAppTrackerPlugin._mobileAppTracker.Call("setDebugMode", new object[] { true });
			MobileAppTrackerPlugin._mobileAppTracker.Call<int>("trackInstall", new object[0]);
			MobileAppTrackerPlugin._initialized = true;
			global::EB.Debug.LogError("MobileAppTrackerPlugin initialized", new object[0]);
		}
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x0003CB34 File Offset: 0x0003AD34
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x0003CB44 File Offset: 0x0003AD44
	public static void Track(string action)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("trackAction", new object[] { action });
		}
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x0003CB6C File Offset: 0x0003AD6C
	public static void SetUserId(string uid)
	{
		if (MobileAppTrackerPlugin._initialized)
		{
			MobileAppTrackerPlugin._mobileAppTracker.Call("setUserId", new object[] { uid });
		}
	}

	// Token: 0x040007EA RID: 2026
	public string AdvertiserId = string.Empty;

	// Token: 0x040007EB RID: 2027
	public string AppKey = string.Empty;

	// Token: 0x040007EC RID: 2028
	public string BundleId = string.Empty;

	// Token: 0x040007ED RID: 2029
	private static bool _initialized;

	// Token: 0x040007EE RID: 2030
	private static AndroidJavaObject _mobileAppTracker;
}
