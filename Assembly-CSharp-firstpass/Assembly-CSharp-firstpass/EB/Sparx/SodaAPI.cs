using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200012B RID: 299
	public class SodaAPI
	{
		// Token: 0x06000844 RID: 2116 RVA: 0x000294F4 File Offset: 0x000276F4
		public SodaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0002950C File Offset: 0x0002770C
		public void GenerateCertificate(Action<string, string> cb)
		{
			Request request = this._api.Post("/wske/cert");
			request.AddData("api", this.SodaAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.str);
				}
				else
				{
					Debug.LogError("GenerateCertificate Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00029568 File Offset: 0x00027768
		public void RedeemLoyaltyReward(KabamSODAPlugin.Reward reward, Action<string, Hashtable> cb)
		{
			Request request = this._api.Post("/wske/redeem");
			request.AddData("api", this.SodaAPIVersion);
			request.AddData("signature", reward.Signature);
			request.AddData("receipt", reward.Receipt);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.LogError("RedeemLoyaltyReward Error: {0}", new object[] { result.localizedError });
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04000530 RID: 1328
		private readonly int SodaAPIVersion = 1;

		// Token: 0x04000531 RID: 1329
		private EndPoint _api;
	}
}
