using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E9 RID: 233
[MenuItem(Path = "Actions/Modify Value")]
public class SequenceAction_ModifyValue : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600073B RID: 1851 RVA: 0x00024958 File Offset: 0x00022B58
	[Entry]
	public void Increment()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x00024970 File Offset: 0x00022B70
	[Entry]
	public void Decrement()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x00024988 File Offset: 0x00022B88
	[Entry]
	public void Zero()
	{
		this.Value.Value = 0f;
		this.Activate();
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x000249A8 File Offset: 0x00022BA8
	public override bool Update()
	{
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x000249B8 File Offset: 0x00022BB8
	private void Modify(float by)
	{
		float num = (float)this.Value.Value;
		Debug.Log("Original Value:" + num, new object[0]);
		num += by;
		this.Value.Value = num;
		Debug.Log("Modified Value:" + num, new object[0]);
	}

	// Token: 0x04000464 RID: 1124
	[Variable(ExpectedType = typeof(float))]
	public Variable Value = Variable.Null;

	// Token: 0x04000465 RID: 1125
	[Property]
	public float IncDecVal = 1f;

	// Token: 0x04000466 RID: 1126
	[Trigger]
	public Trigger Finished = new Trigger();
}
