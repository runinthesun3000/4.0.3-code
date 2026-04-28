using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020001D2 RID: 466
public class KabamSODAPlugin : MonoBehaviour
{
	// Token: 0x17000212 RID: 530
	// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0003B5C8 File Offset: 0x000397C8
	private AndroidJavaObject PlayerActivity
	{
		get
		{
			if (KabamSODAPlugin._playerActivity == null)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				{
					KabamSODAPlugin._playerActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				}
			}
			return KabamSODAPlugin._playerActivity;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0003B634 File Offset: 0x00039834
	private AndroidJavaClass ApiClass
	{
		get
		{
			if (KabamSODAPlugin._apiClass == null)
			{
				KabamSODAPlugin._apiClass = new AndroidJavaClass("com.kabam.soda.unity.UnityKabamSession");
			}
			return KabamSODAPlugin._apiClass;
		}
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0003B668 File Offset: 0x00039868
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0003B678 File Offset: 0x00039878
	public void Initialize()
	{
		if (!string.IsNullOrEmpty(this.WskeUrl) && !string.IsNullOrEmpty(this.ClientId) && !string.IsNullOrEmpty(this.MobileKey) && this.Parser != null && !this._initialized)
		{
			string unityVersion = Application.unityVersion;
			try
			{
				this.ApiClass.CallStatic("config", new object[] { this.ClientId, this.MobileKey, this.WskeUrl, unityVersion });
				this.ApiClass.CallStatic("init", new object[2]);
				this.ApiClass.CallStatic("setReceiverObjectName", new object[] { base.gameObject.name });
				this._initialized = true;
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to initialize SODA: " + ex.ToString(), new object[0]);
			}
		}
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x0003B78C File Offset: 0x0003998C
	public void SODAStartGUI()
	{
		global::EB.Debug.Log("Calling KabamSODA GUI", new object[0]);
		if (this.PlayerActivity != null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.kabam.soda.SodaActivity"))
			{
				using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", new object[] { this.PlayerActivity, androidJavaClass }))
				{
					this.PlayerActivity.Call("startActivity", new object[] { androidJavaObject });
				}
			}
		}
	}

	// Token: 0x06000E45 RID: 3653 RVA: 0x0003B850 File Offset: 0x00039A50
	public void SODALogin(string playerId, string playerCertificate, string languageCode, string countryCode)
	{
		if (!this._initialized)
		{
			global::EB.Debug.Log("SODALogin not initialized", new object[0]);
			return;
		}
		global::EB.Debug.Log(string.Concat(new string[] { "Logging Player In To Kabam SODA.  Player Id: ", playerId, ", Player Certificate: ", playerCertificate, ", Locale: ", languageCode, "_", countryCode }), new object[0]);
		if (languageCode == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale"))
			{
				using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]))
				{
					languageCode = androidJavaObject.Call<string>("getLanguage", new object[0]);
					countryCode = androidJavaObject.Call<string>("getCountry", new object[0]);
					global::EB.Debug.Log("Got locale from Android: " + languageCode + "_" + countryCode, new object[0]);
				}
			}
		}
		if (this.ApiClass != null)
		{
			using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.util.Locale", new object[] { languageCode, countryCode }))
			{
				this.ApiClass.CallStatic("login", new object[] { playerId, playerCertificate, androidJavaObject2 });
			}
		}
	}

