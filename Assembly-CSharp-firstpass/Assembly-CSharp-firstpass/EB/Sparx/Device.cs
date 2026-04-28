using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001B0 RID: 432
	public static class Device
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00037884 File Offset: 0x00035A84
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x000378C4 File Offset: 0x00035AC4
		public static string UniqueIdentifier
		{
			get
			{
				string text = PlayerPrefs.GetString("udid", string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					text = Version.GetUDID();
					if (string.IsNullOrEmpty(text))
					{
						text = Device.NewUniqueIdentifier();
					}
				}
				return text;
			}
			set
			{
				PlayerPrefs.SetString("udid", value);
				PlayerPrefs.Save();
				Debug.Log("Setting udid: " + value, new object[0]);
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x000378F8 File Offset: 0x00035AF8
		public static string NewUniqueIdentifier()
		{
			string text = Guid.NewGuid().ToString();
			PlayerPrefs.SetString("udid", text);
			PlayerPrefs.Save();
			return text;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00037924 File Offset: 0x00035B24
		public static string Platform
		{
			get
			{
				return "android";
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0003792C File Offset: 0x00035B2C
		public static string DeviceModel
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00037934 File Offset: 0x00035B34
		public static string DeviceGPU
		{
			get
			{
				return SystemInfo.graphicsDeviceName;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0003793C File Offset: 0x00035B3C
		public static string DeviceCaps
		{
			get
			{
				return SystemInfo.graphicsDeviceVersion;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00037944 File Offset: 0x00035B44
		public static string MobilePlatform
		{
			get
			{
				if (SystemInfo.deviceModel.ToLower().IndexOf("amazon") != -1)
				{
					return "amazonapp";
				}
				return "android";
			}
		}
	}
}
