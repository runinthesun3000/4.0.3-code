using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012F RID: 303
[MenuItem(Path = "Conditions/Has Fuel")]
public class SequenceCondition_HasFuel : Condition
{
	// Token: 0x060006E4 RID: 1764 RVA: 0x00029980 File Offset: 0x00027B80
	public override bool Update()
	{
		if (Profile.Instance.Energy > 0)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x0400068E RID: 1678
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x0400068F RID: 1679
	[Trigger]
	public Trigger False = new Trigger();
}
