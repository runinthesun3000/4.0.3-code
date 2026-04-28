using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000173 RID: 371
	public class ObjectiveItem
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x000313E8 File Offset: 0x0002F5E8
		public ObjectiveItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.Category = Dot.String("category", data, string.Empty);
				this.Description = Dot.String("description", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				this.Data = Dot.Array("data", data, new ArrayList());
				this.Current = Dot.Integer("current", data, 0);
				this.Target = Dot.Integer("target", data, 0);
				this.CompleteTime = Dot.Integer("complete", data, 0);
				this.NextTime = Dot.Integer("next", data, 0);
				this.ObjectiveType = Dot.String("type", data, "rw");
				this.Rewarded = Dot.Bool("rewarded", data, false);
				this.IsNew = Dot.Bool("isNew", data, false);
				ArrayList arrayList = Dot.Array("rewards", data, null);
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
				this.IsNew = Dot.Bool("first", data, false);
			}
			else
			{
				this.Id = string.Empty;
				this.Category = string.Empty;
				this.Description = string.Empty;
				this.Name = string.Empty;
				this.Data = new ArrayList();
				this.Current = 0;
				this.Target = 0;
				this.Rewards = new List<RedeemerItem>().ToArray();
				this.ObjectiveType = string.Empty;
				this.IsNew = false;
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00031610 File Offset: 0x0002F810
		public override string ToString()
		{
			return string.Format("Category:{0} Description:{1} Name:{2}", this.Category, this.Description, this.Name);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x0003163C File Offset: 0x0002F83C
		public int SecondsUntilNext
		{
			get
			{
				return this.NextTime - Time.Now;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0003164C File Offset: 0x0002F84C
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00031654 File Offset: 0x0002F854
		public string Id { get; private set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00031660 File Offset: 0x0002F860
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x00031668 File Offset: 0x0002F868
		public string Category { get; private set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00031674 File Offset: 0x0002F874
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0003167C File Offset: 0x0002F87C
		public string Description { get; private set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00031688 File Offset: 0x0002F888
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x00031690 File Offset: 0x0002F890
		public string Name { get; private set; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0003169C File Offset: 0x0002F89C
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x000316A4 File Offset: 0x0002F8A4
		public ArrayList Data { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x000316B0 File Offset: 0x0002F8B0
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x000316B8 File Offset: 0x0002F8B8
		public int Current { get; private set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000316C4 File Offset: 0x0002F8C4
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x000316CC File Offset: 0x0002F8CC
		public int Target { get; private set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x000316D8 File Offset: 0x0002F8D8
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x000316E0 File Offset: 0x0002F8E0
		public RedeemerItem[] Rewards { get; private set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x000316EC File Offset: 0x0002F8EC
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x000316F4 File Offset: 0x0002F8F4
		public bool IsNew { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00031700 File Offset: 0x0002F900
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00031708 File Offset: 0x0002F908
		public int CompleteTime { get; private set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00031714 File Offset: 0x0002F914
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x0003171C File Offset: 0x0002F91C
		public int NextTime { get; private set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00031728 File Offset: 0x0002F928
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00031730 File Offset: 0x0002F930
		public string ObjectiveType { get; private set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0003173C File Offset: 0x0002F93C
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00031744 File Offset: 0x0002F944
		public bool Rewarded { get; private set; }

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00031750 File Offset: 0x0002F950
		public void IncrementProgress(int progress)
		{
			this.Current += progress;
			this.Current = Mathf.Min(this.Current, this.Target);
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00031784 File Offset: 0x0002F984
		public bool IsComplete
		{
			get
			{
				return this.Current >= this.Target;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00031798 File Offset: 0x0002F998
		public bool IsValid
		{
			get
			{
				return this.Target > 0;
			}
		}
	}
}
