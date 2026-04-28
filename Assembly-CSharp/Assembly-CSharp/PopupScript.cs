using System;
using EB;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class PopupScript : MonoBehaviour
{
	// Token: 0x06001807 RID: 6151 RVA: 0x000A4E10 File Offset: 0x000A3010
	public void SetParentScreen(GameObject parentScreen)
	{
		this.parentScreen = parentScreen;
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x000A4E1C File Offset: 0x000A301C
	public void ClosePopup()
	{
		this.OnClose();
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x000A4E24 File Offset: 0x000A3024
	protected virtual void OnAwake()
	{
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x000A4E28 File Offset: 0x000A3028
	protected virtual void OnStart()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "CloseButton");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, this.showCloseButton);
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.Close;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch2);
		UIUtils.ResizeLabelForText(uilabel);
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x000A4E98 File Offset: 0x000A3098
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x000A4EC4 File Offset: 0x000A30C4
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel)
	{
		this.SetParameters(title, subtitle, desc, popupType, textureName, okLabel, cancelLabel, "ID_UI_VISUALCONFIRM_LEAVE");
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x000A4EE8 File Offset: 0x000A30E8
	protected virtual void SetParameters(string title, string subtitle, string desc, PopupScript.POPUP_TYPE popupType, string textureName, string okLabel, string cancelLabel, string leaveLabel)
	{
		this._popupType = popupType;
		this.texName = textureName;
		UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
		UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", subtitle);
		UIUtils.SetLabelContents(base.gameObject, "LabelDesc", desc);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnOk", okLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnCancel", cancelLabel);
		UIUtils.SetLabelContents(base.gameObject, "LabelBtnLeave", leaveLabel);
		switch (popupType)
		{
		case PopupScript.POPUP_TYPE.OK:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._okGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, false);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.OK_CANCEL:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, false);
			}
			break;
		case PopupScript.POPUP_TYPE.LEAVE_SOFT_HARD:
			if (this._okGameObject != null)
			{
				NGUITools.SetActive(this._okGameObject, true);
				this._okGameObject.transform.localPosition = new Vector3(this._rightButtonPosition.x, this._okGameObject.transform.localPosition.y, this._rightButtonPosition.z);
			}
			if (this._cancelGameObject != null)
			{
				NGUITools.SetActive(this._cancelGameObject, true);
				this._cancelGameObject.transform.localPosition = new Vector3(this._centerButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._centerButtonPosition.z);
			}
			if (this._leaveGameObject != null)
			{
				NGUITools.SetActive(this._leaveGameObject, true);
				this._leaveGameObject.transform.localPosition = new Vector3(this._leftButtonPosition.x, this._cancelGameObject.transform.localPosition.y, this._leftButtonPosition.z);
			}
			break;
		}
		if (!string.IsNullOrEmpty(textureName))
		{
			TexturePoolManager.Instance.LoadTexture(textureName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "PopupImage");
			NGUITools.SetActive(objectExactMatch, false);
		}
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x000A5274 File Offset: 0x000A3474
	private void OnTextureLoaded(Texture2D tex)
	{
		if (tex == null)
		{
			return;
		}
		global::EB.Debug.Log("OnTextureLoaded: " + tex.name, new object[0]);
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		component.mainTexture = tex;
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x000A52C8 File Offset: 0x000A34C8
	protected virtual void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this.texName))
		{
			TexturePoolManager.Instance.ReleaseTexture(this.texName);
		}
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x000A52F8 File Offset: 0x000A34F8
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x000A52FC File Offset: 0x000A34FC
	protected virtual void HandleOpenPopup()
	{
		this.OnTransitionInComplete();
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x000A5304 File Offset: 0x000A3504
	protected virtual void OnClose()
	{
		this.OnTransitionOutComplete();
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x000A530C File Offset: 0x000A350C
	protected virtual void OnTransitionInComplete()
	{
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x000A5310 File Offset: 0x000A3510
	protected virtual void OnTransitionOutComplete()
	{
		string text = base.GetType().ToString();
		if (text != "PopupScript")
		{
			ScreenManager.Instance.ClosePopup(text);
		}
		else
		{
			ScreenManager.Instance.ClosePopup();
		}
		if (this._callback != null)
		{
			this._callback(this._pressedButton);
		}
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x000A5370 File Offset: 0x000A3570
	private void Start()
	{
		this.OnStart();
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x000A5378 File Offset: 0x000A3578
	private void Awake()
	{
		this.OnAwake();
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x000A5380 File Offset: 0x000A3580
	private void Update()
	{
		string text = base.GetType().ToString();
		this.OnUpdate();
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x000A53A0 File Offset: 0x000A35A0
	private void OnOpenPopup()
	{
		this.HandleOpenPopup();
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x000A53A8 File Offset: 0x000A35A8
	protected virtual void Close(GameObject caller)
	{
		this.OnClose();
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x000A53B0 File Offset: 0x000A35B0
	private void UpdateLabelContents()
	{
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x000A53B4 File Offset: 0x000A35B4
	protected virtual void OnBackClicked()
	{
	}

	// Token: 0x040018BD RID: 6333
	public Vector3 _rightButtonPosition = new Vector3(194f, -76f, -1f);

	// Token: 0x040018BE RID: 6334
	public Vector3 _leftButtonPosition = new Vector3(-229f, -76f, -1f);

	// Token: 0x040018BF RID: 6335
	public Vector3 _centerButtonPosition = new Vector3(0f, -76f, -1f);

	// Token: 0x040018C0 RID: 6336
	public global::EB.Action<PopupScript.CALLBACK_BUTTON> _callback;

	// Token: 0x040018C1 RID: 6337
	public bool showCloseButton = true;

	// Token: 0x040018C2 RID: 6338
	public GameObject parentScreen;

	// Token: 0x040018C3 RID: 6339
	public GameObject _okGameObject;

	// Token: 0x040018C4 RID: 6340
	public GameObject _cancelGameObject;

	// Token: 0x040018C5 RID: 6341
	public GameObject _leaveGameObject;

	// Token: 0x040018C6 RID: 6342
	protected PopupScript.CALLBACK_BUTTON _pressedButton;

	// Token: 0x040018C7 RID: 6343
	protected bool _disableBackButton;

	// Token: 0x040018C8 RID: 6344
	private string texName;

	// Token: 0x040018C9 RID: 6345
	protected PopupScript.POPUP_TYPE _popupType;

	// Token: 0x02000321 RID: 801
	public enum POPUP_TYPE
	{
		// Token: 0x040018CB RID: 6347
		OK,
		// Token: 0x040018CC RID: 6348
		OK_CANCEL,
		// Token: 0x040018CD RID: 6349
		LEAVE_SOFT_HARD
	}

	// Token: 0x02000322 RID: 802
	public enum CALLBACK_BUTTON
	{
		// Token: 0x040018CF RID: 6351
		OK,
		// Token: 0x040018D0 RID: 6352
		CANCEL,
		// Token: 0x040018D1 RID: 6353
		CLOSE,
		// Token: 0x040018D2 RID: 6354
		SOFT_PURCHASE,
		// Token: 0x040018D3 RID: 6355
		HARD_PURCHASE
	}
}
