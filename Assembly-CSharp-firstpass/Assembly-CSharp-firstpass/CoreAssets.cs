using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200004D RID: 77
internal class CoreAssets : MonoBehaviour
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000EFF8 File Offset: 0x0000D1F8
	public static CoreAssets Instance
	{
		get
		{
			if (CoreAssets._this == null)
			{
				GameObject gameObject = new GameObject("_Assets");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				CoreAssets._this = gameObject.AddComponent<CoreAssets>();
			}
			return CoreAssets._this;
		}
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x0000F040 File Offset: 0x0000D240
	private int IndexOf(string path)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].path == path)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0000F088 File Offset: 0x0000D288
	private int IndexOf(global::UnityEngine.Object asset)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].asset == asset)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0000F0D0 File Offset: 0x0000D2D0
	public global::UnityEngine.Object Find(string path)
	{
		int num = this.IndexOf(path);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount++;
			return info.asset;
		}
		return null;
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0000F110 File Offset: 0x0000D310
	private void OnDestroy()
	{
		this.Loaded.Clear();
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000F120 File Offset: 0x0000D320
	public void Add(string path, global::UnityEngine.Object asset, AssetSource source)
	{
		int num = this.IndexOf(path);
		if (num == -1)
		{
			num = this.Loaded.Count;
			this.Loaded.Add(new CoreAssets.Info
			{
				path = path,
				asset = asset,
				source = source
			});
		}
		else
		{
			global::EB.Debug.LogError("Error: loaded asset more than once for path " + path, new object[0]);
		}
		this.Loaded[num].refCount++;
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0000F1A4 File Offset: 0x0000D3A4
	public bool Unload(global::UnityEngine.Object asset)
	{
		int num = this.IndexOf(asset);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
	public bool Unload(string name)
	{
		int num = this.IndexOf(name);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0000F23C File Offset: 0x0000D43C
	private void Unload(int index)
	{
		CoreAssets.Info info = this.Loaded[index];
		if (info.asset != null)
		{
			AssetSource source = info.source;
			if (source != AssetSource.Resources)
			{
				if (source != AssetSource.Bundle)
				{
				}
			}
			else if (!(info.asset is GameObject))
			{
				Resources.UnloadAsset(info.asset);
			}
			info.asset = null;
		}
		this.Loaded[index] = this.Loaded[this.Loaded.Count - 1];
		this.Loaded.RemoveAt(this.Loaded.Count - 1);
	}

	// Token: 0x040001D7 RID: 471
	public List<CoreAssets.Info> Loaded = new List<CoreAssets.Info>();

	// Token: 0x040001D8 RID: 472
	private static CoreAssets _this;

	// Token: 0x0200004E RID: 78
	[global::System.Serializable]
	public class Info
	{
		// Token: 0x040001D9 RID: 473
		public string path;

		// Token: 0x040001DA RID: 474
		public global::UnityEngine.Object asset;

		// Token: 0x040001DB RID: 475
		public int refCount;

		// Token: 0x040001DC RID: 476
		public AssetSource source;
	}
}
