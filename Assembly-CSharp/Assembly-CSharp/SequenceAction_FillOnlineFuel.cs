using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B8 RID: 184
[MenuItem(Path = "Actions/Fill Online Fuel")]
public class SequenceAction_FillOnlineFuel : EB.Sequence.Runtime.Action
{
	// Token: 0x06000560 RID: 1376 RVA: 0x00021DB4 File Offset: 0x0001FFB4
	[Entry]
	public void Fill()
	{
		if (Profile.Instance != null)
		{
			Profile.Instance.RefillOnlineFuel();
		}
		this.Out.Invoke();
	}

	// Token: 0x040004FA RID: 1274
	[Trigger]
	public Trigger Out = new Trigger();
}
