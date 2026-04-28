using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000115 RID: 277
[MenuItem(Path = "Actions/Toggle Tutorial Element")]
public class SequenceAction_ToggleTutorialElement : EB.Sequence.Runtime.Action
{
	// Token: 0x06000696 RID: 1686 RVA: 0x00027FB0 File Offset: 0x000261B0
	[Entry]
	public void TurnOn()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.TurnedOn.Invoke();
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00028010 File Offset: 0x00026210
	[Entry]
	public void TurnOff()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, false);
		this.TurnedOff.Invoke();
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x00028060 File Offset: 0x00026260
	private void Initialize()
	{
		GameObject popup = ScreenManager.Instance.GetPopup("TutorialUI");
		if (popup == null)
		{
			return;
		}
		this._tutorialUI = popup.GetComponent<TutorialUI>();
	}

	// Token: 0x04000623 RID: 1571
	private TutorialUI _tutorialUI;

	// Token: 0x04000624 RID: 1572
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x04000625 RID: 1573
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x04000626 RID: 1574
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x04000627 RID: 1575
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x04000628 RID: 1576
	[Trigger(EditorName = "Turned On")]
	public Trigger TurnedOn = new Trigger();

	// Token: 0x04000629 RID: 1577
	[Trigger(EditorName = "Turned Off")]
	public Trigger TurnedOff = new Trigger();
}
