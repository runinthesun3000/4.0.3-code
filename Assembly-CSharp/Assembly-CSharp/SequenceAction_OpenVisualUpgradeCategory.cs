using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DE RID: 222
[MenuItem(Path = "Actions/Open Visual Upgrade Category")]
public class SequenceAction_OpenVisualUpgradeCategory : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005FB RID: 1531 RVA: 0x00024A84 File Offset: 0x00022C84
	[Entry]
	public void Open()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._vuItems = screen.GetComponentsInChildren<ScrollListItemVisualUpgrade>();
			foreach (ScrollListItemVisualUpgrade scrollListItemVisualUpgrade in this._vuItems)
			{
				if (scrollListItemVisualUpgrade.VisualUpgradeCategory == (CarDB.VISUAL_UPGRADE_CATEGORY)this._vuCategory)
				{
					scrollListItemVisualUpgrade.ToggleItemSelected(true);
					this._myItem = scrollListItemVisualUpgrade;
					Coroutines.Run(this.WaitToOpenScreen(this._openScreenDelay));
					break;
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00024B1C File Offset: 0x00022D1C
	private IEnumerator WaitToOpenScreen(float delay)
	{
		yield return new WaitForSeconds(delay);
		this._myItem.OnScrollItemClicked();
		this.Opened.Invoke();
		yield break;
	}

	// Token: 0x0400056A RID: 1386
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x0400056B RID: 1387
	[Trigger]
	public Trigger Opened = new Trigger();

	// Token: 0x0400056C RID: 1388
	[Property(MapTo = typeof(CarDB.VISUAL_UPGRADE_CATEGORY))]
	public int _vuCategory = 7;

	// Token: 0x0400056D RID: 1389
	[Property]
	public float _openScreenDelay;

	// Token: 0x0400056E RID: 1390
	private ScrollListItemVisualUpgrade[] _vuItems;

	// Token: 0x0400056F RID: 1391
	private ScrollListItemVisualUpgrade _myItem;
}
