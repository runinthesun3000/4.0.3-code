using System;
using EB.Sparx;

// Token: 0x020001DC RID: 476
public class ShowMOTD : PopupShowConditions
{
	// Token: 0x06000BCE RID: 3022 RVA: 0x00046F08 File Offset: 0x00045108
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		if (Hub.Instance.MOTDManager.Templates.Count > 0)
		{
			return true;
		}
		base.SkipThisPopup = true;
		return false;
	}
}
