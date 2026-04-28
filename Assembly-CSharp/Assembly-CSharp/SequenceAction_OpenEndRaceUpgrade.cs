using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D8 RID: 216
[MenuItem(Path = "Actions/Open End Race Upgrades")]
public class SequenceAction_OpenEndRaceUpgrade : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005EA RID: 1514 RVA: 0x00024510 File Offset: 0x00022710
	[Entry]
	public void Open()
	{
		if (RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.DAILY)
		{
			this.OnNext.Invoke();
			AudioControl.Pause(false);
			return;
		}
		if (this.RaceIndex != null && this.RaceIndex.Value != null && RaceManager.Instance.RaceData.raceMode == RaceDB.RACE_MODE.STORY && (int)this.RaceIndex.Value >= 8)
		{
			this.OnNext.Invoke();
			AudioControl.Pause(false);
			return;
		}
		GameObject gameObject = (GameObject)this.PlayerCar.Value;
		if (gameObject != null)
		{
			CarEngineUpgrade component = gameObject.GetComponent<CarEngineUpgrade>();
			int length = Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)).Length;
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				int upgrade = Profile.Instance.Recipe.GetUpgrade((CarDB.ENGINE_UPGRADE_CATEGORY)i);
				int num2 = component.TotalUpgrades((CarDB.ENGINE_UPGRADE_CATEGORY)i) - 1;
				if (upgrade >= num2)
				{
					num++;
				}
			}
			if (num >= length)
			{
				this.OnNext.Invoke();
				AudioControl.Pause(false);
				return;
			}
		}
		PerformanceUpgradeUI.IsFromRaceComplete = true;
		GameObject gameObject2 = ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		if (gameObject2 != null)
		{
			ScreenManager.Instance.DisplayLoadingScreen(false, "ResetGarage");
			PerformanceUpgradeUI component2 = gameObject2.GetComponent<PerformanceUpgradeUI>();
			if (component2 != null)
			{
				component2.OnNextCallback = delegate
				{
					ScreenManager.Instance.DisplayLoadingScreen(true, "ResetGarage");
					this.OnNext.Invoke();
					AudioControl.Pause(false);
				};
			}
			else
			{
				global::EB.Debug.LogWarning("Cannot find screen script in object!", new object[0]);
			}
		}
		else
		{
			ScreenManager.Instance.DisplayLoadingScreen(true, "ResetGarage");
			global::EB.Debug.LogWarning("ScreenManager returned a null object!", new object[0]);
		}
	}

	// Token: 0x04000561 RID: 1377
	[Trigger]
	public Trigger OnNext = new Trigger();

	// Token: 0x04000562 RID: 1378
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable PlayerCar = Variable.Null;

	// Token: 0x04000563 RID: 1379
	[Variable(ExpectedType = typeof(object), Direction = Direction.In)]
	public Variable RaceIndex = Variable.Null;
}
