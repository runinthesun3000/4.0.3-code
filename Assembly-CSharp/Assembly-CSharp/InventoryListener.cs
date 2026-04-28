using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200022E RID: 558
public class InventoryListener : MonoBehaviour, global::EB.Sparx.InventoryListener
{
	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06000EBB RID: 3771 RVA: 0x000579CC File Offset: 0x00055BCC
	// (set) Token: 0x06000EBC RID: 3772 RVA: 0x000579D4 File Offset: 0x00055BD4
	public static global::InventoryListener Instance { get; set; }

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06000EBD RID: 3773 RVA: 0x000579DC File Offset: 0x00055BDC
	public int NumCarTokens
	{
		get
		{
			return this._numCarTokens;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06000EBE RID: 3774 RVA: 0x000579EC File Offset: 0x00055BEC
	public int NumFreePerformanceUpgrades
	{
		get
		{
			return this._numFreePerformanceUpgrades;
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x000579FC File Offset: 0x00055BFC
	public int NumFreeVisualUpgrades
	{
		get
		{
			return this._numFreeVisualUpgrades;
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00057A0C File Offset: 0x00055C0C
	public int NumFuelTokens
	{
		get
		{
			return this._numFuelTokens;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00057A1C File Offset: 0x00055C1C
	public static string EliteCarLicenseName
	{
		get
		{
			if (RaceWarsManager.Instance != null && RaceWarsManager.Instance.RaceWarsOn)
			{
				return "ecl_" + RaceWarsManager.Instance.EventID;
			}
			return "ecl";
		}
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x00057A64 File Offset: 0x00055C64
	private void Awake()
	{
		global::InventoryListener.Instance = this;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00057A6C File Offset: 0x00055C6C
	private void SendInventoryUpdated()
	{
		PremiumAccountManager.Instance.OnInventoryUpdated();
		ScreenManager.Instance.BroadcastMessage("OnInventoryUpdated", SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnInventoryUpdated", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00057AB0 File Offset: 0x00055CB0
	public void OnInventorySynced(int requestId)
	{
		this.CheckInventory();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated();
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00057AF0 File Offset: 0x00055CF0
	public void OnInventoryItemsAdded(int requestId, Hashtable items)
	{
		this.UpdateGachaCounts();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated();
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00057B30 File Offset: 0x00055D30
	public void OnInventoryPurchaseFailed(int requestId)
	{
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Failed);
		}
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00057B64 File Offset: 0x00055D64
	public static Coroutine PurchaseHard(Hashtable items, string src, int cost, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		return Coroutines.Run(global::InventoryListener.Instance._PurchaseHard(items, src, cost, callback));
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x00057B7C File Offset: 0x00055D7C
	private IEnumerator _PurchaseHard(Hashtable items, string src, int cost, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		InventoryManager manager = Hub.Instance.InventoryManager;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		global::InventoryListener.PurchaseResult result = global::InventoryListener.PurchaseResult.Failed;
		int transId = manager.PurchaseItems(items, cost);
		bool done = false;
		this._callbacks[transId] = delegate(global::InventoryListener.PurchaseResult r)
		{
			result = r;
			done = true;
		};
		while (!done)
		{
			yield return 1;
		}
		if (result == global::InventoryListener.PurchaseResult.Ok)
		{
			Profile.Instance.HardCurrencySpent(cost, src, 0);
		}
		while (global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		callback(result);
		yield break;
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x00057BD4 File Offset: 0x00055DD4
	public void CheckInventory()
	{
		if (Hub.Instance.SaveLoadManager.State == SubSystemState.Connected)
		{
			this._carGranted = false;
			string[] array = Tuning.Instance.BeginnerSaleFreeCarName.Split(new char[] { '&' });
			foreach (string text in array)
			{
				if (Hub.Instance.InventoryManager.GetCount(text) > 0 && !this._consuming.Contains(text))
				{
					global::EB.Debug.Log("InventoryListener > OnInventorySynced > CAR TOKEN for " + text + " FOUND!", new object[0]);
					this.GiveFreeCar(text);
				}
			}
			int count = Hub.Instance.InventoryManager.GetCount("coins");
			if (count > 0)
			{
				global::EB.Debug.Log("Adding Coins from the inventory " + count, new object[0]);
				Hub.Instance.InventoryManager.UseItem("coins", count);
				Profile.Instance.AddSoftCurrency(count);
			}
			this.UpdateGachaCounts();
		}
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00057CE0 File Offset: 0x00055EE0
	private void UpdateGachaCounts()
	{
		this._numCarTokens = Hub.Instance.InventoryManager.GetCount("ct");
		this._numFreePerformanceUpgrades = Hub.Instance.InventoryManager.GetCount("pu");
		this._numFreeVisualUpgrades = Hub.Instance.InventoryManager.GetCount("vu");
		this._numFuelTokens = Hub.Instance.InventoryManager.GetCount("fuel");
		if (this._freeGachaSpins == null)
		{
			this._freeGachaSpins = new SafeInt[4];
		}
		for (int i = 0; i < this._freeGachaSpins.Length; i++)
		{
			this._freeGachaSpins[i] = Hub.Instance.InventoryManager.GetCount("gs_" + i.ToString());
		}
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x00057DD0 File Offset: 0x00055FD0
	private void GiveFreeCar(string freeCarName)
	{
		this._consuming.Add(freeCarName);
		global::EB.Debug.Log("InventoryListener > GiveFreeCar: " + freeCarName, new object[0]);
		if (Profile.Instance.IsMinOneRecipeOwned(CarDB.GetCarMetaData(freeCarName).hash))
		{
			global::EB.Debug.Log("We already have one of these cars!", new object[0]);
			if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
			{
				Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
			}
			return;
		}
		CarDB.Recipe newRecipe = CarDB.GetRecipe(freeCarName);
		CarManager.CarRecord record = new CarManager.CarRecord();
		global::EB.Debug.Log("Getting engine upgrade metadata", new object[0]);
		newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(freeCarName, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		record.recipe = newRecipe;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			bool flag = false;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				global::EB.Debug.Log("No owned cars yet - use the new recipe as our active car", new object[0]);
				Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				flag = true;
			}
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				if (flag && ScreenManager.Instance.IsScreenOpen("GarageUI"))
				{
					this.SwapCar(newRecipe);
				}
				if (TutorialManager.Instance.CurrentTutorialId == 0 && ScreenManager.Instance.IsScreenOpen("MyCarsUI"))
				{
					ScreenManager.Instance.CloseScreen("MyCarsUI");
					if (ScreenManager.Instance.IsScreenOpen("MapUI"))
					{
						ScreenManager.Instance.CloseScreen("MapUI");
					}
				}
				if (!this._carGranted)
				{
					this._carGranted = true;
					global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
					global::EB.Sequence.Component.Activate(this.gameObject, "OnBeginnerSaleCar", typeof(SequenceEvent_GameEvent));
				}
				if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
				{
					Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
				}
			}
		}));
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x00057F18 File Offset: 0x00056118
	public void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		if (gameObject2 == null)
		{
			return;
		}
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		if (carCreator == null)
		{
			return;
		}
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
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x04000DB7 RID: 3511
	public const string CarTokensInventoryName = "ct";

	// Token: 0x04000DB8 RID: 3512
	public const string FreePerformanceUpgradesInventoryName = "pu";

	// Token: 0x04000DB9 RID: 3513
	public const string FreeVisualUpgradesInventoryName = "vu";

	// Token: 0x04000DBA RID: 3514
	public const string HeroCarInventoryName = "hc";

	// Token: 0x04000DBB RID: 3515
	public const string LegendaryCarInventoryName = "lc";

	// Token: 0x04000DBC RID: 3516
	public const string SoftCurrencyInventoryName = "sc";

	// Token: 0x04000DBD RID: 3517
	public const string FuelInventoryName = "fuel";

	// Token: 0x04000DBE RID: 3518
	public const string PvpFuelBasicInventoryName = "pvp_f_b";

	// Token: 0x04000DBF RID: 3519
	public const string PvpFuelPremiumInventoryName = "pvp_f_p";

	// Token: 0x04000DC0 RID: 3520
	public const string GachaSpinInventoryNamePrefix = "gs_";

	// Token: 0x04000DC1 RID: 3521
	public const string JerryCanInventoryName = "jcan";

	// Token: 0x04000DC2 RID: 3522
	public const string ReFillInventoryName = "refill";

	// Token: 0x04000DC3 RID: 3523
	public const string _eliteCarLicenseName = "ecl";

	// Token: 0x04000DC4 RID: 3524
	public const float minTime = 0.6f;

	// Token: 0x04000DC5 RID: 3525
	private SafeInt _numCarTokens;

	// Token: 0x04000DC6 RID: 3526
	private SafeInt _numFreePerformanceUpgrades;

	// Token: 0x04000DC7 RID: 3527
	private SafeInt _numFreeVisualUpgrades;

	// Token: 0x04000DC8 RID: 3528
	private SafeInt _numFuelTokens;

	// Token: 0x04000DC9 RID: 3529
	private SafeInt[] _freeGachaSpins;

	// Token: 0x04000DCA RID: 3530
	private bool _carGranted;

	// Token: 0x04000DCB RID: 3531
	private List<string> _consuming = new List<string>();

	// Token: 0x04000DCC RID: 3532
	private Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>> _callbacks = new Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>>();

	// Token: 0x0200022F RID: 559
	public enum PurchaseResult
	{
		// Token: 0x04000DCF RID: 3535
		Ok,
		// Token: 0x04000DD0 RID: 3536
		Failed
	}
}
