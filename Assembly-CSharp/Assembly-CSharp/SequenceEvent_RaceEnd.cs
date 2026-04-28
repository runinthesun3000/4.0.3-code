using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000168 RID: 360
[MenuItem(Path = "Events/Race End")]
public class SequenceEvent_RaceEnd : EB.Sequence.Runtime.Event
{
	// Token: 0x06000769 RID: 1897 RVA: 0x0002C130 File Offset: 0x0002A330
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
