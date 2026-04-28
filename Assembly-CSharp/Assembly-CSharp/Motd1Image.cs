using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class Motd1Image : MotdPopupItem
{
	// Token: 0x060012D6 RID: 4822 RVA: 0x000774AC File Offset: 0x000756AC
	public override void Init(MOTDTemplate template, MotdPopupUI parent)
	{
		base.Init(template, parent);
		base.InitLabel("LabelSubtitle", "subject", true);
		base.InitLabel("LabelDesc", "text", false);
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
