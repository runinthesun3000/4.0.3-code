using System;

// Token: 0x020001DD RID: 477
public class ShowDailyReward : PopupShowConditions
{
	// Token: 0x06000BD0 RID: 3024 RVA: 0x00046F50 File Offset: 0x00045150
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		bool flag = UnlocksManager.Instance.IsUnlocked("tutorial_gacha_1") && !UnlocksManager.Instance.IsUnlocked("tutorial_gacha_2");
		if (flag)
		{
			return false;
		}
		DailyRewardManager.Instance.GetRewards();
		if (DailyRewardManager.Instance.UserHasSeenRewards || !DailyRewardManager.Instance.IsCollectable)
		{
			base.SkipThisPopup = true;
			return false;
		}
		return true;
	}
}
