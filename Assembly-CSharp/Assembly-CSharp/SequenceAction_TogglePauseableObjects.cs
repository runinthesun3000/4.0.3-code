using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000111 RID: 273
[MenuItem(Path = "Actions/Toggle Pauseable Objects")]
public class SequenceAction_TogglePauseableObjects : EB.Sequence.Runtime.Action
{
	// Token: 0x06000689 RID: 1673 RVA: 0x00027D68 File Offset: 0x00025F68
	[Entry]
	public void Pause()
	{
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		this.Paused.Invoke();
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00027D88 File Offset: 0x00025F88
	[Entry]
	public void Unpause()
	{
		PauseManager.ResumeAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
		this.Unpaused.Invoke();
	}

	// Token: 0x04000618 RID: 1560
	[Trigger]
	public Trigger Paused = new Trigger();

	// Token: 0x04000619 RID: 1561
	[Trigger]
	public Trigger Unpaused = new Trigger();
}
