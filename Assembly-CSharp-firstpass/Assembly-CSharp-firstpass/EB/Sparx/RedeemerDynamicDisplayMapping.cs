using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200017A RID: 378
	public class RedeemerDynamicDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x000323A0 File Offset: 0x000305A0
		public RedeemerDynamicDisplayMapping(string type, string data, Function<string, RedeemerItem> texture, Function<string, RedeemerItem> label, Function<string, RedeemerItem> description, Color quantityColour, Color backgroundColour)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = quantityColour;
			this.BackgroundColour = backgroundColour;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x000323D4 File Offset: 0x000305D4
		public override string GetTexture(RedeemerItem item)
		{
			return (this.Texture == null) ? string.Empty : this.Texture(item);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000323F8 File Offset: 0x000305F8
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00032400 File Offset: 0x00030600
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00032408 File Offset: 0x00030608
		public override string GetLabel(RedeemerItem item)
		{
			return (this.Label == null) ? string.Empty : this.Label(item);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0003242C File Offset: 0x0003062C
		public override string GetDescription(RedeemerItem item)
		{
			return (this.Description == null) ? string.Empty : this.Description(item);
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00032450 File Offset: 0x00030650
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400067C RID: 1660
		public readonly Color QuantityColour;

		// Token: 0x0400067D RID: 1661
		public readonly Color BackgroundColour;

		// Token: 0x0400067E RID: 1662
		private Function<string, RedeemerItem> Texture;

		// Token: 0x0400067F RID: 1663
		private Function<string, RedeemerItem> Label;

		// Token: 0x04000680 RID: 1664
		private Function<string, RedeemerItem> Description;
	}
}
