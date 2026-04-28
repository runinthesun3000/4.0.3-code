using System;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class GooglePlayDownloader
{
	// Token: 0x06000167 RID: 359 RVA: 0x000090BC File Offset: 0x000072BC
	static GooglePlayDownloader()
	{
		if (!GooglePlayDownloader.RunningOnAndroid())
		{
			return;
		}
		GooglePlayDownloader.Environment = new AndroidJavaClass("android.os.Environment");
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderService"))
		{
			androidJavaClass.SetStatic<string>("BASE64_PUBLIC_KEY", GooglePlayDownloader.PUBLIC_KEY);
			androidJavaClass.SetStatic<byte[]>("SALT", new byte[]
			{
				1, 43, 244, byte.MaxValue, 54, 98, 156, 244, 43, 2,
				248, 252, 9, 5, 150, 148, 223, 45, byte.MaxValue, 84
			});
		}
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00009154 File Offset: 0x00007354
	public static bool RunningOnAndroid()
	{
		if (GooglePlayDownloader.detectAndroidJNI == null)
		{
			GooglePlayDownloader.detectAndroidJNI = new AndroidJavaClass("android.os.Build");
		}
		return GooglePlayDownloader.detectAndroidJNI.GetRawClass() != IntPtr.Zero;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00009184 File Offset: 0x00007384
	public static string GetExpansionFilePath()
	{
		GooglePlayDownloader.populateOBBData();
		if (GooglePlayDownloader.Environment.CallStatic<string>("getExternalStorageState", new object[0]) != "mounted")
		{
			return null;
		}
		string text2;
		using (AndroidJavaObject androidJavaObject = GooglePlayDownloader.Environment.CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]))
		{
			string text = androidJavaObject.Call<string>("getPath", new object[0]);
			text2 = string.Format("{0}/{1}/{2}", text, "Android/obb", GooglePlayDownloader.obb_package);
		}
		return text2;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00009230 File Offset: 0x00007430
	public static string GetMainOBBPath(string expansionFilePath)
	{
		GooglePlayDownloader.populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = string.Format("{0}/main.{1}.{2}.obb", expansionFilePath, GooglePlayDownloader.obb_version, GooglePlayDownloader.obb_package);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00009274 File Offset: 0x00007474
	public static string GetPatchOBBPath(string expansionFilePath)
	{
		GooglePlayDownloader.populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = string.Format("{0}/patch.{1}.{2}.obb", expansionFilePath, GooglePlayDownloader.obb_version, GooglePlayDownloader.obb_package);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x000092B8 File Offset: 0x000074B8
	public static void FetchOBB()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", new object[]
			{
				@static,
				new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderActivity")
			});
			int num = 65536;
			androidJavaObject.Call<AndroidJavaObject>("addFlags", new object[] { num });
			androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[]
			{
				"unityplayer.Activity",
				@static.Call<AndroidJavaObject>("getClass", new object[0]).Call<string>("getName", new object[0])
			});
			@static.Call("startActivity", new object[] { androidJavaObject });
			if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
			{
				global::EB.Debug.LogError("Exception occurred while attempting to start DownloaderActivity - is the AndroidManifest.xml incorrect?", new object[0]);
				AndroidJNI.ExceptionDescribe();
				AndroidJNI.ExceptionClear();
			}
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x0600016D RID: 365 RVA: 0x000093D0 File Offset: 0x000075D0
	public static int ObbVersion
	{
		get
		{
			return GooglePlayDownloader.obb_version;
		}
	}

	// Token: 0x0600016E RID: 366 RVA: 0x000093D8 File Offset: 0x000075D8
	private static void populateOBBData()
	{
		if (GooglePlayDownloader.obb_version != 0)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			GooglePlayDownloader.obb_package = @static.Call<string>("getPackageName", new object[0]);
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]).Call<AndroidJavaObject>("getPackageInfo", new object[]
			{
				GooglePlayDownloader.obb_package,
				0
			});
			GooglePlayDownloader.obb_version = androidJavaObject.Get<int>("versionCode");
		}
	}

	// Token: 0x040000F4 RID: 244
	private const string Environment_MEDIA_MOUNTED = "mounted";

	// Token: 0x040000F5 RID: 245
	public static string PUBLIC_KEY = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtNxlanMbtucmtn1tkDPDbiZjMv8T0hzaoKMQ31mUFUi4FVKybl3ha6n/kycyi7dUQkZPaRzZ9PT65YB9PiscLU28pqCtY0HO95EUXWlNEkZNWH54L/38k3G8kr/C7A7VaALhzEgUn3YsjhEXBB3z2gtOauQKXs6+A7n52r1+xegkIFpfkvTN4lk4Yk1ISask9pycnTf8T62EjTyUUuYvr6pcQWH+sjJzfXCAAgOd/mOsavvm3pOVmxmaXWvQ11kG8G6YVnRZLv1KPtbmGBVEjZCB4Nm4B7atdfwfI0eljprxCiwL1bhTon5qgCVmwtnOM7Y56Xb9ogahHQxEYocRowIDAQAB";

	// Token: 0x040000F6 RID: 246
	private static AndroidJavaClass detectAndroidJNI;

	// Token: 0x040000F7 RID: 247
	private static AndroidJavaClass Environment;

	// Token: 0x040000F8 RID: 248
	private static string obb_package;

	// Token: 0x040000F9 RID: 249
	private static int obb_version;
}
