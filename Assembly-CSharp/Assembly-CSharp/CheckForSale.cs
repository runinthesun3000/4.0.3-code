using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001AF RID: 431
public class CheckForSale : MonoBehaviour
{
	// Token: 0x06000A6D RID: 2669 RVA: 0x000410EC File Offset: 0x0003F2EC
	public static bool SaleOn()
	{
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		foreach (Item item in payouts)
		{
			if (Dot.Integer("visible", item.metadata, 0) != 0)
			{
				int num = Dot.Integer("salebonus", item.metadata, 0);
				if (num != 0)
				{
					return true;
				}
				int num2 = Dot.Integer("saleoff", item.metadata, 0);
				if (num2 != 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
