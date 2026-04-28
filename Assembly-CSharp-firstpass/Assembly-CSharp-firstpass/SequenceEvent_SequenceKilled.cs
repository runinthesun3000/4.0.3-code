using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FC RID: 252
[MenuItem(Path = "Events/Sequence Killed")]
public class SequenceEvent_SequenceKilled : EB.Sequence.Runtime.Event
{
	// Token: 0x06000773 RID: 1907 RVA: 0x000259F0 File Offset: 0x00023BF0
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x040004B9 RID: 1209
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
