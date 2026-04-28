using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000179 RID: 377
	public class RedeemerStaticDisplayMapping : IRedeemerDisplayMapping
	{
		// Token: 0x06000B38 RID: 2872 RVA: 0x000321B8 File Offset: 0x000303B8
		public RedeemerStaticDisplayMapping(Hashtable data = null)
			: base(string.Empty, string.Empty)
		{
			this.Texture = string.Empty;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = string.Empty;
			if (data != null)
			{
				base.Type = Dot.String("type", data, string.Empty);
				base.Data = Dot.String("data", data, string.Empty);
				this.Texture = Dot.String("texture", data, string.Empty);
				this.QuantityColour = Dot.Colour("color_quantity", data, Color.white);
				this.BackgroundColour = Dot.Colour("color_background", data, Color.white);
				this.Label = Dot.String("label", data, string.Empty);
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0003228C File Offset: 0x0003048C
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x000322BC File Offset: 0x000304BC
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = Color.white;
			this.BackgroundColour = Color.white;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x000322F4 File Offset: 0x000304F4
		public RedeemerStaticDisplayMapping(string type, string data, string texture, string label, string description, Color quantityColour, Color backgroundColour)
			: base(type, data)
		{
			this.Texture = texture;
			this.QuantityColour = quantityColour;
			this.BackgroundColour = backgroundColour;
			this.Label = label;
			this.Description = description;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00032328 File Offset: 0x00030528
		public override string GetTexture(RedeemerItem item)
		{
			return this.Texture;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00032330 File Offset: 0x00030530
		public override Color GetQuantityColour(RedeemerItem item)
		{
			return this.QuantityColour;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00032338 File Offset: 0x00030538
		public override Color GetBackgroundColour(RedeemerItem item)
		{
			return this.BackgroundColour;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00032340 File Offset: 0x00030540
		public override string GetLabel(RedeemerItem item)
		{
			return this.Label;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x00032348 File Offset: 0x00030548
		public override string GetDescription(RedeemerItem item)
		{
			return this.Description;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00032350 File Offset: 0x00030550
		public override bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Texture) && !string.IsNullOrEmpty(this.Label) && !string.IsNullOrEmpty(base.Type) && !string.IsNullOrEmpty(base.Data);
			}
		}

		// Token: 0x04000677 RID: 1655
		public readonly string Texture;

		// Token: 0x04000678 RID: 1656
		public readonly Color QuantityColour;

		// Token: 0x04000679 RID: 1657
		public readonly Color BackgroundColour;

		// Token: 0x0400067A RID: 1658
		public readonly string Label;

		// Token: 0x0400067B RID: 1659
		public readonly string Description;
	}
}
