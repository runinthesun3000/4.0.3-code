using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200026D RID: 621
public class FlashSaleUI : MonoBehaviour
{
	// Token: 0x17000296 RID: 662
	// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00066158 File Offset: 0x00064358
	// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00066160 File Offset: 0x00064360
	public FlashSaleManager.FlashSale SaleInfo { get; private set; }

	// Token: 0x060010D5 RID: 4309 RVA: 0x0006616C File Offset: 0x0006436C
	private void Awake()
	{
		if (FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			this.SaleInfo = FlashSaleManager.Instance.ActiveSale;
			this._topHolder = ((!(this._topHolder == null)) ? this._topHolder : Util.GetObjectExactMatch(base.gameObject, "TopHolder"));
			this._midHolder = ((!(this._midHolder == null)) ? this._midHolder : Util.GetObjectExactMatch(base.gameObject, "MidHolder"));
			this._botHolder = ((!(this._topHolder == null)) ? this._botHolder : Util.GetObjectExactMatch(base.gameObject, "BotHolder"));
			this._fakeSelectBtn = Util.GetObjectExactMatch(this._botHolder, "Select_btn");
			this._hardCurrBtn = Util.GetObjectExactMatch(this._botHolder, "HardCur_btn");
			NGUITools.SetActive(this._hardCurrBtn, false);
			this._panel = Util.GetObjectExactMatch(this._midHolder, "Draggable Panel");
			this._grid = Util.GetObjectExactMatch(this._midHolder, "Grid").GetComponent<UIGrid>();
			this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this._panel);
			this._descLabel = Util.GetObjectExactMatch(this._topHolder, "LabelDesc").GetComponent<UILabel>();
			this._originalCostLabel = Util.GetObjectExactMatch(this._botHolder, "LabelCostSale").GetComponent<UILabel>();
			this._hardCurLabel = Util.GetObjectExactMatch(this._botHolder, "Amount").GetComponent<UILabel>();
			this._discountLabel = Util.GetObjectExactMatch(this._botHolder, "DiscountLabel").GetComponent<UILabel>();
			this._xpRewardLabel = Util.GetObjectExactMatch(this._botHolder, "XPLabel").GetComponent<UILabel>();
			this._topDiscountLabel = Util.GetObjectExactMatch(this._topHolder, "DiscountLabel").GetComponent<UILabel>();
			return;
		}
		this.OnClose();
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x0006635C File Offset: 0x0006455C
	private void Start()
	{
		if (!FlashSaleManager.Instance.ActiveSale.IsActive)
		{
			this.OnClose();
			return;
		}
		bool flag = false;
		int num = -1;
		CarDB.CarMetaData carMetaData = null;
		for (int i = 0; i < this.SaleInfo.Discounts.Length; i++)
		{
			KeyValuePair<string, int> keyValuePair = this.SaleInfo.Discounts[i];
			CarDB.CarMetaData carMetaData2 = CarDB.GetCarMetaData(keyValuePair.Key);
			if (carMetaData2 != null)
			{
				if (num == -1)
				{
					num = i;
					carMetaData = carMetaData2;
				}
				else if (keyValuePair.Value > this.SaleInfo.Discounts[num].Value)
				{
					num = i;
					carMetaData = carMetaData2;
					flag = true;
				}
				this.CreateItem(i, carMetaData2);
			}
		}
		if (num >= 0 && carMetaData != null)
		{
			KeyValuePair<string, int> keyValuePair2 = this.SaleInfo.Discounts[num];
			this._descLabel.text = Localizer.Format("ID_UI_FLASH_SALE_DESC", new object[] { keyValuePair2.Value });
			this._discountLabel.text = keyValuePair2.Value.ToString() + "%";
			this._topDiscountLabel.text = keyValuePair2.Value.ToString() + "%";
			this._originalCostLabel.text = carMetaData.hardCost.ToString();
			this._costAfterDiscount = this.CalculateDiscountedPrice(carMetaData.hardCost, keyValuePair2.Value);
			this._hardCurLabel.text = this._costAfterDiscount.ToString();
			this._xpReward = Economy.CalculateXPForHardSpent(this._costAfterDiscount, true);
			this._xpRewardLabel.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { this._xpReward });
			if (!flag)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._topHolder, "UpToLabel");
				if (objectExactMatch != null)
				{
					NGUITools.SetActive(objectExactMatch, false);
				}
			}
		}
		this._grid.Reposition();
		this._allowInput = true;
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00066570 File Offset: 0x00064770
	private void CreateItem(int counter, CarDB.CarMetaData carData)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back;
		ChooseCarCarItem component = gameObject.GetComponent<ChooseCarCarItem>();
		if (component != null)
		{
			component.Init(carData, counter);
		}
		UICallback componentInChildren = gameObject.GetComponentInChildren<UICallback>();
		if (componentInChildren != null)
		{
			componentInChildren.Target = this;
		}
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x000665F4 File Offset: 0x000647F4
	public void OnCarItemSelected(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		if (this._selectedCarItem != null)
		{
			this._selectedCarItem.Deselect();
		}
		NGUITools.SetActive(this._fakeSelectBtn, false);
		NGUITools.SetActive(this._hardCurrBtn, true);
		this._selectedCarItem = caller.GetComponent<ChooseCarCarItem>();
		this._selectedCarItem.Select();
		if (this._selectedCarItem.SaleIndex >= 0 && this._selectedCarItem.SaleIndex < this.SaleInfo.Discounts.Length)
		{
			KeyValuePair<string, int> keyValuePair = this.SaleInfo.Discounts[this._selectedCarItem.SaleIndex];
			this._costAfterDiscount = this.CalculateDiscountedPrice(this._selectedCarItem.CarMetaData.hardCost, keyValuePair.Value);
			this._xpReward = Economy.CalculateXPForHardSpent(this._costAfterDiscount, true);
			this._originalCostLabel.text = this._selectedCarItem.CarMetaData.hardCost.ToString();
			this._hardCurLabel.text = this._costAfterDiscount.ToString();
			this._discountLabel.text = keyValuePair.Value.ToString() + "%";
			this._xpRewardLabel.text = Localizer.Format("ID_UI_HUD_BONUS_AMOUNT", new object[] { this._xpReward });
		}
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x00066760 File Offset: 0x00064960
	public void OnPurchaseClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (this._selectedCarItem != null)
		{
			this.OnPurchaseHard();
		}
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x00066788 File Offset: 0x00064988
	public void OnCancelClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			component.SetParameters("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", "ID_UI_FLASH_SALE_OFFER", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_CAR_REWARD_FREE_TITLE", "ID_UI_BEGINNERSALE_NO_THANKS", SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON btn)
			{
				if (btn == PopupScript.CALLBACK_BUTTON.CANCEL)
				{
					this.OnClose();
				}
			}));
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x000667F4 File Offset: 0x000649F4
	private void OnPurchaseHard()
	{
		ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_DETAILS_CONFIRM_PURCHASE_TITLE", Localizer.Format("ID_UI_DETAILS_CONFIRM_PURCHASE_DESC", new object[] { this._selectedCarItem.CarMetaData.friendlyName }), true, SafeAction.Wrap<PopupScript.CALLBACK_BUTTON>(this, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
			{
				this.DoPurchaseHard();
			}
		}));
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x00066848 File Offset: 0x00064A48
	private void DoPurchaseHard()
	{
		this._allowInput = false;
		int cost = this._costAfterDiscount;
		int xpReward = this._xpReward;
		if (Profile.Instance.HardCurrency >= cost)
		{
			ScreenManager.Instance.EnableQueue = false;
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub instance = Hub.Instance;
			Request request = instance.ApiEndPoint.Post("/cars/buyCarWithCurrency");
			string text = CarDB.TrimCarNamePrefix(this._selectedCarItem.CarMetaData.name);
			request.AddData("carName", text);
			request.AddData("nonce", Nonce.Generate());
			request.AddData("price", cost);
			request.AddData("payment", "hc");
			request.AddData("xp", xpReward);
			instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				global::EB.Debug.Log("Got a server response - successful? " + response.sucessful, new object[0]);
				ScreenManager.Instance.HideBlockingOperationUI();
				if (response.sucessful)
				{
					Hashtable hashtable = Dot.Object("xp", response.hashtable, null);
					if (hashtable != null)
					{
						int num = Dot.Integer("oldXp", hashtable, 0);
						int num2 = Dot.Integer("newXp", hashtable, 0);
						global::EB.Debug.Log("original xp is " + num, new object[0]);
						global::EB.Debug.Log("new xp is " + num2, new object[0]);
						int num3 = num2 - num;
						Profile.Instance.UpdateXP(num, num2);
					}
					Hashtable hashtable2 = new Hashtable();
					hashtable2["car"] = this._selectedCarItem.CarMetaData._friendlyName;
					hashtable2["hard"] = cost;
					hashtable2["saleid"] = this.SaleInfo.SaleId;
					hashtable2["lastrace"] = Profile.Instance.GetLastStoryWon();
					Telemetry.Event("custom/flashSale_purchase", 1, hashtable2);
					Hashtable hashtable3 = Dot.Object("car", response.hashtable, new Hashtable());
					if (hashtable3 != null)
					{
						string text2 = Dot.String("_id", hashtable3, string.Empty);
						global::EB.Debug.Log("> buyCarWithCurrency granted car with _id: '" + text2 + "'", new object[0]);
						this.StartCoroutine(this.ProcessCarBuy(this._selectedCarItem.CarMetaData.hash, text2));
					}
				}
				ScreenManager.Instance.EnableQueue = true;
				this._allowInput = true;
			}));
		}
		else
		{
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			this._allowInput = true;
		}
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x00066974 File Offset: 0x00064B74
	private IEnumerator ProcessCarBuy(int carHash, string carId)
	{
		this._allowInput = false;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Profile.Instance.SetActiveRecipe(carHash, carId);
		Profile.Instance.Recipe.SanitizeRecipe();
		yield return CarManager.Instance.RefreshCars();
		this.SwapCar(Profile.Instance.Recipe);
		ScreenManager.Instance.HideBlockingOperationUI();
		Hashtable eventData = new Hashtable();
		eventData["car"] = this._selectedCarItem.CarMetaData.name.Replace("car_attribute_", string.Empty);
		Telemetry.Event("custom/flashsalecar", this._costAfterDiscount, eventData);
		this.OnClose();
		GameObject confirmObj = ScreenManager.Instance.OpenPopup("CarPurchasedUI", true);
		if (confirmObj != null)
		{
			CarPurchasedUI confirm = confirmObj.GetComponent<CarPurchasedUI>();
			if (confirm != null)
			{
				confirm.SetParams(this._selectedCarItem.CarMetaData);
			}
		}
		yield break;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x000669AC File Offset: 0x00064BAC
	private void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + gameObject2.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in gameObject2.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in gameObject2.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in gameObject2.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		carCreator = gameObject2.GetComponent<CarCreator>();
		carCreator.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		gameObject2.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			gameObject2.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject3 in array)
			{
				global::UnityEngine.Object.Destroy(gameObject3);
			}
			gameObject2.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x00066B84 File Offset: 0x00064D84
	private void OnClose()
	{
		if (this.SaleInfo.IsActive)
		{
			FlashSaleManager.Instance.ExpireFlashSale(this.SaleInfo.SaleId);
		}
		if (this._hardCurrBtn != null)
		{
			NGUITools.SetActive(this._hardCurrBtn, false);
		}
		if (this._panel != null)
		{
			NGUITools.SetActive(this._panel, false);
		}
		ScreenManager.Instance.ClosePopup(base.name);
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x00066C00 File Offset: 0x00064E00
	private int CalculateDiscountedPrice(int originalPrice, int discount)
	{
		return Mathf.CeilToInt((float)originalPrice * (1f - (float)discount / 100f));
	}

	// Token: 0x040010C3 RID: 4291
	public GameObject _topHolder;

	// Token: 0x040010C4 RID: 4292
	public GameObject _midHolder;

	// Token: 0x040010C5 RID: 4293
	public GameObject _botHolder;

	// Token: 0x040010C6 RID: 4294
	public GameObject _carItemPrefab;

	// Token: 0x040010C7 RID: 4295
	private bool _allowInput;

	// Token: 0x040010C8 RID: 4296
	private UIGrid _grid;

	// Token: 0x040010C9 RID: 4297
	private UIDraggablePanel _draggablePanel;

	// Token: 0x040010CA RID: 4298
	private GameObject _panel;

	// Token: 0x040010CB RID: 4299
	private Vector3 _panelOrigPos;

	// Token: 0x040010CC RID: 4300
	private ChooseCarCarItem _selectedCarItem;

	// Token: 0x040010CD RID: 4301
	private Texture2D _checkmarkTexture;

	// Token: 0x040010CE RID: 4302
	private GameObject _fakeSelectBtn;

	// Token: 0x040010CF RID: 4303
	private GameObject _hardCurrBtn;

	// Token: 0x040010D0 RID: 4304
	private int _originalCost;

	// Token: 0x040010D1 RID: 4305
	private int _costAfterDiscount;

	// Token: 0x040010D2 RID: 4306
	private int _xpReward;

	// Token: 0x040010D3 RID: 4307
	private UILabel _descLabel;

	// Token: 0x040010D4 RID: 4308
	private UILabel _originalCostLabel;

	// Token: 0x040010D5 RID: 4309
	private UILabel _hardCurLabel;

	// Token: 0x040010D6 RID: 4310
	private UILabel _discountLabel;

	// Token: 0x040010D7 RID: 4311
	private UILabel _topDiscountLabel;

	// Token: 0x040010D8 RID: 4312
	private UILabel _xpRewardLabel;
}
