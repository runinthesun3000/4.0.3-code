using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000295 RID: 661
public class LoginNameUI : MonoBehaviour
{
	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06001259 RID: 4697 RVA: 0x00071204 File Offset: 0x0006F404
	// (set) Token: 0x0600125A RID: 4698 RVA: 0x00071230 File Offset: 0x0006F430
	private string Name
	{
		get
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			return uiinput.text;
		}
		set
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			uiinput.text = value;
		}
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x0007125C File Offset: 0x0006F45C
	private void Start()
	{
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -290f);
		this.origPosition = base.transform.localPosition;
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.label = Util.FindComponent<UIInput>(objectExactMatch);
		this.label.validator = new UIInput.Validator(UIUtils.TextValidatorForName);
		if (Hub.Instance.LoginManager.LocalUser != null && !string.IsNullOrEmpty(Hub.Instance.LoginManager.LocalUser.Name))
		{
			this.Name = Hub.Instance.LoginManager.LocalUser.Name;
		}
		this.cameraRotation = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cameraRotation.DisableInput();
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x000713A4 File Offset: 0x0006F5A4
	public void OnSelect(GameObject caller)
	{
		string text = this.Name;
		string caratChar = this.label.caratChar;
		if (text.EndsWith(this.label.caratChar))
		{
			text = text.Remove(text.LastIndexOf(this.label.caratChar));
		}
		if (text.Equals(Localizer.GetString("ID_UI_LOGIN_NAME_INPUT")))
		{
			text = string.Empty;
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		Hub.Instance.LoginManager.SelectName(text, SafeAction.Wrap<string>(this, delegate(string err)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (!string.IsNullOrEmpty(err))
			{
				ScreenManager.Instance.ShowError(err, null);
			}
			else
			{
				ScreenManager.Instance.CloseScreen("LoginNameUI");
			}
		}));
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00071458 File Offset: 0x0006F658
	private void OnDestroy()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnLoginNameUIClosed", typeof(SequenceEvent_GameEvent));
		this.cameraRotation.EnableInput();
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x00071480 File Offset: 0x0006F680
	private string UppercaseFirst(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		return char.ToUpper(s[0]) + s.Substring(1);
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x000714BC File Offset: 0x0006F6BC
	public void OnSubmit(string inputString)
	{
		this.Name = this.UppercaseFirst(inputString);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000714CC File Offset: 0x0006F6CC
	private void Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
		if (uiinput.selected && !this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 207f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = true;
		}
		else if (!uiinput.selected && this.hasMoved)
		{
			AnimatePosition.Do(base.gameObject, EZAnimation.ANIM_MODE.FromTo, this.origPosition, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			this.hasMoved = false;
		}
	}

	// Token: 0x04001271 RID: 4721
	private UIInput label;

	// Token: 0x04001272 RID: 4722
	private bool hasMoved;

	// Token: 0x04001273 RID: 4723
	private Vector3 origPosition;

	// Token: 0x04001274 RID: 4724
	private CameraRotation cameraRotation;
}
