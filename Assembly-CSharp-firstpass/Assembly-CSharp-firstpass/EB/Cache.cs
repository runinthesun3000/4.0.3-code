using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x02000052 RID: 82
	public static class Cache
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00010C5C File Offset: 0x0000EE5C
		private static string CacheFolder
		{
			get
			{
				return Path.Combine(Application.temporaryCachePath, "asset_cache");
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00010C70 File Offset: 0x0000EE70
		private static IEnumerator SaveToCache(string url, WWW www)
		{
			while (!www.isDone)
			{
				yield return 1;
			}
			byte[] bytes = null;
			try
			{
				if (string.IsNullOrEmpty(www.error))
				{
					bytes = www.bytes;
				}
			}
			catch
			{
			}
			if (bytes != null)
			{
				Cache.SaveToCache(url, bytes);
			}
			Cache._ActivelyLoading.Remove(www);
			bool dispose = Cache._DisposeOnRelease.Remove(www);
			if (dispose)
			{
				www.Dispose();
			}
			yield break;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00010CA0 File Offset: 0x0000EEA0
		private static void SaveToCache(string url, byte[] bytes)
		{
			try
			{
				if (!Directory.Exists(Cache.CacheFolder))
				{
					Directory.CreateDirectory(Cache.CacheFolder);
				}
				string cacheFile = Cache.GetCacheFile(url);
				File.WriteAllBytes(cacheFile, bytes);
				Debug.Log("Cached asset: {0}->{1}", new object[] { url, cacheFile });
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to write to cache folder! url:{0}, ex:{1}", new object[] { url, ex });
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00010D2C File Offset: 0x0000EF2C
		private static string GetCacheFile(string url)
		{
			string extension = Path.GetExtension(url);
			int num = Hash.StringHash(url);
			return Path.Combine(Cache.CacheFolder, num + extension);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00010D60 File Offset: 0x0000EF60
		public static WWW LoadFromCacheOrDownload(string url, out bool disposable)
		{
			disposable = true;
			if (url.StartsWith("jar:"))
			{
				return new WWW(url);
			}
			Uri uri = new Uri();
			if (!uri.Parse(url))
			{
				Debug.LogError("LoadFromCacheOrDownload Parse Failed {0}", new object[] { url });
				return null;
			}
			if (uri.Scheme == "file")
			{
				return new WWW(url);
			}
			string cacheFile = Cache.GetCacheFile(url);
			if (File.Exists(cacheFile))
			{
				string text = "file://" + cacheFile;
				return new WWW(text);
			}
			WWW www = new WWW(url);
			disposable = false;
			Debug.Log("Loading to Cache {0}", new object[] { url });
			Cache._ActivelyLoading.Add(www);
			Coroutines.Run(Cache.SaveToCache(url, www));
			return www;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00010E28 File Offset: 0x0000F028
		public static void DisposeOnComplete(WWW www)
		{
			if (www != null)
			{
				if (!Cache._ActivelyLoading.Contains(www))
				{
					Debug.Log("Cache Not Using Dispose", new object[0]);
					www.Dispose();
				}
				else
				{
					Debug.Log("Cache Is Loading Defer Dispose", new object[0]);
					Cache._DisposeOnRelease.Add(www);
				}
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00010E84 File Offset: 0x0000F084
		public static void Precache(string url)
		{
			bool flag = false;
			Cache.LoadFromCacheOrDownload(url, out flag);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00010E9C File Offset: 0x0000F09C
		private static IEnumerator DoPreCache(string url, Action<string> cb)
		{
			bool disposable = false;
			WWW www = Cache.LoadFromCacheOrDownload(url, out disposable);
			yield return www;
			yield return 1;
			string fileName = Cache.GetCacheFile(url);
			if (File.Exists(fileName))
			{
				string cachedPath = "file://" + fileName;
				cb(cachedPath);
			}
			else
			{
				cb(url);
			}
			yield break;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00010ECC File Offset: 0x0000F0CC
		public static Coroutine Precache(string url, Action<string> cb)
		{
			return Coroutines.Run(Cache.DoPreCache(url, cb));
		}

		// Token: 0x040001EA RID: 490
		private static List<WWW> _ActivelyLoading = new List<WWW>();

		// Token: 0x040001EB RID: 491
		private static List<WWW> _DisposeOnRelease = new List<WWW>();
	}
}
