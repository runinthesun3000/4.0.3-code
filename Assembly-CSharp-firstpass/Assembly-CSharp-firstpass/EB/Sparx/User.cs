using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001AC RID: 428
	public class User
	{
		// Token: 0x06000D07 RID: 3335 RVA: 0x00037314 File Offset: 0x00035514
		public User(Id id)
		{
			this.Id = id;
			this.Name = string.Empty;
			this.Email = string.Empty;
			this.GameCenterId = string.Empty;
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00037350 File Offset: 0x00035550
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x00037358 File Offset: 0x00035558
		public Id Id { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00037364 File Offset: 0x00035564
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0003736C File Offset: 0x0003556C
		public string Name { get; private set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00037378 File Offset: 0x00035578
		public bool HasName
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x00037388 File Offset: 0x00035588
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x00037390 File Offset: 0x00035590
		public string Email { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x0003739C File Offset: 0x0003559C
		public bool HasEmail
		{
			get
			{
				return !string.IsNullOrEmpty(this.Email);
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x000373AC File Offset: 0x000355AC
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x000373B4 File Offset: 0x000355B4
		public string FacebookId { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x000373C0 File Offset: 0x000355C0
		public bool HasFacebookId
		{
			get
			{
				return !string.IsNullOrEmpty(this.FacebookId);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x000373D0 File Offset: 0x000355D0
		public bool IsGuest
		{
			get
			{
				return !this.HasEmail;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x000373DC File Offset: 0x000355DC
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x000373E4 File Offset: 0x000355E4
		public string GameCenterId { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x000373F0 File Offset: 0x000355F0
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x000373F8 File Offset: 0x000355F8
		public int CohortDate { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00037404 File Offset: 0x00035604
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x0003740C File Offset: 0x0003560C
		public int RevenueDate { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x00037418 File Offset: 0x00035618
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x00037420 File Offset: 0x00035620
		public int Revenue { get; set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003742C File Offset: 0x0003562C
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x00037434 File Offset: 0x00035634
		public string Naid { get; set; }

		// Token: 0x06000D1E RID: 3358 RVA: 0x00037440 File Offset: 0x00035640
		public void Update(object data)
		{
			this.Name = Dot.String("name", data, this.Name);
			this.Email = Dot.String("email", data, this.Email);
			this.GameCenterId = Dot.String("gcid", data, this.GameCenterId);
			this.FacebookId = Dot.String("fbid", data, this.FacebookId);
			this.CohortDate = Dot.Integer("cohort", data, this.CohortDate);
			this.Revenue = Dot.Integer("revenue", data, this.Revenue);
			this.RevenueDate = Dot.Integer("time_revenue", data, this.RevenueDate);
			this.Naid = Dot.String("naid", data, this.Naid);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00037508 File Offset: 0x00035708
		private Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.Id;
			hashtable["name"] = this.Name;
			return hashtable;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00037540 File Offset: 0x00035740
		public void Load(string key)
		{
			this.Update(SecurePrefs.GetJSON(key));
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00037550 File Offset: 0x00035750
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.ToHashtable());
		}
	}
}
