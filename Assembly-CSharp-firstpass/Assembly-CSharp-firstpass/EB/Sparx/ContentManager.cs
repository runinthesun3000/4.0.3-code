using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB.Net;
using Ionic.Zlib;
using tar_cs;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000145 RID: 325
	public class ContentManager : IDisposable
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x0002BB10 File Offset: 0x00029D10
		public ContentManager(string baseUrl)
		{
			this._baseUrl = baseUrl;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0002BB4C File Offset: 0x00029D4C
		public bool IsMounted
		{
			get
			{
				return ContentManager._mounted != null;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0002BB5C File Offset: 0x00029D5C
		public Coroutine Check()
		{
			return Coroutines.Run(this.DoCheck());
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0002BB6C File Offset: 0x00029D6C
		private string BasePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "Content");
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0002BB80 File Offset: 0x00029D80
		private ContentManager.ContentPack GetPack(int version)
		{
			foreach (ContentManager.ContentPack contentPack in this._packs)
			{
				if (contentPack.version == version)
				{
					return contentPack;
				}
			}
			return null;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0002BBF8 File Offset: 0x00029DF8
		private void Mount(ContentManager.ContentPack pack)
		{
			if (ContentManager._mounted == null)
			{
				ContentManager._mounted = pack;
				foreach (string text in pack.packs)
				{
					Loader.OverridePath(text, "file://" + Path.Combine(pack.folder, text + Path.DirectorySeparatorChar));
				}
				Assets.AddDlcPacks(pack.packs.ToArray());
				foreach (ContentManager.ContentPack contentPack in this._packs)
				{
					if (contentPack.folder != pack.folder)
					{
						contentPack.Delete();
					}
				}
				this._packs.Clear();
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002BD18 File Offset: 0x00029F18
		private void Notify(string txt)
		{
			if (this.ProgessCallback != null)
			{
				this.ProgessCallback(txt);
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002BD34 File Offset: 0x00029F34
		private bool CheckFile(string localpath, long size)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(localpath);
				if (fileInfo != null)
				{
					return fileInfo.Length == size;
				}
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to check file " + localpath + " " + ex.ToString(), new object[0]);
			}
			return false;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0002BDA8 File Offset: 0x00029FA8
		private object ReadJsonFile(string path)
		{
			try
			{
				byte[] array = File.ReadAllBytes(path);
				return JSON.Parse(Encoding.GetString(array));
			}
			catch
			{
				Debug.Log("failed to load json file at path: " + path, new object[0]);
			}
			return null;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0002BE10 File Offset: 0x0002A010
		private bool WriteJsonFile(string path, object data)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
			catch
			{
			}
			bool flag;
			try
			{
				string text = JSON.Stringify(data);
				File.WriteAllBytes(path, Encoding.GetBytes(text));
				flag = true;
			}
			catch
			{
				Debug.Log("failed to write json file at path: " + path, new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0002BEAC File Offset: 0x0002A0AC
		private IEnumerator DoCheck()
		{
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_CHECKING"));
			yield return Coroutines.Run(this.DoEnumerate());
			yield return Coroutines.Run(this.DoCheckServer());
			if (ContentManager._mounted == null && this._packs.Count > 0)
			{
				this.Mount(this._packs[0]);
			}
			this.Notify(string.Empty);
			yield break;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002BEC8 File Offset: 0x0002A0C8
		private IEnumerator DoEnumerate()
		{
			this._packs.Clear();
			string[] directories;
			try
			{
				directories = Directory.GetDirectories(this.BasePath, "*", SearchOption.TopDirectoryOnly);
			}
			catch
			{
				directories = new string[0];
			}
			foreach (string directory in directories)
			{
				yield return Coroutines.Run(this.DoVerify(new ContentManager.ContentPack
				{
					folder = directory
				}));
			}
			this._packs.Sort((ContentManager.ContentPack x, ContentManager.ContentPack y) => y.version.CompareTo(x.version));
			Debug.Log("Enumerated  " + this._packs.Count + " packs ", new object[0]);
			yield break;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0002BEE4 File Offset: 0x0002A0E4
		private IEnumerator DoVerify(ContentManager.ContentPack pack)
		{
			string infoPath = Path.Combine(pack.folder, "info.txt");
			object info = this.ReadJsonFile(infoPath);
			if (info == null)
			{
				Debug.Log("failed to load info file for content path: " + pack.folder, new object[0]);
				yield break;
			}
			yield return 1;
			pack.version = Dot.Integer("cl", info, -1);
			foreach (object file in Dot.Array("files", info, new ArrayList()))
			{
				pack.packs.Add(Dot.String("pack", file, string.Empty));
			}
			if (pack.version < Version.GetChangeList())
			{
				Debug.LogWarning("pack is too old, deleteing " + pack.version, new object[0]);
				pack.Delete();
				yield break;
			}
			if (pack.packs.Count == 0)
			{
				Debug.LogWarning("pack is empty, removing ", new object[0]);
				pack.Delete();
				yield break;
			}
			foreach (string p in pack.packs)
			{
				string folder = Path.Combine(pack.folder, p);
				if (!this.Verify(folder))
				{
					Debug.LogWarning("pack verification failed for pack " + p, new object[0]);
					pack.Delete();
					yield break;
				}
			}
			Debug.Log("content is ok at " + pack.folder, new object[0]);
			this._packs.Add(pack);
			yield break;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002BF10 File Offset: 0x0002A110
		private bool Verify(string folder)
		{
			string text = Path.Combine(folder, "files.txt");
			ArrayList arrayList = (ArrayList)this.ReadJsonFile(text);
			if (arrayList == null)
			{
				return false;
			}
			foreach (object obj in arrayList)
			{
				string text2 = Dot.String("0", obj, string.Empty);
				long num = Dot.Long("1", obj, 0L);
				string text3 = Path.Combine(folder, text2);
				if (!this.CheckFile(text3, num))
				{
					Debug.LogError("failed verification on file  " + text3, new object[0]);
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002BFF0 File Offset: 0x0002A1F0
		public static Coroutine CheckForNewContent(Action<bool> callback)
		{
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				callback(false);
				return null;
			}
			EndPoint apiEndPoint = Hub.Instance.ApiEndPoint;
			Request request = apiEndPoint.Get("/content");
			request.AddQuery("platform", Device.MobilePlatform);
			request.AddQuery("cl", Mathf.Max(1, Version.GetChangeList()));
			request.AddQuery("udid", Device.UniqueIdentifier);
			request.AddQuery("check", 1);
			return apiEndPoint.ServiceCoroutine(request, delegate(Response r)
			{
				if (r.sucessful)
				{
					int num = Dot.Integer("cl", r.hashtable, 0);
					if (num > 0 && (ContentManager._mounted == null || ContentManager._mounted.version != num))
					{
						Debug.Log("New Content Available!", new object[0]);
						callback(true);
						return;
					}
				}
				callback(false);
			});
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002C09C File Offset: 0x0002A29C
		private IEnumerator DoCheckServer()
		{
			if (string.IsNullOrEmpty(this._baseUrl))
			{
				yield break;
			}
			if (!this.DownloadOverCarrierDataNetwork && Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
			{
				yield break;
			}
			this._endpoint = new HttpEndPoint(this._baseUrl, default(EndPointOptions));
			Request request = this._endpoint.Get("/content");
			request.AddQuery("platform", Device.MobilePlatform);
			request.AddQuery("cl", Mathf.Max(1, Version.GetChangeList()));
			request.AddQuery("udid", Device.UniqueIdentifier);
			request.numRetries = 2;
			Response r = null;
			yield return this._endpoint.ServiceCoroutine(request, delegate(Response result)
			{
				r = result;
			});
			if (!r.sucessful)
			{
				Debug.Log("Check for content failed: " + r.localizedError, new object[0]);
				yield break;
			}
			if (r.hashtable == null)
			{
				Debug.Log("server has no content packs, removing old ones", new object[0]);
				this._packs.Clear();
				yield break;
			}
			int version = Dot.Integer("cl", r.hashtable, 0);
			ContentManager.ContentPack pack = this.GetPack(version);
			if (pack == null)
			{
				Debug.Log("Downloading new pack " + version, new object[0]);
				yield return Coroutines.Run(this.DoDownload(r.hashtable));
			}
			else
			{
				Debug.Log("already have pack, mounting " + version, new object[0]);
				this.Mount(pack);
			}
			yield break;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
		private IEnumerator DoDownload(Hashtable info)
		{
			int version = Dot.Integer("cl", info, 0);
			ArrayList files = Dot.Array("files", info, null);
			if (files == null || files.Count == 0)
			{
				Debug.LogError("missing file list!", new object[0]);
				yield break;
			}
			ContentManager.ContentPack pack = new ContentManager.ContentPack();
			pack.version = version;
			pack.folder = Path.Combine(this.BasePath, version.ToString());
			pack.packs = new List<string>();
			try
			{
				Directory.CreateDirectory(pack.folder);
			}
			catch (Exception ex2)
			{
				Exception ex = ex2;
				Debug.LogError(string.Concat(new object[] { "failed to create directory  ", pack.folder, " ", ex }), new object[0]);
				yield break;
			}
			if (!this.WriteJsonFile(Path.Combine(pack.folder, "info.txt"), info))
			{
				yield break;
			}
			string cdn = Dot.String("cdn", info, string.Empty);
			using (HttpEndPoint endpoint = new HttpEndPoint(cdn, default(EndPointOptions)))
			{
				ArrayList filesToDownload = new ArrayList();
				foreach (object file in files)
				{
					string url = Dot.String("url", file, string.Empty);
					long size = Dot.Long("size", file, 0L);
					string filename = Path.GetFileName(url);
					string localPath = Path.Combine(pack.folder, filename);
					if (!this.CheckFile(localPath, size))
					{
						filesToDownload.Add(file);
					}
					pack.packs.Add(Dot.String("pack", file, string.Empty));
				}
				for (int i = 0; i < filesToDownload.Count; i++)
				{
					object file2 = filesToDownload[i];
					string url2 = Dot.String("url", file2, string.Empty);
					long size2 = Dot.Long("size", file2, 0L);
					string filename2 = Path.GetFileName(url2);
					string localPath2 = Path.Combine(pack.folder, filename2);
					yield return Coroutines.Run(this.DoDownloadFile(i, filesToDownload.Count, size2, endpoint, localPath2, url2));
					if (!this.CheckFile(localPath2, size2))
					{
						Debug.LogError("Failed to download file! " + url2, new object[0]);
						yield break;
					}
				}
			}
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_EXTRACTING"));
			yield return new WaitForFixedUpdate();
			if (ContentManager._pool == null)
			{
				ContentManager._pool = new ThreadPool(1);
			}
			ThreadPool.AsyncTask async = ContentManager._pool.Queue(new Action<object>(this.ThreadTask), pack);
			while (!async.done)
			{
				yield return new WaitForFixedUpdate();
			}
			if (async.exception != null)
			{
				this.Error = "ID_SPARX_CONTENT_FAILED_EXTRACT";
				this.Notify(Localizer.GetString("ID_SPARX_CONTENT_FAILED_EXTRACT"));
				yield break;
			}
			this.Mount(pack);
			yield break;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002C0E4 File Offset: 0x0002A2E4
		private void ThreadTask(object packObj)
		{
			ContentManager.ContentPack contentPack = (ContentManager.ContentPack)packObj;
			if (contentPack != null)
			{
				foreach (string text in contentPack.packs)
				{
					string text2 = Path.Combine(contentPack.folder, text);
					string text3 = Path.Combine(contentPack.folder, text + ".tar.gz");
					if (!this.Extract(text2, text3))
					{
						Debug.LogError("Extraction failed!", new object[0]);
						throw new IOException("Failed to extract bundle");
					}
				}
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002C1A0 File Offset: 0x0002A3A0
		private bool Extract(string directory, string localPath)
		{
			Debug.Log("extracting " + localPath + " to " + directory, new object[0]);
			bool flag;
			try
			{
				ArrayList arrayList = new ArrayList();
				FileStream fileStream = new FileStream(localPath, FileMode.Open, FileAccess.Read);
				GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
				TarReader tarReader = new TarReader(gzipStream);
				while (tarReader.MoveNext(false))
				{
					ITarHeader fileInfo = tarReader.FileInfo;
					string text = Path.Combine(directory, fileInfo.FileName);
					string fileName = Path.GetFileName(text);
					string text2 = text.Remove(text.Length - fileName.Length);
					Directory.CreateDirectory(text2);
					Debug.Log("extracting " + fileName, new object[0]);
					using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
					{
						tarReader.Read(fileStream2);
					}
					arrayList.Add(new object[] { fileInfo.FileName, fileInfo.SizeInBytes });
				}
				if (!this.WriteJsonFile(Path.Combine(directory, "files.txt"), arrayList))
				{
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("extraction failed " + ex, new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002C324 File Offset: 0x0002A524
		private IEnumerator DoDownloadFile(int index, int count, long size, EndPoint endpoint, string localPath, string remoteUrl)
		{
			Debug.Log("Do Download file " + remoteUrl, new object[0]);
			Uri uri = new Uri(remoteUrl);
			Digest md5 = Digest.MD5();
			string etag = string.Empty;
			long downloaded = 0L;
			Debug.Log("downloading to  " + localPath, new object[0]);
			Action<WebRequest> onHeaders = delegate(WebRequest r)
			{
				if (r.statusCode != 200)
				{
					Debug.LogError("NON-200 " + r.statusCode, new object[0]);
					return;
				}
				etag = r.GetResponseHeader("etag").Replace("\"", string.Empty).ToUpper();
				md5.Reset();
				downloaded = 0L;
				Debug.Log("etag: " + etag, new object[0]);
				try
				{
					Directory.CreateDirectory(Path.GetDirectoryName(localPath));
				}
				catch (Exception ex)
				{
					Debug.Log("Failed to create directory " + ex.ToString(), new object[0]);
				}
				try
				{
					FileStream stream;
					if (stream != null)
					{
						stream.Close();
						stream = null;
					}
					stream = new FileStream(localPath, FileMode.Create, FileAccess.ReadWrite);
				}
				catch (Exception ex2)
				{
					Debug.LogError(string.Concat(new object[] { "Failed to create file ", localPath, " ", ex2 }), new object[0]);
				}
			};
			Action<byte[]> onData = delegate(byte[] data)
			{
				try
				{
					if (stream != null)
					{
						stream.Write(data, 0, data.Length);
						md5.Update(data, 0, data.Length);
						downloaded += (long)data.Length;
					}
				}
				catch (Exception ex3)
				{
					Debug.Log("Write Failed!! " + ex3.ToString(), new object[0]);
					this.Error = "ID_SPARX_CONTENT_FAILED_EXTRACT";
					throw ex3;
				}
			};
			Request request = endpoint.Get(uri.Path);
			request.dataCallback = onData;
			request.headersCallback = onHeaders;
			int id = endpoint.Service(request, delegate(Response r)
			{
				if (stream != null)
				{
					stream.Flush();
					stream.Close();
				}
				if (r.sucessful)
				{
					byte[] array = md5.Final();
					string text = Encoding.ToHexString(array, 0);
					if (!(text != etag))
					{
						return;
					}
					Debug.LogError("md5 failure " + text + "!=" + etag, new object[0]);
				}
				Debug.LogError("download failed, removing file " + localPath, new object[0]);
				try
				{
					File.Delete(localPath);
				}
				catch
				{
				}
			});
			WaitForFixedUpdate waiter = new WaitForFixedUpdate();
			string info = string.Empty;
			while (string.IsNullOrEmpty(this.Error))
			{
				int progress = (int)(100f * (float)downloaded / (float)size);
				info = Localizer.Format("ID_SPARX_CONTENT_DOWNLOAD_PROGRESS", new object[]
				{
					index + 1,
					count,
					progress
				});
				this.Notify(info);
				yield return waiter;
				if (endpoint.IsDone(id))
				{
					break;
				}
			}
			yield break;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002C39C File Offset: 0x0002A59C
		public void Dispose()
		{
			if (this._endpoint != null)
			{
				this._endpoint.Dispose();
			}
		}

		// Token: 0x04000591 RID: 1425
		private string _baseUrl;

		// Token: 0x04000592 RID: 1426
		private HttpEndPoint _endpoint;

		// Token: 0x04000593 RID: 1427
		private List<ContentManager.ContentPack> _packs = new List<ContentManager.ContentPack>();

		// Token: 0x04000594 RID: 1428
		private static ContentManager.ContentPack _mounted;

		// Token: 0x04000595 RID: 1429
		public bool DownloadOverCarrierDataNetwork = true;

		// Token: 0x04000596 RID: 1430
		public Action<string> ProgessCallback;

		// Token: 0x04000597 RID: 1431
		private static ThreadPool _pool;

		// Token: 0x04000598 RID: 1432
		public string Error = string.Empty;

		// Token: 0x02000146 RID: 326
		private class ContentPack
		{
			// Token: 0x06000947 RID: 2375 RVA: 0x0002C3C8 File Offset: 0x0002A5C8
			public void Delete()
			{
				Debug.Log("Deleteing pack " + this.folder, new object[0]);
				try
				{
					Directory.Delete(this.folder, true);
				}
				catch
				{
				}
			}

			// Token: 0x04000599 RID: 1433
			public string folder;

			// Token: 0x0400059A RID: 1434
			public List<string> packs = new List<string>();

			// Token: 0x0400059B RID: 1435
			public int version;
		}
	}
}
