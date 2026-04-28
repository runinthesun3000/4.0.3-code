using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x02000150 RID: 336
	public class GachaBox
	{
		// Token: 0x06000991 RID: 2449 RVA: 0x0002D2C8 File Offset: 0x0002B4C8
		public GachaBox(int index, Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Index = index;
			this.Token = string.Empty;
			this.Image = string.Empty;
			this.Multiplier = 0;
			this.PossiblePrizes = new List<GachaPossiblePrize>();
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Token = Dot.String("token", data, string.Empty);
				this.Image = Dot.String("image", data, string.Empty);
				this.Multiplier = Dot.Integer("multiplier", data, 0);
				ArrayList arrayList = Dot.Array("possiblePrizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						GachaPossiblePrize gachaPossiblePrize = new GachaPossiblePrize(obj as Hashtable);
						if (gachaPossiblePrize.IsValid)
						{
							this.PossiblePrizes.Add(gachaPossiblePrize);
						}
					}
				}
				this.SoftCurrency = new GachaBoxSpendInfo(Dot.Object("sc", data, null));
				this.HardCurrency = new GachaBoxSpendInfo(Dot.Object("hc", data, null));
				this.Tokens = new GachaBoxSpendInfo(Dot.Object("tokenc", data, null));
			}
			else
			{
				this.SoftCurrency = new GachaBoxSpendInfo(null);
				this.HardCurrency = new GachaBoxSpendInfo(null);
				this.Tokens = new GachaBoxSpendInfo(null);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002D468 File Offset: 0x0002B668
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002D478 File Offset: 0x0002B678
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GachaPossiblePrize gachaPossiblePrize in this.PossiblePrizes)
			{
				stringBuilder.Append(gachaPossiblePrize.Type);
				stringBuilder.Append("->");
				stringBuilder.Append(gachaPossiblePrize.Data);
				stringBuilder.Append(",");
			}
			return string.Format("Name:{0} Index:{1} Multiplier:{2} SC:{3} HC:{4} Token:{5} PossiblePrizes:{6}", new object[] { this.Name, this.Index, this.Multiplier, this.SoftCurrency, this.HardCurrency, this.Tokens, stringBuilder });
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0002D564 File Offset: 0x0002B764
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0002D56C File Offset: 0x0002B76C
		public string Name { get; private set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0002D578 File Offset: 0x0002B778
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0002D580 File Offset: 0x0002B780
		public int Index { get; private set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002D58C File Offset: 0x0002B78C
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0002D594 File Offset: 0x0002B794
		public string Token { get; private set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0002D5A0 File Offset: 0x0002B7A0
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0002D5A8 File Offset: 0x0002B7A8
		public string Image { get; private set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0002D5B4 File Offset: 0x0002B7B4
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0002D5BC File Offset: 0x0002B7BC
		public int Multiplier { get; private set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0002D5C8 File Offset: 0x0002B7C8
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0002D5D0 File Offset: 0x0002B7D0
		public GachaBoxSpendInfo SoftCurrency { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0002D5DC File Offset: 0x0002B7DC
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0002D5E4 File Offset: 0x0002B7E4
		public GachaBoxSpendInfo HardCurrency { get; private set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0002D5F0 File Offset: 0x0002B7F0
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0002D5F8 File Offset: 0x0002B7F8
		public GachaBoxSpendInfo Tokens { get; private set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0002D604 File Offset: 0x0002B804
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0002D60C File Offset: 0x0002B80C
		public List<GachaPossiblePrize> PossiblePrizes { get; private set; }
	}
}
