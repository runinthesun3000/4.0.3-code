using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000183 RID: 387
	public class SodaManager : SubSystem
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00032D14 File Offset: 0x00030F14
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x00032D1C File Offset: 0x00030F1C
		public bool ShouldShowBomb { get; private set; }

		// Token: 0x06000B7C RID: 2940 RVA: 0x00032D28 File Offset: 0x00030F28
		public override void Initialize(Config config)
		{
			this._api = new SodaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00032D40 File Offset: 0x00030F40
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("wske", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				if (this._plugin == null)
				{
					this._plugin = new GameObject("wske_sdk", new Type[] { typeof(KabamSODAPlugin) }).GetComponent<KabamSODAPlugin>();
					global::UnityEngine.Object.DontDestroyOnLoad(this._plugin.gameObject);
					this._plugin.WskeUrl = Dot.String("wskeUrl", hashtable, string.Empty);
					this._plugin.ClientId = Dot.String("clientId", hashtable, string.Empty);
					this._plugin.MobileKey = Dot.String("mobileKey", hashtable, string.Empty);
					this._plugin.Parser = new SodaManager.JSONParserImpl();
					this._plugin.OnCertificateExpired = new Action(this.OnCertificateExpired);
					this._plugin.OnRewardRedeemed = new Action<KabamSODAPlugin.Reward>(this.OnRewardRedeemed);
					this._plugin.OnVisibilityChanged = new Action<bool>(this.OnVisibilityChanged);
					this._plugin.Initialize();
				}
				this._playerId = Dot.String("playerId", hashtable, string.Empty);
				string text = Dot.String("playerCertificate", hashtable, string.Empty);
				this._plugin.SODALogin(this._playerId, text, null, null);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00032EAC File Offset: 0x000310AC
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00032EB0 File Offset: 0x000310B0
		public void ShowUI()
		{
			this._plugin.SODAStartGUI();
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00032EC0 File Offset: 0x000310C0
		private void OnRewardRedeemed(KabamSODAPlugin.Reward reward)
		{
			KabamSODAPlugin.Receipt receiptInfo = reward.ReceiptInfo;
			Debug.Log("WSKE Reward Redeem. Player {0} redeemed {1} for {2} loyalty points at {3} with transaction {4}", new object[] { receiptInfo.PlayerId, receiptInfo.ProductId, receiptInfo.Price, receiptInfo.PurchaseTime, receiptInfo.TransactionId });
			this._api.RedeemLoyaltyReward(reward, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("WSKE Reward Redeem Failed. Error:{0}", new object[] { err });
				}
				else
				{
					SodaManager.RedeemReport redeemReport = new SodaManager.RedeemReport(data);
					if (redeemReport.Success)
					{
						if (this._plugin != null)
						{
							this._plugin.SODAFulfillReward(redeemReport.TransactionID);
						}
					}
					else
					{
						Debug.LogError("WSKE Not reporting an error, but wasn't successful.", new object[0]);
					}
				}
			});
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00032F34 File Offset: 0x00031134
		private void OnVisibilityChanged(bool showBomb)
		{
			this.ShouldShowBomb = showBomb;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00032F40 File Offset: 0x00031140
		private void OnCertificateExpired()
		{
			this._api.GenerateCertificate(delegate(string err, string certificate)
			{
				if (!string.IsNullOrEmpty(certificate) && this._plugin != null)
				{
					this._plugin.SODALogin(this._playerId, certificate, null, null);
				}
			});
		}

		// Token: 0x04000699 RID: 1689
		private SodaAPI _api;

		// Token: 0x0400069A RID: 1690
		private KabamSODAPlugin _plugin;

		// Token: 0x0400069B RID: 1691
		private string _playerId = string.Empty;

		// Token: 0x02000184 RID: 388
		public class RedeemReport
		{
			// Token: 0x06000B85 RID: 2949 RVA: 0x00033018 File Offset: 0x00031218
			public RedeemReport(Hashtable data = null)
			{
				this.TransactionID = string.Empty;
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (data != null)
				{
					this.TransactionID = Dot.String("transactionId", data, string.Empty);
					ArrayList arrayList = Dot.Array("rewards", data, new ArrayList());
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
			}

			// Token: 0x06000B86 RID: 2950 RVA: 0x000330F8 File Offset: 0x000312F8
			public override string ToString()
			{
				return string.Format("TransactionID:{0} Rewards:{1}", this.TransactionID, this.Rewards.Length);
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00033118 File Offset: 0x00031318
			public bool Success
			{
				get
				{
					return !string.IsNullOrEmpty(this.TransactionID);
				}
			}

			// Token: 0x0400069D RID: 1693
			public readonly string TransactionID;

			// Token: 0x0400069E RID: 1694
			public readonly RedeemerItem[] Rewards;
		}

		// Token: 0x02000185 RID: 389
		private class JSONParserImpl : KabamSODAPlugin.JSONParser
		{
			// Token: 0x06000B89 RID: 2953 RVA: 0x00033130 File Offset: 0x00031330
			public object Parse(string str)
			{
				return JSON.Parse(str);
			}
		}
	}
}
