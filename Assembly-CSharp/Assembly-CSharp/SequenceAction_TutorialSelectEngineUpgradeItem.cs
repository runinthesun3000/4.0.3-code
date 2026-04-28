using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000121 RID: 289
[MenuItem(Path = "Actions/Tutorial Select Engine Upgrade Item")]
public class SequenceAction_TutorialSelectEngineUpgradeItem : EB.Sequence.Runtime.Action
{
	// Token: 0x060006C3 RID: 1731 RVA: 0x000292DC File Offset: 0x000274DC
	[Entry]
	public void Select()
	{
		if (ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI"))
		{
			PerformanceUpgradeUI component = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI").GetComponent<PerformanceUpgradeUI>();
			component.SelectPerformanceUpgradeItem((CarDB.ENGINE_UPGRADE_CATEGORY)this._engineUpgradeToSelect);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000665 RID: 1637
	[Property(MapTo = typeof(CarDB.ENGINE_UPGRADE_CATEGORY))]
	public int _engineUpgradeToSelect;

	// Token: 0x04000666 RID: 1638
	private PerformanceUpgradeUI _performanceUpgradeUI;

	// Token: 0x04000667 RID: 1639
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
