using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F2 RID: 242
[MenuItem(Path = "Actions/Set Value to Number")]
public class SequenceAction_SetValueToNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x06000755 RID: 1877 RVA: 0x00025114 File Offset: 0x00023314
	[Entry]
	public void Set()
	{
		float num = (float)this.ToThisNumber.Value;
		if (this.clamp)
		{
			num = Mathf.Clamp(num, this.minValue, this.maxValue);
		}
		this.SetThisNumber.Value = num;
		this.Finished.Invoke();
	}

	// Token: 0x04000488 RID: 1160
	[Variable(ExpectedType = typeof(float))]
	public Variable SetThisNumber = Variable.Null;

	// Token: 0x04000489 RID: 1161
	[Variable(ExpectedType = typeof(float))]
	public Variable ToThisNumber = Variable.Null;

	// Token: 0x0400048A RID: 1162
	[Property]
	public bool clamp;

	// Token: 0x0400048B RID: 1163
	[Property]
	public float minValue;

	// Token: 0x0400048C RID: 1164
	[Property]
	public float maxValue;

	// Token: 0x0400048D RID: 1165
	[Trigger]
	public Trigger Finished = new Trigger();
}
