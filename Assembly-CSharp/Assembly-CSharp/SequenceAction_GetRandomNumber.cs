using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C3 RID: 195
[MenuItem(Path = "Actions/Get Random Number")]
public class SequenceAction_GetRandomNumber : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057B RID: 1403 RVA: 0x000223E0 File Offset: 0x000205E0
	[Entry]
	public void In()
	{
		this.Number.Value = Mathf.RoundToInt(global::UnityEngine.Random.Range(this.Min, this.Max));
		this.Out.Invoke();
	}

	// Token: 0x0400051A RID: 1306
	[Property]
	public float Min;

	// Token: 0x0400051B RID: 1307
	[Property]
	public float Max = 1f;

	// Token: 0x0400051C RID: 1308
	[Variable(ExpectedType = typeof(float))]
	public Variable Number = new Variable();

	// Token: 0x0400051D RID: 1309
	[Trigger]
	public Trigger Out = new Trigger();
}
