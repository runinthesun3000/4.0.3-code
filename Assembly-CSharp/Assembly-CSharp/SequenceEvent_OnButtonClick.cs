using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000163 RID: 355
[MenuItem(Path = "Events/OnButtonClick")]
public class SequenceEvent_OnButtonClick : EB.Sequence.Runtime.Event
{
	// Token: 0x0600075F RID: 1887 RVA: 0x0002C01C File Offset: 0x0002A21C
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x0400075A RID: 1882
	[Property]
	public string TutorialId = string.Empty;
}
