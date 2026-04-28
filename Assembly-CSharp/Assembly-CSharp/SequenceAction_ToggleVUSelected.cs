using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000117 RID: 279
[MenuItem(Path = "Actions/VU Item Toggle Selected")]
public class SequenceAction_ToggleVUSelected : EB.Sequence.Runtime.Action
{
	// Token: 0x0600069F RID: 1695 RVA: 0x000282D0 File Offset: 0x000264D0
	[Entry]
	public void Start()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._vuItems = screen.GetComponentsInChildren<ScrollListItemVisualUpgrade>();
			foreach (ScrollListItemVisualUpgrade scrollListItemVisualUpgrade in this._vuItems)
			{
				if (scrollListItemVisualUpgrade.VisualUpgradeMetadata.Hash == this._vuHash)
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(true);
					screen.GetComponent<VisualUpgradeUI>().OnVisualUpgradeClicked(CarDB.GetVisualUpgradeMetaData(this._vuHash));
				}
				else
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(false);
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000634 RID: 1588
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x04000635 RID: 1589
	[Property]
	public int _vuHash;

	// Token: 0x04000636 RID: 1590
	private ScrollListItemVisualUpgrade[] _vuItems;
}
