using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012E RID: 302
[MenuItem(Path = "Conditions/Gate")]
public class SequenceCondition_Gate : Condition
{
	// Token: 0x060006DF RID: 1759 RVA: 0x00029900 File Offset: 0x00027B00
	[Entry]
	public void Open()
	{
		this._isOpen = true;
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x0002990C File Offset: 0x00027B0C
	[Entry]
	public void Close()
	{
		this._isOpen = false;
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x00029918 File Offset: 0x00027B18
	public override void Init()
	{
		if (this.StartOpen)
		{
			this._isOpen = true;
		}
		base.Init();
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x00029934 File Offset: 0x00027B34
	public override bool Update()
	{
		if (this._isOpen)
		{
			this.Out.Invoke();
			if (this.CloseImmediate)
			{
				this._isOpen = false;
			}
		}
		return false;
	}

	// Token: 0x0400068A RID: 1674
	[Property]
	public bool StartOpen;

	// Token: 0x0400068B RID: 1675
	[Property]
	public bool CloseImmediate;

	// Token: 0x0400068C RID: 1676
	private bool _isOpen;

	// Token: 0x0400068D RID: 1677
	[Trigger]
	public Trigger Out = new Trigger();
}
