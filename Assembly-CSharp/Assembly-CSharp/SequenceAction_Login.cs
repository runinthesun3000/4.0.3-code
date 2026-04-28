using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000D3 RID: 211
[MenuItem(Path = "Actions/Login")]
public class SequenceAction_Login : EB.Sequence.Runtime.Action
{
	// Token: 0x060005DD RID: 1501 RVA: 0x00024324 File Offset: 0x00022524
	[Entry]
	public void Login()
	{
		this.Activate();
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00024354 File Offset: 0x00022554
	public override bool Update()
	{
		if (Hub.Instance.State == HubState.Connected)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x0400055A RID: 1370
	[Property]
	public bool Silent = true;

	// Token: 0x0400055B RID: 1371
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
