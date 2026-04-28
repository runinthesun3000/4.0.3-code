using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C9 RID: 457
public class InventoryRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00044D50 File Offset: 0x00042F50
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
			string text = "ui_gacha/";
			string text2 = text + "Gacha_Icons_";
			string text3 = "inv";
			list.Add(new RedeemerStaticDisplayMapping(text3, "ct", text + "Gacha_Icons_Token", Localizer.Format("ID_UI_GACHA_REWARDTYPE_CT", new object[0]), "ID_UI_ITEM_DESCRIPTION_CT", new Color(0.7765f, 0.4627f, 0.0902f, 1f), new Color(0.7765f, 0.4627f, 0.0902f, 1f)));
			list.Add(new RedeemerStaticDisplayMapping(text3, "jcan", text2 + "Jerrytank", Localizer.Format("ID_UI_GACHA_REWARDTYPE_JCAN", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "refill", text2 + "Refill", Localizer.Format("ID_UI_GACHA_REWARDTYPE_REFILL", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "fuel", text2 + "Fuel", Localizer.Format("ID_UI_GACHA_REWARDTYPE_FUEL", new object[0])));
			list.Add(new RedeemerStaticDisplayMapping(text3, "pu", text2 + "Perf", Localizer.Format("ID_UI_GACHA_REWARDTYPE_PU", new object[0]), "ID_UI_ITEM_DESCRIPTION_PU"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "vu", text2 + "Visual", Localizer.Format("ID_UI_GACHA_REWARDTYPE_VU", new object[0]), "ID_UI_ITEM_DESCRIPTION_VU"));
			list.Add(new RedeemerStaticDisplayMapping(text3, "coins", text2 + "Silver", Localizer.Format("ID_UI_GACHA_REWARDTYPE_SC", new object[0]), "ID_UI_ITEM_DESCRIPTION_SC"));
			return list;
		}
	}
}
