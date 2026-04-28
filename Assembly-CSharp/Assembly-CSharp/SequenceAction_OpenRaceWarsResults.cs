using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DB RID: 219
[MenuItem(Path = "Actions/Open Race Wars Results")]
public class SequenceAction_OpenRaceWarsResults : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005F3 RID: 1523 RVA: 0x000248BC File Offset: 0x00022ABC
	[Entry]
	public void Open()
	{
		global::EB.Debug.Log("About to open the race wars results screen!!!!!!", new object[0]);
		GameObject gameObject = ScreenManager.Instance.OpenScreen("RaceWarsResultsUI", false);
		if (gameObject != null)
		{
			RaceWarsResultsUI component = gameObject.GetComponent<RaceWarsResultsUI>();
			if (component != null)
			{
				component.Callback = delegate(RaceWarsResultsUI.RACEWARS_RESULT_ACTION resultAction)
				{
					if (resultAction == RaceWarsResultsUI.RACEWARS_RESULT_ACTION.NEXT)
					{
						this.OnNext.Invoke();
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
	}

	// Token: 0x04000567 RID: 1383
	[Trigger]
	public Trigger OnNext = new Trigger();
}
