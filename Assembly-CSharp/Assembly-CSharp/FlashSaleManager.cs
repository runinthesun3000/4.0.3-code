using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001E9 RID: 489
public class FlashSaleManager : SubSystem, Updatable, IRaceReporingClient
{
	// Token: 0x06000C18 RID: 3096 RVA: 0x00049014 File Offset: 0x00047214
	public FlashSaleManager()
	{
		FlashSaleManager.Instance = this;
		this.ActiveSale = new FlashSaleManager.FlashSale(null);
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00049030 File Offset: 0x00047230
	// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00049038 File Offset: 0x00047238
	public static FlashSaleManager Instance { get; private set; }

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00049040 File Offset: 0x00047240
	// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00049048 File Offset: 0x00047248
	public FlashSaleManager.FlashSale ActiveSale { get; private set; }

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00049054 File Offset: 0x00047254
	public string DataLookup
	{
		get
		{
			return "flashsale";
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x06000C1E RID: 3102 RVA: 0x0004905C File Offset: 0x0004725C
	public bool IsReportingComplete
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x00049060 File Offset: 0x00047260
	public void OnReportingData(string error, Hashtable data)
	{
		this.ActiveSale = new FlashSaleManager.FlashSale(data);
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00049070 File Offset: 0x00047270
	public void ExpireFlashSale(string saleId)
	{
		this.Api.Expire(saleId, delegate(string error, Hashtable DataLookup)
		{
			this.ActiveSale = new FlashSaleManager.FlashSale(null);
		});
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x0004908C File Offset: 0x0004728C
	public override void Initialize(Config config)
	{
		this.Api = new FlashSaleAPI(base.Hub.ApiEndPoint);
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000C22 RID: 3106 RVA: 0x000490A4 File Offset: 0x000472A4
	public bool UpdateOffline
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x000490A8 File Offset: 0x000472A8
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x000490B4 File Offset: 0x000472B4
	public void Update()
	{
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x000490B8 File Offset: 0x000472B8
	public override void Disconnect(bool isLogout)
	{
	}

	// Token: 0x04000B67 RID: 2919
	private FlashSaleAPI Api;

	// Token: 0x020001EA RID: 490
	public class FlashSale
	{
		// Token: 0x06000C27 RID: 3111 RVA: 0x000490CC File Offset: 0x000472CC
		public FlashSale(Hashtable data = null)
		{
			this.SaleId = string.Empty;
			List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
			if (data != null)
			{
				this.SaleId = Dot.String("id", data, string.Empty);
				ArrayList arrayList = Dot.Array("discounts", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = obj as Hashtable;
					if (hashtable != null)
					{
						string text = Dot.String("car", hashtable, string.Empty);
						int num = Dot.Integer("discount", hashtable, 0);
						if (!string.IsNullOrEmpty(text) && num > 0)
						{
							list.Add(new KeyValuePair<string, int>(text, num));
						}
					}
				}
			}
			this.Discounts = list.ToArray();
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x000491D4 File Offset: 0x000473D4
		public override string ToString()
		{
			return string.Format("Active:{0} Id:{1} Count:{2}", this.IsActive, this.SaleId, this.Discounts.Length);
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0004920C File Offset: 0x0004740C
		public bool IsActive
		{
			get
			{
				return !string.IsNullOrEmpty(this.SaleId) && this.Discounts.Length > 0;
			}
		}

		// Token: 0x04000B6A RID: 2922
		public readonly string SaleId;

		// Token: 0x04000B6B RID: 2923
		public readonly KeyValuePair<string, int>[] Discounts;
	}
}
