using System;
using UnityEngine;

// Token: 0x0200018B RID: 395
public class FastGamepad
{
	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000869 RID: 2153 RVA: 0x00032268 File Offset: 0x00030468
	public static FastGamepad Instance
	{
		get
		{
			if (FastGamepad._instance == null)
			{
				FastGamepad._instance = new FastGamepad();
			}
			return FastGamepad._instance;
		}
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00032284 File Offset: 0x00030484
	public static bool ActivateButtonPressed()
	{
		if (FastGamepad.Instance != null)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x000322C8 File Offset: 0x000304C8
	public static bool ActivateButtonDown()
	{
		if (FastGamepad.Instance != null)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x0003230C File Offset: 0x0003050C
	public bool ShiftUpPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) > 0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.DPad().y > 0f;
		}
		return false;
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x000323B4 File Offset: 0x000305B4
	public bool ShiftDownPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) < -0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.DPad().y < 0f;
		}
		return false;
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0003245C File Offset: 0x0003065C
	public bool LaunchPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x000324A0 File Offset: 0x000306A0
	public bool DriftPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x000324F0 File Offset: 0x000306F0
	public bool DriftReleased()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x00032540 File Offset: 0x00030740
	public bool NitrousPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		return false;
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x000325A4 File Offset: 0x000307A4
	public bool DoubleNitrousPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		return false;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00032608 File Offset: 0x00030808
	public float GetCarRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return 0f;
		}
		return Mathf.Clamp(-EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) + -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER), -1f, 1f);
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00032694 File Offset: 0x00030894
	public Vector2 GetCameraRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return new Vector2(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		float num = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), -1f, 1f);
		float num2 = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y), -1f, 1f);
		return new Vector2(num, num2);
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x00032738 File Offset: 0x00030938
	public bool ZoomInPressed()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x00032770 File Offset: 0x00030970
	public bool ZoomOutPressed()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x000327A8 File Offset: 0x000309A8
	public bool Paused()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 1) != EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 0);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE);
		}
		return false;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0003280C File Offset: 0x00030A0C
	public bool FullScreenPressed()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return gamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
	}

	// Token: 0x04000827 RID: 2087
	private static FastGamepad _instance;
}
