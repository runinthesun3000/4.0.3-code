using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009B RID: 155
	public static class Version
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x0001A05C File Offset: 0x0001825C
		public static string GetUDID()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001A064 File Offset: 0x00018264
		public static Hashtable GetDeviceInfo()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["os"] = SystemInfo.operatingSystem;
			hashtable["mac"] = Version.GetMACAddress();
			hashtable["device_id"] = Version.GetAndroidDeviceID();
			hashtable["model"] = SystemInfo.deviceModel;
			return hashtable;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001A0B8 File Offset: 0x000182B8
		public static string GetVersion()
		{
			if (string.IsNullOrEmpty(Version._version))
			{
				TextAsset textAsset = Assets.Load<TextAsset>("version");
				if (textAsset != null && textAsset.text.Length > 0)
				{
					Version._version = textAsset.text.Replace("\n", string.Empty);
				}
				else
				{
					Version._version = "0.0.0.0";
					Debug.LogError("Could not load version text file. Defaulting to 0.0.0.0", new object[0]);
				}
			}
			return Version._version;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001A13C File Offset: 0x0001833C
		public static string GetBuildInfo()
		{
			if (string.IsNullOrEmpty(Version._buildInfo))
			{
				Version._buildInfo = Assets.Load<TextAsset>("BuildInfos").text;
			}
			return Version._buildInfo;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001A174 File Offset: 0x00018374
		public static string GetLocale()
		{
			return Version.GetLanguageCode() + "_" + Version.GetCountryCode();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001A18C File Offset: 0x0001838C
		public static Language GetDefaultLanguageFromLanguageCode()
		{
			string preferredLanguageCode = Version.GetPreferredLanguageCode();
			Debug.Log("----------Language: " + preferredLanguageCode, new object[0]);
			if (Symbols.LanguageCode.ContainsKey(preferredLanguageCode))
			{
				return Symbols.LanguageCode[preferredLanguageCode];
			}
			return Symbols.LanguageCode["en"];
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001A1E0 File Offset: 0x000183E0
		public static bool IsNorthAmerica()
		{
			return Version.IsCountryUS() || Version.GetCountry() == Country.Canada;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001A1F8 File Offset: 0x000183F8
		public static bool IsCountryUS()
		{
			string countryCode = Version.GetCountryCode();
			return Symbols.CountryCode.ContainsKey(countryCode) && Symbols.CountryCode[countryCode] == Country.USA;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001A230 File Offset: 0x00018430
		public static Country GetCountryFromCountryCode(string country)
		{
			Debug.Log("----------Country: " + country, new object[0]);
			if (Symbols.CountryCode.ContainsKey(country))
			{
				return Symbols.CountryCode[country];
			}
			return Symbols.CountryCode["US"];
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001A280 File Offset: 0x00018480
		public static string GetPreferredLanguageCode()
		{
			return Version.GetLanguageCode();
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001A288 File Offset: 0x00018488
		public static string ConvertLanguageCodeFromUnity(SystemLanguage lang)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			string text = androidJavaObject3.Call<string>("toString", new object[0]);
			string text2 = text.Substring(0, 2);
			string text3;
			if (text2.StartsWith("zh"))
			{
				text3 = text;
				if (text3 != null)
				{
					if (Version.<>f__switch$map2 == null)
					{
						Version.<>f__switch$map2 = new Dictionary<string, int>(17)
						{
							{ "zh", 0 },
							{ "zh_CN", 0 },
							{ "zh_rCN", 0 },
							{ "zh_Hans", 0 },
							{ "zh_Hans_CN", 0 },
							{ "zh_Hans_HK", 0 },
							{ "zh_Hans_MO", 0 },
							{ "zh_Hans_SG", 0 },
							{ "zh_SG", 0 },
							{ "zh_TW", 1 },
							{ "zh_rTW", 1 },
							{ "zh_Hant", 1 },
							{ "zh_Hant_HK", 1 },
							{ "zh_HK", 1 },
							{ "zh_Hant_MO", 1 },
							{ "zh_MO", 1 },
							{ "zh_Hant_TW", 1 }
						};
					}
					int num;
					if (Version.<>f__switch$map2.TryGetValue(text3, out num))
					{
						if (num == 0)
						{
							return Localizer.GetLanguageCode(Language.ChineseSimplified);
						}
						if (num == 1)
						{
							return Localizer.GetLanguageCode(Language.ChineseTraditional);
						}
					}
				}
				return Localizer.GetLanguageCode(Language.ChineseSimplified);
			}
			text3 = text2;
			if (text3 != null)
			{
				if (Version.<>f__switch$map3 == null)
				{
					Version.<>f__switch$map3 = new Dictionary<string, int>(10)
					{
						{ "en", 0 },
						{ "fr", 0 },
						{ "it", 0 },
						{ "de", 0 },
						{ "es", 0 },
						{ "pt", 0 },
						{ "ru", 0 },
						{ "ko", 0 },
						{ "ja", 0 },
						{ "tr", 0 }
					};
				}
				int num;
				if (Version.<>f__switch$map3.TryGetValue(text3, out num))
				{
					if (num == 0)
					{
						return text2;
					}
				}
			}
			return "en";
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001A51C File Offset: 0x0001871C
		public static string GetLanguageCode()
		{
			return Version.ConvertLanguageCodeFromUnity(Application.systemLanguage);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001A528 File Offset: 0x00018728
		public static Country GetCountry()
		{
			string text = Version.GetCountryCode();
			string country = (Hub.Instance.LoginManager as LoginManagerKabam).Country;
			if (!string.IsNullOrEmpty(country))
			{
				text = country;
			}
			return Version.GetCountryFromCountryCode(text);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001A564 File Offset: 0x00018764
		public static string GetCountryCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			return androidJavaObject3.Call<string>("getCountry", new object[0]);
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001A5CC File Offset: 0x000187CC
		public static int GetChangeList()
		{
			string version = Version.GetVersion();
			int num;
			try
			{
				string[] array = version.Split(new char[] { '.' });
				num = int.Parse(array[array.Length - 1]);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001A634 File Offset: 0x00018834
		public static string GetAndroidDeviceID()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("GetDeviceID", new object[0]);
			}
			return text;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001A66C File Offset: 0x0001886C
		public static string GetMACAddress()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("WifiMacAddress", new object[0]);
				text = text.Replace(":", string.Empty);
			}
			return text;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001A6B4 File Offset: 0x000188B4
		public static int GetTimeZoneOffset()
		{
			if (Version._TimeZoneOffset == -1)
			{
				Version._TimeZoneOffset = (int)TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).TotalSeconds;
			}
			return Version._TimeZoneOffset;
		}

		// Token: 0x040002DB RID: 731
		public const string DefaultCountryCode = "US";

		// Token: 0x040002DC RID: 732
		public const Country DefaultCountry = Country.USA;

		// Token: 0x040002DD RID: 733
		public const string DefaultLocaleCode = "en";

		// Token: 0x040002DE RID: 734
		public const Language DefaultLanguage = Language.English;

		// Token: 0x040002DF RID: 735
		private const string _defaultVersionString = "0.0.0.0";

		// Token: 0x040002E0 RID: 736
		public static string BrowserAgent = string.Empty;

		// Token: 0x040002E1 RID: 737
		private static string _version = string.Empty;

		// Token: 0x040002E2 RID: 738
		private static string _buildInfo = string.Empty;

		// Token: 0x040002E3 RID: 739
		private static int _TimeZoneOffset = -1;
	}
}
