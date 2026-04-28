using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200029E RID: 670
public class MotdSale : MotdPopupItem
{
	// Token: 0x060012F6 RID: 4854 RVA: 0x000784C8 File Offset: 0x000766C8
	public override void Init(MOTDTemplate template, MotdPopupUI parent)
	{
		base.Init(template, parent);
		base.InitLabel("LabelSubject", "subject", true);
		base.InitLabel("LabelBanner", "bannerText", true);
		base.InitLabel("LabelDesc1", "descriptionLine1", false);
		base.InitLabel("LabelDesc2", "descriptionLine2", false);
		if (this._texture != null)
		{
			this._imageUrl = template.GetParamAsImage("imageURL");
			if (!string.IsNullOrEmpty(this._imageUrl))
			{
				TexturePoolManager.Instance.LoadTexture(this._imageUrl, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
			}
		}
	}
}
