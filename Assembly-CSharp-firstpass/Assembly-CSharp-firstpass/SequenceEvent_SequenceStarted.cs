using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Events/Sequence Started")]
public class SequenceEvent_SequenceStarted : EB.Sequence.Runtime.Event
{
	// Token: 0x06000775 RID: 1909 RVA: 0x00025A48 File Offset: 0x00023C48
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (this.Sequence.IsNull)
		{
			return instigator == base.Parent.gameObject;
		}
		return Utils.Filter<GameObject>(this.Sequence, instigator);
	}

	// Token: 0x040004BA RID: 1210
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;
}
