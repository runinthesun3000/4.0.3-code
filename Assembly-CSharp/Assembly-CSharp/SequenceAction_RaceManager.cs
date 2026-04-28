using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E7 RID: 231
[MenuItem(Path = "Actions/Race Manager")]
public class SequenceAction_RaceManager : EB.Sequence.Runtime.Action
{
	// Token: 0x0600060F RID: 1551 RVA: 0x000257D4 File Offset: 0x000239D4
	[Entry]
	public void StartRace()
	{
		RaceManager.Instance.StartRace();
		this.Activate();
		this.OnRaceStarted.Invoke();
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x000257F4 File Offset: 0x000239F4
	[Entry]
	public void PlayerEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._PlayerCar.Value);
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00025810 File Offset: 0x00023A10
	[Entry]
	public void AiEndRace()
	{
		RaceManager.Instance.EndRace((GameObject)this._AiCar.Value);
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0002582C File Offset: 0x00023A2C
	[Entry]
	public void IncrementTotalGatesPassed()
	{
		RaceManager.Instance.IncrementTotalGatesPassed();
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x00025838 File Offset: 0x00023A38
	[Entry]
	public void ResetRace()
	{
		RaceManager.Instance.ResetRace();
		if (Setup.Instance.RestartRace)
		{
			this.OnRaceRestarted.Invoke();
		}
		else
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			RaceDB.RACE_MODE raceMode = raceDB.raceMode;
			if (raceMode != RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceManager.Instance.AiCarRecipe = null;
			}
			if (raceDB.PlayerCarType != RaceDB.CAR_TYPE.MANAGER)
			{
				RaceManager.Instance.PlayerCarRecipe = null;
			}
			RaceManager.Instance.AiName = string.Empty;
			this.OnRaceReset.Invoke();
		}
		Setup.Instance.Restarted();
	}

	// Token: 0x04000588 RID: 1416
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _PlayerCar = Variable.Null;

	// Token: 0x04000589 RID: 1417
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _AiCar = Variable.Null;

	// Token: 0x0400058A RID: 1418
	[Trigger]
	public Trigger OnRaceStarted = new Trigger();

	// Token: 0x0400058B RID: 1419
	[Trigger]
	public Trigger OnRaceReset = new Trigger();

	// Token: 0x0400058C RID: 1420
	[Trigger]
	public Trigger OnRaceRestarted = new Trigger();
}
