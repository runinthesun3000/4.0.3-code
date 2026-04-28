using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x02000074 RID: 116
	public static class Loader
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00014C0C File Offset: 0x00012E0C
		public static string Folder
		{
			get
			{
				return "android/";
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00014C14 File Offset: 0x00012E14
		public static string DataPath
		{
			get
			{
				if (string.IsNullOrEmpty(Loader._dataPath))
				{
					if (Application.isWebPlayer)
					{
						Loader._dataPath = Application.dataPath + "/" + Loader.Folder;
					}
					else if (Application.platform == RuntimePlatform.Android)
					{
						Loader._dataPath = "jar:file://" + Application.dataPath + "!/assets/";
					}
					else if (Application.platform == RuntimePlatform.IPhonePlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/" + Loader.Folder;
					}
					else if (Application.platform == RuntimePlatform.OSXPlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../../" + Loader.Folder;
					}
					else
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../" + Loader.Folder;
					}
				}
				return Loader._dataPath;
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00014D04 File Offset: 0x00012F04
		public static void OverridePath(string dp)
		{
			Loader._dataPath = dp;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00014D0C File Offset: 0x00012F0C
		public static void OverridePath(string pack, string path)
		{
			Loader._packs[pack] = path;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00014D1C File Offset: 0x00012F1C
		public static string GetBaseURL(string pack)
		{
			string empty = string.Empty;
			if (Loader._packs.TryGetValue(pack, out empty))
			{
				return empty;
			}
			return Loader.DataPath + pack + "/";
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00014D54 File Offset: 0x00012F54
		public static WWW Load(string pack, string path)
		{
			string text = Loader.GetBaseURL(pack) + path;
			if (Loader.CanUseCache)
			{
				Debug.Log("Loading " + text + " from cache", new object[0]);
				return WWW.LoadFromCacheOrDownload(text, 1);
			}
			Debug.Log("Loading " + text, new object[0]);
			return new WWW(text);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00014DB8 File Offset: 0x00012FB8
		public static string GetBundlePath(string bundleId)
		{
			string text = string.Empty;
			string text2 = bundleId;
			int num = bundleId.LastIndexOf('/');
			if (num >= 0)
			{
				text = bundleId.Substring(0, num + 1);
				text2 = bundleId.Substring(num + 1);
			}
			return string.Format("{0}bundle_{1}.assetbundle", text, text2);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00014E00 File Offset: 0x00013000
		public static WWW LoadBundle(string pack, string bundleId)
		{
			string bundlePath = Loader.GetBundlePath(bundleId);
			return Loader.Load(pack, bundlePath);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00014E1C File Offset: 0x0001301C
		public static WWW LoadScene(string pack, string name)
		{
			string text = string.Format("scene_{0}.assetbundle", name);
			return Loader.Load(pack, text);
		}

		// Token: 0x04000248 RID: 584
		public static bool CanUseCache = false;

		// Token: 0x04000249 RID: 585
		private static string _dataPath = string.Empty;

		// Token: 0x0400024A RID: 586
		private static Dictionary<string, string> _packs = new Dictionary<string, string>();
	}
}
