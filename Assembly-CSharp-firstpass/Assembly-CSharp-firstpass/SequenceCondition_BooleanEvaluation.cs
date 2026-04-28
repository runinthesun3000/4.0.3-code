using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F4 RID: 244
[MenuItem(Path = "Conditions/Boolean Evaluation")]
public class SequenceCondition_BooleanEvaluation : Condition
{
	// Token: 0x0600075E RID: 1886 RVA: 0x000252C4 File Offset: 0x000234C4
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.Input.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00025310 File Offset: 0x00023510
	public void EvaluationExpression(string eval, Trigger trigger)
	{
		if (eval.Length == 0)
		{
			return;
		}
		string text = eval;
		for (int i = 0; i < this.Input.Length; i++)
		{
			Variable variable = this.Input[i] ?? Variable.Null;
			object value = variable.Value;
			if (value != null)
			{
				text = text.Replace(Node.kAlphabet.Substring(i, 1), value.ToString());
			}
		}
		bool flag = BooleanEvaluator.Evaluate(text);
		Debug.Log("SequenceCondition_BooleanEvaluation Result:" + flag, new object[0]);
		Debug.Log("SequenceCondition_BooleanEvaluation Evaluation:" + text, new object[0]);
		if (flag && trigger != null)
		{
			trigger.Invoke();
		}
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x000253CC File Offset: 0x000235CC
	public override bool Update()
	{
		for (int i = 0; i < this.Evaluations.Length; i++)
		{
			this.EvaluationExpression(this.Evaluations[i], this.Triggers[i]);
		}
		return false;
	}

	// Token: 0x04000495 RID: 1173
	[Property]
	public int Inputs;

	// Token: 0x04000496 RID: 1174
	[Property]
	public string[] Evaluations = new string[0];

	// Token: 0x04000497 RID: 1175
	[Variable(ExpectedType = typeof(float), Show = false)]
	public Variable[] Input = new Variable[0];

	// Token: 0x04000498 RID: 1176
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
