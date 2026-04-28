using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F4 RID: 244
[MenuItem(Path = "Actions/Set Map Race Difficulty")]
public class SequenceAction_SetMapRaceDifficulty : EB.Sequence.Runtime.Action
{
	// Token: 0x06000638 RID: 1592 RVA: 0x00026588 File Offset: 0x00024788
	[Entry]
	public void Set()
	{
		if (MapUI.Instance != null)
		{
			MapUI.Instance.SetDifficulty(this._difficulty);
		}
		this.Out.Invoke();
	}

	// Token: 0x040005C1 RID: 1473
	[Property]
	public int _difficulty;

	// Token: 0x040005C2 RID: 1474
	[Trigger]
	public Trigger Out = new Trigger();
}
