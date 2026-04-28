using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000287 RID: 647
public class ItemDeliveredUI : PopupScript
{
	// Token: 0x060011DE RID: 4574 RVA: 0x0006D944 File Offset: 0x0006BB44
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonLater");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnLater;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonShowMe");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnShowMe;
		}
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this.engineUpgradeCategory.ToString();
		this._levelNumber.text = (Profile.Instance.Recipe._engineUpgradeList[(int)this.engineUpgradeCategory] + 1).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this.engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x0006DA34 File Offset: 0x0006BC34
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x0006DA70 File Offset: 0x0006BC70
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x0006DA8C File Offset: 0x0006BC8C
	private void OnLater(GameObject caller)
	{
		GameObject gameObject = GameObject.Find("GoalProgressPanelUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<GoalProgressPanel>().ShowProgress();
		}
		ScreenManager.Instance.ClosePopup("ItemDeliveredUI");
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x0006DACC File Offset: 0x0006BCCC
	private void OnShowMe(GameObject caller)
	{
		GameObject gameObject = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		}
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
		PerformanceUpgradeUI performanceUpgradeUI = Util.FindComponent<PerformanceUpgradeUI>(gameObject);
		performanceUpgradeUI.PartDelivered = this.engineUpgradeCategory;
		performanceUpgradeUI.StartCoroutine("OnPartDelivered");
		GameObject gameObject2 = GameObject.Find("GoalProgressPanelUI");
		if (gameObject2 != null)
		{
			gameObject2.GetComponent<GoalProgressPanel>().ShowProgress();
		}
		ScreenManager.Instance.ClosePopup("ItemDeliveredUI");
	}

	// Token: 0x040011D4 RID: 4564
	internal CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory;

	// Token: 0x040011D5 RID: 4565
	public UILabel _levelNumber;

	// Token: 0x040011D6 RID: 4566
	public UILabel _partName;

	// Token: 0x040011D7 RID: 4567
	public UITexture _thumbnail;
}
