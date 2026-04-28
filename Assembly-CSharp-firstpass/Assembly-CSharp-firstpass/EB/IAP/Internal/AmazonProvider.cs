using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020000C3 RID: 195
	public class AmazonProvider : MonoBehaviour, Provider
	{
		// Token: 0x0600060C RID: 1548 RVA: 0x0001E750 File Offset: 0x0001C950
		public static AmazonProvider Create(Config config)
		{
			AmazonProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_kindle");
			gameObject.AddComponent<AmazonIAPManager>();
			return gameObject.AddComponent<IAPAmazonProvider>();
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001E77C File Offset: 0x0001C97C
		private void Awake()
		{
			Debug.Log("AmazonProvider.Awake : DontDestroyOnLoad", new object[0]);
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001E794 File Offset: 0x0001C994
		private IEnumerator RetryPendingPurchases()
		{
			Debug.Log("Retrying Amazon pending PURCHASES", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount)
			{
				if (AmazonProvider._config.ReceiptPersistance == null)
				{
					Debug.Log("NO RECEIPT PERSISTANCE", new object[0]);
					break;
				}
				Hashtable pendingPurchases = AmazonProvider._config.ReceiptPersistance.GetPendingPurchaseReceipts();
				if (pendingPurchases.Count <= 0)
				{
					Debug.Log("No Pending Purchases! Done!", new object[0]);
					break;
				}
				Hashtable pendingPurchasesCopy = new Hashtable(pendingPurchases);
				IDictionaryEnumerator iter = pendingPurchasesCopy.GetEnumerator();
				while (iter.MoveNext())
				{
					string receiptString = (string)iter.Key;
					string sku = (string)iter.Value;
					Debug.Log("Retrying Amazon pending purchase token " + receiptString + " - " + sku, new object[0]);
					Hashtable ht = new Hashtable();
					ht["token"] = receiptString;
					ht["sku"] = sku;
					ht["type"] = "CONSUMABLE";
					AmazonReceipt amazonReceipt = new AmazonReceipt(ht);
					this.purchaseSuccessfulEvent(amazonReceipt);
				}
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			Debug.Log("Retrying Amazon pending PURCHASES DONE", new object[0]);
			yield break;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001E7B0 File Offset: 0x0001C9B0
		private IEnumerator RequestAmazonUserId()
		{
			Debug.Log("Getting Amazon User ID", new object[0]);
			int retryCount = 0;
			float waitSeconds = 1f;
			while (retryCount < this.kMaxRetryCount && string.IsNullOrEmpty(this._userId))
			{
				AmazonIAP.initiateGetUserIdRequest();
				yield return new WaitForSeconds(waitSeconds);
				waitSeconds *= 2f;
				retryCount++;
			}
			if (!string.IsNullOrEmpty(this._userId))
			{
				Coroutines.Run(this.RetryPendingPurchases());
			}
			Debug.Log("RequestAmazonUserId Finished - Result: {0}", new object[] { (!string.IsNullOrEmpty(this._userId)) ? this._userId : "failed." });
			yield break;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0001E7CC File Offset: 0x0001C9CC
		public void PurchaseItem(Item item)
		{
			AmazonIAP.initiatePurchaseRequest(item.productId);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001E7DC File Offset: 0x0001C9DC
		public void Enumerate(List<Item> items)
		{
			this._items = items;
			List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
			string[] array = list.ToArray();
			AmazonIAP.initiateItemDataRequest(array);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001E824 File Offset: 0x0001CA24
		public void Complete(Transaction transaction)
		{
			Debug.Log("AmazonProvider.Complete.", new object[0]);
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				AmazonProvider._config.ReceiptPersistance.RemovePendingPurchaseReceipt(transaction.transactionId);
				Debug.Log("+++++++++++++ REMOVAL SUCCESSFUL", new object[0]);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001E88C File Offset: 0x0001CA8C
		private void OnEnable()
		{
			Debug.Log("AmazonIAPOnEnable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent += this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent += this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent += this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent += this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent += this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent += this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent += this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent += this.onGetUserIdResponseEvent;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001E934 File Offset: 0x0001CB34
		private void OnDisable()
		{
			Debug.Log("AmazonIAPOnDisable", new object[0]);
			AmazonIAPManager.itemDataRequestFailedEvent -= this.itemDataRequestFailedEvent;
			AmazonIAPManager.itemDataRequestFinishedEvent -= this.itemDataRequestFinishedEvent;
			AmazonIAPManager.purchaseFailedEvent -= this.purchaseFailedEvent;
			AmazonIAPManager.purchaseSuccessfulEvent -= this.purchaseSuccessfulEvent;
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent -= this.purchaseUpdatesRequestFailedEvent;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent -= this.purchaseUpdatesRequestSuccessfulEvent;
			AmazonIAPManager.onSdkAvailableEvent -= this.onSdkAvailableEvent;
			AmazonIAPManager.onGetUserIdResponseEvent -= this.onGetUserIdResponseEvent;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001E9DC File Offset: 0x0001CBDC
		private void itemDataRequestFailedEvent()
		{
			Debug.Log("itemDataRequestFailedEvent", new object[0]);
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = false;
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		private void itemDataRequestFinishedEvent(List<string> unavailableSkus, List<AmazonItem> availableItems)
		{
			Debug.Log(string.Concat(new object[] { "itemDataRequestFinishedEvent. unavailable skus: ", unavailableSkus.Count, ", available items: ", availableItems.Count }), new object[0]);
			if (this._items != null && availableItems != null)
			{
				Debug.Log("AmazonItems:", new object[0]);
				foreach (AmazonItem amazonItem in availableItems)
				{
					Debug.Log(amazonItem.ToString(), new object[0]);
				}
				foreach (Item item in this._items)
				{
					item.valid = false;
					foreach (AmazonItem amazonItem2 in availableItems)
					{
						if (amazonItem2.sku == item.productId)
						{
							item.valid = true;
							item.localizedCost = amazonItem2.price;
							item.localizedTitle = amazonItem2.title;
							item.localizedDesc = amazonItem2.description;
							Debug.Log("parsing cents: {0}", new object[] { amazonItem2.price });
							float num = 0f;
							string price = amazonItem2.price;
							bool flag = float.TryParse(price, out num);
							if (flag)
							{
								item.cents = (int)(num * 100f);
								Debug.Log("cents: {0}", new object[] { item.cents });
								break;
							}
							item.cents = (int)item.cost * 100;
							Debug.Log("Cost {0}", new object[] { item.cost });
							Debug.Log("item currency code {0}", new object[] { item.currencyCode });
							break;
						}
					}
				}
				if (AmazonProvider._config.OnEnumerate != null)
				{
					AmazonProvider._config.OnEnumerate();
				}
				Coroutines.Run(this.RequestAmazonUserId());
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001ED14 File Offset: 0x0001CF14
		private void purchaseFailedEvent(string reason)
		{
			Debug.Log("purchaseFailedEvent: " + reason, new object[0]);
			if (AmazonProvider._config.OnPurchaseFailed != null)
			{
				if (reason == "Unknown Reason")
				{
					Debug.Log("purchaseFailedEvent: Unknown Reason -- assuming this means a closed window.", new object[0]);
					AmazonProvider._config.OnPurchaseCanceled();
				}
				else
				{
					Debug.LogError("Purchase failed: {0}", new object[] { reason });
					AmazonProvider._config.OnPurchaseFailed(reason);
				}
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		private void purchaseSuccessfulEvent(AmazonReceipt receipt)
		{
			Debug.Log("purchaseSuccessfulEvent: " + receipt, new object[0]);
			Transaction transaction = new Transaction();
			transaction.transactionId = receipt.token;
			transaction.signature = string.Empty;
			Hashtable hashtable = new Hashtable();
			hashtable["token"] = receipt.token;
			hashtable["sku"] = receipt.sku;
			hashtable["userId"] = this._userId;
			transaction.payload = JSON.Stringify(hashtable);
			transaction.productId = receipt.sku;
			if (AmazonProvider._config.ReceiptPersistance != null)
			{
				AmazonProvider._config.ReceiptPersistance.AddPendingPurchaseReceipt(receipt.token, receipt.sku);
			}
			else
			{
				Debug.Log("++++++++ NO RECEIPT PERSISTANCE!!", new object[0]);
			}
			if (AmazonProvider._config.Verify != null)
			{
				AmazonProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001EE9C File Offset: 0x0001D09C
		private void purchaseUpdatesRequestFailedEvent()
		{
			Debug.LogWarning("purchaseUpdatesRequestFailedEvent", new object[0]);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		private void purchaseUpdatesRequestSuccessfulEvent(List<string> revokedSkus, List<AmazonReceipt> receipts)
		{
			Debug.Log("purchaseUpdatesRequestSuccessfulEvent. revoked skus count: {0} - receipts count: {1}", new object[] { revokedSkus.Count, receipts.Count });
			foreach (AmazonReceipt amazonReceipt in receipts)
			{
				Debug.Log("Purchase Update Receipt: {0}", new object[] { amazonReceipt });
				this.purchaseSuccessfulEvent(amazonReceipt);
			}
			foreach (string text in revokedSkus)
			{
				Debug.LogError("Purchase Update Revoked SKU: {0}", new object[] { text });
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001EFB0 File Offset: 0x0001D1B0
		private void onSdkAvailableEvent(bool isTestMode)
		{
			Debug.Log("onSdkAvailableEvent. isTestMode: " + isTestMode, new object[0]);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001EFD0 File Offset: 0x0001D1D0
		private void onGetUserIdResponseEvent(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				Debug.Log("onGetUserIdResponseEvent: failed - re-requesting!", new object[0]);
			}
			else
			{
				Debug.Log("onGetUserIdResponseEvent: " + userId, new object[0]);
				this._userId = userId;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001F010 File Offset: 0x0001D210
		public string Name
		{
			get
			{
				return "amazonapp";
			}
		}

		// Token: 0x040003A5 RID: 933
		private static Config _config;

		// Token: 0x040003A6 RID: 934
		private AndroidJavaClass _class;

		// Token: 0x040003A7 RID: 935
		private List<Item> _items;

		// Token: 0x040003A8 RID: 936
		private string _userId;

		// Token: 0x040003A9 RID: 937
		private int kMaxRetryCount = 3;
	}
}
