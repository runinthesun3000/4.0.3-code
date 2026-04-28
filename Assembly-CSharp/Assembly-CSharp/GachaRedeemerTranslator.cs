using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x020001C8 RID: 456
public class GachaRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00044C90 File Offset: 0x00042E90
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			List<IRedeemerDisplayMapping> list = new List<IRedeemerDisplayMapping>();
			string text = "ui_gacha/";
			string text2 = "gs";
			list.Add(new RedeemerStaticDisplayMapping(text2, "bronze", text + "free_gagha_spin_black", "ID_UI_GACHA_REWARDTYPE_GS_BASE_BRONZE", "ID_UI_ITEM_DESCRIPTION_GT"));
			list.Add(new RedeemerStaticDisplayMapping(text2, "silver", text + "free_gagha_spin_bronze", "ID_UI_GACHA_REWARDTYPE_GS_BASE_SILVER", "ID_UI_ITEM_DESCRIPTION_GT"));
			list.Add(new RedeemerStaticDisplayMapping(text2, "gold", text + "free_gagha_spin_silver", "ID_UI_GACHA_REWARDTYPE_GS_BASE_GOLD", "ID_UI_ITEM_DESCRIPTION_GT"));
			list.Add(new RedeemerStaticDisplayMapping(text2, "platinum", text + "free_gagha_spin_gold", "ID_UI_GACHA_REWARDTYPE_GS_BASE_PLATINUM", "ID_UI_ITEM_DESCRIPTION_GT"));
			return list;
		}
	}
}
