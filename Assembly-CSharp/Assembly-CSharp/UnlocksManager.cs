using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200032F RID: 815
public class UnlocksManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06001889 RID: 6281 RVA: 0x000A74D0 File Offset: 0x000A56D0
	// (set) Token: 0x0600188A RID: 6282 RVA: 0x000A74D8 File Offset: 0x000A56D8
	public static UnlocksManager Instance { get; private set; }

	// Token: 0x0600188B RID: 6283 RVA: 0x000A74E0 File Offset: 0x000A56E0
	private void Awake()
	{
		UnlocksManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x000A74F8 File Offset: 0x000A56F8
	public static void UnlockAll()
	{
		if (UnlocksManager.Instance != null)
		{
			UnlocksManager.Instance._unlockAll = true;
			UnlocksManager instance = UnlocksManager.Instance;
			instance._unlockVersion = SafeInt.op_Increment(instance._unlockVersion);
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x0600188D RID: 6285 RVA: 0x000A7530 File Offset: 0x000A5730
	public int Version
	{
		get
		{
			return this._unlockVersion;
		}
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x000A7540 File Offset: 0x000A5740
	public bool IsUnlocked(string id)
	{
		return this._unlockAll || this._unlocks.Contains(id) || this._defaults.Contains(id);
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x000A7580 File Offset: 0x000A5780
	public List<string> GetUnlocks()
	{
		return this._unlocks;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x000A7588 File Offset: 0x000A5788
	public bool AreAnyUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (this.IsUnlocked(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x000A75C0 File Offset: 0x000A57C0
	public bool AreAllUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (!this.IsUnlocked(text))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x000A75F8 File Offset: 0x000A57F8
	public void UnlockDefault(string id)
	{
		if (!this._defaults.Contains(id))
		{
			this._defaults.Add(id);
		}
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x000A7618 File Offset: 0x000A5818
	public Coroutine Unlock(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		if (!this.IsUnlocked(id))
		{
			this._unlocks.Add(id);
			this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
			if (this._canSave)
			{
				return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			}
			global::EB.Debug.LogError("Can't save until we have loaded!", new object[0]);
		}
		return null;
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000A7694 File Offset: 0x000A5894
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["values"] = this._unlocks.ToArray();
		yield break;
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000A76C0 File Offset: 0x000A58C0
	public IEnumerator Load(Id userId, Hashtable data)
	{
		ArrayList tmp = Dot.Array("values", data, new ArrayList());
		this._unlocks.Clear();
		foreach (object item in tmp)
		{
			string str = item.ToString();
			if (!string.IsNullOrEmpty(str) && !this.IsUnlocked(str))
			{
				global::EB.Debug.LogWarning("adding unlock " + str, new object[0]);
				this._unlocks.Add(str);
			}
		}
		this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
		this._canSave = true;
		if (DebugSettings.UnlockAll)
		{
			UnlocksManager.UnlockAll();
		}
		yield break;
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000A76EC File Offset: 0x000A58EC
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06001897 RID: 6295 RVA: 0x000A7700 File Offset: 0x000A5900
	public string Key
	{
		get
		{
			return "unlocks";
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06001898 RID: 6296 RVA: 0x000A7708 File Offset: 0x000A5908
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04001941 RID: 6465
	private List<string> _unlocks = new List<string>();

	// Token: 0x04001942 RID: 6466
	private List<string> _defaults = new List<string>();

	// Token: 0x04001943 RID: 6467
	private SafeInt _unlockVersion = 1;

	// Token: 0x04001944 RID: 6468
	private bool _canSave;

	// Token: 0x04001945 RID: 6469
	private SafeBool _unlockAll = false;
}
