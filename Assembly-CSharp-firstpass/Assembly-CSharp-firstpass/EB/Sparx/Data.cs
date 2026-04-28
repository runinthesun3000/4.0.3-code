using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000147 RID: 327
	public class Data
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x0002C424 File Offset: 0x0002A624
		public Data(Id id)
		{
			this.userId = id;
			this.data = new Hashtable();
			this.fragments = new Hashtable();
			this.fullFetch = false;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002C45C File Offset: 0x0002A65C
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0002C464 File Offset: 0x0002A664
		public Id userId { get; private set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0002C470 File Offset: 0x0002A670
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0002C478 File Offset: 0x0002A678
		public Hashtable data { get; private set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0002C484 File Offset: 0x0002A684
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0002C48C File Offset: 0x0002A68C
		public Hashtable fragments { get; private set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0002C498 File Offset: 0x0002A698
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x0002C4A0 File Offset: 0x0002A6A0
		public bool fullFetch { get; private set; }

		// Token: 0x06000951 RID: 2385 RVA: 0x0002C4AC File Offset: 0x0002A6AC
		public void Load(string key)
		{
			object json = SecurePrefs.GetJSON(key);
			if (json != null && json is Hashtable)
			{
				this.StoreResult((Hashtable)json, true);
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002C4E0 File Offset: 0x0002A6E0
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.fragments);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002C4F0 File Offset: 0x0002A6F0
		public void StoreResult(Hashtable obj, bool full)
		{
			if (obj == null)
			{
				return;
			}
			if (full)
			{
				this.fullFetch = true;
			}
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string text = dictionaryEntry.Key.ToString();
				this.data[text] = dictionaryEntry.Value;
				this.fragments[text] = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
			}
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002C5A4 File Offset: 0x0002A7A4
		public Hashtable Delta(Hashtable obj)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				object obj3 = this.fragments[dictionaryEntry.Key];
				JSON.Fragment fragment = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
				if (obj3 == null || !this.Equal(obj3, fragment))
				{
					hashtable.Add(dictionaryEntry.Key, fragment);
				}
				else
				{
					Debug.Log("skipping save for key: " + dictionaryEntry.Key, new object[0]);
				}
			}
			return hashtable;
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002C67C File Offset: 0x0002A87C
		private bool Equal(object o1, object o2)
		{
			return JSON.Stringify(o1) == JSON.Stringify(o2);
		}
	}
}
