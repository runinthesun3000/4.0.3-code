using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F1 RID: 241
[MenuItem(Path = "Actions/Set Value")]
public class SequenceAction_SetValue : EB.Sequence.Runtime.Action
{
	// Token: 0x06000753 RID: 1875 RVA: 0x000250B8 File Offset: 0x000232B8
	[Entry]
	public void Set()
	{
		this.Target.Value = (float)this.value;
		this.Finished.Invoke();
	}

	// Token: 0x04000485 RID: 1157
	[Property]
	public int value;

	// Token: 0x04000486 RID: 1158
	[Variable(ExpectedType = typeof(float))]
	public Variable Target = Variable.Null;

	// Token: 0x04000487 RID: 1159
	[Trigger]
	public Trigger Finished = new Trigger();
}
