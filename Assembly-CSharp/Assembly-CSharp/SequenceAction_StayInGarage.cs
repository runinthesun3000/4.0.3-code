using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Actions/Stay In Garage If Race Complete")]
public class SequenceAction_StayInGarage : EB.Sequence.Runtime.Action
{
	// Token: 0x0600065C RID: 1628 RVA: 0x000272CC File Offset: 0x000254CC
	[Entry]
	public void CheckStayInGarage()
	{
		if (this.RaceIdToCheck != string.Empty)
		{
			bool flag = Profile.Instance.IsRaceWon(this.RaceIdToCheck);
			if (flag)
			{
				UserGuideManager.Instance.ShouldStayInGarage = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x040005EF RID: 1519
	[Property]
	public string RaceIdToCheck = string.Empty;

	// Token: 0x040005F0 RID: 1520
	[Trigger(EditorName = "On Checked")]
	public Trigger Out = new Trigger();
}
