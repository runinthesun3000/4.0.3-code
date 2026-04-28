using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001AA RID: 426
	public class Request
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x00036FA4 File Offset: 0x000351A4
		public Request(string url, bool isPost)
		{
			this._url = new Uri(url);
			this._isPost = isPost;
			this.numRetries = 5;
			this._query = QueryString.Parse(this._url.Query);
			if (isPost)
			{
				this._data = new Hashtable();
			}
			else
			{
				this._data = this._query;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0003700C File Offset: 0x0003520C
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x00037014 File Offset: 0x00035214
		public object userData { get; set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00037020 File Offset: 0x00035220
		// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00037028 File Offset: 0x00035228
		public int id { get; set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00037034 File Offset: 0x00035234
		// (set) Token: 0x06000CDE RID: 3294 RVA: 0x0003703C File Offset: 0x0003523C
		public Action<byte[]> dataCallback { get; set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x00037048 File Offset: 0x00035248
		// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x00037050 File Offset: 0x00035250
		public Action<WebRequest> headersCallback { get; set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0003705C File Offset: 0x0003525C
		public Hashtable query
		{
			get
			{
				return this._query;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00037064 File Offset: 0x00035264
		public Hashtable data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0003706C File Offset: 0x0003526C
		public bool isPost
		{
			get
			{
				return this._isPost;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00037074 File Offset: 0x00035274
		public Uri uri
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0003707C File Offset: 0x0003527C
		// (set) Token: 0x06000CE6 RID: 3302 RVA: 0x00037084 File Offset: 0x00035284
		public int numRetries { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00037090 File Offset: 0x00035290
		public string url
		{
			get
			{
				return string.Concat(new string[]
				{
					this._url.Scheme,
					"://",
					this._url.HostAndPort,
					this._url.Path,
					"?",
					QueryString.Stringify(this._query)
				});
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000370F4 File Offset: 0x000352F4
		public void AddQuery(string key, object value)
		{
			this._query[key] = value;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00037104 File Offset: 0x00035304
		public void AddData(string key, object value)
		{
			this._data[key] = value;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00037114 File Offset: 0x00035314
		public void AddData(Hashtable data)
		{
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
		}

		// Token: 0x0400073B RID: 1851
		private Hashtable _data;

		// Token: 0x0400073C RID: 1852
		private Hashtable _query;

		// Token: 0x0400073D RID: 1853
		private Uri _url;

		// Token: 0x0400073E RID: 1854
		private bool _isPost;
	}
}
