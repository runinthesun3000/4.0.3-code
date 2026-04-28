using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000167 RID: 359
[MenuItem(Path = "Events/On Race Selected")]
public class SequenceEvent_OnRaceSelected : EB.Sequence.Runtime.Event
{
	// Token: 0x06000767 RID: 1895 RVA: 0x0002C0F4 File Offset: 0x0002A2F4
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this._raceID) || this._raceID == text;
	}

	// Token: 0x0400075D RID: 1885
	[Property]
	public string _raceID = string.Empty;
}
