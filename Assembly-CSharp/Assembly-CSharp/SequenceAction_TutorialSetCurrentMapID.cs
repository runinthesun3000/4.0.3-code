using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000122 RID: 290
[MenuItem(Path = "Actions/Tutorial Set Current Map ID")]
public class SequenceAction_TutorialSetCurrentMapID : EB.Sequence.Runtime.Action
{
	// Token: 0x060006C5 RID: 1733 RVA: 0x0002934C File Offset: 0x0002754C
	[Entry]
	public void SetMapID()
	{
		if (this._mapID != string.Empty)
		{
			Profile.Instance.CurrentMapId = this._mapID;
		}
		this.Done.Invoke();
	}

	// Token: 0x04000668 RID: 1640
	[Trigger(EditorName = "Done")]
	public Trigger Done = new Trigger();

	// Token: 0x04000669 RID: 1641
	[Property]
	public string _mapID = string.Empty;
}
