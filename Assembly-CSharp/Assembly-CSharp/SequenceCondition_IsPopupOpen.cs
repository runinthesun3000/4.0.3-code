using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200013B RID: 315
[MenuItem(Path = "Conditions/Is Popup Open")]
public class SequenceCondition_IsPopupOpen : Condition
{
	// Token: 0x06000701 RID: 1793 RVA: 0x0002A3C4 File Offset: 0x000285C4
	public override bool Update()
	{
		if (ScreenManager.Instance.IsPopupOpen(this.PopupName))
		{
			this.IsOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006BC RID: 1724
	[Property]
	public string PopupName = string.Empty;

	// Token: 0x040006BD RID: 1725
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006BE RID: 1726
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x040006BF RID: 1727
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
