using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000127 RID: 295
	public class LoginRewardsAPI
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x000290F8 File Offset: 0x000272F8
		public LoginRewardsAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00029110 File Offset: 0x00027310
		public void ClaimReward(int x, int y, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/claim");
			request.AddData("api", this.LoginRewardsAPIVersion);
			request.AddData("x", this.LoginRewardsAPIVersion);
			request.AddData("y", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00029198 File Offset: 0x00027398
		public void FetchLoginRewardsStatus(Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/loginrewards/fetch");
			request.AddData("api", this.LoginRewardsAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("ExecuteLoginRewardStep Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04000529 RID: 1321
		private readonly int LoginRewardsAPIVersion = 1;

		// Token: 0x0400052A RID: 1322
		private EndPoint _api;
	}
}
