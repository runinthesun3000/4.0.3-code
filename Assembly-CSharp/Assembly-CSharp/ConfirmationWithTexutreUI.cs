using System;
using EB;
using UnityEngine;

// Token: 0x0200025D RID: 605
public class ConfirmationWithTexutreUI : PopupScript
{
	// Token: 0x0600103A RID: 4154 RVA: 0x00062024 File Offset: 0x00060224
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.SetParameters(titleStringId, subtitleStringId, description, textureName, currency, disableBackButton, popupType, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", callback);
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00062050 File Offset: 0x00060250
	public void SetParameters(string titleStringId, string subtitleStringId, string description, string textureName, int currency, bool disableBackButton, PopupScript.POPUP_TYPE popupType, string okLabel, string cancelLabel, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(titleStringId, subtitleStringId, description, popupType, textureName, okLabel, cancelLabel);
		this._disableBackButton = disableBackButton;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		if (objectExactMatch != null)
		{
			if (currency > 0)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UIUtils.SetLabelContents(objectExactMatch, Localizer.FormatNumber((float)currency, true));
			}
			else
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
		}
		this._callback = callback;
		if (string.IsNullOrEmpty(textureName))
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
			if (objectExactMatch2 != null)
			{
				UILabel component = objectExactMatch2.GetComponent<UILabel>();
				if (component != null)
				{
					component.pivot = UIWidget.Pivot.Top;
				}
				objectExactMatch2.transform.localPosition = new Vector3(0f, objectExactMatch2.transform.localPosition.y, objectExactMatch2.transform.localPosition.z);
			}
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle");
			if (objectExactMatch3 != null)
			{
				UILabel component2 = objectExactMatch3.GetComponent<UILabel>();
				if (component2 != null)
				{
					component2.pivot = UIWidget.Pivot.Center;
				}
				objectExactMatch3.transform.localPosition = new Vector3(0f, objectExactMatch3.transform.localPosition.y, objectExactMatch3.transform.localPosition.z);
			}
		}
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x000621BC File Offset: 0x000603BC
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x000621CC File Offset: 0x000603CC
	private void OnCancel()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x000621DC File Offset: 0x000603DC
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnCancel();
		}
	}
}
