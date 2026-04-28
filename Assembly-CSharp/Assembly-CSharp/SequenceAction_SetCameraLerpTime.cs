using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F0 RID: 240
[MenuItem(Path = "Actions/Set Camera Lerp Time")]
public class SequenceAction_SetCameraLerpTime : EB.Sequence.Runtime.Action
{
	// Token: 0x06000630 RID: 1584 RVA: 0x00026410 File Offset: 0x00024610
	[Entry]
	public void SetLerpTime()
	{
		DirectorInformation.LerpTime = this.LerpTime;
		this.Finish.Invoke();
	}

	// Token: 0x040005B5 RID: 1461
	[Property]
	public float LerpTime = 1f;

	// Token: 0x040005B6 RID: 1462
	[Trigger]
	public Trigger Finish = new Trigger();
}
