using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E1 RID: 225
[MenuItem(Path = "Actions/Print Debug Message")]
public class SequenceAction_DebugMessage : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000726 RID: 1830 RVA: 0x00024218 File Offset: 0x00022418
	[Entry]
	public void Fire()
	{
		Debug.LogWarning(this.Text, new object[0]);
		this.Finished.Invoke();
	}

	// Token: 0x04000442 RID: 1090
	[Property]
	public string Text = string.Empty;

	// Token: 0x04000443 RID: 1091
	[Trigger]
	public Trigger Finished = new Trigger();
}
