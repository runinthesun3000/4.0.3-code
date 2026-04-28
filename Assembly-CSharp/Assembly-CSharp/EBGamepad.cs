using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000186 RID: 390
public class EBGamepad : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x0600084C RID: 2124 RVA: 0x00030D04 File Offset: 0x0002EF04
	// (remove) Token: 0x0600084D RID: 2125 RVA: 0x00030D20 File Offset: 0x0002EF20
	public event EBGamepad.ControllerConnectionHandler OnControllerConnectionChanged;

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x0600084E RID: 2126 RVA: 0x00030D3C File Offset: 0x0002EF3C
	// (set) Token: 0x0600084F RID: 2127 RVA: 0x00030D44 File Offset: 0x0002EF44
	public static EBGamepad Instance { get; private set; }

	// Token: 0x06000850 RID: 2128 RVA: 0x00030D4C File Offset: 0x0002EF4C
	protected virtual void Awake()
	{
		EBGamepad.Instance = this;
		for (int i = 0; i < 3; i++)
		{
			this.mEBGamepadData.Add(default(EBGamepad.EBGamepadSnapShotData));
		}
		this.SetupGamepad();
		if (this.mGamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = -1;
		}
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x00030D9C File Offset: 0x0002EF9C
	private void Update()
	{
		if (this.GamepadNumberChanged())
		{
			this._gamepadCount = this.DetermineGamepad();
			if (this.OnControllerConnectionChanged != null)
			{
				this.OnControllerConnectionChanged();
			}
		}
		this.mCurrentSnapshotIndex = (this.mCurrentSnapshotIndex + 1) % 3;
		this._knownPadMappings[this._readPadIdx]._readPadFn();
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x00030E04 File Offset: 0x0002F004
	private void OnGUI()
	{
		if (!this.ShowDebugInfo)
		{
			return;
		}
		string text = string.Empty;
		GUI.Box(new Rect(100f, 80f, 300f, 600f), "Gamepad Controls");
		text = text + "buttonA: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		text = text + "\nbuttonB: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		text = text + "\nbuttonX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		text = text + "\nbuttonY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		text = text + "\ndpadX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X);
		text = text + "\ndpadY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y);
		text = text + "\nleftShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER);
		text = text + "\nrightShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		text = text + "\npaused: " + this.mEBGamepadData[this.mCurrentSnapshotIndex].pause;
		text = text + "\ntype: " + this.mGamepadType;
		text += "\n---------------extended gamepad----------------";
		text = text + "\nleftThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X);
		text = text + "\nleftThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y);
		text = text + "\nrightThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X);
		text = text + "\nrightThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y);
		text = text + "\nleftTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER);
		text = text + "\nrightTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER);
		GUI.color = Color.green;
		GUI.Label(new Rect(100f, 100f, 2000f, 600f), text);
		GUI.color = Color.white;
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000853 RID: 2131 RVA: 0x0003101C File Offset: 0x0002F21C
	public EBGamepad.GAMEPAD_TYPE GamepadType
	{
		get
		{
			return this.mGamepadType;
		}
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00031024 File Offset: 0x0002F224
	public void ToggleKeyboardGamepadType(bool enable)
	{
		this.mGamepadType = ((!enable) ? EBGamepad.GAMEPAD_TYPE.NONE : EBGamepad.GAMEPAD_TYPE.KEYBOARD);
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0003103C File Offset: 0x0002F23C
	public bool ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonDown(button);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKey(keyCode);
			}
			return Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x000310E8 File Offset: 0x0002F2E8
	public bool ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 1) != 0f && this.GetGamepadButtonValue(button, 0) == 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyUp(keyCode);
			}
			global::EB.Debug.LogError("RETURNING " + (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow)), new object[0]);
			return Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x000311E8 File Offset: 0x0002F3E8
	public bool ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 2) == 0f && this.GetGamepadButtonValue(button, 1) == 0f && Mathf.Abs(this.GetGamepadButtonValue(button, 0)) != 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyDown(keyCode);
			}
			return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x000312CC File Offset: 0x0002F4CC
	public float ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 0);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return ((!Input.GetKey(KeyCode.LeftArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.RightArrow)) ? 0f : 1f);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				return (!this.ButtonDown(button)) ? 0f : 1f;
			}
			return ((!Input.GetKey(KeyCode.DownArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.UpArrow)) ? 0f : 1f);
		}
		return 0f;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x000313B8 File Offset: 0x0002F5B8
	public Vector2 LeftStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y));
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x000313F4 File Offset: 0x0002F5F4
	public Vector2 RightStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y));
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x00031430 File Offset: 0x0002F630
	public Vector2 DPad()
	{
		switch (this.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return new Vector2(((!Input.GetKeyDown(KeyCode.LeftArrow)) ? 0f : (-1f)) + ((!Input.GetKeyDown(KeyCode.RightArrow)) ? 0f : 1f), ((!Input.GetKeyDown(KeyCode.DownArrow)) ? 0f : (-1f)) + ((!Input.GetKeyDown(KeyCode.UpArrow)) ? 0f : 1f));
		}
		return Vector2.zero;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x000314FC File Offset: 0x0002F6FC
	public float GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button, int framePast = 0)
	{
		int num = (3 + this.mCurrentSnapshotIndex - framePast) % 3;
		switch (button)
		{
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X:
			return this.mEBGamepadData[num].dpadX;
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y:
			return this.mEBGamepadData[num].dpadY;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A:
			return this.mEBGamepadData[num].buttonA;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B:
			return this.mEBGamepadData[num].buttonB;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X:
			return this.mEBGamepadData[num].buttonX;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y:
			return this.mEBGamepadData[num].buttonY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER:
			return this.mEBGamepadData[num].leftShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER:
			return this.mEBGamepadData[num].rightShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X:
			return this.mEBGamepadData[num].leftThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].leftThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X:
			return this.mEBGamepadData[num].rightThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].rightThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER:
			return this.mEBGamepadData[num].leftTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER:
			return this.mEBGamepadData[num].rightTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE:
			return this.mEBGamepadData[num].pause;
		default:
			return 0f;
		}
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x000316AC File Offset: 0x0002F8AC
	public bool GetGamepadButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		return Mathf.Abs(this.GetGamepadButtonValue(button, 0)) > 0f;
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x000316C4 File Offset: 0x0002F8C4
	private void ReadNullPad()
	{
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x000316C8 File Offset: 0x0002F8C8
	private void ReadAndroid()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = Input.GetAxis("5th axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("6th axis");
		ebgamepadSnapShotData.leftTrigger = Input.GetAxis("7th axis");
		ebgamepadSnapShotData.rightTrigger = Input.GetAxis("8th axis");
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x00031858 File Offset: 0x0002FA58
	private void Read360()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 18")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 19")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 16")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 17")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
			ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 8")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("5th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		}
		else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("4th axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("5th axis");
			ebgamepadSnapShotData.dpadX = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.dpadY = Input.GetAxis("7th axis");
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("9th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("10th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 7")) ? 0f : 1f);
		}
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x00031C24 File Offset: 0x0002FE24
	private void ReadiOSExtendedGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 4")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x00031E5C File Offset: 0x0003005C
	private void ReadiOSBasicGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.dpadX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00031FF4 File Offset: 0x000301F4
	private int KnownPad(string padName)
	{
		return this._knownPadMappings.FindIndex((EBGamepad.PadMapping p) => padName.Contains(p._identification));
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00032028 File Offset: 0x00030228
	private void SetupGamepad()
	{
		this._readPadIdx = 0;
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "null",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadNullPad)
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "NVIDIA Corporation NVIDIA Controller v01",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "360",
			_readPadFn = new EBGamepad.ReadControllerFn(this.Read360),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "extended",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSExtendedGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "basic",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSBasicGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "Broadcom Bluetooth HID",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._gamepadCount = this.DetermineGamepad();
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x000321A4 File Offset: 0x000303A4
	private bool GamepadNumberChanged()
	{
		string[] joystickNames = Input.GetJoystickNames();
		return joystickNames.Length != this._gamepadCount;
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x000321C8 File Offset: 0x000303C8
	private int DetermineGamepad()
	{
		this.mGamepadType = EBGamepad.GAMEPAD_TYPE.NONE;
		string[] joystickNames = Input.GetJoystickNames();
		if (joystickNames.Length > 0)
		{
			int num = this.KnownPad(joystickNames[0]);
			if (num != -1)
			{
				this._readPadIdx = num;
				global::EB.Debug.Log(string.Format("Known pad is {0}  ", num), new object[0]);
				this.mGamepadType = this._knownPadMappings[this._readPadIdx]._eType;
			}
		}
		return joystickNames.Length;
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00032240 File Offset: 0x00030440
	public static EBGamepad.GAMEPAD_TYPE TheGamepadType()
	{
		if (EBGamepad.Instance)
		{
			return EBGamepad.Instance.GamepadType;
		}
		return EBGamepad.GAMEPAD_TYPE.NONE;
	}

	// Token: 0x040007F2 RID: 2034
	private const float XBOX_CONTROLLER_DEAD_ZONE = 0.2f;

	// Token: 0x040007F3 RID: 2035
	private const int SNAPSHOT_BUFFER_SIZE = 3;

	// Token: 0x040007F4 RID: 2036
	public readonly Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode> GamepadKeyboardMap = new Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode>
	{
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A,
			KeyCode.Space
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B,
			KeyCode.D
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X,
			KeyCode.A
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y,
			(Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXWebPlayer && Application.platform != RuntimePlatform.OSXPlayer && Application.platform != RuntimePlatform.OSXDashboardPlayer) ? KeyCode.F11 : KeyCode.F8
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER,
			KeyCode.LeftShift
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER,
			KeyCode.RightShift
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER,
			KeyCode.I
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER,
			KeyCode.O
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE,
			KeyCode.Backspace
		}
	};

	// Token: 0x040007F5 RID: 2037
	protected List<EBGamepad.EBGamepadSnapShotData> mEBGamepadData = new List<EBGamepad.EBGamepadSnapShotData>(3);

	// Token: 0x040007F6 RID: 2038
	protected int mCurrentSnapshotIndex;

	// Token: 0x040007F7 RID: 2039
	protected EBGamepad.GAMEPAD_TYPE mGamepadType;

	// Token: 0x040007F8 RID: 2040
	public bool SimulateExtendedGamepad;

	// Token: 0x040007F9 RID: 2041
	public bool ShowDebugInfo;

	// Token: 0x040007FA RID: 2042
	private int _readPadIdx;

	// Token: 0x040007FB RID: 2043
	private List<EBGamepad.PadMapping> _knownPadMappings = new List<EBGamepad.PadMapping>();

	// Token: 0x040007FC RID: 2044
	private int _gamepadCount;

	// Token: 0x02000187 RID: 391
	public enum GAMEPAD_TYPE
	{
		// Token: 0x04000800 RID: 2048
		NONE,
		// Token: 0x04000801 RID: 2049
		GAMEPAD,
		// Token: 0x04000802 RID: 2050
		EXTENDED_GAMEPAD,
		// Token: 0x04000803 RID: 2051
		KEYBOARD = 4
	}

	// Token: 0x02000188 RID: 392
	public enum EB_GAMEPAD_BUTTON
	{
		// Token: 0x04000805 RID: 2053
		DPAD_X,
		// Token: 0x04000806 RID: 2054
		DPAD_Y,
		// Token: 0x04000807 RID: 2055
		BUTTON_A,
		// Token: 0x04000808 RID: 2056
		BUTTON_B,
		// Token: 0x04000809 RID: 2057
		BUTTON_X,
		// Token: 0x0400080A RID: 2058
		BUTTON_Y,
		// Token: 0x0400080B RID: 2059
		LEFT_SHOULDER,
		// Token: 0x0400080C RID: 2060
		RIGHT_SHOULDER,
		// Token: 0x0400080D RID: 2061
		LEFT_THUMBSTICK_X,
		// Token: 0x0400080E RID: 2062
		LEFT_THUMBSTICK_Y,
		// Token: 0x0400080F RID: 2063
		RIGHT_THUMBSTICK_X,
		// Token: 0x04000810 RID: 2064
		RIGHT_THUMBSTICK_Y,
		// Token: 0x04000811 RID: 2065
		LEFT_TRIGGER,
		// Token: 0x04000812 RID: 2066
		RIGHT_TRIGGER,
		// Token: 0x04000813 RID: 2067
		BUTTON_PAUSE
	}

	// Token: 0x02000189 RID: 393
	public struct EBGamepadSnapShotData
	{
		// Token: 0x04000814 RID: 2068
		public float dpadX;

		// Token: 0x04000815 RID: 2069
		public float dpadY;

		// Token: 0x04000816 RID: 2070
		public float buttonA;

		// Token: 0x04000817 RID: 2071
		public float buttonB;

		// Token: 0x04000818 RID: 2072
		public float buttonX;

		// Token: 0x04000819 RID: 2073
		public float buttonY;

		// Token: 0x0400081A RID: 2074
		public float leftShoulder;

		// Token: 0x0400081B RID: 2075
		public float rightShoulder;

		// Token: 0x0400081C RID: 2076
		public float pause;

		// Token: 0x0400081D RID: 2077
		public float gamepadType;

		// Token: 0x0400081E RID: 2078
		public float leftThumbstickX;

		// Token: 0x0400081F RID: 2079
		public float leftThumbstickY;

		// Token: 0x04000820 RID: 2080
		public float rightThumbstickX;

		// Token: 0x04000821 RID: 2081
		public float rightThumbstickY;

		// Token: 0x04000822 RID: 2082
		public float leftTrigger;

		// Token: 0x04000823 RID: 2083
		public float rightTrigger;
	}

	// Token: 0x0200018A RID: 394
	private struct PadMapping
	{
		// Token: 0x04000824 RID: 2084
		public string _identification;

		// Token: 0x04000825 RID: 2085
		public EBGamepad.ReadControllerFn _readPadFn;

		// Token: 0x04000826 RID: 2086
		public EBGamepad.GAMEPAD_TYPE _eType;
	}

	// Token: 0x02000334 RID: 820
	// (Invoke) Token: 0x060018BC RID: 6332
	public delegate void ControllerConnectionHandler();

	// Token: 0x02000335 RID: 821
	// (Invoke) Token: 0x060018C0 RID: 6336
	private delegate void ReadControllerFn();
}
