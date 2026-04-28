using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F5 RID: 245
[MenuItem(Path = "Conditions/Equality")]
public class SequenceCondition_Equality : Condition
{
	// Token: 0x06000762 RID: 1890 RVA: 0x00025478 File Offset: 0x00023678
	public override bool Update()
	{
		object value = this.A.Value;
		object value2 = this.B.Value;
		if (value != null && value2 != null)
		{
			float num = (float)value;
			float num2 = (float)value2;
			if (num == num2)
			{
				this.Check1.Invoke();
			}
			if (num > num2)
			{
				this.Check2.Invoke();
			}
			if (num < num2)
			{
				this.Check3.Invoke();
			}
			if (num >= num2)
			{
				this.Check4.Invoke();
			}
			if (num <= num2)
			{
				this.Check5.Invoke();
			}
			if (num != num2)
			{
				this.Check6.Invoke();
			}
		}
		else
		{
			Debug.Log("Equality test failed, item A or B is null - Parent:" + base.Parent.name, new object[0]);
		}
		return false;
	}

	// Token: 0x04000499 RID: 1177
	[Variable(ExpectedType = typeof(float))]
	public Variable A = Variable.Null;

	// Token: 0x0400049A RID: 1178
	[Variable(ExpectedType = typeof(float))]
	public Variable B = Variable.Null;

	// Token: 0x0400049B RID: 1179
	[Trigger(EditorName = "A == B")]
	public Trigger Check1 = new Trigger();

	// Token: 0x0400049C RID: 1180
	[Trigger(EditorName = "A > B")]
	public Trigger Check2 = new Trigger();

	// Token: 0x0400049D RID: 1181
	[Trigger(EditorName = "A < B")]
	public Trigger Check3 = new Trigger();

	// Token: 0x0400049E RID: 1182
	[Trigger(EditorName = "A >= B")]
	public Trigger Check4 = new Trigger();

	// Token: 0x0400049F RID: 1183
	[Trigger(EditorName = "A <= B")]
	public Trigger Check5 = new Trigger();

	// Token: 0x040004A0 RID: 1184
	[Trigger(EditorName = "A != B")]
	public Trigger Check6 = new Trigger();
}
