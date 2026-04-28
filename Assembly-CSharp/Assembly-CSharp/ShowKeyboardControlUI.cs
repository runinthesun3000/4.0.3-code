using System;

// Token: 0x020001E2 RID: 482
public class ShowKeyboardControlUI : ShowControlUI
{
	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0004719C File Offset: 0x0004539C
	public override EBGamepad.GAMEPAD_TYPE controlType
	{
		get
		{
			return EBGamepad.GAMEPAD_TYPE.KEYBOARD;
		}
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x000471A0 File Offset: 0x000453A0
	public override bool CheckShowConditions()
	{
		return base.CheckShowConditions();
	}
}
