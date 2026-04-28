using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B1 RID: 177
[MenuItem(Path = "Actions/Destroy Screen")]
public class SequenceAction_DestoryScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x0600054C RID: 1356 RVA: 0x00021850 File Offset: 0x0001FA50
	[Entry]
	public void DestoryAll()
	{
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		ScreenManager.Instance.ClearPersistentScreens();
		this.Out.Invoke();
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00021888 File Offset: 0x0001FA88
	[Entry]
	public void Destroy()
	{
		switch (this._screenType)
		{
		case 0:
			ScreenManager.Instance.CloseScreen(this.UIScreenName);
			break;
		case 1:
			ScreenManager.Instance.RmvPersistentScreen(this.UIScreenName);
			break;
		case 2:
			ScreenManager.Instance.ClosePopup(this.UIScreenName);
			break;
		case 3:
			ScreenManager.Instance.CloseSocial();
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x040004E6 RID: 1254
	[Property]
	public string UIScreenName;

	// Token: 0x040004E7 RID: 1255
	[Property(MapTo = typeof(ScreenManager.SCREEN_TYPE))]
	public int _screenType;

	// Token: 0x040004E8 RID: 1256
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
