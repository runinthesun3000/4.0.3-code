using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200006F RID: 111
public class CarEngineUpgrade : MonoBehaviour
{
	// Token: 0x0600033F RID: 831 RVA: 0x00013BB8 File Offset: 0x00011DB8
	private void Awake()
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			this._upgradeIndexList.Add((CarDB.ENGINE_UPGRADE_CATEGORY)i, -1);
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00013BFC File Offset: 0x00011DFC
	public void LoadTuningData(string prestige = "")
	{
		string text;
		if (prestige == string.Empty)
		{
			text = "pi." + StringUtil.SafeKey(base.name.Replace("(Clone)", string.Empty));
		}
		else
		{
			text = "pi." + prestige;
		}
		TuningManager tuningManager = Hub.Instance.TuningManager;
		this.LoadTuning<CarEngineUpgrade.EngineUpgradeValue>(tuningManager, this._engineUpgrade, text + "_e_");
		this.LoadTuning<CarEngineUpgrade.IntakeUpgradeValue>(tuningManager, this._intakeUpgrade, text + "_i_");
		this.LoadTuning<CarEngineUpgrade.ExhaustUpgradeValue>(tuningManager, this._exhaustUpgrade, text + "_x_");
		this.LoadTuning<CarEngineUpgrade.GearboxUpgradeValue>(tuningManager, this._gearboxUpgrade, text + "_g_");
		this.LoadTuning<CarEngineUpgrade.FlywheelUpgradeValue>(tuningManager, this._flywheelUpgrade, text + "_f_");
		this.LoadTuning<CarEngineUpgrade.TireUpgradeValue>(tuningManager, this._tireUpgrade, text + "_t_");
		this.LoadTuning<CarEngineUpgrade.BodyUpgradeValue>(tuningManager, this._bodyUpgrade, text + "_b_");
		this.LoadTuning<CarEngineUpgrade.NosUpgradeValue>(tuningManager, this._nosUpgrade, text + "_n_");
		this.LoadTuning<CarEngineUpgrade.SuspensionUpgradeValue>(tuningManager, this._suspensionUpgrade, text + "_s_");
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00013D34 File Offset: 0x00011F34
	private void LoadTuning<T>(TuningManager tm, T[] list, string baseKey) where T : CarEngineUpgrade.UpgradeAttributes
	{
		int num = 0;
		foreach (T t in list)
		{
			t.BaseHardCurrency = tm.GetFloat(baseKey + num + ".h", t.BaseHardCurrency);
			t.BaseSoftCurrency = tm.GetFloat(baseKey + num + ".s", t.BaseSoftCurrency);
			t.BaseSaleHardCurrency = tm.GetFloat(baseKey + num + ".sh", t.BaseSaleHardCurrency);
			t.BaseSaleSoftCurrency = tm.GetFloat(baseKey + num + ".ss", t.BaseSaleSoftCurrency);
			num++;
		}
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00013E2C File Offset: 0x0001202C
	public int TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade.Length;
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade.Length;
		default:
			return -1;
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x00013EBC File Offset: 0x000120BC
	public object GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeIndex)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade[upgradeIndex];
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade[upgradeIndex];
		default:
			return null;
		}
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00013F4C File Offset: 0x0001214C
	public CarEngineUpgrade.UpgradeAttributes[] GetUpgradeIndexList(CarDB.ENGINE_UPGRADE_CATEGORY category)
	{
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
			return this._engineUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
			return this._intakeUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
			return this._exhaustUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
			return this._gearboxUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
			return this._flywheelUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
			return this._tireUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
			return this._bodyUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
			return this._nosUpgrade;
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
			return this._suspensionUpgrade;
		default:
			return null;
		}
	}

	// Token: 0x06000345 RID: 837 RVA: 0x00013FCC File Offset: 0x000121CC
	public static int GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY category, string upgradeIndexString)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		return engineUpgradeIndexListFromUpgradeString[(int)category];
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00013FE8 File Offset: 0x000121E8
	public static List<int> GetEngineUpgradeIndexListFromUpgradeString(string upgradeIndexString)
	{
		string[] array = upgradeIndexString.Split(new char[] { ',' });
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add((int)Convert.ToInt16(array[i]));
		}
		return list;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x00014030 File Offset: 0x00012230
	public static string GetEngineUpgradeStringFromUpgradeList(int[] engineUpgradeIndexList)
	{
		string text = string.Empty;
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			text = text + engineUpgradeIndexList[i] + ",";
		}
		return text.TrimEnd(new char[] { ',' });
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00014090 File Offset: 0x00012290
	public float GetEBrakeMultiplier(string upgradeIndexString)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		return this.GetEBrakeMultiplier(engineUpgradeIndexListFromUpgradeString);
	}

	// Token: 0x06000349 RID: 841 RVA: 0x000140AC File Offset: 0x000122AC
	public float GetEBrakeMultiplier(List<int> engineUpgradeIndexList)
	{
		float num = 0f;
		float num2 = 0f;
		if (engineUpgradeIndexList.Count >= 5)
		{
			CarEngineUpgrade.TireUpgradeValue tireUpgradeValue = new CarEngineUpgrade.TireUpgradeValue();
			int num3 = engineUpgradeIndexList[5];
			if (num3 >= 0 && num3 < this.TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES))
			{
				tireUpgradeValue = this.GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, num3) as CarEngineUpgrade.TireUpgradeValue;
				num = tireUpgradeValue._driftEBrakeDecPercentage;
			}
		}
		if (engineUpgradeIndexList.Count >= 8)
		{
			CarEngineUpgrade.SuspensionUpgradeValue suspensionUpgradeValue = new CarEngineUpgrade.SuspensionUpgradeValue();
			int num4 = engineUpgradeIndexList[8];
			if (num4 >= 0 && num4 < this.TotalUpgrades(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION))
			{
				suspensionUpgradeValue = this.GetUpgradeDetails(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, num4) as CarEngineUpgrade.SuspensionUpgradeValue;
				num2 = suspensionUpgradeValue._driftEBrakeMultiplierPercentageDecrease;
			}
		}
		return num + num2 - num2 * num;
	}

	// Token: 0x0600034A RID: 842 RVA: 0x00014160 File Offset: 0x00012360
	public void UpgradeCar(string upgradeIndexString, CarEngine carEngine, RevEngineModel soundEngine)
	{
		List<int> engineUpgradeIndexListFromUpgradeString = CarEngineUpgrade.GetEngineUpgradeIndexListFromUpgradeString(upgradeIndexString);
		for (int i = 0; i < engineUpgradeIndexListFromUpgradeString.Count; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexListFromUpgradeString[i], carEngine, soundEngine);
		}
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0001419C File Offset: 0x0001239C
	public void UpgradeCar(List<int> engineUpgradeIndexList, CarEngine carEngine, RevEngineModel soundEngine)
	{
		for (int i = 0; i < engineUpgradeIndexList.Count; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, engineUpgradeIndexList[i], carEngine, soundEngine);
		}
	}

	// Token: 0x0600034C RID: 844 RVA: 0x000141D0 File Offset: 0x000123D0
	public void UpgradeCar(CarDB.ENGINE_UPGRADE_CATEGORY category, int upgradeIndex, CarEngine carEngine, RevEngineModel soundEngine)
	{
		if (upgradeIndex >= this.TotalUpgrades(category))
		{
			return;
		}
		this._upgradeIndexList[category] = upgradeIndex;
		switch (category)
		{
		case CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE:
		{
			CarEngineUpgrade.EngineUpgradeValue engineUpgradeValue = new CarEngineUpgrade.EngineUpgradeValue();
			if (upgradeIndex != -1)
			{
				engineUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.EngineUpgradeValue;
			}
			carEngine.CarTorque.UpgradeRedZone(engineUpgradeValue._redZoneIncrease);
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.ENGINE, engineUpgradeValue._torqueIncrease);
			if (soundEngine != null)
			{
				soundEngine.Initialize(engineUpgradeValue._engineSoundModFileName, engineUpgradeValue._engineSoundVolume);
			}
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE:
		{
			CarEngineUpgrade.IntakeUpgradeValue intakeUpgradeValue = new CarEngineUpgrade.IntakeUpgradeValue();
			if (upgradeIndex != -1)
			{
				intakeUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.IntakeUpgradeValue;
			}
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.INTAKE, intakeUpgradeValue._torqueIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST:
		{
			CarEngineUpgrade.ExhaustUpgradeValue exhaustUpgradeValue = new CarEngineUpgrade.ExhaustUpgradeValue();
			if (upgradeIndex != -1)
			{
				exhaustUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.ExhaustUpgradeValue;
			}
			carEngine.CarTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.EXHAUST, exhaustUpgradeValue._torqueIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX:
		{
			CarEngineUpgrade.GearboxUpgradeValue gearboxUpgradeValue = new CarEngineUpgrade.GearboxUpgradeValue();
			if (upgradeIndex != -1)
			{
				gearboxUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.GearboxUpgradeValue;
			}
			carEngine.CarDifferential.UpgradeDifferentialRatio(gearboxUpgradeValue._differentialRatioIncrease);
			carEngine.CarTorque.UpgradeShiftWindow(gearboxUpgradeValue._shiftWindowPercentageIncrease, gearboxUpgradeValue._startShiftWindowPercentageIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL:
		{
			CarEngineUpgrade.FlywheelUpgradeValue flywheelUpgradeValue = new CarEngineUpgrade.FlywheelUpgradeValue();
			if (upgradeIndex != -1)
			{
				flywheelUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.FlywheelUpgradeValue;
			}
			carEngine.CarGear.UpgradeFlywheelShiftDelay(flywheelUpgradeValue._flywheelShiftDelayDecrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.TIRES:
		{
			CarEngineUpgrade.TireUpgradeValue tireUpgradeValue = new CarEngineUpgrade.TireUpgradeValue();
			if (upgradeIndex != -1)
			{
				tireUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.TireUpgradeValue;
			}
			carEngine.CarWheels.UpgradeFrictionCoefficient(tireUpgradeValue._frictionCoefficientIncrease);
			carEngine.CarNOS.UpgradePerfectLaunchBoostIncPercentage(tireUpgradeValue._perfectLaunchBoostIncPercentage);
			carEngine.CarBrake.UpgradeDriftEBrakeDecPercentage(tireUpgradeValue._driftEBrakeDecPercentage);
			carEngine.CarBrake.UpgradeLaunchBrakingForceDecPercentage(tireUpgradeValue._launchBrakingForceDecPercentage);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.BODY:
		{
			CarEngineUpgrade.BodyUpgradeValue bodyUpgradeValue = new CarEngineUpgrade.BodyUpgradeValue();
			if (upgradeIndex != -1)
			{
				bodyUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.BodyUpgradeValue;
			}
			carEngine.CarWeight.UpgradeWeight(bodyUpgradeValue._weightDecrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS:
		{
			CarEngineUpgrade.NosUpgradeValue nosUpgradeValue = new CarEngineUpgrade.NosUpgradeValue();
			if (upgradeIndex != -1)
			{
				nosUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.NosUpgradeValue;
			}
			carEngine.CarNOS.UpgradeNOS(nosUpgradeValue._torqueIncrease, nosUpgradeValue._durationIncrease);
			break;
		}
		case CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION:
		{
			CarEngineUpgrade.SuspensionUpgradeValue suspensionUpgradeValue = new CarEngineUpgrade.SuspensionUpgradeValue();
			if (upgradeIndex != -1)
			{
				suspensionUpgradeValue = this.GetUpgradeDetails(category, upgradeIndex) as CarEngineUpgrade.SuspensionUpgradeValue;
			}
			carEngine.CarBrake.UpgradeEBrakeMultiplier(suspensionUpgradeValue._driftEBrakeMultiplierPercentageDecrease);
			carEngine.CarBrake.UpgradeDriftGreenWindow(suspensionUpgradeValue._driftGreenWindowPercentageIncrease);
			carEngine.CarWeight.UpgradeMaxWeightShiftAngle(suspensionUpgradeValue._pitchAngleDecrease, suspensionUpgradeValue._rollAngleDecrease);
			break;
		}
		}
	}

	// Token: 0x0600034D RID: 845 RVA: 0x000144AC File Offset: 0x000126AC
	public void ResetAllUpgrades(CarEngine carEngine)
	{
		int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			this.UpgradeCar((CarDB.ENGINE_UPGRADE_CATEGORY)i, -1, carEngine, null);
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600034E RID: 846 RVA: 0x000144EC File Offset: 0x000126EC
	public static string StockEngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + -1 + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x0600034F RID: 847 RVA: 0x0001454C File Offset: 0x0001274C
	public static string MaxEngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000350 RID: 848 RVA: 0x000145B0 File Offset: 0x000127B0
	public string EngineUpgradeIndexString
	{
		get
		{
			string text = string.Empty;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				text = text + this._upgradeIndexList[(CarDB.ENGINE_UPGRADE_CATEGORY)i] + ",";
			}
			return text.TrimEnd(new char[] { ',' });
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000351 RID: 849 RVA: 0x00014618 File Offset: 0x00012818
	public int MaxUpgradeIndex
	{
		get
		{
			int num = 0;
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			for (int i = 0; i < length; i++)
			{
				int num2 = this.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1;
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00014664 File Offset: 0x00012864
	public void LoadPrestigeUpgrade(CarDB.Recipe recipe)
	{
		this.PrestigeCar(base.gameObject, recipe.PrestigeCar, recipe.CarClass);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x0001468C File Offset: 0x0001288C
	public void PrestigeUpgradeCar(string prestigeCarPrefabName, CarClass.CAR_CLASS prestigeCarClass, global::EB.Action<bool> cb)
	{
		if (string.IsNullOrEmpty(prestigeCarPrefabName))
		{
			return;
		}
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		recipe.PrestigeCar = prestigeCarPrefabName;
		recipe.CarClass = prestigeCarClass;
		this.PrestigeCar(base.gameObject, prestigeCarPrefabName, prestigeCarClass);
		Profile.Instance.SaveActiveRecipe(recipe, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			if (cb != null)
			{
				cb(success);
			}
		}));
	}

	// Token: 0x06000354 RID: 852 RVA: 0x000146F8 File Offset: 0x000128F8
	public void PrestigeUpgradedCar(GameObject carAttributeObj, string prestigeCarPrefabName, CarClass.CAR_CLASS prestigeCarClass)
	{
		if (string.IsNullOrEmpty(prestigeCarPrefabName))
		{
			return;
		}
		this.PrestigeCar(carAttributeObj, prestigeCarPrefabName, prestigeCarClass);
	}

	// Token: 0x06000355 RID: 853 RVA: 0x00014710 File Offset: 0x00012910
	private void PrestigeCar(GameObject carAttributeObj, string prestigeCarPrefabName, CarClass.CAR_CLASS prestigeCarClass)
	{
		GameObject @object = Util.GetObject(carAttributeObj.transform.root.gameObject, prestigeCarPrefabName);
		if (@object != null && @object.tag.Equals("Prestige"))
		{
			global::UnityEngine.Object.Destroy(@object);
		}
		if (string.IsNullOrEmpty(CarDB.GetPrefabPath(prestigeCarPrefabName)))
		{
			global::EB.Debug.LogError("prestige car prefab path for " + prestigeCarPrefabName + " is bad!", new object[0]);
			return;
		}
		global::UnityEngine.Object object2 = Assets.Load(CarDB.GetPrefabPath(prestigeCarPrefabName));
		GameObject gameObject = global::UnityEngine.Object.Instantiate(object2) as GameObject;
		gameObject.tag = "Prestige";
		gameObject.hideFlags = HideFlags.DontSave;
		gameObject.transform.parent = carAttributeObj.transform.root;
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarEngine>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarController>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<PlayerController>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarModelAttributes>());
		global::UnityEngine.Object.Destroy(gameObject.GetComponent<CarData>());
		global::UnityEngine.Object.Destroy(Util.GetObjectExactMatch(gameObject, "Collider"));
		CarClass.CAR_CLASS @class = gameObject.GetComponent<CarClass>()._class;
		if (@class != prestigeCarClass)
		{
			global::EB.Debug.LogError(string.Concat(new object[] { "The prestige car prefab does not have the matching car class. Class required: ", prestigeCarClass, " --- Prestige prefab car class: ", @class }), new object[0]);
		}
		carAttributeObj.GetComponent<CarClass>()._class = prestigeCarClass;
		carAttributeObj.GetComponent<RevEngineModel>().CopyFrom(gameObject.GetComponentInChildren<RevEngineModel>());
		carAttributeObj.GetComponentInChildren<CarBrake>().CopyFrom(gameObject.GetComponentInChildren<CarBrake>());
		carAttributeObj.GetComponentInChildren<CarDifferential>().CopyFrom(gameObject.GetComponentInChildren<CarDifferential>());
		carAttributeObj.GetComponentInChildren<CarGear>().CopyFrom(gameObject.GetComponentInChildren<CarGear>());
		carAttributeObj.GetComponentInChildren<CarNOS>().CopyFrom(gameObject.GetComponentInChildren<CarNOS>());
		carAttributeObj.GetComponentInChildren<CarSuspension>().CopyFrom(gameObject.GetComponentInChildren<CarSuspension>());
		carAttributeObj.GetComponentInChildren<CarTorque>().CopyFrom(gameObject.GetComponentInChildren<CarTorque>());
		carAttributeObj.GetComponentInChildren<CarWeight>().CopyFrom(gameObject.GetComponentInChildren<CarWeight>());
		carAttributeObj.GetComponentInChildren<CarWheels>().CopyFrom(gameObject.GetComponentInChildren<CarWheels>());
		CarEngineUpgrade component = gameObject.GetComponent<CarEngineUpgrade>();
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			CarEngineUpgrade.UpgradeAttributes[] upgradeIndexList = component.GetUpgradeIndexList(engine_UPGRADE_CATEGORY);
			CarEngineUpgrade.UpgradeAttributes[] upgradeIndexList2 = this.GetUpgradeIndexList(engine_UPGRADE_CATEGORY);
			for (int i = 0; i <= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL; i++)
			{
				upgradeIndexList2[i] = upgradeIndexList[i];
			}
		}
		CarEngine component2 = carAttributeObj.GetComponent<CarEngine>();
		component2.SetupEngineUpgrades(Profile.Instance.Recipe, false);
		global::UnityEngine.Object.Destroy(gameObject);
	}

	// Token: 0x040002D7 RID: 727
	public static readonly int MAXIMUM_UPGRADE_LEVEL = 4;

	// Token: 0x040002D8 RID: 728
	public CarEngineUpgrade.EngineUpgradeValue[] _engineUpgrade;

	// Token: 0x040002D9 RID: 729
	public CarEngineUpgrade.IntakeUpgradeValue[] _intakeUpgrade;

	// Token: 0x040002DA RID: 730
	public CarEngineUpgrade.ExhaustUpgradeValue[] _exhaustUpgrade;

	// Token: 0x040002DB RID: 731
	public CarEngineUpgrade.GearboxUpgradeValue[] _gearboxUpgrade;

	// Token: 0x040002DC RID: 732
	public CarEngineUpgrade.FlywheelUpgradeValue[] _flywheelUpgrade;

	// Token: 0x040002DD RID: 733
	public CarEngineUpgrade.TireUpgradeValue[] _tireUpgrade;

	// Token: 0x040002DE RID: 734
	public CarEngineUpgrade.BodyUpgradeValue[] _bodyUpgrade;

	// Token: 0x040002DF RID: 735
	public CarEngineUpgrade.NosUpgradeValue[] _nosUpgrade;

	// Token: 0x040002E0 RID: 736
	public CarEngineUpgrade.SuspensionUpgradeValue[] _suspensionUpgrade;

	// Token: 0x040002E1 RID: 737
	private Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> _upgradeIndexList = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int>();

	// Token: 0x02000070 RID: 112
	[global::System.Serializable]
	public class UpgradeAttributes
	{
		// Token: 0x06000357 RID: 855 RVA: 0x000149E0 File Offset: 0x00012BE0
		public int GetHardCurrency(CarClass.CAR_CLASS carClass, int upgradeIndex, float eliteCarModifier = 0f)
		{
			int num = this.GetSaleHardCurrency(carClass);
			num = ((num == 0) ? Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._hardCurrency) : num);
			float num2 = 1f - Tuning.Instance.PUHardCurDiscPerUpgradeLevel(upgradeIndex);
			if (PremiumAccountManager.Instance.IsMember())
			{
				num2 += Tuning.Instance.PremiumAccountDiscount;
			}
			num2 = Mathf.Min(num2, 0.99f);
			float num3 = Mathf.Min(eliteCarModifier, 0.99f);
			int num4 = Mathf.RoundToInt(Mathf.Min((float)num * (1f - num2), this._hardCurrency * (1f - num3)));
			return Mathf.Max(1, num4);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00014A90 File Offset: 0x00012C90
		public int GetSoftCurrency(CarClass.CAR_CLASS carClass, int upgradeIndex, float eliteCarModifier = 0f)
		{
			int num = this.GetSaleSoftCurrency(carClass);
			num = ((num == 0) ? Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._softCurrency) : num);
			float num2 = 1f - Tuning.Instance.PUSoftCurDiscPerUpgradeLevel(upgradeIndex);
			if (PremiumAccountManager.Instance.IsMember())
			{
				num2 += Tuning.Instance.PremiumAccountDiscount;
			}
			num2 = Mathf.Min(num2, 0.99f);
			float num3 = Mathf.Min(eliteCarModifier, 0.99f);
			int num4 = Mathf.RoundToInt(Mathf.Min((float)num * (1f - num2), this._softCurrency * (1f - num3)));
			return Mathf.Max(1, num4);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00014B40 File Offset: 0x00012D40
		public int GetOrigHardCurrency(CarClass.CAR_CLASS carClass)
		{
			return Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._hardCurrency);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00014B5C File Offset: 0x00012D5C
		public int GetOrigSoftCurrency(CarClass.CAR_CLASS carClass)
		{
			return Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._softCurrency);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00014B78 File Offset: 0x00012D78
		public bool OnSoftCurrencySale(CarClass.CAR_CLASS carClass)
		{
			return this._saleSoftCurrency != 0f || Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass) != 1f;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00014BB0 File Offset: 0x00012DB0
		public bool OnHardCurrencySale(CarClass.CAR_CLASS carClass)
		{
			return this._saleHardCurrency != 0f || Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass) != 1f;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00014BE8 File Offset: 0x00012DE8
		private int GetSaleHardCurrency(CarClass.CAR_CLASS carClass)
		{
			if (this._saleHardCurrency != 0f)
			{
				return Mathf.RoundToInt(Tuning.Instance.PUHardCurCarClassMultiplier[(int)carClass] * this._saleHardCurrency);
			}
			if (Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass) != 1f)
			{
				return Mathf.RoundToInt((float)this.GetOrigHardCurrency(carClass) * Tuning.Instance.PUHardCurDiscPerCarClass((int)carClass));
			}
			return 0;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00014C50 File Offset: 0x00012E50
		private int GetSaleSoftCurrency(CarClass.CAR_CLASS carClass)
		{
			if (this._saleSoftCurrency != 0f)
			{
				return Mathf.RoundToInt(Tuning.Instance.PUSoftCurCarClassMultiplier[(int)carClass] * this._saleSoftCurrency);
			}
			if (Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass) != 1f)
			{
				return Mathf.RoundToInt((float)this.GetOrigSoftCurrency(carClass) * Tuning.Instance.PUSoftCurDiscPerCarClass((int)carClass));
			}
			return 0;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00014CB8 File Offset: 0x00012EB8
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00014CC0 File Offset: 0x00012EC0
		public float BaseHardCurrency
		{
			get
			{
				return this._hardCurrency;
			}
			set
			{
				this._hardCurrency = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00014CCC File Offset: 0x00012ECC
		// (set) Token: 0x06000362 RID: 866 RVA: 0x00014CD4 File Offset: 0x00012ED4
		public float BaseSoftCurrency
		{
			get
			{
				return this._softCurrency;
			}
			set
			{
				this._softCurrency = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00014CE0 File Offset: 0x00012EE0
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00014CE8 File Offset: 0x00012EE8
		public float BaseSaleHardCurrency
		{
			get
			{
				return this._saleHardCurrency;
			}
			set
			{
				this._saleHardCurrency = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00014CF4 File Offset: 0x00012EF4
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00014CFC File Offset: 0x00012EFC
		public float BaseSaleSoftCurrency
		{
			get
			{
				return this._saleSoftCurrency;
			}
			set
			{
				this._saleSoftCurrency = value;
			}
		}

		// Token: 0x040002E2 RID: 738
		public string _description;

		// Token: 0x040002E3 RID: 739
		[SerializeField]
		private float _hardCurrency;

		// Token: 0x040002E4 RID: 740
		[SerializeField]
		private float _softCurrency;

		// Token: 0x040002E5 RID: 741
		[SerializeField]
		private float _saleHardCurrency;

		// Token: 0x040002E6 RID: 742
		[SerializeField]
		private float _saleSoftCurrency;

		// Token: 0x040002E7 RID: 743
		public int _deliveryTime = 300;

		// Token: 0x040002E8 RID: 744
		internal int StartDeliveryTime;

		// Token: 0x040002E9 RID: 745
		internal bool _HasBeenDelivered;
	}

	// Token: 0x02000071 RID: 113
	[global::System.Serializable]
	public class EngineUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002EA RID: 746
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE;

		// Token: 0x040002EB RID: 747
		public float _torqueIncrease;

		// Token: 0x040002EC RID: 748
		public float _redZoneIncrease;

		// Token: 0x040002ED RID: 749
		public string _engineSoundModFileName;

		// Token: 0x040002EE RID: 750
		public float _engineSoundVolume;
	}

	// Token: 0x02000072 RID: 114
	[global::System.Serializable]
	public class IntakeUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002EF RID: 751
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE;

		// Token: 0x040002F0 RID: 752
		public float _torqueIncrease;
	}

	// Token: 0x02000073 RID: 115
	[global::System.Serializable]
	public class ExhaustUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002F1 RID: 753
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST;

		// Token: 0x040002F2 RID: 754
		public float _torqueIncrease;
	}

	// Token: 0x02000074 RID: 116
	[global::System.Serializable]
	public class GearboxUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002F3 RID: 755
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX;

		// Token: 0x040002F4 RID: 756
		public float _differentialRatioIncrease;

		// Token: 0x040002F5 RID: 757
		public float _shiftWindowPercentageIncrease;

		// Token: 0x040002F6 RID: 758
		public float _startShiftWindowPercentageIncrease;
	}

	// Token: 0x02000075 RID: 117
	[global::System.Serializable]
	public class FlywheelUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002F7 RID: 759
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL;

		// Token: 0x040002F8 RID: 760
		public float _flywheelShiftDelayDecrease;
	}

	// Token: 0x02000076 RID: 118
	[global::System.Serializable]
	public class TireUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002F9 RID: 761
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.TIRES;

		// Token: 0x040002FA RID: 762
		public float _frictionCoefficientIncrease;

		// Token: 0x040002FB RID: 763
		public float _driftEBrakeDecPercentage;

		// Token: 0x040002FC RID: 764
		public float _launchBrakingForceDecPercentage;

		// Token: 0x040002FD RID: 765
		public float _perfectLaunchBoostIncPercentage;
	}

	// Token: 0x02000077 RID: 119
	[global::System.Serializable]
	public class BodyUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x040002FE RID: 766
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.BODY;

		// Token: 0x040002FF RID: 767
		public float _weightDecrease;
	}

	// Token: 0x02000078 RID: 120
	[global::System.Serializable]
	public class NosUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000300 RID: 768
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS;

		// Token: 0x04000301 RID: 769
		public float _torqueIncrease;

		// Token: 0x04000302 RID: 770
		public float _durationIncrease;
	}

	// Token: 0x02000079 RID: 121
	[global::System.Serializable]
	public class SuspensionUpgradeValue : CarEngineUpgrade.UpgradeAttributes
	{
		// Token: 0x04000303 RID: 771
		public const CarDB.ENGINE_UPGRADE_CATEGORY _category = CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION;

		// Token: 0x04000304 RID: 772
		public float _driftGreenWindowPercentageIncrease;

		// Token: 0x04000305 RID: 773
		public float _driftEBrakeMultiplierPercentageDecrease;

		// Token: 0x04000306 RID: 774
		public float _pitchAngleDecrease;

		// Token: 0x04000307 RID: 775
		public float _rollAngleDecrease;

		// Token: 0x04000308 RID: 776
		public float _animationWeighting = 1f;
	}
}
