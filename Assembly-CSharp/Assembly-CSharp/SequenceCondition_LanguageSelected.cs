using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000148 RID: 328
[MenuItem(Path = "Conditions/Language Selected")]
public class SequenceCondition_LanguageSelected : Condition
{
	// Token: 0x0600071D RID: 1821 RVA: 0x0002AC08 File Offset: 0x00028E08
	public override bool Update()
	{
		if (Profile.Instance.Language == Language.Unknown)
		{
			this.LanguageNotSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.LanguageSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006E9 RID: 1769
	[Trigger(EditorName = "Language Selected")]
	public Trigger LanguageSelected = new Trigger();

	// Token: 0x040006EA RID: 1770
	[Trigger(EditorName = "Language Not Selected")]
	public Trigger LanguageNotSelected = new Trigger();

	// Token: 0x040006EB RID: 1771
	[Property]
	public bool onlyTriggerOnce;
}
