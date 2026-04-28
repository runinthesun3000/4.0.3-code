using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000164 RID: 356
[MenuItem(Path = "Events/OnButtonPressed")]
public class SequenceEvent_OnButtonPressed : EB.Sequence.Runtime.Event
{
	// Token: 0x06000761 RID: 1889 RVA: 0x0002C064 File Offset: 0x0002A264
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x0400075B RID: 1883
	[Property]
	public string TutorialId = string.Empty;
}
