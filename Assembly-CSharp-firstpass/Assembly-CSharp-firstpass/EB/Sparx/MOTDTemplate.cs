using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200016D RID: 365
	public class MOTDTemplate
	{
		// Token: 0x06000A96 RID: 2710 RVA: 0x00030C84 File Offset: 0x0002EE84
		public MOTDTemplate(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Title = string.Empty;
			this.CallToAction = string.Empty;
			this.ActionButton = string.Empty;
			this.ActionImage = string.Empty;
			this.ActionColour = Color.white;
			this.Params = new Dictionary<string, string>();
			this.CDN = string.Empty;
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Title = Dot.String("title", data, string.Empty);
				this.CallToAction = Dot.String("calltoaction", data, string.Empty);
				this.ActionButton = Dot.String("actionbutton", data, string.Empty);
				this.CDN = Dot.String("cdn", data, string.Empty);
				this.ActionImage = Dot.String("actionimage", data, string.Empty);
				if (!string.IsNullOrEmpty(this.ActionImage))
				{
					this.ActionImage = this.CDN + "/" + this.ActionImage;
				}
				this.ActionColour = Dot.Colour("actioncolour", data, Color.white);
				Hashtable hashtable = Dot.Object("params", data, new Hashtable());
				foreach (object obj in hashtable.Keys)
				{
					string text = obj as string;
					string text2 = hashtable[text] as string;
					if (text != null && text2 != null)
					{
						this.Params[text] = text2;
					}
				}
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00030E58 File Offset: 0x0002F058
		public string GetParamAsImage(string param)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(this.CDN))
			{
				string text2 = null;
				if (this.Params.TryGetValue(param, out text2) && !string.IsNullOrEmpty(text2))
				{
					text = this.CDN + "/" + text2;
				}
			}
			return text;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00030EC0 File Offset: 0x0002F0C0
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00030EC8 File Offset: 0x0002F0C8
		public string Name { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00030ED4 File Offset: 0x0002F0D4
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00030EDC File Offset: 0x0002F0DC
		public string Title { get; private set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00030EE8 File Offset: 0x0002F0E8
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00030EF0 File Offset: 0x0002F0F0
		public string CallToAction { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00030EFC File Offset: 0x0002F0FC
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00030F04 File Offset: 0x0002F104
		public string ActionButton { get; private set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00030F10 File Offset: 0x0002F110
		// (set) Token: 0x06000AA2 RID: 2722 RVA: 0x00030F18 File Offset: 0x0002F118
		public string ActionImage { get; private set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00030F24 File Offset: 0x0002F124
		// (set) Token: 0x06000AA4 RID: 2724 RVA: 0x00030F2C File Offset: 0x0002F12C
		public Color ActionColour { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00030F38 File Offset: 0x0002F138
		// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x00030F40 File Offset: 0x0002F140
		private string CDN { get; set; }

		// Token: 0x04000644 RID: 1604
		public readonly Dictionary<string, string> Params;
	}
}
