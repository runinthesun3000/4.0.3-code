using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000088 RID: 136
	public static class SecurePrefs
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x0001736C File Offset: 0x0001556C
		private static string GetKey(string key)
		{
			return key;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017370 File Offset: 0x00015570
		private static byte[] Get(string key)
		{
			string @string = PlayerPrefs.GetString(SecurePrefs.GetKey(key), string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return SignedRequest.Parse(@string, SecurePrefs.Key);
			}
			return null;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000173A8 File Offset: 0x000155A8
		private static void Set(string key, byte[] data)
		{
			if (data != null)
			{
				PlayerPrefs.SetString(SecurePrefs.GetKey(key), SignedRequest.Stringify(data, SecurePrefs.Key));
			}
			else
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(key));
			}
			SecurePrefs.Save();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000173DC File Offset: 0x000155DC
		public static void Save()
		{
			PlayerPrefs.Save();
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000173E4 File Offset: 0x000155E4
		public static void DeleteKey(params string[] keys)
		{
			foreach (string text in keys)
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(text));
			}
			SecurePrefs.Save();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001741C File Offset: 0x0001561C
		public static int GetInt(string key, int defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToInt32(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00017440 File Offset: 0x00015640
		public static void SetInt(string key, int value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00017450 File Offset: 0x00015650
		public static float GetFloat(string key, float defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToSingle(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00017474 File Offset: 0x00015674
		public static void SetFloat(string key, float value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00017484 File Offset: 0x00015684
		public static string GetString(string key, string defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return Encoding.GetString(array);
			}
			return defaultValue;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000174A8 File Offset: 0x000156A8
		public static void SetString(string key, string value)
		{
			SecurePrefs.Set(key, Encoding.GetBytes(value));
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000174B8 File Offset: 0x000156B8
		public static object GetJSON(string key)
		{
			string @string = SecurePrefs.GetString(key, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return JSON.Parse(@string);
			}
			return null;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000174E4 File Offset: 0x000156E4
		public static string SetJSON(string key, object json)
		{
			string text = JSON.Stringify(json);
			SecurePrefs.SetString(key, text);
			return text;
		}

		// Token: 0x040002A9 RID: 681
		public static Hmac Key = Hmac.Sha1(Crypto.CreateKey("3498=32wcqeDS#!wfad93r2/3tf"));
	}
}
