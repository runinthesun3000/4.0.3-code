using System;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200026A RID: 618
public class DemoUI : MonoBehaviour
{
	// Token: 0x060010B5 RID: 4277 RVA: 0x000659C4 File Offset: 0x00063BC4
	public void OnTutorialOn()
	{
		if (!this.ignoreInput)
		{
			DebugMenu.DeletePlayerPrefs();
			string[] files = Directory.GetFiles(Application.persistentDataPath, "CarThumb_*");
			foreach (string text in files)
			{
				global::EB.Debug.Log("Deleting " + text, new object[0]);
				File.Delete(text);
			}
			DebugSettings.SkipTutorials = false;
			Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
			Setup.Instance.Logout();
			Setup.Instance.Login(false);
			this.ignoreInput = true;
		}
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x00065A54 File Offset: 0x00063C54
	private void OnLoggedIn()
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00065A6C File Offset: 0x00063C6C
	public void OnTutorialOff()
	{
		if (!this.ignoreInput)
		{
			Profile.Instance.LastCompletedTutorialId = 17;
			Setup.Instance.LoadMainScene();
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x00065AA4 File Offset: 0x00063CA4
	public void OnUnlockAll()
	{
		if (!this.ignoreInput)
		{
			List<CarDB.CarMetaData> cars = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData in cars)
			{
				UnlocksManager.Instance.Unlock(carMetaData.name);
			}
			UnlocksManager.UnlockAll();
			Profile.Instance.AddRaceWon("e_story_09");
			Profile.Instance.AddRaceWon("d_story_09");
			Profile.Instance.AddRaceWon("c_story_09");
			Profile.Instance.AddRaceWon("b_story_09");
			Profile.Instance.AddRaceWon("a_story_09");
			Hub.Instance.WalletManager.Credit(50000, "debug");
			Profile.Instance.AddSoftCurrency(1000000);
			Profile.Instance.Save();
			Profile.Instance.LastCompletedTutorialId = 17;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				CarManager.CarRecord record = new CarManager.CarRecord();
				CarDB.Recipe newRecipe = CarDB.GetRecipe("car_attribute_honda_civic_euro2012");
				newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData("car_attribute_honda_civic_euro2012", CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
				record.recipe = newRecipe;
				CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
					Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				}));
				Profile.Instance.CurrentRaceId = "e_drag_ladder_01";
			}
			else
			{
				Setup.Instance.LoadMainScene();
				ScreenManager.Instance.ClosePopup();
			}
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x00065C60 File Offset: 0x00063E60
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00065C78 File Offset: 0x00063E78
	public void OnDrag()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRAG);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00065C98 File Offset: 0x00063E98
	public void OnDrift()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRIFT);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00065CB8 File Offset: 0x00063EB8
	public void OnHeist1()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 1;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00065CE8 File Offset: 0x00063EE8
	public void OnHeist2()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 2;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00065D18 File Offset: 0x00063F18
	public void OnHeist3()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 3;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00065D48 File Offset: 0x00063F48
	public void OnExit()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00065D54 File Offset: 0x00063F54
	private void StartRace(RaceDB.RACE_TYPE raceType)
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoRaceType = (int)raceType;
			Setup.Instance.introDone = true;
			Setup.Instance.LoadMainScene();
		}
	}

	// Token: 0x040010B8 RID: 4280
	private bool ignoreInput;
}
