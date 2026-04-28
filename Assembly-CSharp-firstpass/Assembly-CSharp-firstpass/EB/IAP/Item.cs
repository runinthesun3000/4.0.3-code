using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020000C0 RID: 192
	public class Item
	{
		// Token: 0x06000603 RID: 1539 RVA: 0x0001E3F8 File Offset: 0x0001C5F8
		public Item(string trkId, Hashtable data)
		{
			this.cost = Dot.Single("cost", data, 0f);
			this.cents = (int)(this.cost * 100f);
			this.value = Dot.Integer("numOfIGC", data, 0);
			this.localizedCost = Dot.String("coststring", data, string.Empty);
			this.productId = Dot.String("thirdPartyId", data, string.Empty);
			this.type = ItemType.Consumable;
			this.show = Dot.Bool("show", data, false);
			this.payoutId = Dot.Integer("payoutid", data, 0);
			this.metadata = Dot.Object("metadata", data, new Hashtable());
			this.bonusCurrency = Dot.Integer("igcBonus", data, 0);
			this.localizedTitle = Dot.String("longName", data, string.Empty);
			this.longName = Dot.String("longName", data, string.Empty);
			this.localizedDesc = Dot.String("description", data, string.Empty);
			this.includesBonus = Dot.Bool("includesBonus", data, true);
			ArrayList arrayList = Dot.Array("redeemers", data, new ArrayList());
			foreach (object obj in arrayList)
			{
				Hashtable hashtable = obj as Hashtable;
				if (hashtable != null)
				{
					RedeemerItem redeemerItem = new RedeemerItem(hashtable);
					if (redeemerItem.IsValid)
					{
						this.redeemers.Add(redeemerItem);
					}
				}
			}
			this.developerPayload = trkId + "@=>@" + Dot.String("payoutid", data, string.Empty);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001E634 File Offset: 0x0001C834
		public bool ContainsRedeemer(RedeemerItem item)
		{
			foreach (RedeemerItem redeemerItem in this.redeemers)
			{
				if (redeemerItem.IsSameItem(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400038D RID: 909
		public string productId = string.Empty;

		// Token: 0x0400038E RID: 910
		public int payoutId;

		// Token: 0x0400038F RID: 911
		public float cost;

		// Token: 0x04000390 RID: 912
		public int cents;

		// Token: 0x04000391 RID: 913
		public string localizedCost = string.Empty;

		// Token: 0x04000392 RID: 914
		public bool valid;

		// Token: 0x04000393 RID: 915
		public bool show = true;

		// Token: 0x04000394 RID: 916
		public ItemType type;

		// Token: 0x04000395 RID: 917
		public int value;

		// Token: 0x04000396 RID: 918
		public Hashtable metadata;

		// Token: 0x04000397 RID: 919
		public string currencyCode = string.Empty;

		// Token: 0x04000398 RID: 920
		public string localizedTitle = string.Empty;

		// Token: 0x04000399 RID: 921
		public string longName = string.Empty;

		// Token: 0x0400039A RID: 922
		public string localizedDesc = string.Empty;

		// Token: 0x0400039B RID: 923
		public string developerPayload = string.Empty;

		// Token: 0x0400039C RID: 924
		public int bonusCurrency;

		// Token: 0x0400039D RID: 925
		public bool includesBonus = true;

		// Token: 0x0400039E RID: 926
		public List<RedeemerItem> redeemers = new List<RedeemerItem>();
	}
}
