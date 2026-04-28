using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000116 RID: 278
[MenuItem(Path = "Actions/Toggle Tutorial Screen")]
public class SequenceAction_ToggleTutorialScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600069A RID: 1690 RVA: 0x000280F0 File Offset: 0x000262F0
	[Entry]
	public void Open()
	{
		this._isReady = false;
		this._inProgress = false;
		if (Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		this.Activate();
		AudioControl.Pause(true);
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x00028124 File Offset: 0x00026324
	private void DoOpen()
	{
		if (!ScreenManager.Instance.IsPopupOpen("TutorialUI"))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("TutorialUI", false);
			this._tutorialUI = gameObject.GetComponent<TutorialUI>();
			this._tutorialUI._enableInputOnDestroy = this._enableInputOnClose;
		}
		else
		{
			this._tutorialUI = ScreenManager.Instance.GetPopup("TutorialUI").GetComponent<TutorialUI>();
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.Opened.Invoke();
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x000281CC File Offset: 0x000263CC
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			this.DoOpen();
			return false;
		}
		return true;
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x00028220 File Offset: 0x00026420
	[Entry]
	public void Close()
	{
		string text = "TutorialUI";
		if (ScreenManager.Instance.IsPopupOpen(text))
		{
			global::EB.Debug.Log("Closing: TutorialUI, in : " + this.ToString() + " in sequence: " + base.Parent.name, new object[0]);
			ScreenManager.Instance.ClosePopup("TutorialUI");
		}
		else
		{
			global::EB.Debug.LogWarning("Screen " + text + " is already closed! Trying to close again in sequence: " + base.Parent.name, new object[0]);
		}
		AudioControl.Pause(false);
		this.Closed.Invoke();
	}

	// Token: 0x0400062A RID: 1578
	private bool _isReady;

	// Token: 0x0400062B RID: 1579
	private bool _inProgress;

	// Token: 0x0400062C RID: 1580
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x0400062D RID: 1581
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x0400062E RID: 1582
	[Property]
	public bool _enableInputOnClose = true;

	// Token: 0x0400062F RID: 1583
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x04000630 RID: 1584
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x04000631 RID: 1585
	private TutorialUI _tutorialUI;

	// Token: 0x04000632 RID: 1586
	[Trigger(EditorName = "Opened")]
	public Trigger Opened = new Trigger();

	// Token: 0x04000633 RID: 1587
	[Trigger(EditorName = "Closed")]
	public Trigger Closed = new Trigger();
}
