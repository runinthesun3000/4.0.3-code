using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200015F RID: 351
	public class InventoryManager : SubSystem
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0002EE08 File Offset: 0x0002D008
		private Hashtable _inventory
		{
			get
			{
				return (this._overrides.Count <= 0 && !this.ForceOverride) ? this._data : this._overrides;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0002EE38 File Offset: 0x0002D038
		public bool IsOverriden
		{
			get
			{
				return this._overrides.Count > 0 || this.ForceOverride;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0002EE54 File Offset: 0x0002D054
		public int OverrideCount
		{
			get
			{
				return this._overrides.Count;
			}
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0002EE64 File Offset: 0x0002D064
		public string GetOverrideItem(int index)
		{
			if (index < this._overrideKeys.Count)
			{
				return this._overrideKeys[index];
			}
			Debug.LogWarning("Warning: index out of range, returning empty string", new object[0]);
			return string.Empty;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002EE9C File Offset: 0x0002D09C
		public override void Initialize(Config config)
		{
			Debug.LogWarning("Inventory initialize", new object[0]);
			this._config = config.InventoryConfig;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Must provide a valid inventory listener");
			}
			this._api = new InventoryAPI(base.Hub.ApiEndPoint);
			this._used = new Hashtable();
			this._data = new Hashtable();
			this._overrides = new Hashtable();
			this._overrideKeys = new List<string>();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002EF30 File Offset: 0x0002D130
		public override void Connect()
		{
			Debug.LogWarning("Inventory Connect", new object[0]);
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("inventory", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnSync(0, null, hashtable);
			}
			else
			{
				this.Sync();
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0002EF8C File Offset: 0x0002D18C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002EF90 File Offset: 0x0002D190
		public void Override(Hashtable items)
		{
			this._overrides = this.SafeNames(items);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002EFA0 File Offset: 0x0002D1A0
		public void ClearOverride()
		{
			this._overrides.Clear();
			this._overrideKeys.Clear();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
		public void AddOverride(string name, int count)
		{
			name = this.SafeName(name);
			this._overrides[name] = count;
			this.AddOverrideKey(name);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002F004 File Offset: 0x0002D204
		public void AddOverrideKey(string key)
		{
			this._overrideKeys.Add(key);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0002F014 File Offset: 0x0002D214
		public void ClearOverrideKeys()
		{
			this._overrideKeys.Clear();
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0002F024 File Offset: 0x0002D224
		public void SinglePlayerClearUsedInventory()
		{
			this._used.Clear();
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002F034 File Offset: 0x0002D234
		public bool IsEmpty()
		{
			if (this.EverythingFree)
			{
				return false;
			}
			foreach (object obj in this._inventory.Keys)
			{
				string text = (string)obj;
				if (this.GetCount(text) > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		public int GetCount(string item)
		{
			item = this.SafeName(item);
			int num = Dot.Integer(item, this._inventory, 0);
			int num2 = Dot.Integer(item, this._used, 0);
			return Mathf.Max(0, num - num2);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002F104 File Offset: 0x0002D304
		public int AddItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.AddItems(hashtable);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002F130 File Offset: 0x0002D330
		public int UseItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.UseItems(hashtable);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0002F15C File Offset: 0x0002D35C
		public int UseItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Use(items, new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0002F180 File Offset: 0x0002D380
		public bool UseInGame(string item, int quantity)
		{
			item = this.SafeName(item);
			if (this.GetCount(item) >= quantity)
			{
				int num = Dot.Integer(item, this._used, 0);
				num += quantity;
				this._used[item] = num;
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game != null)
				{
					base.Hub.GameManager.Game.SendGameCommand(0U, "use", new Hashtable { { item, quantity } });
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0002F220 File Offset: 0x0002D420
		public int AddItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0002F244 File Offset: 0x0002D444
		public int PurchaseItems(Hashtable items, int cost)
		{
			items = this.SafeNames(items);
			if (cost > 0)
			{
				return this._api.Purchase(items, cost, new Action<int, string, Hashtable>(this.OnPurchase));
			}
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002F294 File Offset: 0x0002D494
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (InventoryManager.<>f__switch$map6 == null)
				{
					InventoryManager.<>f__switch$map6 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (InventoryManager.<>f__switch$map6.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.Log("recieved sync notification", new object[0]);
						this.Sync();
					}
				}
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002F30C File Offset: 0x0002D50C
		public int Sync()
		{
			Debug.LogWarning("Sync", new object[0]);
			return this._api.Sync(new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002F338 File Offset: 0x0002D538
		public Coroutine Wait(int requestId)
		{
			return this._api.Wait(requestId);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002F348 File Offset: 0x0002D548
		private void OnPurchase(int transId, string err, Hashtable data)
		{
			if (err == "nsf")
			{
				this._config.Listener.OnInventoryPurchaseFailed(transId);
				return;
			}
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			Hashtable hashtable = Dot.Object("__wallet", data, null);
			if (hashtable != null)
			{
				base.Hub.WalletManager.StoreBalance(hashtable);
				data.Remove("__wallet");
			}
			else
			{
				base.Hub.WalletManager.Fetch();
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0002F460 File Offset: 0x0002D660
		private void OnAdd(int transId, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002F50C File Offset: 0x0002D70C
		private void OnSync(int transId, string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Debug.LogWarning("OnSync", new object[0]);
				base.State = SubSystemState.Connected;
				if (data == null)
				{
					Debug.LogWarning("data is null", new object[0]);
					this._data = new Hashtable();
					if (this._config.StartingInventory.Count > 0)
					{
						Debug.Log("initializing inventory", new object[0]);
						this.AddItems(this._config.StartingInventory);
					}
				}
				else
				{
					Debug.LogWarning("data is not null", new object[0]);
					Debug.Log("_data.Count is " + data.Count, new object[0]);
					foreach (object obj in data)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						Debug.Log("Entry: " + dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value.ToString(), new object[0]);
					}
					this._data = this.SafeNames(data);
				}
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game == null)
				{
					this._used.Clear();
				}
				this._config.Listener.OnInventorySynced(transId);
				return;
			}
			if (err == "nsf")
			{
				return;
			}
			base.FatalError(err);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002F6B8 File Offset: 0x0002D8B8
		public string SafeName(string src)
		{
			return StringUtil.SafeKey(src);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002F6C0 File Offset: 0x0002D8C0
		private Hashtable SafeNames(Hashtable src)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in src)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashtable[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			return hashtable;
		}

		// Token: 0x040005FB RID: 1531
		private InventoryConfig _config;

		// Token: 0x040005FC RID: 1532
		private InventoryAPI _api;

		// Token: 0x040005FD RID: 1533
		private Hashtable _data;

		// Token: 0x040005FE RID: 1534
		private Hashtable _used;

		// Token: 0x040005FF RID: 1535
		private Hashtable _overrides;

		// Token: 0x04000600 RID: 1536
		public bool ForceOverride;

		// Token: 0x04000601 RID: 1537
		public bool EverythingFree;

		// Token: 0x04000602 RID: 1538
		private List<string> _overrideKeys;
	}
}
