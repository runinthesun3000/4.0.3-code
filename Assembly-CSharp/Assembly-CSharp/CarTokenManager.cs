using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001BF RID: 447
public class CarTokenManager : MonoBehaviour
{
	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x0004362C File Offset: 0x0004182C
	// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00043634 File Offset: 0x00041834
	public static CarTokenManager Instance { get; private set; }

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0004363C File Offset: 0x0004183C
	public bool GotTokenInfo
	{
		get
		{
			return this._gotTokenInfo;
		}
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x00043644 File Offset: 0x00041844
	private void Awake()
	{
		CarTokenManager.Instance = this;
		this._carTokenData = new Dictionary<string, CarTokenManager.TokenInfo>();
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x00043658 File Offset: 0x00041858
	private void Update()
	{
		if (this._expiryTime > 0 && global::EB.Time.Now > this._expiryTime)
		{
			this.BuildTokenData();
			ScreenManager.Instance.BroadcastMessage("CarTokensUpdated", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x00043690 File Offset: 0x00041890
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.GetCars();
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x000436A4 File Offset: 0x000418A4
	public CarTokenManager.TokenInfo GetCarTokenInfo(string carName)
	{
		CarTokenManager.TokenInfo tokenInfo = null;
		return (!this._carTokenData.TryGetValue(carName, out tokenInfo)) ? CarTokenManager.TokenInfo.Empty : tokenInfo;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x000436D4 File Offset: 0x000418D4
	public void Refresh(global::EB.Action<bool> cb)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Get("/carinfo/check");
		request.AddData("hash", this._checkHash);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				string text = Dot.String("check", response.hashtable, null);
				if (text != null)
				{
					this._serverData = response.hashtable;
					this.BuildTokenData();
				}
				cb(true);
			}
			else
			{
				cb(false);
			}
		});
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x00043738 File Offset: 0x00041938
	public void BuyCar(string carName, global::EB.Action<string, string> cb)
	{
		CarTokenManager.TokenInfo carTokenInfo = this.GetCarTokenInfo(carName);
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/cars/buyCarWithTokens2");
		string text = CarDB.TrimCarNamePrefix(carName);
		request.AddData("carName", text);
		request.AddData("hash", carTokenInfo.versionID);
		request.AddData("set", carTokenInfo.setID);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
				string text2 = Dot.String("_id", response.hashtable, string.Empty);
				cb(null, text2);
			}
			else
			{
				cb(response.localizedError, null);
			}
		});
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x000437C4 File Offset: 0x000419C4
	public void SellCar(CarManager.CarRecord carRecord, global::EB.Action<string> cb)
	{
		Hub instance = Hub.Instance;
		CarTokenManager.TokenInfo tokenInfo = this.GetCarTokenInfo(carRecord.recipe.Name);
		if (!string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
		{
			tokenInfo = this.GetCarTokenInfo(carRecord.recipe.PrestigeCar);
		}
		Request request = instance.ApiEndPoint.Post("/cars/sellCarForTokens");
		request.AddData("carId", carRecord.carId);
		request.AddData("carClass", carRecord.recipe.CarClass);
		request.AddData("hash", tokenInfo.versionID);
		request.AddData("set", tokenInfo.setID);
		instance.ApiEndPoint.Service(request, delegate(Response response)
		{
			if (response.sucessful)
			{
				cb(null);
			}
			else
			{
				cb(response.localizedError);
			}
		});
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00043898 File Offset: 0x00041A98
	private void GetCars()
	{
		global::EB.Debug.Log("GachaManager > GetTables > Do request ...", new object[0]);
		Request request = this.hub.ApiEndPoint.Get("/carinfo");
		this.hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this._serverData = response.hashtable;
				this._gotTokenInfo = this.BuildTokenData();
			}
			else
			{
				global::EB.Debug.LogError("Error: /carinfo/getCars '{0}'", new object[] { response.error.ToString() });
				Coroutines.SetTimeout(SafeAction.Wrap(this, delegate
				{
					this.GetCars();
				}), 5000);
			}
		}));
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x000438F0 File Offset: 0x00041AF0
	private bool BuildTokenData()
	{
		bool flag = false;
		this._carTokenData.Clear();
		this._expiryTime = -1;
		if (this._serverData != null)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = Dot.Array("sets", this._serverData, arrayList);
			string text = Dot.String("hash", this._serverData, string.Empty);
			this._checkHash = Dot.String("check", this._serverData, string.Empty);
			int now = global::EB.Time.Now;
			foreach (object obj in arrayList2)
			{
				string text2 = Dot.String("_id", obj, string.Empty);
				ArrayList arrayList3 = Dot.Array("items", obj, arrayList);
				foreach (object obj2 in arrayList3)
				{
					string text3 = Dot.String("name", obj2, string.Empty);
					if (!string.IsNullOrEmpty(text3))
					{
						int num = Dot.Integer("ts", obj2, -1);
						if (num <= 0 || num >= now)
						{
							string text4 = "car_attribute_" + text3;
							if (!this._carTokenData.ContainsKey(text4))
							{
								if ((this._expiryTime == -1 || num < this._expiryTime) && num != -1)
								{
									this._expiryTime = num;
								}
								int num2 = Dot.Integer("buy", obj2, -1);
								int num3 = Dot.Integer("sell", obj2, -1);
								int num4 = Dot.Integer("sale", obj2, -1);
								CarTokenManager.TokenInfo tokenInfo = new CarTokenManager.TokenInfo(text, text2, num2, num3, num4, num);
								this._carTokenData[text4] = tokenInfo;
								flag = true;
							}
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x04000AB1 RID: 2737
	private const int RetryTime = 5000;

	// Token: 0x04000AB2 RID: 2738
	private Hub hub;

	// Token: 0x04000AB3 RID: 2739
	private bool _gotTokenInfo;

	// Token: 0x04000AB4 RID: 2740
	private Dictionary<string, CarTokenManager.TokenInfo> _carTokenData;

	// Token: 0x04000AB5 RID: 2741
	private Hashtable _serverData;

	// Token: 0x04000AB6 RID: 2742
	private string _checkHash = string.Empty;

	// Token: 0x04000AB7 RID: 2743
	private int _expiryTime = -1;

	// Token: 0x020001C0 RID: 448
	public class TokenInfo
	{
		// Token: 0x06000AE6 RID: 2790 RVA: 0x00043BA0 File Offset: 0x00041DA0
		public TokenInfo(string version, string set, int buy, int sell, int onSale, int saleTime)
		{
			this.versionID = version;
			this.setID = set;
			this.buyPrice = buy;
			this.sellValue = sell;
			this.onSalePrice = onSale;
			this.saleExpiryTime = saleTime;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00043BF4 File Offset: 0x00041DF4
		public int saleTimeRemaining
		{
			get
			{
				int num = this.saleExpiryTime - global::EB.Time.Now;
				return (num <= 0) ? (-1) : num;
			}
		}

		// Token: 0x04000AB9 RID: 2745
		public static CarTokenManager.TokenInfo Empty = new CarTokenManager.TokenInfo(string.Empty, string.Empty, -1, -1, -1, -1);

		// Token: 0x04000ABA RID: 2746
		public readonly string versionID;

		// Token: 0x04000ABB RID: 2747
		public readonly string setID;

		// Token: 0x04000ABC RID: 2748
		public readonly int buyPrice;

		// Token: 0x04000ABD RID: 2749
		public readonly int sellValue;

		// Token: 0x04000ABE RID: 2750
		public readonly int onSalePrice;

		// Token: 0x04000ABF RID: 2751
		public readonly int saleExpiryTime;
	}
}
