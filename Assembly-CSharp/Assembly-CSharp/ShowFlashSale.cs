using System;

// Token: 0x020001DF RID: 479
public class ShowFlashSale : PopupShowConditions
{
	// Token: 0x06000BD4 RID: 3028 RVA: 0x000470AC File Offset: 0x000452AC
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		if (!FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
