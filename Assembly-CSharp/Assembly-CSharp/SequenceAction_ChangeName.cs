using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000AD RID: 173
[MenuItem(Path = "Actions/Change Name")]
public class SequenceAction_ChangeName : EB.Sequence.Runtime.Action
{
	// Token: 0x06000540 RID: 1344 RVA: 0x00021394 File Offset: 0x0001F594
	[Entry]
	public void Login()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
		}
		else
		{
			if (Profile.Instance.NumOfLevelUpPopups == 0)
			{
				this._isReady = true;
			}
			this.Activate();
		}
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x000213E8 File Offset: 0x0001F5E8
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			Hub.Instance.LoginManager.ChangeName();
		}
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040004D6 RID: 1238
	private bool _isReady;

	// Token: 0x040004D7 RID: 1239
	private bool _inProgress;

	// Token: 0x040004D8 RID: 1240
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
