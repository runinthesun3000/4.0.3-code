using System;
using EB;
using UnityEngine;

// Token: 0x020002A0 RID: 672
public class CarStatsDisplayHelper : MonoBehaviour
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06001321 RID: 4897 RVA: 0x0007978C File Offset: 0x0007798C
	// (set) Token: 0x06001322 RID: 4898 RVA: 0x00079794 File Offset: 0x00077994
	public static CarStatsDisplayHelper Instance { get; private set; }

	// Token: 0x06001323 RID: 4899 RVA: 0x0007979C File Offset: 0x0007799C
	private void Awake()
	{
		CarStatsDisplayHelper.Instance = this;
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x000797A4 File Offset: 0x000779A4
	public void Init()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this.carEngine = gameObject.GetComponentInChildren<CarEngine>();
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x000797C8 File Offset: 0x000779C8
	public void Deinit()
	{
		this.carEngine = null;
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x000797D4 File Offset: 0x000779D4
	public int GetPI(string carName, string carId, int carHash)
	{
		CarDB.Recipe recipe = Profile.Instance.GetRecipe(carId, carHash);
		if (recipe != null && recipe.quartermile != 0f)
		{
			return this.GetPIFromRecipe(recipe);
		}
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x00079864 File Offset: 0x00077A64
	public int GetStockPI(string carName)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x000798C8 File Offset: 0x00077AC8
	public int GetMaxPI(CarDB.CarMetaData carMd)
	{
		string text = ((carMd.carClass != 5) ? carMd.prestigeUpgradeList[carMd.prestigeUpgradeList.Count - 1] : carMd.name);
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(text, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00079934 File Offset: 0x00077B34
	public int GetMaxPiForDefaultClass(CarDB.CarMetaData carMd)
	{
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(carMd.name, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00079974 File Offset: 0x00077B74
	public int GetMaxPIForPrestigeCar(CarManager.CarRecord record)
	{
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(record.recipe.PrestigeCar, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x000799B8 File Offset: 0x00077BB8
	public int GetPIAfterUpgrade(CarDB.Recipe recipe)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
		float num = 0f;
		float num2 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		return this.GetPI(num2, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x00079A00 File Offset: 0x00077C00
	public float GetAdjustedQuarterMileTime(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (raceData.LaunchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (raceData.ShiftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (raceData.DriftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		if (recipe != null)
		{
			return recipe.quartermile;
		}
		return raceData.aiTargetTime;
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x00079B2C File Offset: 0x00077D2C
	public int GetPIFromRecipe(CarDB.Recipe recipe)
	{
		return this.GetPI(recipe.quartermile, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x00079B58 File Offset: 0x00077D58
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		return this.GetAdjustedPIFromRecipe(recipe, raceData.LaunchDifficulty, raceData.ShiftDifficulty, raceData.DriftDifficulty);
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x00079B80 File Offset: 0x00077D80
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY difficulty)
	{
		return this.GetAdjustedPIFromRecipe(recipe, difficulty, difficulty, difficulty);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x00079B8C File Offset: 0x00077D8C
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY launchDifficulty, UserSettings.DIFFICULTY shiftDifficulty, UserSettings.DIFFICULTY driftDifficulty)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		return this.GetPI(recipe.quartermile, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x00079CB4 File Offset: 0x00077EB4
	public int GetPI(float quartermile, float suspensionUpgradeIndex, float tireUpgradeIndex)
	{
		int num = 1800 - (int)(quartermile * 100f) + (int)(suspensionUpgradeIndex * Tuning.Instance.PiSuspensionUpgradeMultiplier + tireUpgradeIndex * Tuning.Instance.PiTireUpgradeMultiplier);
		return Mathf.Max(num, 100);
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x00079CF4 File Offset: 0x00077EF4
	public int GetGrip()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = 4000f / stockWeightInKg;
		float launchBrakingForceDecPercentage = this.carEngine.CarBrake.LaunchBrakingForceDecPercentage;
		float driftEBrakeDecPercentage = this.carEngine.CarBrake.DriftEBrakeDecPercentage;
		float perfectLaunchBoostIncPercentage = this.carEngine.CarNOS.PerfectLaunchBoostIncPercentage;
		float num2 = this.carEngine.CarWheels.FrictionCoefficient * 33.3333f * (num + launchBrakingForceDecPercentage + driftEBrakeDecPercentage + perfectLaunchBoostIncPercentage);
		return (int)num2;
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x00079D98 File Offset: 0x00077F98
	public int GetHP(float quarterMileTime)
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarTorque carTorque = this.carEngine.CarTorque;
		CarNOS carNOS = this.carEngine.CarNOS;
		float totalTorqueIncrease = carNOS.GetTotalTorqueIncrease();
		float totalDurationIncrease = carNOS.GetTotalDurationIncrease();
		float num = totalTorqueIncrease * totalDurationIncrease / quarterMileTime * 0.5f;
		float stockTorqueInLbFt = carTorque.GetStockTorqueInLbFt(5252f);
		float torqueUpgradeIncrease = carTorque.GetTorqueUpgradeIncrease();
		return Mathf.FloorToInt(stockTorqueInLbFt + (torqueUpgradeIncrease + num) * Tuning.Instance.EnginePowerMagicMultiplier);
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x00079E28 File Offset: 0x00078028
	public int GetWeight()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarWeight carWeight = this.carEngine.CarWeight;
		float totalWeightInKg = carWeight.TotalWeightInKg;
		return (int)totalWeightInKg;
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x00079E70 File Offset: 0x00078070
	public int GetGearBox()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarGear carGear = this.carEngine.CarGear;
		CarDifferential carDifferential = this.carEngine.CarDifferential;
		float flywheelShiftDelay = carGear.FlywheelShiftDelay;
		float differentialRatioStock = carDifferential.DifferentialRatioStock;
		float num = Mathf.Abs(carDifferential.DifferentialRatioIncrease);
		float num2 = differentialRatioStock + num + Tuning.Instance.MaxFlywheelShiftDelay / flywheelShiftDelay;
		return (int)(num2 * 100f);
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x00079EF0 File Offset: 0x000780F0
	public int GetSuspension(int upgradeLevel)
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = Tuning.Instance.MinWeightStatValue * (float)Tuning.Instance.SuspensionUIUpgradeMultiplier / stockWeightInKg;
		float ebrakeMultiplierPercentageDecrease = this.carEngine.CarBrake.EBrakeMultiplierPercentageDecrease;
		return (int)((float)Tuning.Instance.SuspensionUIUpgradeMultiplier * ebrakeMultiplierPercentageDecrease + num);
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x00079F70 File Offset: 0x00078170
	public int GetPerformanceStat(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, float quarterMileTime, int suspensionUpgradeLevel)
	{
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			return this.GetGrip();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			return this.GetHP(quarterMileTime);
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			return this.GetWeight();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			return this.GetGearBox();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			return this.GetSuspension(suspensionUpgradeLevel);
		default:
			global::EB.Debug.LogError("Unknown performance upgrade type", new object[0]);
			return 0;
		}
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x00079FD4 File Offset: 0x000781D4
	public float GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, int val)
	{
		float num = 0f;
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			num = (float)val / Tuning.Instance.MaxGripStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			num = (float)val / Tuning.Instance.MaxPowerStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			num = (Tuning.Instance.MaxWeightStatValue - (float)val) / (Tuning.Instance.MaxWeightStatValue - Tuning.Instance.MinWeightStatValue);
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			num = (float)val / Tuning.Instance.MaxGearBoxStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			num = (float)val / Tuning.Instance.MaxSuspensionStatValue;
			break;
		default:
			global::EB.Debug.LogError("Unknown performance bar type!!!", new object[0]);
			break;
		}
		return Mathf.Clamp01(num);
	}

	// Token: 0x04001320 RID: 4896
	private CarEngine carEngine;
}
