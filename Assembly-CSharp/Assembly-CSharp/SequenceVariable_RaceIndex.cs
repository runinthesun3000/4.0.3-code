using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000172 RID: 370
[MenuItem(Path = "Variables/Race Index", VariableType = typeof(GameObject))]
public class SequenceVariable_RaceIndex : Variable
{
	// Token: 0x170000FF RID: 255
	// (get) Token: 0x06000785 RID: 1925 RVA: 0x0002C36C File Offset: 0x0002A56C
	// (set) Token: 0x06000786 RID: 1926 RVA: 0x0002C398 File Offset: 0x0002A598
	public override object Value
	{
		get
		{
			string currentRaceId = Profile.Instance.CurrentRaceId;
			int raceIndex = MapManager.Instance.GetRaceIndex(currentRaceId);
			return raceIndex;
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
