using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000150 RID: 336
[MenuItem(Path = "Conditions/Player Won Race")]
public class SequenceCondition_PlayerWonRace : Condition
{
	// Token: 0x0600072D RID: 1837 RVA: 0x0002B088 File Offset: 0x00029288
	public override bool Update()
	{
		if (RaceManager.Instance.HasPlayerWon())
		{
			this.PlayerWon.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.PlayerLost.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000708 RID: 1800
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x04000709 RID: 1801
	[Trigger(EditorName = "Player Won")]
	public Trigger PlayerWon = new Trigger();

	// Token: 0x0400070A RID: 1802
	[Trigger(EditorName = "Player Lost")]
	public Trigger PlayerLost = new Trigger();
}
