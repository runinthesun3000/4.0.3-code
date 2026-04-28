using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000166 RID: 358
[MenuItem(Path = "Events/On Race Complete")]
public class SequenceEvent_OnRaceComplete : EB.Sequence.Runtime.Event
{
	// Token: 0x06000765 RID: 1893 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target as string;
		return this.RaceID == text;
	}

	// Token: 0x0400075C RID: 1884
	[Property]
	public string RaceID = string.Empty;
}
