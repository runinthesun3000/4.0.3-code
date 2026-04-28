using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000123 RID: 291
[MenuItem(Path = "Actions/Tutorial Set Last Complete")]
public class SequenceAction_TutorialSetLastComplete : EB.Sequence.Runtime.Action
{
	// Token: 0x060006C7 RID: 1735 RVA: 0x000293A0 File Offset: 0x000275A0
	[Entry]
	public void In()
	{
		this._tutorialId = Mathf.Clamp(this._tutorialId, 0, 17);
		Profile.Instance.LastCompletedTutorialId = this._tutorialId;
		this.Out.Invoke();
	}

	// Token: 0x0400066A RID: 1642
	[Property]
	public int _tutorialId;

	// Token: 0x0400066B RID: 1643
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
