using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AB RID: 171
[MenuItem(Path = "Actions/Camera Lerp")]
public class SequenceAction_CameraLerp : EB.Sequence.Runtime.Action
{
	// Token: 0x0600053A RID: 1338 RVA: 0x00021300 File Offset: 0x0001F500
	[Entry]
	public void Enable()
	{
		DirectorInformation.LerpToNextCamera = true;
		Component.Activate(null, "OnCameraLerp", typeof(SequenceEvent_GameEvent));
		this.Finished.Invoke();
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x00021334 File Offset: 0x0001F534
	[Entry]
	public void Disable()
	{
		DirectorInformation.LerpToNextCamera = false;
		this.Finished.Invoke();
	}

	// Token: 0x040004D4 RID: 1236
	[Trigger]
	public Trigger Finished = new Trigger();
}
