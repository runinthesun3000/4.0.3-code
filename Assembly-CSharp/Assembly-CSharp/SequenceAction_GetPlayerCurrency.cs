using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C1 RID: 193
[MenuItem(Path = "Actions/Get Player Currency")]
public class SequenceAction_GetPlayerCurrency : EB.Sequence.Runtime.Action
{
	// Token: 0x06000577 RID: 1399 RVA: 0x000222C4 File Offset: 0x000204C4
	[Entry]
	public void In()
	{
		this.SoftCurrency.Value = (float)Profile.Instance.SoftCurrency;
		this.CarTokens.Value = (float)Setup.Instance.InventoryListener.NumCarTokens;
		this.Out.Invoke();
	}

	// Token: 0x04000514 RID: 1300
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable SoftCurrency = new Variable();

	// Token: 0x04000515 RID: 1301
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable CarTokens = new Variable();

	// Token: 0x04000516 RID: 1302
	[Trigger]
	public Trigger Out = new Trigger();
}
