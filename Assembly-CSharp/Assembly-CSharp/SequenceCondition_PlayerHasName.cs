using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x0200014E RID: 334
[MenuItem(Path = "Conditions/Player Has Name")]
public class SequenceCondition_PlayerHasName : Condition
{
	// Token: 0x06000729 RID: 1833 RVA: 0x0002AF60 File Offset: 0x00029160
	public override bool Update()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Named.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.Unnamed.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000703 RID: 1795
	[Trigger(EditorName = "Named")]
	public Trigger Named = new Trigger();

	// Token: 0x04000704 RID: 1796
	[Trigger(EditorName = "Unnamed")]
	public Trigger Unnamed = new Trigger();

	// Token: 0x04000705 RID: 1797
	[Property]
	public bool onlyTriggerOnce;
}
