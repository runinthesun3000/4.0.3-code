using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200022D RID: 557
public class CurrencyManager : MonoBehaviour
{
	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00057804 File Offset: 0x00055A04
	// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x0005780C File Offset: 0x00055A0C
	public static CurrencyManager Instance { get; private set; }

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00057814 File Offset: 0x00055A14
	private void Awake()
	{
		CurrencyManager.Instance = this;
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x0005781C File Offset: 0x00055A1C
	public int SoftCurrency
	{
		get
		{
			return Hub.Instance.InventoryManager.GetCount("sc");
		}
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00057834 File Offset: 0x00055A34
	public Coroutine CreditSoftCurrency(int quantity)
	{
		return this.Credit("sc", quantity);
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00057844 File Offset: 0x00055A44
	public Coroutine Credit(string type, int quantity)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/currency/credit");
		request.AddData("q", quantity);
		request.AddData("t", type);
		request.AddData("nonce", Nonce.Generate());
		return instance.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
			}
			else
			{
				global::EB.Debug.LogError(res.localizedError, new object[0]);
			}
		});
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x000578C0 File Offset: 0x00055AC0
	public Coroutine DebitSoftCurrency(int quantity, int xp, string reason, global::EB.Action<bool> callback)
	{
		return this.Debit("sc", quantity, xp, reason, callback);
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x000578D4 File Offset: 0x00055AD4
	public Coroutine Debit(string type, int quantity, int xp, string reason, global::EB.Action<bool> callback)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/currency/debit");
		request.AddData("q", quantity);
		request.AddData("t", type);
		request.AddData("nonce", Nonce.Generate());
		request.AddData("xp", xp);
		request.AddData("d", reason);
		return instance.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
				Hashtable hashtable = res.hashtable;
				if (hashtable != null)
				{
					int num = Dot.Integer("oldXp", hashtable, 0);
					int num2 = Dot.Integer("newXp", hashtable, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
			}
			else
			{
				global::EB.Debug.LogError(res.localizedError, new object[0]);
			}
			callback(res.sucessful);
		});
	}
}
