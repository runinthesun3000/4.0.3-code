using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000233 RID: 563
public class WalletListener : MonoBehaviour, global::EB.Sparx.WalletListener
{
	// Token: 0x06000EED RID: 3821 RVA: 0x0005886C File Offset: 0x00056A6C
	public WalletListener()
	{
		global::WalletListener.Instance = this;
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06000EEE RID: 3822 RVA: 0x0005889C File Offset: 0x00056A9C
	// (set) Token: 0x06000EEF RID: 3823 RVA: 0x000588A4 File Offset: 0x00056AA4
	public static global::WalletListener Instance { get; set; }

	// Token: 0x06000EF0 RID: 3824 RVA: 0x000588AC File Offset: 0x00056AAC
	public void RegisterListener(FastWalletListener listener)
	{
		this.UnregisterListener(listener);
		this._listeners.Add(listener);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x000588C4 File Offset: 0x00056AC4
	public void UnregisterListener(FastWalletListener listener)
	{
		this._listeners.Remove(listener);
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x000588D4 File Offset: 0x00056AD4
	public void Debit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		value = Mathf.Max(0, value);
		if (value == 0)
		{
			cb(true);
			return;
		}
		Coroutines.Run(this.DoDebit(value, reason, xpAward, cb));
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0005890C File Offset: 0x00056B0C
	private IEnumerator DoDebit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		int id = Hub.Instance.WalletManager.Debit(value, reason);
		bool result = false;
		bool done = false;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		this._callbacks[id] = delegate(bool r)
		{
			result = r;
			done = true;
			if (r)
			{
				Profile.Instance.HardCurrencySpent(value, reason, xpAward);
			}
		};
		while (!done || global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		cb(result);
		yield break;
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x00058964 File Offset: 0x00056B64
	public void OnBalanceUpdated(int balance)
	{
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00058968 File Offset: 0x00056B68
	public void OnCreditSuceeded(int id)
	{
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0005896C File Offset: 0x00056B6C
	public void OnDebitFailed(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(false);
		}
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x000589A0 File Offset: 0x00056BA0
	public void OnDebitSuceeded(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(true);
		}
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x000589D4 File Offset: 0x00056BD4
	public void OnOffersFetched()
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOffersFetched();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOffersFetched", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x00058A5C File Offset: 0x00056C5C
	public void OnOfferPurchaseFailed(string error)
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseFailed(error);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseFailed", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x00058AE4 File Offset: 0x00056CE4
	public void OnOfferPurchaseSuceeded(Item item)
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseSucceeded(item);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseSucceeded", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x00058B6C File Offset: 0x00056D6C
	public void OnOfferPurchaseCanceled()
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseCanceled();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseCanceled", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x04000DDC RID: 3548
	public const float minTime = 0.6f;

	// Token: 0x04000DDD RID: 3549
	public List<FastWalletListener> _listeners = new List<FastWalletListener>();

	// Token: 0x04000DDE RID: 3550
	private Dictionary<int, global::EB.Action<bool>> _callbacks = new Dictionary<int, global::EB.Action<bool>>();
}
