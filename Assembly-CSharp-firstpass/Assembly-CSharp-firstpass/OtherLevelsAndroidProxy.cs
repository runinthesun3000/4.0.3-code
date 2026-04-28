using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000287 RID: 647
public class OtherLevelsAndroidProxy : MonoBehaviour
{
	// Token: 0x06001339 RID: 4921 RVA: 0x0005ADFC File Offset: 0x00058FFC
	private void Awake()
	{
		if (Device.MobilePlatform == "amazonapp")
		{
			global::EB.Debug.Log("Amazon device - disabling otherlevels", new object[0]);
			global::UnityEngine.Object.DestroyImmediate(this);
			return;
		}
		if (Array.Exists<global::UnityEngine.Object>(global::UnityEngine.Object.FindObjectsOfType(typeof(OtherLevelsAndroidProxy)), (global::UnityEngine.Object obj) => obj != this))
		{
			global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		OtherLevelsSDK.appKey = this.appKey;
		global::EB.Debug.Log("Proxy:Create", new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		androidJavaObject.Call("registerCreate", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x0005AEDC File Offset: 0x000590DC
	private void OnApplicationFocus(bool focus)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!focus)
		{
			global::EB.Debug.Log("Proxy:Stop", new object[0]);
			androidJavaObject.Call("registerStop", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			this.lostFocus = true;
		}
		else
		{
			if (this.lostFocus)
			{
				global::EB.Debug.Log("Proxy:Restart", new object[0]);
				androidJavaObject.Call("registerRestart", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.lostFocus = false;
			}
			global::EB.Debug.Log("Proxy:Start", new object[0]);
			androidJavaObject.Call("registerStart", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
			if (this.firstStart)
			{
				global::EB.Debug.Log("Proxy:Resume", new object[0]);
				androidJavaObject.Call("registerResume", new object[]
				{
					OtherLevelsSDK.appKey,
					@static
				});
				this.firstStart = false;
				if (this.push_enabled)
				{
					GCM.Initialize();
					GCM.Register(OtherLevelsAndroidProxy.SENDER_IDS);
				}
			}
		}
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x0005B024 File Offset: 0x00059224
	private void OnApplicationPause(bool paused)
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (paused)
		{
			global::EB.Debug.Log("Proxy:Pause", new object[0]);
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		else
		{
			global::EB.Debug.Log("Proxy:Resume", new object[0]);
			androidJavaObject.Call("registerResume", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		this.isPaused = paused;
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x0005B0D4 File Offset: 0x000592D4
	private void OnApplicationQuit()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.otherlevels.android.library.OlAndroidLibrary");
		AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
		if (!this.isPaused)
		{
			global::EB.Debug.Log("Proxy:Pause", new object[0]);
			androidJavaObject.Call("registerPause", new object[]
			{
				OtherLevelsSDK.appKey,
				@static
			});
		}
		global::EB.Debug.Log("Proxy:Stop", new object[0]);
		androidJavaObject.Call("registerStop", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
		global::EB.Debug.Log("Proxy:Destroy", new object[0]);
		androidJavaObject.Call("registerDestroy", new object[]
		{
			OtherLevelsSDK.appKey,
			@static
		});
	}

	// Token: 0x04000C57 RID: 3159
	public string appKey = "APP_KEY";

	// Token: 0x04000C58 RID: 3160
	public bool push_enabled;

	// Token: 0x04000C59 RID: 3161
	private bool lostFocus;

	// Token: 0x04000C5A RID: 3162
	private bool isPaused;

	// Token: 0x04000C5B RID: 3163
	private bool firstStart = true;

	// Token: 0x04000C5C RID: 3164
	public static string[] SENDER_IDS = new string[] { "657280365397" };
}
