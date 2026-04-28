using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200016B RID: 363
	public class LoginRewardsManager : SubSystem, Updatable
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00030860 File Offset: 0x0002EA60
		public LoginRewardsStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00030868 File Offset: 0x0002EA68
		public List<LoginRewardsTile> Tiles
		{
			get
			{
				List<LoginRewardsTile> list;
				if (this._status != null && this._status.Board != null)
				{
					list = this._status.Board.Tiles;
				}
				else
				{
					list = new List<LoginRewardsTile>();
				}
				return list;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000308B0 File Offset: 0x0002EAB0
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x000308B8 File Offset: 0x0002EAB8
		public bool HasDisconnected { get; set; }

		// Token: 0x06000A89 RID: 2697 RVA: 0x000308C4 File Offset: 0x0002EAC4
		public List<LoginRewardsTile> GetTilesForRow(int row)
		{
			List<LoginRewardsTile> list = new List<LoginRewardsTile>();
			if (this._status != null && this._status.Board != null)
			{
				foreach (LoginRewardsTile loginRewardsTile in this._status.Board.Tiles)
				{
					if (loginRewardsTile.X == row)
					{
						list.Add(loginRewardsTile);
					}
				}
			}
			list.Sort((LoginRewardsTile lhs, LoginRewardsTile rhs) => lhs.Y - rhs.Y);
			return list;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00030988 File Offset: 0x0002EB88
		public bool IsTileClaimed(int x, int y, out bool isNewlyClaimed)
		{
			bool flag = false;
			isNewlyClaimed = false;
			if (this._status != null)
			{
				foreach (LoginRewardsTileClaim loginRewardsTileClaim in this._status.Claimed)
				{
					if (loginRewardsTileClaim.X == x && loginRewardsTileClaim.Y == y)
					{
						flag = true;
						foreach (LoginRewardsTileClaim loginRewardsTileClaim2 in this._status.NewlyClaimed)
						{
							if (loginRewardsTileClaim2.X == x && loginRewardsTileClaim2.Y == y)
							{
								isNewlyClaimed = true;
								break;
							}
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00030A94 File Offset: 0x0002EC94
		public void ClaimPrizes()
		{
			if (this._status != null)
			{
				this._status.NewlyClaimed.Clear();
				this._status.SetChasePrizeClaimed();
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00030AC8 File Offset: 0x0002ECC8
		public void PickReward(int x, int y, Action<string, LoginRewardsTileClaim> onComplete)
		{
			this._api.ClaimReward(x, y, delegate(string error, Hashtable data)
			{
				if (data != null)
				{
					LoginRewardsTileClaim loginRewardsTileClaim = new LoginRewardsTileClaim(Dot.Object("tile", data, null));
					onComplete(null, loginRewardsTileClaim);
				}
				else
				{
					Debug.LogError("Server responded with error to LoginRewards ClaimReward: '{0}'", new object[] { error });
					onComplete(error, null);
				}
			});
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00030AFC File Offset: 0x0002ECFC
		private void OnFetch(string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				this._status = new LoginRewardsStatus(data);
			}
			else
			{
				Debug.LogError("Error Fetching Login Rewards: {0}", new object[] { err });
			}
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00030B3C File Offset: 0x0002ED3C
		public override void Initialize(Config config)
		{
			this._api = new LoginRewardsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00030B54 File Offset: 0x0002ED54
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00030B58 File Offset: 0x0002ED58
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("loginrewards", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00030B98 File Offset: 0x0002ED98
		public void Update()
		{
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00030B9C File Offset: 0x0002ED9C
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout)
			{
				this.HasDisconnected = true;
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00030BAC File Offset: 0x0002EDAC
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginRewardsManager.<>f__switch$map7 == null)
				{
					LoginRewardsManager.<>f__switch$map7 = new Dictionary<string, int>(2)
					{
						{ "admin-update", 0 },
						{ "sync", 1 }
					};
				}
				int num;
				if (LoginRewardsManager.<>f__switch$map7.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this._api.FetchLoginRewardsStatus(new Action<string, Hashtable>(this.OnFetch));
						}
					}
					else
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable == null)
						{
							hashtable = JSON.Parse(payload as string) as Hashtable;
						}
						if (hashtable != null)
						{
							this.OnFetch(null, hashtable);
						}
					}
				}
			}
		}

		// Token: 0x0400063D RID: 1597
		private LoginRewardsAPI _api;

		// Token: 0x0400063E RID: 1598
		private LoginRewardsStatus _status = new LoginRewardsStatus(null);
	}
}
