using System;

// Token: 0x020001E0 RID: 480
public class ShowLevelUp : PopupShowConditions
{
	// Token: 0x06000BD6 RID: 3030 RVA: 0x000470EC File Offset: 0x000452EC
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		if (Profile.Instance.NumOfLevelUpPopups <= 0)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
