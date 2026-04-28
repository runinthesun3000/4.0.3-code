using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000151 RID: 337
[MenuItem(Path = "Conditions/Player XP")]
public class SequenceCondition_PlayerXP : Condition
{
	// Token: 0x0600072F RID: 1839 RVA: 0x0002B114 File Offset: 0x00029314
	[Entry]
	public void CheckXP()
	{
		int xp = Profile.Instance.XP;
		Debug.Log("XP = " + xp, new object[0]);
		if ((float)xp == this._amount)
		{
			Debug.Log("Invoking Equals", new object[0]);
			this.Equal.Invoke();
		}
		else if ((float)xp < this._amount)
		{
			this.LessThanAmount.Invoke();
		}
		else if ((float)xp > this._amount)
		{
			this.GreaterThanAmount.Invoke();
		}
	}

	// Token: 0x0400070B RID: 1803
	[Property]
	public float _amount;

	// Token: 0x0400070C RID: 1804
	[Trigger]
	public Trigger Equal = new Trigger();

	// Token: 0x0400070D RID: 1805
	[Trigger]
	public Trigger GreaterThanAmount = new Trigger();

	// Token: 0x0400070E RID: 1806
	[Trigger]
	public Trigger LessThanAmount = new Trigger();
}
