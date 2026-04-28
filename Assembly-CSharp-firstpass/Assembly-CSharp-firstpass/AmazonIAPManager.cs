using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000004 RID: 4
public class AmazonIAPManager : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x0600000A RID: 10 RVA: 0x00002358 File Offset: 0x00000558
	// (remove) Token: 0x0600000B RID: 11 RVA: 0x00002370 File Offset: 0x00000570
	public static event global::System.Action itemDataRequestFailedEvent;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x0600000C RID: 12 RVA: 0x00002388 File Offset: 0x00000588
	// (remove) Token: 0x0600000D RID: 13 RVA: 0x000023A0 File Offset: 0x000005A0
	public static event global::System.Action<List<string>, List<AmazonItem>> itemDataRequestFinishedEvent;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x0600000E RID: 14 RVA: 0x000023B8 File Offset: 0x000005B8
	// (remove) Token: 0x0600000F RID: 15 RVA: 0x000023D0 File Offset: 0x000005D0
	public static event global::System.Action<string> purchaseFailedEvent;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000010 RID: 16 RVA: 0x000023E8 File Offset: 0x000005E8
	// (remove) Token: 0x06000011 RID: 17 RVA: 0x00002400 File Offset: 0x00000600
	public static event global::System.Action<AmazonReceipt> purchaseSuccessfulEvent;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000012 RID: 18 RVA: 0x00002418 File Offset: 0x00000618
	// (remove) Token: 0x06000013 RID: 19 RVA: 0x00002430 File Offset: 0x00000630
	public static event global::System.Action purchaseUpdatesRequestFailedEvent;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06000014 RID: 20 RVA: 0x00002448 File Offset: 0x00000648
	// (remove) Token: 0x06000015 RID: 21 RVA: 0x00002460 File Offset: 0x00000660
	public static event global::System.Action<List<string>, List<AmazonReceipt>> purchaseUpdatesRequestSuccessfulEvent;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06000016 RID: 22 RVA: 0x00002478 File Offset: 0x00000678
	// (remove) Token: 0x06000017 RID: 23 RVA: 0x00002490 File Offset: 0x00000690
	public static event global::System.Action<bool> onSdkAvailableEvent;

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06000018 RID: 24 RVA: 0x000024A8 File Offset: 0x000006A8
	// (remove) Token: 0x06000019 RID: 25 RVA: 0x000024C0 File Offset: 0x000006C0
	public static event global::System.Action<string> onGetUserIdResponseEvent;

	// Token: 0x0600001A RID: 26 RVA: 0x000024D8 File Offset: 0x000006D8
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		global::EB.Debug.Log("AmazonIAPManager.Awake called. " + base.gameObject.name, new object[0]);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002524 File Offset: 0x00000724
	public void itemDataRequestFailed(string empty)
	{
		if (AmazonIAPManager.itemDataRequestFailedEvent != null)
		{
			AmazonIAPManager.itemDataRequestFailedEvent();
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x0000253C File Offset: 0x0000073C
	public void itemDataRequestFinished(string json)
	{
		if (AmazonIAPManager.itemDataRequestFinishedEvent != null)
		{
			Hashtable hashtable = json.hashtableFromJson();
			ArrayList arrayList = hashtable["unavailableSkus"] as ArrayList;
			ArrayList arrayList2 = hashtable["availableSkus"] as ArrayList;
			AmazonIAPManager.itemDataRequestFinishedEvent(arrayList.ToList<string>(), AmazonItem.fromArrayList(arrayList2));
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002594 File Offset: 0x00000794
	public void purchaseFailed(string reason)
	{
		global::EB.Debug.Log("IAPManager.purchaseFailed", new object[0]);
		if (AmazonIAPManager.purchaseFailedEvent != null)
		{
			global::EB.Debug.Log("IAPManager.purchaseFailed2", new object[0]);
			AmazonIAPManager.purchaseFailedEvent(reason);
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x000025CC File Offset: 0x000007CC
	public void purchaseSuccessful(string json)
	{
		global::EB.Debug.Log("IAPManager.purchaseSuccessful", new object[0]);
		if (AmazonIAPManager.purchaseSuccessfulEvent != null)
		{
			global::EB.Debug.Log("IAPManager.purchaseSuccessful2", new object[0]);
			AmazonIAPManager.purchaseSuccessfulEvent(new AmazonReceipt(json.hashtableFromJson()));
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002618 File Offset: 0x00000818
	public void purchaseUpdatesRequestFailed(string empty)
	{
		global::EB.Debug.Log("IAPManager.purchaseUpdatesRequestFailed", new object[0]);
		if (AmazonIAPManager.purchaseUpdatesRequestFailedEvent != null)
		{
			global::EB.Debug.Log("IAPManager.purchaseUpdatesRequestFailed2", new object[0]);
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent();
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0000265C File Offset: 0x0000085C
	public void purchaseUpdatesRequestSuccessful(string json)
	{
		global::EB.Debug.Log("IAPManager.purchaseUpdatesRequestSuccessful", new object[0]);
		if (AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent != null)
		{
			Hashtable hashtable = json.hashtableFromJson();
			ArrayList arrayList = hashtable["revokedSkus"] as ArrayList;
			ArrayList arrayList2 = hashtable["receipts"] as ArrayList;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent(arrayList.ToList<string>(), AmazonReceipt.fromArrayList(arrayList2));
		}
	}

	// Token: 0x06000021 RID: 33 RVA: 0x000026C4 File Offset: 0x000008C4
	public void onSdkAvailable(string param)
	{
		if (AmazonIAPManager.onSdkAvailableEvent != null)
		{
			AmazonIAPManager.onSdkAvailableEvent(param == "1");
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x000026E8 File Offset: 0x000008E8
	public void onGetUserIdResponse(string param)
	{
		if (AmazonIAPManager.onGetUserIdResponseEvent != null)
		{
			AmazonIAPManager.onGetUserIdResponseEvent(param);
		}
	}
}
