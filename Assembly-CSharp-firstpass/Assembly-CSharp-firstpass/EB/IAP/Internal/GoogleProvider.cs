using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000C6 RID: 198
	public class GoogleProvider : MonoBehaviour, Provider
	{
		// Token: 0x06000627 RID: 1575 RVA: 0x0001F100 File Offset: 0x0001D300
		public static GoogleProvider Create(Config config)
		{
			GoogleProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_android");
			return gameObject.AddComponent<IAPGoogleProvider>();
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001F124 File Offset: 0x0001D324
		private void Awake()
		{
			this._class = new AndroidJavaClass("com.explodingbarrel.iap.MainActivity");
			this._class.CallStatic("Setup", new object[]
			{
				GoogleProvider._config.PublicKey,
				true
			});
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001F178 File Offset: 0x0001D378
		public void PurchaseItem(Item item)
		{
			this.Wait(delegate
			{
				string text = "inapp";
				if (item.type == ItemType.Subscription)
				{
					text = "subs";
				}
				Debug.Log("PurchaseItem: " + item.productId, new object[0]);
				this._inFlight = true;
				this._class.CallStatic("PurchaseItem", new object[] { item.productId, text, item.developerPayload });
			});
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001F1AC File Offset: 0x0001D3AC
		public void Enumerate(List<Item> items)
		{
			this.Wait(delegate
			{
				this._items = items;
				List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
				string text = ArrayUtils.Join(list, ',');
				this._inFlight = true;
				this._class.CallStatic("Enumerate", new object[] { text });
			});
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F1E0 File Offset: 0x0001D3E0
		private void Wait(Action callback)
		{
			Coroutines.Run(this.DoWait(callback));
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001F1F0 File Offset: 0x0001D3F0
		private IEnumerator DoWait(Action callback)
		{
			while (this._inFlight)
			{
				yield return 1;
			}
			callback();
			yield break;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F21C File Offset: 0x0001D41C
		private void OnIAPUnsupported()
		{
			Debug.Log("OnIAPUnsupported", new object[0]);
			this._inFlight = false;
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
		private void OnIAPSuppored(string skuDetails)
		{
			Debug.Log("OnIAPSuppored: " + skuDetails, new object[0]);
			this._inFlight = false;
			if (this._items != null && !string.IsNullOrEmpty(skuDetails))
			{
				ArrayList arrayList = JSON.Parse(skuDetails) as ArrayList;
				foreach (Item item in this._items)
				{
					item.valid = false;
					foreach (object obj in arrayList)
					{
						if (Dot.String("productId", obj, string.Empty) == item.productId)
						{
							item.valid = true;
							item.localizedCost = Dot.String("price", obj, string.Empty);
							item.localizedTitle = Dot.String("title", obj, string.Empty);
							item.localizedDesc = Dot.String("description", obj, string.Empty);
							item.currencyCode = Dot.String("price_currency_code", obj, string.Empty);
							item.cents = Dot.Integer("cents", obj, (int)(item.cost * 100f));
							break;
						}
					}
				}
				if (GoogleProvider._config.OnEnumerate != null)
				{
					GoogleProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F480 File Offset: 0x0001D680
		private void OnIAPComplete(string details)
		{
			Debug.Log("OnIAPComplete: " + details, new object[0]);
			this._inFlight = false;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001F4A0 File Offset: 0x0001D6A0
		public void Complete(Transaction transaction)
		{
			this.Wait(delegate
			{
				this._inFlight = true;
				this._class.CallStatic("CompletePurchase", new object[] { transaction.payload, transaction.signature });
			});
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001F4D4 File Offset: 0x0001D6D4
		private void OnItemPurchaseCanceled(string ignore)
		{
			Debug.Log("OnItemPurchaseCanceled:", new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseCanceled != null)
			{
				GoogleProvider._config.OnPurchaseCanceled();
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001F50C File Offset: 0x0001D70C
		private void OnItemPurchaseFailed(string error)
		{
			Debug.Log("OnItemPurchaseFailed: " + error, new object[0]);
			this._inFlight = false;
			if (GoogleProvider._config.OnPurchaseFailed != null)
			{
				GoogleProvider._config.OnPurchaseFailed(error);
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001F558 File Offset: 0x0001D758
		private void OnItemPurchased(string jsonParts)
		{
			Debug.Log("OnItemPurchased: " + jsonParts, new object[0]);
			this._inFlight = false;
			string[] array = jsonParts.Split(new char[] { '|' });
			string text = array[0];
			string text2 = array[1];
			object obj = JSON.Parse(text);
			Transaction transaction = new Transaction();
			transaction.transactionId = Dot.String("orderId", obj, string.Empty);
			transaction.signature = text2;
			transaction.payload = text;
			transaction.productId = Dot.String("productId", obj, string.Empty);
			if (GoogleProvider._config.Verify != null)
			{
				GoogleProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001F618 File Offset: 0x0001D818
		public string Name
		{
			get
			{
				return "googleapp";
			}
		}

		// Token: 0x040003AC RID: 940
		private static Config _config;

		// Token: 0x040003AD RID: 941
		private AndroidJavaClass _class;

		// Token: 0x040003AE RID: 942
		private List<Item> _items;

		// Token: 0x040003AF RID: 943
		private bool _inFlight;
	}
}
