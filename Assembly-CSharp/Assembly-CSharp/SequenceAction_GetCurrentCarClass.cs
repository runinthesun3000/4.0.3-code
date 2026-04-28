using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BD RID: 189
[MenuItem(Path = "Actions/Get Current Car Class")]
public class SequenceAction_GetCurrentCarClass : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056F RID: 1391 RVA: 0x00022044 File Offset: 0x00020244
	[Entry]
	public void In()
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		this.CarClass.Value = (float)recipe.CarClass;
		this.Out.Invoke();
	}

	// Token: 0x04000507 RID: 1287
	[Variable]
	public Variable CarClass = new Variable();

	// Token: 0x04000508 RID: 1288
	[Trigger]
	public Trigger Out = new Trigger();
}
