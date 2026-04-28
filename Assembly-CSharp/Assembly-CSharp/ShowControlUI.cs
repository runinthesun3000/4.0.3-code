using System;

// Token: 0x020001E1 RID: 481
public class ShowControlUI : PopupShowConditions
{
	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00047128 File Offset: 0x00045328
	public virtual EBGamepad.GAMEPAD_TYPE controlType
	{
		get
		{
			return (EBGamepad.GAMEPAD_TYPE)3;
		}
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0004712C File Offset: 0x0004532C
	public override bool CheckShowConditions()
	{
		if (!base.CheckShowConditions())
		{
			return false;
		}
		bool flag = (EBGamepad.Instance.GamepadType & this.controlType) != EBGamepad.GAMEPAD_TYPE.NONE;
		if (!Profile.Instance.ShowedControlsUI && flag)
		{
			Profile.Instance.ShowedControlsUI = true;
			Profile.Instance.Save();
			return true;
		}
		base.SkipThisPopup = true;
		return false;
	}
}
