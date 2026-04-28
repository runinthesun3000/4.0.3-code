using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000147 RID: 327
[MenuItem(Path = "Conditions/Is Unlocked")]
public class SequenceCondition_IsUnlocked : Condition
{
	// Token: 0x0600071B RID: 1819 RVA: 0x0002ABB4 File Offset: 0x00028DB4
	public override bool Update()
	{
		if (UnlocksManager.Instance.IsUnlocked(this.unlock))
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006E6 RID: 1766
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x040006E7 RID: 1767
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x040006E8 RID: 1768
	[Property]
	public string unlock = string.Empty;
}
