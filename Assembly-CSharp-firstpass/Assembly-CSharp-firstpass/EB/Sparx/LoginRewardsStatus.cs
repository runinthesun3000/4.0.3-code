using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200016A RID: 362
	public class LoginRewardsStatus
	{
		// Token: 0x06000A6C RID: 2668 RVA: 0x00030470 File Offset: 0x0002E670
		public LoginRewardsStatus(Hashtable data = null)
		{
			this.ChasePrizes = new List<RedeemerItem>();
			this.NewlyClaimed = new List<LoginRewardsTileClaim>();
			this.Claimed = new List<LoginRewardsTileClaim>();
			this.IsNew = false;
			this.IsEnabled = false;
			this.IsChasePrizeNewlyClaimed = false;
			this.IsChasePrizeClaimed = false;
			if (data != null)
			{
				this.IsEnabled = true;
				Hashtable hashtable = Dot.Object("login", data, null);
				this.Current = new LoginRewardsState(hashtable);
				this.Old = new LoginRewardsState(Dot.Object("old", data, null));
				this.Offset = new LoginRewardsState(Dot.Object("offset", data, null));
				this.Board = new LoginRewardsBoard(Dot.Object("source", data, null));
				this.IsNew = Dot.Bool("isnew", data, false);
				this.IsChasePrizeNewlyClaimed = Dot.Bool("chasenewlyclaimed", data, false);
				this.IsChasePrizeClaimed = Dot.Bool("chaseclaimed", data, false);
				ArrayList arrayList = Dot.Array("newlyclaimed", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable2 = obj as Hashtable;
						if (hashtable2 != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim = new LoginRewardsTileClaim(hashtable2);
							if (loginRewardsTileClaim.IsValid(this.Board))
							{
								this.NewlyClaimed.Add(loginRewardsTileClaim);
							}
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("claimed", data, null);
				if (arrayList2 != null)
				{
					foreach (object obj2 in arrayList2)
					{
						Hashtable hashtable3 = obj2 as Hashtable;
						if (hashtable3 != null)
						{
							LoginRewardsTileClaim loginRewardsTileClaim2 = new LoginRewardsTileClaim(hashtable3);
							if (loginRewardsTileClaim2.IsValid(this.Board))
							{
								this.Claimed.Add(loginRewardsTileClaim2);
							}
						}
					}
				}
				ArrayList arrayList3 = Dot.Array("chase", data, null);
				if (arrayList3 != null)
				{
					foreach (object obj3 in arrayList3)
					{
						Hashtable hashtable4 = obj3 as Hashtable;
						if (hashtable4 != null)
						{
							this.ChasePrizes.Add(new RedeemerItem(hashtable4));
						}
					}
				}
			}
			else
			{
				this.Current = new LoginRewardsState(null);
				this.Old = new LoginRewardsState(null);
				this.Offset = new LoginRewardsState(null);
				this.Board = new LoginRewardsBoard(null);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00030764 File Offset: 0x0002E964
		public void SetChasePrizeClaimed()
		{
			this.IsChasePrizeNewlyClaimed = false;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00030770 File Offset: 0x0002E970
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00030778 File Offset: 0x0002E978
		public LoginRewardsState Current { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00030784 File Offset: 0x0002E984
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0003078C File Offset: 0x0002E98C
		public LoginRewardsState Old { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00030798 File Offset: 0x0002E998
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x000307A0 File Offset: 0x0002E9A0
		public LoginRewardsState Offset { get; private set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x000307AC File Offset: 0x0002E9AC
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x000307B4 File Offset: 0x0002E9B4
		public List<RedeemerItem> ChasePrizes { get; private set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x000307C0 File Offset: 0x0002E9C0
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x000307C8 File Offset: 0x0002E9C8
		public bool IsChasePrizeNewlyClaimed { get; private set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x000307D4 File Offset: 0x0002E9D4
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x000307DC File Offset: 0x0002E9DC
		public bool IsChasePrizeClaimed { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x000307E8 File Offset: 0x0002E9E8
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x000307F0 File Offset: 0x0002E9F0
		public List<LoginRewardsTileClaim> NewlyClaimed { get; private set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x000307FC File Offset: 0x0002E9FC
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x00030804 File Offset: 0x0002EA04
		public List<LoginRewardsTileClaim> Claimed { get; private set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00030810 File Offset: 0x0002EA10
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x00030818 File Offset: 0x0002EA18
		public LoginRewardsBoard Board { get; private set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00030824 File Offset: 0x0002EA24
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x0003082C File Offset: 0x0002EA2C
		public bool IsNew { get; private set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00030838 File Offset: 0x0002EA38
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x00030840 File Offset: 0x0002EA40
		public bool IsEnabled { get; private set; }
	}
}
