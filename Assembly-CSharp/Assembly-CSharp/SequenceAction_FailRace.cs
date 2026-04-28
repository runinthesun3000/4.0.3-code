using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[MenuItem(Path = "Actions/Fail Race")]
public class SequenceAction_FailRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600055D RID: 1373 RVA: 0x00021D24 File Offset: 0x0001FF24
	[Entry]
	public void FailRace()
	{
		RaceManager.Instance.ForceEndRace();
		if (this.TimeScaleOverride > 0f)
		{
			this.setTimeScaleOverride = true;
		}
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00021D48 File Offset: 0x0001FF48
	public override bool Update()
	{
		if (!this.setTimeScaleOverride)
		{
			return false;
		}
		GameObject screen = ScreenManager.Instance.GetScreen("PreResultsUI");
		if (screen == null)
		{
			return false;
		}
		screen.SendMessage("SetTimeScaleOverride", this.TimeScaleOverride);
		this.setTimeScaleOverride = false;
		return true;
	}

	// Token: 0x040004F8 RID: 1272
	[Property]
	public float TimeScaleOverride;

	// Token: 0x040004F9 RID: 1273
	private bool setTimeScaleOverride;
}
