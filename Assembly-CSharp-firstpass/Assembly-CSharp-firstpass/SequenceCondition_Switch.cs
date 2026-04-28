using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F8 RID: 248
[MenuItem(Path = "Conditions/Switch")]
public class SequenceCondition_Switch : Condition
{
	// Token: 0x06000768 RID: 1896 RVA: 0x00025770 File Offset: 0x00023970
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.TestValues.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x06000769 RID: 1897 RVA: 0x000257BC File Offset: 0x000239BC
	public override bool Update()
	{
		string text = this.Value.Value.ToString();
		for (int i = 0; i < this.TestValues.Length; i++)
		{
			if (this.TestValues[i] == text)
			{
				this.Triggers[i].Invoke();
				return false;
			}
		}
		this.Default.Invoke();
		return false;
	}

	// Token: 0x040004AB RID: 1195
	[Variable(ExpectedType = typeof(object))]
	public Variable Value = Variable.Null;

	// Token: 0x040004AC RID: 1196
	[Property]
	public string[] TestValues = new string[0];

	// Token: 0x040004AD RID: 1197
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];

	// Token: 0x040004AE RID: 1198
	[Trigger(EditorName = "Default")]
	public Trigger Default = new Trigger();
}
