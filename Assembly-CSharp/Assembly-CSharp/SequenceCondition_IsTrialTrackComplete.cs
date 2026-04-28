using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000145 RID: 325
[MenuItem(Path = "Conditions/Is Trial Track Complete")]
public class SequenceCondition_IsTrialTrackComplete : Condition
{
	// Token: 0x06000717 RID: 1815 RVA: 0x0002AA14 File Offset: 0x00028C14
	public override bool Update()
	{
		if (!(Profile.Instance != null) || !(TournamentCarUseTracker.Instance != null) || TournamentManager.Instance.Latest == null)
		{
			return true;
		}
		if (!TournamentManager.Instance.Latest.IsActive() || !TournamentManager.Instance.Latest.isTestTrackEvent)
		{
			this.NoEvent.Invoke();
			return false;
		}
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId))
		{
			this.Complete.Invoke();
			return false;
		}
		this.NotComplete.Invoke();
		return false;
	}

	// Token: 0x040006DF RID: 1759
	[Trigger]
	public Trigger Complete = new Trigger();

	// Token: 0x040006E0 RID: 1760
	[Trigger]
	public Trigger NotComplete = new Trigger();

	// Token: 0x040006E1 RID: 1761
	[Trigger]
	public Trigger NoEvent = new Trigger();
}
