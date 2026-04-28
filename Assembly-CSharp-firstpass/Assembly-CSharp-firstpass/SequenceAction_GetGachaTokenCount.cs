using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000E5 RID: 229
[MenuItem(Path = "Actions/Get Gacha Token Count")]
public class SequenceAction_GetGachaTokenCount : EB.Sequence.Runtime.Action
{
	// Token: 0x0600072E RID: 1838 RVA: 0x000243C4 File Offset: 0x000225C4
	[Entry]
	public void Sync()
	{
		if (!string.IsNullOrEmpty(this.tokenName))
		{
			Hub.Instance.GachaManager.Sync(delegate(Dictionary<string, int> tokens)
			{
				if (!this.Count.IsNull)
				{
					int num = 0;
					tokens.TryGetValue(this.tokenName, out num);
					this.Count.Value = (float)num;
				}
				this.Out.Invoke();
			});
		}
		else
		{
			if (!this.Count.IsNull)
			{
				this.Count.Value = 0f;
			}
			this.Out.Invoke();
		}
	}

	// Token: 0x0400044C RID: 1100
	[Variable(ExpectedType = typeof(float))]
	public Variable Count = Variable.Null;

	// Token: 0x0400044D RID: 1101
	[Property]
	public string tokenName = string.Empty;

	// Token: 0x0400044E RID: 1102
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
