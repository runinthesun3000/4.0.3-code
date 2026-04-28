using System;
using EB;
using UnityEngine;

// Token: 0x0200025E RID: 606
public class ControllerCursor : MonoBehaviour
{
	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06001040 RID: 4160 RVA: 0x00062214 File Offset: 0x00060414
	// (set) Token: 0x06001041 RID: 4161 RVA: 0x0006221C File Offset: 0x0006041C
	public static ControllerCursor Instance { get; private set; }

	// Token: 0x06001042 RID: 4162 RVA: 0x00062224 File Offset: 0x00060424
	private void Awake()
	{
		ControllerCursor.Instance = this;
		UICamera.onCustomInput = new UICamera.OnCustomInput(this.CustomInput);
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00062240 File Offset: 0x00060440
	private void Start()
	{
		this._cursorPos = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
		this._pointer = base.GetComponentInChildren<UITexture>();
		if (this._uiCamera == null)
		{
			this._uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this._bEnable = true;
		this._Enable(false, true);
		EBGamepad.Instance.OnControllerConnectionChanged += this.HandleOnControllerConnectionChanged;
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x000622C8 File Offset: 0x000604C8
	private void HandleOnControllerConnectionChanged()
	{
		global::EB.Debug.LogWarning("Got connection change!", new object[0]);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE || EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			this._Enable(false, true);
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x0006230C File Offset: 0x0006050C
	private void CustomInput()
	{
		if (!this._bEnable || !EBGamepad.Instance)
		{
			return;
		}
		if (!this._bPosLock)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			if (gamepadType != EBGamepad.GAMEPAD_TYPE.GAMEPAD)
			{
				if (gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
				{
					if (this._useLeftStick)
					{
						Vector2 vector = EBGamepad.Instance.LeftStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta = vector;
					}
					if (this._useRightStick)
					{
						Vector2 vector = EBGamepad.Instance.RightStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta += vector;
					}
				}
			}
			else
			{
				this._delta = EBGamepad.Instance.DPad();
			}
		}
		this._cursorPos += this._delta * this._pointerSpeed * (float)Screen.height / 640f;
		this._cursorPos.x = Mathf.Clamp(this._cursorPos.x, 0f, (float)Screen.width);
		this._cursorPos.y = Mathf.Clamp(this._cursorPos.y, 0f, (float)Screen.height);
		RaycastHit raycastHit = default(RaycastHit);
		if (!(UICamera.selectedObject != null) || !(UICamera.selectedObject.GetComponent<UIInput>() != null))
		{
			if (UICamera.Raycast(this._cursorPos, out raycastHit))
			{
				GameObject gameObject = raycastHit.collider.gameObject;
				bool flag = gameObject.GetComponent<UIDragPanelContents>();
				this._scrolly = flag;
				if (gameObject.GetComponent<UIInput>() == null)
				{
					if (EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
					{
						UICamera.Notify(gameObject, "OnPress", true);
						UICamera.Notify(gameObject, "OnClick", null);
					}
					else if (flag)
					{
						UICamera.currentTouch = UICamera.GetTouch(1);
						UICamera.currentTouch.pos = this._cursorPos;
						UICamera.hoveredObject = ((!UICamera.Raycast(UICamera.currentTouch.pos, out UICamera.lastHit)) ? null : UICamera.lastHit.collider.gameObject);
						UICamera.currentTouch.current = gameObject;
						if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							this._cursorDownAt = this._cursorPos;
							UICamera.Notify(gameObject, "OnPress", true);
						}
						if (EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							UICamera.Notify(gameObject, "OnDrag", this._delta * 10f);
						}
					}
				}
				else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
				{
					UICamera.selectedObject = gameObject;
				}
			}
			else
			{
				UICamera.selectedObject = null;
			}
		}
		else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
		{
			UICamera.selectedObject = null;
		}
		if (this._pointer != null)
		{
			Vector3 zero = Vector3.zero;
			if (this._uiCamera != null)
			{
				zero.x = Mathf.Clamp01(this._cursorPos.x / (float)Screen.width);
				zero.y = Mathf.Clamp01(this._cursorPos.y / (float)Screen.height);
				base.transform.position = this._uiCamera.ViewportToWorldPoint(zero);
				Vector3 vector2 = new Vector3(0f, 0f, this._zBias);
				base.transform.localPosition += vector2;
			}
		}
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00062718 File Offset: 0x00060918
	public static void LockToPos(Vector2 worldPos)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._LockToPos(worldPos);
		}
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x0006273C File Offset: 0x0006093C
	public static void UnlockPos()
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._UnlockPos();
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00062758 File Offset: 0x00060958
	private void _LockToPos(Vector3 worldPos)
	{
		Vector3 vector = this._uiCamera.WorldToScreenPoint(worldPos);
		this._cursorPos.x = vector.x;
		this._cursorPos.y = vector.y;
		this._bPosLock = true;
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x000627A0 File Offset: 0x000609A0
	private void _UnlockPos()
	{
		this._bPosLock = false;
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x000627AC File Offset: 0x000609AC
	private void _Enable(bool enable, bool hide)
	{
		if ((!enable || (EBGamepad.Instance && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.KEYBOARD)) && this._bEnable != enable)
		{
			if (hide || !enable)
			{
				this._Hide(true);
			}
			else
			{
				this._Hide(false);
			}
			this._bEnable = enable;
		}
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00062820 File Offset: 0x00060A20
	private void _Hide(bool hide)
	{
		if (this._pointer != null)
		{
			this._pointer.enabled = !hide;
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00062850 File Offset: 0x00060A50
	public static void Enable(bool enable, bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Enable(enable, hide);
		}
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x00062870 File Offset: 0x00060A70
	public static void Hide(bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Hide(hide);
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600104E RID: 4174 RVA: 0x0006288C File Offset: 0x00060A8C
	public static Vector2 CursorPosition
	{
		get
		{
			if (ControllerCursor.Instance)
			{
				return ControllerCursor.Instance._cursorPos;
			}
			return new Vector2(float.MaxValue, float.MaxValue);
		}
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x000628B8 File Offset: 0x00060AB8
	private void OnDestroy()
	{
		if (EBGamepad.Instance)
		{
			EBGamepad.Instance.OnControllerConnectionChanged -= this.HandleOnControllerConnectionChanged;
		}
	}

	// Token: 0x04001030 RID: 4144
	public Camera _uiCamera;

	// Token: 0x04001031 RID: 4145
	public float _zBias;

	// Token: 0x04001032 RID: 4146
	public bool _useLeftStick = true;

	// Token: 0x04001033 RID: 4147
	public bool _useRightStick = true;

	// Token: 0x04001034 RID: 4148
	public float _pointerSpeed = 10f;

	// Token: 0x04001035 RID: 4149
	private Vector2 _cursorPos;

	// Token: 0x04001036 RID: 4150
	private Vector2 _cursorDownAt;

	// Token: 0x04001037 RID: 4151
	private Vector2 _delta;

	// Token: 0x04001038 RID: 4152
	private Texture2D _cursorTex;

	// Token: 0x04001039 RID: 4153
	private UITexture _pointer;

	// Token: 0x0400103A RID: 4154
	private bool _bEnable;

	// Token: 0x0400103B RID: 4155
	private bool _bPosLock;

	// Token: 0x0400103C RID: 4156
	private bool _scrolly;
}
