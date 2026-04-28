using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000158 RID: 344
[MenuItem(Path = "Actions/Enable UI Arrow")]
public class SequenceAction_EnableUIArrow : EB.Sequence.Runtime.Action
{
	// Token: 0x0600073F RID: 1855 RVA: 0x0002B814 File Offset: 0x00029A14
	public override void Dispose()
	{
		if (this.show && this.autoHide)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		base.Dispose();
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0002B844 File Offset: 0x00029A44
	[Entry]
	public void Process()
	{
		if (this.show)
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, true);
		}
		else
		{
			TutorialManager.Instance.EnableArrow(this.tutorialId, false);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0400072E RID: 1838
	[Property]
	public string tutorialId;

	// Token: 0x0400072F RID: 1839
	[Property]
	public bool show = true;

	// Token: 0x04000730 RID: 1840
	[Property]
	public bool autoHide = true;

	// Token: 0x04000731 RID: 1841
	[Trigger]
	public Trigger Finished = new Trigger();
}