	// Token: 0x06000E46 RID: 3654 RVA: 0x0003B9F0 File Offset: 0x00039BF0
	private void SODAOnReward(string message)
	{
		global::EB.Debug.Log("Kabam SODA Reward Redeemed: " + message, new object[0]);
		KabamSODAPlugin.Reward reward = null;
		try
		{
			reward = new KabamSODAPlugin.Reward(message, this.Parser);
		}
		catch (Exception ex)
		{
			global::EB.Debug.Log(string.Format("Failed to parse reward:\n{0}", ex.ToString()), new object[0]);
		}
		if (reward != null && this.OnRewardRedeemed != null)
		{
			this.OnRewardRedeemed(reward);
		}
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x0003BA84 File Offset: 0x00039C84
	private void SODAOnVisibilityChange(string message)
	{
		global::EB.Debug.Log("Kabam SODA Visibility Changed: " + message, new object[0]);
		bool flag = false;
		try
		{
			IDictionary dictionary = this.Parser.Parse(message) as IDictionary;
			bool.TryParse(dictionary["visible"].ToString(), out flag);
		}
		catch
		{
		}
		if (this.OnVisibilityChanged != null)
		{
			this.OnVisibilityChanged(flag);
		}
	}

	// Token: 0x06000E48 RID: 3656 RVA: 0x0003BB14 File Offset: 0x00039D14
	private void SODAOnCertificateExpired(string message)
	{
		global::EB.Debug.Log("Kabam SODA Player Certificate Expired: " + message, new object[0]);
		if (this.OnCertificateExpired != null)
		{
			this.OnCertificateExpired();
		}
	}

	// Token: 0x06000E49 RID: 3657 RVA: 0x0003BB50 File Offset: 0x00039D50
	public void SODAFulfillReward(string transactionId)
	{
		if (this.ApiClass != null)
		{
			this.ApiClass.CallStatic("fulfillReward", new object[] { transactionId });
		}
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x0003BB84 File Offset: 0x00039D84
	public void SODASetRewardPayload(string payload)
	{
		if (this.ApiClass != null)
		{
			this.ApiClass.CallStatic("setRewardPayload", new object[] { payload });
		}
	}

	// Token: 0x040007C6 RID: 1990
	private static volatile AndroidJavaObject _playerActivity;

	// Token: 0x040007C7 RID: 1991
	private static volatile AndroidJavaClass _apiClass;

	// Token: 0x040007C8 RID: 1992
	public string WskeUrl = "https://api.wske.kabam.com";

	// Token: 0x040007C9 RID: 1993
	public string ClientId = string.Empty;

	// Token: 0x040007CA RID: 1994
	public string MobileKey = string.Empty;

	// Token: 0x040007CB RID: 1995
	public KabamSODAPlugin.JSONParser Parser;

	// Token: 0x040007CC RID: 1996
	public global::System.Action<bool> OnVisibilityChanged;

	// Token: 0x040007CD RID: 1997
	public global::System.Action<KabamSODAPlugin.Reward> OnRewardRedeemed;

	// Token: 0x040007CE RID: 1998
	public global::System.Action OnCertificateExpired;

	// Token: 0x040007CF RID: 1999
	private bool _initialized;

	// Token: 0x020001D3 RID: 467
	public interface JSONParser
	{
		// Token: 0x06000E4B RID: 3659
		object Parse(string str);
	}

	// Token: 0x020001D4 RID: 468
	public class Reward
	{
		// Token: 0x06000E4C RID: 3660 RVA: 0x0003BBB8 File Offset: 0x00039DB8
		public Reward(string json, KabamSODAPlugin.JSONParser parser)
		{
			IDictionary dictionary = parser.Parse(json) as IDictionary;
			this.Signature = dictionary["signature"].ToString();
			this.Receipt = dictionary["receipt"].ToString();
			this.ReceiptInfo = new KabamSODAPlugin.Receipt(this.Receipt, parser);
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0003BC18 File Offset: 0x00039E18
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x0003BC20 File Offset: 0x00039E20
		public string Signature { get; private set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0003BC2C File Offset: 0x00039E2C
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0003BC34 File Offset: 0x00039E34
		public string Receipt { get; private set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0003BC40 File Offset: 0x00039E40
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0003BC48 File Offset: 0x00039E48
		public KabamSODAPlugin.Receipt ReceiptInfo { get; private set; }
	}

	// Token: 0x020001D5 RID: 469
	public class Receipt
	{
		// Token: 0x06000E53 RID: 3667 RVA: 0x0003BC54 File Offset: 0x00039E54
		public Receipt(string receipt, KabamSODAPlugin.JSONParser parser)
		{
			IDictionary dictionary = parser.Parse(receipt) as IDictionary;
			this.ClientId = dictionary["clientId"].ToString();
			this.PlayerId = dictionary["playerId"].ToString();
			this.ProductId = dictionary["productId"].ToString();
			this.Price = Convert.ToInt32(dictionary["price"]);
			this.Status = dictionary["status"].ToString();
			this.TransactionId = dictionary["transactionId"].ToString();
			this.PurchaseTime = DateTime.Parse(dictionary["purchaseTime"].ToString());
			this.DeveloperPayload = dictionary["developerPayload"].ToString();
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0003BD2C File Offset: 0x00039F2C
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x0003BD34 File Offset: 0x00039F34
		public string ClientId { get; private set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0003BD40 File Offset: 0x00039F40
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x0003BD48 File Offset: 0x00039F48
		public string PlayerId { get; private set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0003BD54 File Offset: 0x00039F54
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x0003BD5C File Offset: 0x00039F5C
		public string ProductId { get; private set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0003BD68 File Offset: 0x00039F68
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0003BD70 File Offset: 0x00039F70
		public int Price { get; private set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0003BD7C File Offset: 0x00039F7C
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x0003BD84 File Offset: 0x00039F84
		public string Status { get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0003BD90 File Offset: 0x00039F90
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x0003BD98 File Offset: 0x00039F98
		public string TransactionId { get; private set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0003BDA4 File Offset: 0x00039FA4
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x0003BDAC File Offset: 0x00039FAC
		public DateTime PurchaseTime { get; private set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0003BDB8 File Offset: 0x00039FB8
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x0003BDC0 File Offset: 0x00039FC0
		public string DeveloperPayload { get; private set; }
	}
}
