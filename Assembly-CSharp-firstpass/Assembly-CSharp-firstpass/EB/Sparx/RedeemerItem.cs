using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000177 RID: 375
	public class RedeemerItem
	{
		// Token: 0x06000B1D RID: 2845 RVA: 0x00031E60 File Offset: 0x00030060
		public RedeemerItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.Type = Dot.String("type", data, string.Empty);
				if (string.IsNullOrEmpty(this.Type))
				{
					this.Type = Dot.String("t", data, string.Empty);
				}
				this.Data = Dot.String("data", data, string.Empty);
				if (string.IsNullOrEmpty(this.Data))
				{
					this.Data = Dot.String("n", data, string.Empty);
				}
				this.Quantity = Dot.Integer("quantity", data, 0);
				if (this.Quantity == 0)
				{
					this.Quantity = Dot.Integer("q", data, 0);
				}
			}
			else
			{
				this.Type = string.Empty;
				this.Data = string.Empty;
				this.Quantity = 0;
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00031F44 File Offset: 0x00030144
		public RedeemerItem(string type, string data, int quantity)
		{
			this.Type = type;
			this.Data = data;
			this.Quantity = quantity;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00031F6C File Offset: 0x0003016C
		public override string ToString()
		{
			return string.Format("Type:{0} Data:{1} Quantity:{2}", this.Type, this.Data, this.Quantity);
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00031F9C File Offset: 0x0003019C
		public bool IsValid
		{
			get
			{
				return this.Quantity > 0 && !string.IsNullOrEmpty(this.Type);
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00031FBC File Offset: 0x000301BC
		public bool IsSameItem(RedeemerItem candidate)
		{
			return this.Type == candidate.Type && this.Data == candidate.Data;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x00031FF4 File Offset: 0x000301F4
		public override bool Equals(object obj)
		{
			RedeemerItem redeemerItem = obj as RedeemerItem;
			return redeemerItem != null && redeemerItem == this;
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00032020 File Offset: 0x00030220
		public override int GetHashCode()
		{
			return this.Type.GetHashCode() ^ this.Data.GetHashCode() ^ this.Quantity.GetHashCode();
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00032054 File Offset: 0x00030254
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x0003205C File Offset: 0x0003025C
		public string Type { get; private set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00032068 File Offset: 0x00030268
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00032070 File Offset: 0x00030270
		public string Data { get; private set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0003207C File Offset: 0x0003027C
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00032084 File Offset: 0x00030284
		public int Quantity { get; private set; }

		// Token: 0x06000B2A RID: 2858 RVA: 0x00032090 File Offset: 0x00030290
		public static bool operator ==(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs == null && lhs == null;
			}
			return lhs.Type == rhs.Type && lhs.Data == rhs.Data && lhs.Quantity == rhs.Quantity;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000320F8 File Offset: 0x000302F8
		public static bool operator !=(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs != null || lhs != null;
			}
			return lhs.Type != rhs.Type || lhs.Data != rhs.Data || lhs.Quantity != rhs.Quantity;
		}
	}
}
