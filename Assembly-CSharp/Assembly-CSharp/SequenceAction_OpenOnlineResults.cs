using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DA RID: 218
[MenuItem(Path = "Actions/Open Online Results")]
public class SequenceAction_OpenOnlineResults : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005EF RID: 1519 RVA: 0x00024784 File Offset: 0x00022984
	[Entry]
	public void Open()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("OnlineResultsUI", false);
		if (gameObject != null)
		{
			OnlineResultsUI component = gameObject.GetComponent<OnlineResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(OnlineResultsUI.ONLINE_RESULT_ACTION resultAction)
				{
					if (resultAction == OnlineResultsUI.ONLINE_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
					}
					else
					{
						this.RestartOnlineRace();
					}
				};
				return;
			}
			global::EB.Debug.LogWarning("Cannot find screen script in object!", new object[0]);
		}
		else
		{
			global::EB.Debug.LogWarning("ScreenManager returned a null object!", new object[0]);
		}
		this.OnNext.Invoke();
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00024804 File Offset: 0x00022A04
	private void RestartOnlineRace()
	{
		bool flag = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE && Tuning.Instance.UseOnlineFuel;
		bool flag2;
		if (flag)
		{
			flag2 = Profile.Instance.UseOnlineFuel(1, Profile.Instance.CurrentRaceId);
		}
		else
		{
			flag2 = Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId);
		}
		if (flag2)
		{
			OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.LOST;
			Setup.Instance.Restart();
		}
	}

	// Token: 0x04000566 RID: 1382
	[Trigger]
	public Trigger OnNext = new Trigger();
}
