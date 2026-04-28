using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000190 RID: 400
	public class PayoutSale
	{
		// Token: 0x06000BBC RID: 3004 RVA: 0x00033AE8 File Offset: 0x00031CE8
		public PayoutSale(Hashtable data)
		{
			this.Title = string.Empty;
			this.Description = string.Empty;
			this.Chevron = string.Empty;
			this.Image = string.Empty;
			this.Flash = string.Empty;
			this.Colour = Color.white;
			this.Notification = string.Empty;
			this.EndTime = 0;
			if (data != null)
			{
				this.Title = Dot.String("title", data, string.Empty);
				this.Description = Dot.String("desc", data, string.Empty);
				this.Chevron = Dot.String("chevron", data, string.Empty);
				this.Image = Dot.String("image", data, string.Empty);
				this.Flash = Dot.String("flash", data, string.Empty);
				this.Colour = Dot.Colour("colour", data, Color.white);
				this.Notification = Dot.String("notification", data, string.Empty);
				this.Banner = new PayoutSale.PayoutBanner(Dot.Object("banner", data, null));
				this.EndTime = Dot.Integer("endtime", data, 0);
			}
			else
			{
				this.Banner = new PayoutSale.PayoutBanner(null);
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00033C2C File Offset: 0x00031E2C
		public override string ToString()
		{
			return string.Format("{0}:{1} Chevron:{7} Image:{2} Flash:{3} Colour:{4} Notification:{5} Banner:{6}", new object[] { this.Title, this.Description, this.Image, this.Flash, this.Colour, this.Notification, this.Banner, this.Chevron });
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00033C98 File Offset: 0x00031E98
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x00033CA0 File Offset: 0x00031EA0
		public string Title { get; private set; }

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00033CAC File Offset: 0x00031EAC
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x00033CB4 File Offset: 0x00031EB4
		public string Description { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00033CC0 File Offset: 0x00031EC0
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x00033CC8 File Offset: 0x00031EC8
		public string Chevron { get; private set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00033CD4 File Offset: 0x00031ED4
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x00033CDC File Offset: 0x00031EDC
		public string Image { get; private set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00033CE8 File Offset: 0x00031EE8
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x00033CF0 File Offset: 0x00031EF0
		public string Flash { get; private set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00033CFC File Offset: 0x00031EFC
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x00033D04 File Offset: 0x00031F04
		public Color Colour { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00033D10 File Offset: 0x00031F10
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x00033D18 File Offset: 0x00031F18
		public string Notification { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00033D24 File Offset: 0x00031F24
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00033D2C File Offset: 0x00031F2C
		public PayoutSale.PayoutBanner Banner { get; private set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00033D38 File Offset: 0x00031F38
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x00033D40 File Offset: 0x00031F40
		public int EndTime { get; private set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x00033D4C File Offset: 0x00031F4C
		public int SecondsRemaining
		{
			get
			{
				int num = -1;
				if (this.EndTime > 0)
				{
					num = this.EndTime - Time.Now;
				}
				return num;
			}
		}

		// Token: 0x02000191 RID: 401
		public class PayoutBanner
		{
			// Token: 0x06000BD1 RID: 3025 RVA: 0x00033D78 File Offset: 0x00031F78
			public PayoutBanner(Hashtable data)
			{
				this.Title = string.Empty;
				this.SubTitle = string.Empty;
				this.Chevron = string.Empty;
				this.Image = string.Empty;
				if (data != null)
				{
					this.Title = Dot.String("title", data, string.Empty);
					this.SubTitle = Dot.String("subtitle", data, string.Empty);
					this.Chevron = Dot.String("chevron", data, string.Empty);
					this.Image = Dot.String("image", data, string.Empty);
				}
			}

			// Token: 0x06000BD2 RID: 3026 RVA: 0x00033E18 File Offset: 0x00032018
			public override string ToString()
			{
				return string.Format("{0}:{1} Image:{2} Chevron:{3}", new object[] { this.Title, this.SubTitle, this.Image, this.Chevron });
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00033E5C File Offset: 0x0003205C
			// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00033E64 File Offset: 0x00032064
			public string Title { get; private set; }

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00033E70 File Offset: 0x00032070
			// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00033E78 File Offset: 0x00032078
			public string SubTitle { get; private set; }

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00033E84 File Offset: 0x00032084
			// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00033E8C File Offset: 0x0003208C
			public string Chevron { get; private set; }

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00033E98 File Offset: 0x00032098
			// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00033EA0 File Offset: 0x000320A0
			public string Image { get; private set; }
		}
	}
}
