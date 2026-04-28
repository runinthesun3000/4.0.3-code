using System;
using UnityEngine;

// Token: 0x020001CB RID: 459
public class GCM
{
	// Token: 0x06000E03 RID: 3587 RVA: 0x00039D3C File Offset: 0x00037F3C
	public static void Initialize()
	{
		if (Application.platform == RuntimePlatform.Android && GCM._receiver == null)
		{
			GCM._receiver = new GameObject("GCMReceiver");
			GCM._receiver.AddComponent("GCMReceiver");
		}
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x00039D7C File Offset: 0x00037F7C
	public static void ShowToast(string message)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.Util"))
			{
				androidJavaClass.CallStatic("showToast", new object[] { message });
			}
		}
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x00039DE4 File Offset: 0x00037FE4
	public static void Register(params string[] senderIds)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				string text = string.Join(",", senderIds);
				androidJavaClass.CallStatic("register", new object[] { text });
			}
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x00039E58 File Offset: 0x00038058
	public static void Unregister()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("unregister", new object[0]);
			}
		}
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x00039EBC File Offset: 0x000380BC
	public static bool IsRegistered()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegistered", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000E08 RID: 3592 RVA: 0x00039F28 File Offset: 0x00038128
	public static string GetRegistrationId()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<string>("getRegistrationId", new object[0]);
			}
		}
		return null;
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x00039F94 File Offset: 0x00038194
	public static void SetRegisteredOnServer(bool isRegistered)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisteredOnServer", new object[] { isRegistered });
			}
		}
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0003A000 File Offset: 0x00038200
	public static bool IsRegisteredOnServer()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<bool>("isRegisteredOnServer", new object[0]);
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x0003A06C File Offset: 0x0003826C
	public static void SetRegisterOnServerLifespan(long lifespan)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				androidJavaClass.CallStatic("setRegisterOnServerLifespan", new object[] { lifespan });
			}
		}
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x0003A0D8 File Offset: 0x000382D8
	public static long GetRegisterOnServerLifespan()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.otherlevels.androidportal.UnityGCMRegister"))
			{
				return androidJavaClass.CallStatic<long>("getRegisterOnServerLifespan", new object[0]);
			}
		}
		return 0L;
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0003A148 File Offset: 0x00038348
	public static void SetErrorCallback(Action<string> onError)
	{
		GCMReceiver._onError = onError;
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x0003A150 File Offset: 0x00038350
	public static void SetMessageCallback(Action<string> onMessage)
	{
		GCMReceiver._onMessage = onMessage;
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0003A158 File Offset: 0x00038358
	public static void SetRegisteredCallback(Action<string> onRegistered)
	{
		GCMReceiver._onRegistered = onRegistered;
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x0003A160 File Offset: 0x00038360
	public static void SetUnregisteredCallback(Action<string> onUnregistered)
	{
		GCMReceiver._onUnregistered = onUnregistered;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0003A168 File Offset: 0x00038368
	public static void SetDeleteMessagesCallback(Action<int> onDeleteMessages)
	{
		GCMReceiver._onDeleteMessages = onDeleteMessages;
	}

	// Token: 0x040007A7 RID: 1959
	private const string CLASS_NAME = "com.otherlevels.androidportal.UnityGCMRegister";

	// Token: 0x040007A8 RID: 1960
	private static GameObject _receiver;
}
