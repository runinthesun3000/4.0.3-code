using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010F RID: 271
[MenuItem(Path = "Actions/Set tutorial drift Sub-Icon")]
public class SequenceAction_ToggleMapSubIcon : EB.Sequence.Runtime.Action
{
	// Token: 0x06000684 RID: 1668 RVA: 0x00027BD0 File Offset: 0x00025DD0
	[Entry]
	public void Toggle()
	{
		foreach (MapIcon mapIcon in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			if (mapIcon.Parent._mapId == this._mapID)
			{
				this._icon = mapIcon.GetComponent<MapIcon>();
			}
		}
		if (this._icon != null && this._icon._isCollapsible)
		{
			UICameraController.Instance.SetMapFocus(this._icon.Parent.transform, true);
			this._icon.Select(true);
			this._icon.SetSubIconEnabled((RaceDB.RACE_TYPE)this._raceType, this._disableOthers);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000611 RID: 1553
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000612 RID: 1554
	[Property]
	public string _mapID = string.Empty;

	// Token: 0x04000613 RID: 1555
	[Property]
	public bool _enable;

	// Token: 0x04000614 RID: 1556
	[Property]
	public bool _disableOthers = true;

	// Token: 0x04000615 RID: 1557
	[Property(MapTo = typeof(RaceDB.RACE_TYPE))]
	public int _raceType;

	// Token: 0x04000616 RID: 1558
	private MapIcon _icon;
}
