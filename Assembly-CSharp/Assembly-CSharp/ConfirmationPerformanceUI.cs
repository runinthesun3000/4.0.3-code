using System;
using EB;

// Token: 0x0200025A RID: 602
public class ConfirmationPerformanceUI : PopupScript
{
	// Token: 0x0600101E RID: 4126 RVA: 0x00061698 File Offset: 0x0005F898
	public void SetParameters(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCategory, string title, string desc, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null);
		this._callback = callback;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCategory];
		int num2 = num + 1;
		CarDB.Recipe recipe = Profile.Instance.Recipe.Clone();
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		recipe.SetUpgrade(upgradeCategory, num2);
		int piafterUpgrade = CarStatsDisplayHelper.Instance.GetPIAfterUpgrade(recipe);
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "LabelCurrentPI").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "LabelUpdatedPI").GetComponent<UILabel>();
		if (component != null)
		{
			component.text = pifromRecipe.ToString();
		}
		if (component2 != null)
		{
			component2.text = piafterUpgrade.ToString();
		}
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00061774 File Offset: 0x0005F974
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00061784 File Offset: 0x0005F984
	protected override void OnBackClicked()
	{
		this.OnCancel();
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x0006178C File Offset: 0x0005F98C
	private void OnCancel()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this.OnOk();
			return;
		}
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}
}
