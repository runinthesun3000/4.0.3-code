using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using UnityEngine;

// Token: 0x02000090 RID: 144
public class TexturePoolManager : MonoBehaviour
{
	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00018368 File Offset: 0x00016568
	public static TexturePoolManager Instance
	{
		get
		{
			return TexturePoolManager._this;
		}
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x00018370 File Offset: 0x00016570
	private void Awake()
	{
		TexturePoolManager._this = this;
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x00018378 File Offset: 0x00016578
	private void Start()
	{
		base.StartCoroutine(this.UpdateTexturePoolManager());
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x00018388 File Offset: 0x00016588
	private IEnumerator UpdateTexturePoolManager()
	{
		for (;;)
		{
			if (this._loads.Count > 0 && this._concurrentRequests < 4)
			{
				string textureName = this._loads.Dequeue();
				TexturePoolManager.TextureInfo info = this.GetTextureInfo(textureName);
				if (info != null && info.texture == null)
				{
					this._concurrentRequests++;
					base.StartCoroutine(this.ProcessNextTexture(info));
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x000183A4 File Offset: 0x000165A4
	private TexturePoolManager.TextureInfo GetTextureInfo(string textureName)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.textureName == textureName)
			{
				return textureInfo;
			}
		}
		return null;
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x00018420 File Offset: 0x00016620
	private void Print()
	{
	}

	// Token: 0x060004E7 RID: 1255 RVA: 0x00018424 File Offset: 0x00016624
	private void Evict(string nextTextureToLoad = "")
	{
		List<TexturePoolManager.TextureInfo> list = new List<TexturePoolManager.TextureInfo>();
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.refCount <= 0 && textureInfo.textureName != nextTextureToLoad)
			{
				list.Add(textureInfo);
			}
		}
		if (list.Count > 48)
		{
			list.Sort(delegate(TexturePoolManager.TextureInfo ti1, TexturePoolManager.TextureInfo ti2)
			{
				if (ti1.size != ti2.size)
				{
					return ti2.size - ti1.size;
				}
				if (ti1.time > ti2.time)
				{
					return 1;
				}
				if (ti1.time < ti2.time)
				{
					return -1;
				}
				return 0;
			});
			this.Print();
			int num = list.Count - 48;
			int num2 = 0;
			while (num2 < list.Count && num2 < num)
			{
				TexturePoolManager.TextureInfo textureInfo2 = list[num2];
				global::UnityEngine.Object.Destroy(textureInfo2.texture);
				this._all.Remove(textureInfo2);
				this._evictions++;
				num2++;
			}
		}
		if (this._evictions >= 16)
		{
			this._evictions = 0;
		}
	}

	// Token: 0x060004E8 RID: 1256 RVA: 0x00018558 File Offset: 0x00016758
	public static string GetUrl(string texture)
	{
		if (texture.StartsWith("http://") || texture.StartsWith("https://") || texture.StartsWith("file://"))
		{
			return texture;
		}
		return Assets.FindDiskAsset(texture);
	}

	// Token: 0x060004E9 RID: 1257 RVA: 0x000185A0 File Offset: 0x000167A0
	private IEnumerator ProcessNextTexture(TexturePoolManager.TextureInfo info)
	{
		string url = TexturePoolManager.GetUrl(info.textureName);
		this.Evict(url);
		WWW textureLoader = null;
		bool disposable = true;
		for (int i = 0; i < 5; i++)
		{
			textureLoader = Cache.LoadFromCacheOrDownload(url, out disposable);
			if (textureLoader == null)
			{
				break;
			}
			yield return textureLoader;
			if (string.IsNullOrEmpty(textureLoader.error))
			{
				break;
			}
			if (url.StartsWith("file://"))
			{
				break;
			}
			global::EB.Debug.LogWarning("COULD NOT FIND TEXTURE: " + url, new object[0]);
			yield return new WaitForSeconds(0.5f * (float)i);
		}
		if (Application.isEditor)
		{
			yield return new WaitForSeconds(0.15f);
		}
		if (textureLoader != null && string.IsNullOrEmpty(textureLoader.error))
		{
			info.texture = textureLoader.textureNonReadable;
			info.texture.wrapMode = TextureWrapMode.Clamp;
			info.texture.name = info.textureName;
			info.DoCallbacks();
		}
		else
		{
			info.DoCallbacks();
		}
		if (textureLoader != null)
		{
			if (disposable)
			{
				textureLoader.Dispose();
			}
			else
			{
				Cache.DisposeOnComplete(textureLoader);
			}
		}
		this._concurrentRequests--;
		yield break;
	}

	// Token: 0x060004EA RID: 1258 RVA: 0x000185CC File Offset: 0x000167CC
	public void ClearPool(bool forceGarbageCollect = false)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			global::UnityEngine.Object.Destroy(textureInfo.texture);
		}
		this._all.Clear();
		this._evictions = 0;
		if (forceGarbageCollect && Assets.RequiresUnloadAssets())
		{
			Assets.UnloadUnusedAssets();
		}
	}

	// Token: 0x060004EB RID: 1259 RVA: 0x00018660 File Offset: 0x00016860
	public void ReleaseTexture(string textureName)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount--;
		}
	}

	// Token: 0x060004EC RID: 1260 RVA: 0x00018698 File Offset: 0x00016898
	public void LoadTexture(string textureName, MonoBehaviour obj, global::EB.Action<Texture2D> cb)
	{
		this.LoadTexture(textureName, SafeAction.Wrap<Texture2D>(obj, cb));
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x000186A8 File Offset: 0x000168A8
	private void LoadTexture(string textureName, global::EB.Action<Texture2D> cb)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			global::EB.Debug.LogWarning("Attempt to load empty texture.", new object[0]);
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount++;
			textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
			if (textureInfo.texture != null)
			{
				if (cb != null)
				{
					cb(textureInfo.texture);
				}
			}
			else
			{
				textureInfo.callbacks.Add(cb);
				this._loads.Add(textureName);
			}
			return;
		}
		textureInfo = new TexturePoolManager.TextureInfo();
		textureInfo.textureName = textureName;
		textureInfo.refCount = 1;
		textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
		textureInfo.callbacks.Add(cb);
		this._all.Add(textureInfo);
		this._loads.Add(textureName);
	}

	// Token: 0x040002B6 RID: 694
	private const int kMaxConcurrentRequests = 4;

	// Token: 0x040002B7 RID: 695
	private const int kPoolSize = 48;

	// Token: 0x040002B8 RID: 696
	private const int kGCAfterEvictions = 16;

	// Token: 0x040002B9 RID: 697
	private static TexturePoolManager _this;

	// Token: 0x040002BA RID: 698
	private int _concurrentRequests;

	// Token: 0x040002BB RID: 699
	private int _evictions;

	// Token: 0x040002BC RID: 700
	private List<TexturePoolManager.TextureInfo> _all = new List<TexturePoolManager.TextureInfo>();

	// Token: 0x040002BD RID: 701
	private global::EB.Collections.Queue<string> _loads = new global::EB.Collections.Queue<string>();

	// Token: 0x02000091 RID: 145
	private class TextureInfo
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000187E4 File Offset: 0x000169E4
		public int size
		{
			get
			{
				if (this.texture != null)
				{
					return this.texture.width * this.texture.height;
				}
				return 0;
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001881C File Offset: 0x00016A1C
		public void DoCallbacks()
		{
			while (this.callbacks.Count > 0)
			{
				global::EB.Action<Texture2D> action = this.callbacks[this.callbacks.Count - 1];
				this.callbacks.RemoveAt(this.callbacks.Count - 1);
				if (action != null)
				{
					action(this.texture);
				}
			}
		}

		// Token: 0x040002BF RID: 703
		public string textureName;

		// Token: 0x040002C0 RID: 704
		public Texture2D texture;

		// Token: 0x040002C1 RID: 705
		public float time;

		// Token: 0x040002C2 RID: 706
		public List<global::EB.Action<Texture2D>> callbacks = new List<global::EB.Action<Texture2D>>();

		// Token: 0x040002C3 RID: 707
		public int refCount;
	}
}
