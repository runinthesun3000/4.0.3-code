using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200015A RID: 346
[MenuItem(Path = "Actions/Show Confirmation Popup")]
public class SequenceAction_ShowConfirmationPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x06000749 RID: 1865 RVA: 0x0002BB4C File Offset: 0x00029D4C
	[Entry]
	public void Open()
	{
		if (string.IsNullOrEmpty(this.TextureName))
		{
			this._useTexture = false;
		}
		this._opened = false;
		if (this._useTexture)
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationWithTexutreUI", true, null);
		}
		else
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationUI", true, null);
		}
		this.SetupScreen();
		this.Activate();
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0002BBC4 File Offset: 0x00029DC4
	public override bool Update()
	{
		if (this._opened)
		{
			return false;
		}
		if (this._screenInfo.screenObj == null)
		{
			return true;
		}
		this.SetupScreen();
		return false;
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x0002BC00 File Offset: 0x00029E00
	private void SetupScreen()
	{
		if (this._screenInfo.screenObj == null)
		{
			return;
		}
		string text = this.Description;
		if (this._description.Value != null && !string.IsNullOrEmpty(this._description.Value.ToString()))
		{
			text = this._description.Value.ToString();
		}
		if (this._useTexture)
		{
			ConfirmationWithTexutreUI component = this._screenInfo.screenObj.GetComponent<ConfirmationWithTexutreUI>();
			if (component != null)
			{
				component.SetParameters(this.Title, this.SubTitle, text, this.TextureName, 0, this.DisableBackButton, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		else
		{
			ConfirmationUI component2 = this._screenInfo.screenObj.GetComponent<ConfirmationUI>();
			if (component2 != null)
			{
				component2.SetParameters(this.Title, text, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		this._opened = true;
		this.Opened.Invoke();
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x0002BD2C File Offset: 0x00029F2C
	[Entry]
	public void Close()
	{
		if (this._useTexture)
		{
			ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
		}
		else
		{
			ScreenManager.Instance.ClosePopup("ConfirmationUI");
		}
		this.Cancel.Invoke();
	}

	// Token: 0x04000739 RID: 1849
	[Property(MapTo = typeof(PopupScript.POPUP_TYPE))]
	public int PopupType;

	// Token: 0x0400073A RID: 1850
	[Property]
	public string Title = string.Empty;

	// Token: 0x0400073B RID: 1851
	[Property]
	public string SubTitle = string.Empty;

	// Token: 0x0400073C RID: 1852
	[Property]
	public string Description = string.Empty;

	// Token: 0x0400073D RID: 1853
	[Property]
	public string TextureName = string.Empty;

	// Token: 0x0400073E RID: 1854
	[Property]
	public string OkLabel = string.Empty;

	// Token: 0x0400073F RID: 1855
	[Property]
	public string CancelLabel = string.Empty;

	// Token: 0x04000740 RID: 1856
	[Property]
	public bool DisableBackButton;

	// Token: 0x04000741 RID: 1857
	[Trigger]
	public Trigger Opened = new Trigger();

	// Token: 0x04000742 RID: 1858
	[Trigger]
	public Trigger Ok = new Trigger();

	// Token: 0x04000743 RID: 1859
	[Trigger]
	public Trigger Cancel = new Trigger();

	// Token: 0x04000744 RID: 1860
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _description = Variable.Null;

	// Token: 0x04000745 RID: 1861
	private ScreenManager.ScreenInfo _screenInfo;

	// Token: 0x04000746 RID: 1862
	private bool _opened;

	// Token: 0x04000747 RID: 1863
	private bool _useTexture = true;
}
