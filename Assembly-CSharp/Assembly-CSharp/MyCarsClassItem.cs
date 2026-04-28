using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002A6 RID: 678
public class MyCarsClassItem : MonoBehaviour
{
	// Token: 0x06001368 RID: 4968 RVA: 0x0007BBA8 File Offset: 0x00079DA8
	private void Awake()
	{
		this.grid = Util.FindComponent<UIGrid>(base.gameObject);
		this.label = Util.GetObjectExactMatch(base.gameObject, "Label").GetComponent<UILabel>();
		this.TierLabel = Util.GetObjectExactMatch(base.gameObject, "TierLabel");
		this.count = 0;
		this.selectedIndex = 0;
		this.currentlyLoadedIndex = 0;
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x0007BC0C File Offset: 0x00079E0C
	private void Start()
	{
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x0007BC10 File Offset: 0x00079E10
	private void Update()
	{
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x0007BC14 File Offset: 0x00079E14
	public int GetCarCount()
	{
		return this.count;
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x0007BC1C File Offset: 0x00079E1C
	public int GetSelectedIndex()
	{
		return this.selectedIndex;
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x0007BC24 File Offset: 0x00079E24
	public int GetCurrentlyLoadedIndex()
	{
		return this.currentlyLoadedIndex;
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x0007BC2C File Offset: 0x00079E2C
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return b.carMetaData.sortPriority - a.carMetaData.sortPriority;
	}

	// Token: 0x0600136F RID: 4975 RVA: 0x0007BC48 File Offset: 0x00079E48
	public static int SortByPI(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return CarStatsDisplayHelper.Instance.GetPIFromRecipe(b.record.recipe) - CarStatsDisplayHelper.Instance.GetPIFromRecipe(a.record.recipe);
	}

	// Token: 0x06001370 RID: 4976 RVA: 0x0007BC80 File Offset: 0x00079E80
	public void Init(MyCarsUI parentScreen, CarClass.CAR_CLASS carClass, bool showSelectedCar)
	{
		base.StartCoroutine("InitInternal", new MyCarsClassItem.InitData
		{
			Parent = parentScreen,
			CarClass = carClass,
			ShowSelected = showSelectedCar
		});
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x0007BCB8 File Offset: 0x00079EB8
	private IEnumerator InitInternal(MyCarsClassItem.InitData data)
	{
		this.label.text = ((int)(data.CarClass + 1)).ToString();
		string tierlabeltext = Localizer.Format("ID_UI_MYCAR_CLASSITEM_TITLE", new object[] { this.label.text });
		UIUtils.SetLabelContents(this.TierLabel, tierlabeltext);
		int tierIndex = (int)data.CarClass;
		tierIndex = Mathf.Clamp(tierIndex, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject iconFlag = Util.GetObjectExactMatch(base.gameObject, "iconFlag");
		if (iconFlag != null)
		{
			UISprite icon = iconFlag.GetComponent<UISprite>();
			icon.color = Tuning.Instance.TierColors[tierIndex];
		}
		int counter = 0;
		List<MyCarsCarItem.MyCarInfo> infos = new List<MyCarsCarItem.MyCarInfo>();
		bool includeDefaultCar = Tuning.Instance.ShowDefaultCarAsOwned;
		List<CarDB.CarMetaData> cars = new List<CarDB.CarMetaData>();
		List<CarDB.CarMetaData> totalCars = CarDB.GetCarDataForClass(data.CarClass);
		for (int i = 0; i < totalCars.Count; i++)
		{
			cars.Add(totalCars[i]);
		}
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (CarManager.CarRecord carRecord in ownedCars)
		{
			CarDB.CarMetaData ownedCarOrigMetadata = CarDB.GetCarMetaData(carRecord.recipe.hash);
			if (carRecord.recipe.CarClass == data.CarClass && ownedCarOrigMetadata.carClass != (int)carRecord.recipe.CarClass)
			{
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"-----------------Adding ",
					carRecord.recipe.Name,
					" ---for car class: ",
					data.CarClass
				}), new object[0]);
				cars.Add(CarDB.GetCarMetaData(carRecord.recipe.hash));
			}
		}
		for (int j = 0; j < ownedCars.Count; j++)
		{
			MyCarsCarItem.MyCarInfo info = new MyCarsCarItem.MyCarInfo();
			info.record = ownedCars[j];
			info.state = MyCarsCarItem.MyCarInfo.CarState.Owned;
			for (int k = 0; k < cars.Count; k++)
			{
				if (cars[k].hash == ownedCars[j].recipe.hash && ownedCars[j].recipe.CarClass == data.CarClass)
				{
					global::EB.Debug.LogWarning("-------ADDING: " + cars[k].friendlyName, new object[0]);
					info.carMetaData = cars[k];
					if (CarDB.GetDefaultCarRecipeHash() == ownedCars[j].recipe.hash)
					{
						includeDefaultCar = false;
					}
					break;
				}
			}
			if (info.carMetaData != null)
			{
				bool isSelected = Profile.Instance.ActiveRecipeHash == info.record.recipe.hash && Profile.Instance.ActiveCarId == info.record.carId;
				if (isSelected)
				{
					if (!data.ShowSelected)
					{
						goto IL_04BF;
					}
					info.state = MyCarsCarItem.MyCarInfo.CarState.Selected;
				}
				infos.Add(info);
				counter++;
			}
			IL_04BF:;
		}
		int l = 0;
		while (l < cars.Count)
		{
			MyCarsCarItem.MyCarInfo info2 = new MyCarsCarItem.MyCarInfo();
			info2.carMetaData = cars[l];
			bool isSelected2 = Profile.Instance.Recipe.Name == cars[l].name && Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)cars[l].carClass;
			bool isOwned = false;
			bool isElitePrestige = false;
			List<CarManager.CarRecord> records = CarManager.Instance.GetCars(info2.carMetaData.hash, data.CarClass);
			foreach (CarManager.CarRecord record in records)
			{
				if (!record.recipe.IsEliteCar())
				{
					isOwned = true;
					break;
				}
				if (record.recipe.CarClass != (CarClass.CAR_CLASS)info2.carMetaData.carClass)
				{
					isElitePrestige = true;
				}
			}
			if (includeDefaultCar && info2.carMetaData.hash == CarDB.GetDefaultCarRecipeHash() && Profile.Instance.Recipe.CarClass == data.CarClass)
			{
				info2.state = ((!isSelected2) ? MyCarsCarItem.MyCarInfo.CarState.Owned : MyCarsCarItem.MyCarInfo.CarState.Selected);
				goto IL_076B;
			}
			if (!isOwned)
			{
				if (!isElitePrestige)
				{
					if ((!info2.carMetaData.isHidden || DebugMenu.debugUnlock) && !info2.carMetaData.isPrestige)
					{
						if (!info2.carMetaData.isUsed || DebugMenu.debugUnlock)
						{
							bool isLocked = !UnlocksManager.Instance.IsUnlocked(info2.carMetaData.name);
							info2.state = ((!isLocked) ? MyCarsCarItem.MyCarInfo.CarState.Unselected : MyCarsCarItem.MyCarInfo.CarState.Locked);
							goto IL_076B;
						}
					}
				}
			}
			IL_07BA:
			l++;
			continue;
			IL_076B:
			info2.record = new CarManager.CarRecord();
			info2.record.recipe = CarDB.GetRecipe(info2.carMetaData);
			infos.Add(info2);
			counter++;
			goto IL_07BA;
		}
		infos.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(MyCarsClassItem.SortByPI));
		this.count = infos.Count;
		for (int m = 0; m < infos.Count; m++)
		{
			MyCarsCarItem.MyCarInfo info3 = infos[m];
			if (info3.state == MyCarsCarItem.MyCarInfo.CarState.Selected)
			{
				this.selectedIndex = m;
				break;
			}
		}
		float repositionTimer = 0f;
		this.currentlyLoadedIndex = 0;
		while (this.currentlyLoadedIndex < infos.Count)
		{
			if (!infos[this.currentlyLoadedIndex].carMetaData.HasNoCost() || infos[this.currentlyLoadedIndex].carMetaData.IsGachaOnly())
			{
				this.CreateItem(this.currentlyLoadedIndex, infos[this.currentlyLoadedIndex], data.Parent);
				if (this.currentlyLoadedIndex % Tuning.Instance.MyCarsBatchSize == 0)
				{
					repositionTimer += Tuning.Instance.MyCarsBatchDelay;
					if (repositionTimer > Tuning.Instance.MyCarsRepositionDelay)
					{
						repositionTimer = 0f;
						this.grid.Reposition();
					}
					yield return new WaitForSeconds(Tuning.Instance.MyCarsBatchDelay);
				}
			}
			this.currentlyLoadedIndex++;
		}
		if (counter == 0)
		{
			int remainder = counter % this.grid.maxPerLine;
			for (int n = 0; n < this.grid.maxPerLine - remainder; n++)
			{
				MyCarsCarItem.MyCarInfo info4 = new MyCarsCarItem.MyCarInfo();
				info4.carMetaData = new CarDB.CarMetaData
				{
					friendlyName = "ID_UI_MYCAR_PADDED_ITEM"
				};
				info4.state = MyCarsCarItem.MyCarInfo.CarState.Unknown;
				this.CreateItem(counter + n, info4, data.Parent);
			}
		}
		this.grid.Reposition();
		yield break;
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x0007BCE4 File Offset: 0x00079EE4
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info, MyCarsUI parentScreen)
	{
		GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = new Vector3(0f, -1000f, -5f);
		MyCarsCarItem component = gameObject.GetComponent<MyCarsCarItem>();
		if (component != null)
		{
			component.Init(parentScreen, info);
		}
	}

	// Token: 0x0400135D RID: 4957
	public GameObject carItemPrefab;

	// Token: 0x0400135E RID: 4958
	private UIGrid grid;

	// Token: 0x0400135F RID: 4959
	private UILabel label;

	// Token: 0x04001360 RID: 4960
	private GameObject TierLabel;

	// Token: 0x04001361 RID: 4961
	private int count;

	// Token: 0x04001362 RID: 4962
	private int selectedIndex;

	// Token: 0x04001363 RID: 4963
	private int currentlyLoadedIndex;

	// Token: 0x020002A7 RID: 679
	private class InitData
	{
		// Token: 0x04001364 RID: 4964
		public MyCarsUI Parent;

		// Token: 0x04001365 RID: 4965
		public CarClass.CAR_CLASS CarClass;

		// Token: 0x04001366 RID: 4966
		public bool ShowSelected;
	}
}
