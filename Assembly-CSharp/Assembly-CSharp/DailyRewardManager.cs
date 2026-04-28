using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class DailyRewardManager : MonoBehaviour
{
	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0004519C File Offset: 0x0004339C
	// (set) Token: 0x06000B44 RID: 2884 RVA: 0x000451A4 File Offset: 0x000433A4
	public static DailyRewardManager Instance { get; private set; }

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000451AC File Offset: 0x000433AC
	// (set) Token: 0x06000B46 RID: 2886 RVA: 0x000451B4 File Offset: 0x000433B4
	public int ChasePrizePosition { get; private set; }

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000B47 RID: 2887 RVA: 0x000451C0 File Offset: 0x000433C0
	// (set) Token: 0x06000B48 RID: 2888 RVA: 0x000451C8 File Offset: 0x000433C8
	public string ChasePrizeName { get; private set; }

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000B49 RID: 2889 RVA: 0x000451D4 File Offset: 0x000433D4
	// (set) Token: 0x06000B4A RID: 2890 RVA: 0x000451DC File Offset: 0x000433DC
	public int CurrentPosition { get; private set; }

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000B4B RID: 2891 RVA: 0x000451E8 File Offset: 0x000433E8
	// (set) Token: 0x06000B4C RID: 2892 RVA: 0x000451F0 File Offset: 0x000433F0
	public int LoginCount { get; private set; }

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000B4D RID: 2893 RVA: 0x000451FC File Offset: 0x000433FC
	// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00045204 File Offset: 0x00043404
	public int LoginOffset { get; private set; }

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00045210 File Offset: 0x00043410
	// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00045218 File Offset: 0x00043418
	public int TotalRewardes { get; private set; }

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00045224 File Offset: 0x00043424
	// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0004522C File Offset: 0x0004342C
	public bool IsCollectable { get; private set; }

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00045238 File Offset: 0x00043438
	// (set) Token: 0x06000B54 RID: 2900 RVA: 0x0004526C File Offset: 0x0004346C
	public bool UserHasSeenRewards
	{
		get
		{
			return this._userIdsSeenRewards.Contains(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
		}
		set
		{
			if (value && !this.UserHasSeenRewards)
			{
				this._userIdsSeenRewards.Add(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
			}
			else if (!value && this.UserHasSeenRewards)
			{
				this._userIdsSeenRewards.Remove(Hub.Instance.LoginManager.LocalUserId.Value.ToString());
			}
		}
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x000452F0 File Offset: 0x000434F0
	private void SetupRewardData()
	{
		this._rewards.Clear();
		LoginRewardsManager loginRewardsManager = Hub.Instance.LoginRewardsManager;
		LoginRewardsStatus status = loginRewardsManager.Status;
		this.LoginCount = status.Current.Nonconsecutive;
		this.LoginOffset = status.Offset.Nonconsecutive;
		this.CurrentPosition = 0;
		List<LoginRewardsTile> tilesForRow = loginRewardsManager.GetTilesForRow(0);
		DailyRewardManager.RewardState rewardState = DailyRewardManager.RewardState.COLLECTED;
		int num = 0;
		this.IsCollectable = false;
		foreach (LoginRewardsTile loginRewardsTile in tilesForRow)
		{
			RedeemerItem redeemerItem = ((loginRewardsTile.Prizes.Count <= 0) ? null : loginRewardsTile.Prizes[0]);
			if (redeemerItem != null)
			{
				DailyRewardManager.RewardState rewardState2 = DailyRewardManager.RewardState.LOCKED;
				bool flag = false;
				bool flag2 = loginRewardsManager.IsTileClaimed(0, loginRewardsTile.Y, out flag);
				if (flag)
				{
					rewardState2 = DailyRewardManager.RewardState.COLLECTABLE;
					this.IsCollectable = true;
					this.UserHasSeenRewards = false;
					this.CurrentPosition = num;
				}
				else if (flag2)
				{
					rewardState2 = DailyRewardManager.RewardState.COLLECTED;
				}
				if (rewardState2 == DailyRewardManager.RewardState.LOCKED && rewardState == DailyRewardManager.RewardState.COLLECTED)
				{
					rewardState2 = DailyRewardManager.RewardState.NEXT;
					this.CurrentPosition = num;
				}
				rewardState = rewardState2;
				DailyRewardManager.LoginReward loginReward = new DailyRewardManager.LoginReward(redeemerItem, loginRewardsTile.Y + 1, rewardState2);
				this._rewards.Add(loginReward);
			}
			num++;
		}
		if (loginRewardsManager.Status.ChasePrizes.Count > 0)
		{
			RedeemerItem redeemerItem2 = loginRewardsManager.Status.ChasePrizes[0];
			this.ChasePrizePosition = loginRewardsManager.Status.Board.MaxColumns + 1;
			this.ChasePrizeName = redeemerItem2.Data;
			DailyRewardManager.RewardState rewardState3 = DailyRewardManager.RewardState.LOCKED;
			bool isChasePrizeNewlyClaimed = loginRewardsManager.Status.IsChasePrizeNewlyClaimed;
			bool isChasePrizeClaimed = loginRewardsManager.Status.IsChasePrizeClaimed;
			if (isChasePrizeNewlyClaimed)
			{
				rewardState3 = DailyRewardManager.RewardState.COLLECTABLE;
			}
			else if (isChasePrizeClaimed)
			{
				rewardState3 = DailyRewardManager.RewardState.COLLECTED;
			}
			DailyRewardManager.LoginReward loginReward2 = new DailyRewardManager.LoginReward(redeemerItem2, this.ChasePrizePosition, rewardState3);
			this._rewards.Add(loginReward2);
		}
		if (tilesForRow.Count > 0)
		{
			bool flag3 = false;
			if (loginRewardsManager.IsTileClaimed(0, tilesForRow[tilesForRow.Count - 1].Y, out flag3) && this.CurrentPosition == 0)
			{
				this.CurrentPosition = this._rewards.Count - 1;
			}
		}
		this.TotalRewardes = this._rewards.Count;
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x00045568 File Offset: 0x00043768
	public void OnCloseUI(DailyRewardUI.REWARDS_CLOSE_ACTION action)
	{
		Hub.Instance.LoginRewardsManager.ClaimPrizes();
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x0004557C File Offset: 0x0004377C
	public List<DailyRewardManager.LoginReward> GetRewards()
	{
		this.SetupRewardData();
		return this._rewards;
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x0004558C File Offset: 0x0004378C
	public int GetNextRewardDay()
	{
		DailyRewardManager.LoginReward loginReward = null;
		foreach (DailyRewardManager.LoginReward loginReward2 in this._rewards)
		{
			if (loginReward2.Day > this.LoginCount - this.LoginOffset)
			{
				loginReward = loginReward2;
				break;
			}
		}
		if (loginReward != null)
		{
			return loginReward.Day - (this.LoginCount - this.LoginOffset);
		}
		return 0;
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x00045628 File Offset: 0x00043828
	private void Awake()
	{
		DailyRewardManager.Instance = this;
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x00045630 File Offset: 0x00043830
	private void Update()
	{
		if (Hub.Instance.LoginRewardsManager.HasDisconnected && Hub.Instance.LoginRewardsManager.State == SubSystemState.Connected)
		{
			Hub.Instance.LoginRewardsManager.HasDisconnected = false;
			Hub.Instance.LoginRewardsManager.Async("sync", null);
			this.SetupRewardData();
		}
	}

	// Token: 0x04000AE4 RID: 2788
	private List<DailyRewardManager.LoginReward> _rewards = new List<DailyRewardManager.LoginReward>();

	// Token: 0x04000AE5 RID: 2789
	private List<string> _userIdsSeenRewards = new List<string>();

	// Token: 0x020001CD RID: 461
	public class LoginReward
	{
		// Token: 0x06000B5B RID: 2907 RVA: 0x00045694 File Offset: 0x00043894
		public LoginReward(RedeemerItem item, int day, DailyRewardManager.RewardState state)
		{
			this.RewardItem = item;
			this.Day = day;
			this.State = state;
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x000456BC File Offset: 0x000438BC
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x000456C4 File Offset: 0x000438C4
		public RedeemerItem RewardItem { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x000456D0 File Offset: 0x000438D0
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x000456D8 File Offset: 0x000438D8
		public int Day { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x000456E4 File Offset: 0x000438E4
		// (set) Token: 0x06000B61 RID: 2913 RVA: 0x000456EC File Offset: 0x000438EC
		public DailyRewardManager.RewardState State { get; private set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000456F8 File Offset: 0x000438F8
		public string RewardTextureName
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetTextureName(this.RewardItem);
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0004571C File Offset: 0x0004391C
		public string RewardName
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetLabel(this.RewardItem);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00045740 File Offset: 0x00043940
		public string RewardDescription
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetDescription(this.RewardItem);
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00045764 File Offset: 0x00043964
		public Color RewardQuantityColour
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetQuantityTextColour(this.RewardItem);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00045788 File Offset: 0x00043988
		public Color RewardBackgroundColour
		{
			get
			{
				return Hub.Instance.RedeemerManager.GetBackgroundColour(this.RewardItem);
			}
		}
	}

	// Token: 0x020001CE RID: 462
	public enum RewardState
	{
		// Token: 0x04000AF2 RID: 2802
		COLLECTED,
		// Token: 0x04000AF3 RID: 2803
		COLLECTABLE,
		// Token: 0x04000AF4 RID: 2804
		LOCKED,
		// Token: 0x04000AF5 RID: 2805
		NEXT
	}
}
