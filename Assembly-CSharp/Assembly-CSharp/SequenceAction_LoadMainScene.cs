using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D0 RID: 208
[MenuItem(Path = "Actions/Load Main Scene")]
public class SequenceAction_LoadMainScene : EB.Sequence.Runtime.Action
{
	// Token: 0x060005D6 RID: 1494 RVA: 0x00024274 File Offset: 0x00022474
	[Entry]
	public void LoadMainScene()
	{
		Setup.Instance.LoadMainScene();
		this.Finished.Invoke();
	}

	// Token: 0x04000554 RID: 1364
	[Trigger]
	public Trigger Finished = new Trigger();
}
