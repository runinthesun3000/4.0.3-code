using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000165 RID: 357
[MenuItem(Path = "Events/OnDisconnect")]
public class SequenceEvent_OnDisconnect : EB.Sequence.Runtime.Event
{
	// Token: 0x06000763 RID: 1891 RVA: 0x0002C0A0 File Offset: 0x0002A2A0
	public override bool CheckActivate(GameObject instigator, object target)
	{
		return true;
	}
}
