using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C7 RID: 455
public class CurrencyRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00044BE8 File Offset: 0x00042DE8
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
			string text = "ui_gacha/";
			list.Add(new RedeemerStaticDisplayMapping("hc", "*", text + "Gacha_Icons_Gold", "ID_UI_GACHA_REWARDTYPE_HC", "ID_UI_ITEM_DESCRIPTION_HC", new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f)));
			list.Add(new RedeemerStaticDisplayMapping("sc", "*", text + "Gacha_Icons_Silver", "ID_UI_GACHA_REWARDTYPE_SC", "ID_UI_ITEM_DESCRIPTION_SC"));
			return list;
		}
	}
}
