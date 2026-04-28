using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x02000151 RID: 337
	public class GachaSet
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x0002D618 File Offset: 0x0002B818
		public GachaSet(Hashtable data = null)
		{
			this.Version = string.Empty;
			this.Name = string.Empty;
			this.AttractImages = new List<string>();
			this.PossiblePrizes = new List<GachaPossiblePrize>();
			this.Boxes = new List<GachaBox>();
			if (data != null)
			{
				this.Version = Dot.String("version", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				ArrayList arrayList = Dot.Array("attracts", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						if (obj is string)
						{
							this.AttractImages.Add(obj as string);
						}
					}
					this.AttractImages.Reverse();
				}
				ArrayList arrayList2 = Dot.Array("possiblePrizes", data, null);
				if (arrayList2 != null)
				{
					foreach (object obj2 in arrayList2)
					{
						GachaPossiblePrize gachaPossiblePrize = new GachaPossiblePrize(obj2 as Hashtable);
						if (gachaPossiblePrize.IsValid)
						{
							this.PossiblePrizes.Add(gachaPossiblePrize);
						}
					}
					this.PossiblePrizes.Reverse();
				}
				ArrayList arrayList3 = Dot.Array("boxes", data, null);
				if (arrayList3 != null)
				{
					for (int i = 0; i < arrayList3.Count; i++)
					{
						GachaBox gachaBox = new GachaBox(i, arrayList3[i] as Hashtable);
						if (gachaBox.IsValid)
						{
							this.Boxes.Add(gachaBox);
						}
					}
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0002D820 File Offset: 0x0002BA20
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.Version);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002D850 File Offset: 0x0002BA50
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
			return string.Format("Name:{0} Boxes:{3} Attracts:{1} PossiblePrizes:{2}", new object[]
			{
				this.Name,
				string.Join(",", this.AttractImages.ToArray()),
				stringBuilder,
				this.Boxes.Count
			});
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0002D930 File Offset: 0x0002BB30
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x0002D938 File Offset: 0x0002BB38
		public string Version { get; private set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0002D944 File Offset: 0x0002BB44
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0002D94C File Offset: 0x0002BB4C
		public string Name { get; private set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0002D958 File Offset: 0x0002BB58
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x0002D960 File Offset: 0x0002BB60
		public List<string> AttractImages { get; private set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0002D96C File Offset: 0x0002BB6C
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x0002D974 File Offset: 0x0002BB74
		public List<GachaPossiblePrize> PossiblePrizes { get; private set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0002D980 File Offset: 0x0002BB80
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x0002D988 File Offset: 0x0002BB88
		public List<GachaBox> Boxes { get; private set; }
	}
}
