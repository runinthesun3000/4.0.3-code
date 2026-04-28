using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020001E8 RID: 488
public class FlashSaleAPI
{
	// Token: 0x06000C16 RID: 3094 RVA: 0x00048F94 File Offset: 0x00047194
	public FlashSaleAPI(EndPoint api)
	{
		this._api = api;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x00048FAC File Offset: 0x000471AC
	public void Expire(string saleId, global::EB.Action<string, Hashtable> cb)
	{
		Request request = this._api.Post("/flashsale/expire");
		request.AddData("api", this.FlashSaleAPIVersion);
		request.AddData("id", saleId);
		this._api.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				cb(null, result.hashtable);
			}
			else
			{
				cb(result.localizedError, null);
			}
		});
	}

	// Token: 0x04000B65 RID: 2917
	private readonly int FlashSaleAPIVersion = 1;

	// Token: 0x04000B66 RID: 2918
	private EndPoint _api;
}
