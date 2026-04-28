using System;
using System.Collections;
using System.Runtime.InteropServices;
using EB;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class APKSignature
{
	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600015F RID: 351 RVA: 0x00009014 File Offset: 0x00007214
	public static bool IsValid
	{
		get
		{
			if (APKSignature.DetectAndroidJNI == null)
			{
				APKSignature.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return APKSignature.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x06000160 RID: 352
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start(string jarPath);

	// Token: 0x06000161 RID: 353
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Start_Salt(string jarPath, string salt);

	// Token: 0x06000162 RID: 354
	[DllImport("apkprotect")]
	private static extern bool APK_Check_Step(int maxBytesToRead, int maxFilesToExamine, int stepsBeforeLog);

	// Token: 0x06000163 RID: 355
	[DllImport("apkprotect")]
	private static extern string APK_Check_Complete();

	// Token: 0x06000164 RID: 356 RVA: 0x00009044 File Offset: 0x00007244
	public static IEnumerator SyncGenerateSHA1SignatureFromAPK(string jarPath, global::EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start(jarPath);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete();
		}
		callback(signature);
		yield break;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00009074 File Offset: 0x00007274
	public static IEnumerator SyncGenerateHMACSignatureFromAPK(string jarPath, string salt, global::EB.Action<string> callback)
	{
		string signature = string.Empty;
		bool success = APKSignature.APK_Check_Start_Salt(jarPath, salt);
		if (success)
		{
			bool complete = false;
			do
			{
				yield return 1;
				complete = APKSignature.APK_Check_Step(51200, 20, 10);
			}
			while (!complete);
			signature = APKSignature.APK_Check_Complete();
		}
		callback(signature);
		yield break;
	}

	// Token: 0x040000F3 RID: 243
	private static AndroidJavaClass DetectAndroidJNI;
}
