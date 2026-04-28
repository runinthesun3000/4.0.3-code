using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000109 RID: 265
[MenuItem(Path = "Actions/Toggle Camera Input")]
public class SequenceAction_ToggleCameraInput : EB.Sequence.Runtime.Action
{
	// Token: 0x06000671 RID: 1649 RVA: 0x00027734 File Offset: 0x00025934
	[Entry]
	public void TurnOn()
	{
		UICameraController.Instance.ToggleEnableInput(true);
		this.TurnedOn.Invoke();
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0002774C File Offset: 0x0002594C
	[Entry]
	public void TurnOff()
	{
		UICameraController.Instance.ToggleEnableInput(false);
		this.TurnedOff.Invoke();
	}

	// Token: 0x04000606 RID: 1542
	[Trigger(EditorName = "Turned On")]
	public Trigger TurnedOn = new Trigger();

	// Token: 0x04000607 RID: 1543
	[Trigger(EditorName = "Turned Off")]
	public Trigger TurnedOff = new Trigger();
}
