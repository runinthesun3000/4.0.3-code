using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FA RID: 250
[MenuItem(Path = "Events/Game Event")]
public class SequenceEvent_GameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x0600076E RID: 1902 RVA: 0x000258FC File Offset: 0x00023AFC
	public override bool CheckActivate(GameObject instigator, object target)
	{
		if (target.ToString() == this.eventName)
		{
			this.Instigator.Value = instigator;
			return true;
		}
		return false;
	}

	// Token: 0x040004B3 RID: 1203
	[Property]
	public string eventName = string.Empty;

	// Token: 0x040004B4 RID: 1204
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Instigator = Variable.Null;
}
