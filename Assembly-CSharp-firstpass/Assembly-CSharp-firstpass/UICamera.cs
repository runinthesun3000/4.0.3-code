using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200025A RID: 602
[AddComponentMenu("NGUI/UI/Camera")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06001173 RID: 4467 RVA: 0x0004EB48 File Offset: 0x0004CD48
	private bool handlesEvents
	{
		get
		{
			return UICamera.eventHandler == this;
		}
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06001174 RID: 4468 RVA: 0x0004EB58 File Offset: 0x0004CD58
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.camera;
			}
			return this.mCam;
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06001175 RID: 4469 RVA: 0x0004EB80 File Offset: 0x0004CD80
	// (set) Token: 0x06001176 RID: 4470 RVA: 0x0004EB88 File Offset: 0x0004CD88
	public static GameObject selectedObject
	{
		get
		{
			return UICamera.mSel;
		}
		set
		{
			if (UICamera.mSel != value)
			{
				if (UICamera.mSel != null)
				{
					UICamera uicamera = UICamera.FindCameraForLayer(UICamera.mSel.layer);
					if (uicamera != null)
					{
						UICamera.current = uicamera;
						UICamera.currentCamera = uicamera.mCam;
						UICamera.Notify(UICamera.mSel, "OnSelect", false);
						if (uicamera.useController || uicamera.useKeyboard)
						{
							UICamera.Highlight(UICamera.mSel, false);
						}
						UICamera.current = null;
					}
				}
				UICamera.mSel = value;
				if (UICamera.mSel != null)
				{
					UICamera uicamera2 = UICamera.FindCameraForLayer(UICamera.mSel.layer);
					if (uicamera2 != null)
					{
						UICamera.current = uicamera2;
						UICamera.currentCamera = uicamera2.mCam;
						if (uicamera2.useController || uicamera2.useKeyboard)
						{
							UICamera.Highlight(UICamera.mSel, true);
						}
						UICamera.Notify(UICamera.mSel, "OnSelect", true);
						UICamera.current = null;
					}
				}
			}
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06001177 RID: 4471 RVA: 0x0004ECA0 File Offset: 0x0004CEA0
	public static int touchCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < UICamera.mMouse.Length; i++)
			{
				if (UICamera.mMouse[i].pressed != null)
				{
					num++;
				}
			}
			if (UICamera.mController.pressed != null)
			{
				num++;
			}
			for (int j = 0; j < UICamera.mTouches.Count; j++)
			{
				if (UICamera.mTouches[j].pressed != null)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0004ED38 File Offset: 0x0004CF38
	private void OnApplicationQuit()
	{
		UICamera.mHighlighted.Clear();
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06001179 RID: 4473 RVA: 0x0004ED44 File Offset: 0x0004CF44
	public static Camera mainCamera
	{
		get
		{
			UICamera eventHandler = UICamera.eventHandler;
			return (!(eventHandler != null)) ? null : eventHandler.cachedCamera;
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600117A RID: 4474 RVA: 0x0004ED70 File Offset: 0x0004CF70
	public static UICamera eventHandler
	{
		get
		{
			for (int i = 0; i < UICamera.mList.Count; i++)
			{
				UICamera uicamera = UICamera.mList[i];
				if (!(uicamera == null) && uicamera.enabled && NGUITools.GetActive(uicamera.gameObject))
				{
					return uicamera;
				}
			}
			return null;
		}
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x0004EDD4 File Offset: 0x0004CFD4
	private static int CompareFunc(UICamera a, UICamera b)
	{
		if (a.cachedCamera.depth < b.cachedCamera.depth)
		{
			return 1;
		}
		if (a.cachedCamera.depth > b.cachedCamera.depth)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0004EE1C File Offset: 0x0004D01C
	public static bool Raycast(Vector3 inPos, out RaycastHit hit)
	{
		hit = default(RaycastHit);
		for (int i = 0; i < UICamera.mList.Count; i++)
		{
			UICamera uicamera = UICamera.mList[i];
			if (uicamera.enabled && NGUITools.GetActive(uicamera.gameObject))
			{
				UICamera.currentCamera = uicamera.cachedCamera;
				Vector3 vector = UICamera.currentCamera.ScreenToViewportPoint(inPos);
				if (vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f)
				{
					Ray ray = UICamera.currentCamera.ScreenPointToRay(inPos);
					int num = UICamera.currentCamera.cullingMask & uicamera.eventReceiverMask;
					float num2 = ((uicamera.rangeDistance <= 0f) ? (UICamera.currentCamera.farClipPlane - UICamera.currentCamera.nearClipPlane) : uicamera.rangeDistance);
					if (uicamera.clipRaycasts)
					{
						RaycastHit[] array = Physics.RaycastAll(ray, num2, num);
						if (array.Length > 1)
						{
							Array.Sort<RaycastHit>(array, (RaycastHit r1, RaycastHit r2) => r1.distance.CompareTo(r2.distance));
							int j = 0;
							int num3 = array.Length;
							while (j < num3)
							{
								if (UICamera.IsVisible(ref array[j]))
								{
									hit = array[j];
									return true;
								}
								j++;
							}
						}
						else if (array.Length == 1 && UICamera.IsVisible(ref array[0]))
						{
							hit = array[0];
							return true;
						}
					}
					else if (Physics.Raycast(ray, out hit, num2, num))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0004F010 File Offset: 0x0004D210
	private static bool IsVisible(ref RaycastHit hit)
	{
		UIPanel uipanel = NGUITools.FindInParents<UIPanel>(hit.collider.gameObject);
		return uipanel == null || uipanel.IsVisible(hit.point);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0004F050 File Offset: 0x0004D250
	public static UICamera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		for (int i = 0; i < UICamera.mList.Count; i++)
		{
			UICamera uicamera = UICamera.mList[i];
			Camera cachedCamera = uicamera.cachedCamera;
			if (cachedCamera != null && (cachedCamera.cullingMask & num) != 0)
			{
				return uicamera;
			}
		}
		return null;
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0004F0B0 File Offset: 0x0004D2B0
	private static int GetDirection(KeyCode up, KeyCode down)
	{
		if (Input.GetKeyDown(up))
		{
			return 1;
		}
		if (Input.GetKeyDown(down))
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0004F0D0 File Offset: 0x0004D2D0
	private static int GetDirection(KeyCode up0, KeyCode up1, KeyCode down0, KeyCode down1)
	{
		if (Input.GetKeyDown(up0) || Input.GetKeyDown(up1))
		{
			return 1;
		}
		if (Input.GetKeyDown(down0) || Input.GetKeyDown(down1))
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0004F104 File Offset: 0x0004D304
	private static int GetDirection(string axis)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (UICamera.mNextEvent < realtimeSinceStartup)
		{
			float axis2 = Input.GetAxis(axis);
			if (axis2 > 0.75f)
			{
				UICamera.mNextEvent = realtimeSinceStartup + 0.25f;
				return 1;
			}
			if (axis2 < -0.75f)
			{
				UICamera.mNextEvent = realtimeSinceStartup + 0.25f;
				return -1;
			}
		}
		return 0;
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0004F15C File Offset: 0x0004D35C
	public static bool IsHighlighted(GameObject go)
	{
		int i = UICamera.mHighlighted.Count;
		while (i > 0)
		{
			UICamera.Highlighted highlighted = UICamera.mHighlighted[--i];
			if (highlighted.go == go)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0004F1A4 File Offset: 0x0004D3A4
	private static void Highlight(GameObject go, bool highlighted)
	{
		if (go != null)
		{
			int i = UICamera.mHighlighted.Count;
			while (i > 0)
			{
				UICamera.Highlighted highlighted2 = UICamera.mHighlighted[--i];
				if (highlighted2 == null || highlighted2.go == null)
				{
					UICamera.mHighlighted.RemoveAt(i);
				}
				else if (highlighted2.go == go)
				{
					if (highlighted)
					{
						highlighted2.counter++;
					}
					else if (--highlighted2.counter < 1)
					{
						UICamera.mHighlighted.Remove(highlighted2);
						UICamera.Notify(go, "OnHover", false);
					}
					return;
				}
			}
			if (highlighted)
			{
				UICamera.Highlighted highlighted3 = new UICamera.Highlighted();
				highlighted3.go = go;
				highlighted3.counter = 1;
				UICamera.mHighlighted.Add(highlighted3);
				UICamera.Notify(go, "OnHover", true);
			}
		}
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0004F2A0 File Offset: 0x0004D4A0
	public static void Notify(GameObject go, string funcName, object obj)
	{
		if (go != null)
		{
			go.SendMessage(funcName, obj, SendMessageOptions.DontRequireReceiver);
			if (UICamera.genericEventHandler != null && UICamera.genericEventHandler != go)
			{
				UICamera.genericEventHandler.SendMessage(funcName, obj, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0004F2F0 File Offset: 0x0004D4F0
	public static UICamera.MouseOrTouch GetTouch(int id)
	{
		UICamera.MouseOrTouch mouseOrTouch;
		if (!UICamera.mTouches.TryGetValue(id, out mouseOrTouch))
		{
			mouseOrTouch = new UICamera.MouseOrTouch();
			mouseOrTouch.touchBegan = true;
			UICamera.mTouches.Add(id, mouseOrTouch);
		}
		return mouseOrTouch;
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0004F32C File Offset: 0x0004D52C
	public static void RemoveTouch(int id)
	{
		UICamera.mTouches.Remove(id);
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0004F33C File Offset: 0x0004D53C
	private void Awake()
	{
		this.cachedCamera.eventMask = 0;
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			this.useMouse = false;
			this.useTouch = true;
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				this.useKeyboard = false;
				this.useController = false;
			}
		}
		else if (Application.platform == RuntimePlatform.PS3 || Application.platform == RuntimePlatform.XBOX360)
		{
			this.useMouse = false;
			this.useTouch = false;
			this.useKeyboard = false;
			this.useController = true;
		}
		else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
		{
			this.mIsEditor = true;
		}
		UICamera.mMouse[0].pos.x = Input.mousePosition.x;
		UICamera.mMouse[0].pos.y = Input.mousePosition.y;
		UICamera.lastTouchPosition = UICamera.mMouse[0].pos;
		UICamera.mList.Add(this);
		UICamera.mList.Sort(new Comparison<UICamera>(UICamera.CompareFunc));
		if (this.eventReceiverMask == -1)
		{
			this.eventReceiverMask = this.cachedCamera.cullingMask;
		}
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0004F484 File Offset: 0x0004D684
	private void OnDestroy()
	{
		UICamera.mList.Remove(this);
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0004F494 File Offset: 0x0004D694
	private void FixedUpdate()
	{
		if (this.useMouse && Application.isPlaying && this.handlesEvents)
		{
			UICamera.hoveredObject = ((!UICamera.Raycast(Input.mousePosition, out UICamera.lastHit)) ? UICamera.fallThrough : UICamera.lastHit.collider.gameObject);
			if (UICamera.hoveredObject == null)
			{
				UICamera.hoveredObject = UICamera.genericEventHandler;
			}
			for (int i = 0; i < 3; i++)
			{
				UICamera.mMouse[i].current = UICamera.hoveredObject;
			}
		}
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0004F530 File Offset: 0x0004D730
	private void Update()
	{
		if (!Application.isPlaying || !this.handlesEvents)
		{
			return;
		}
		UICamera.current = this;
		if (this.useMouse || (this.useTouch && this.mIsEditor))
		{
			this.ProcessMouse();
		}
		if (this.useTouch)
		{
			this.ProcessTouches();
		}
		if (UICamera.onCustomInput != null)
		{
			UICamera.onCustomInput();
		}
		if (this.useMouse && UICamera.mSel != null && ((this.cancelKey0 != KeyCode.None && Input.GetKeyDown(this.cancelKey0)) || (this.cancelKey1 != KeyCode.None && Input.GetKeyDown(this.cancelKey1))))
		{
			UICamera.selectedObject = null;
		}
		if (UICamera.mSel != null)
		{
			string text = Input.inputString;
			if (this.useKeyboard && Input.GetKeyDown(KeyCode.Delete))
			{
				text += "\b";
			}
			if (text.Length > 0)
			{
				if (!this.stickyTooltip && this.mTooltip != null)
				{
					this.ShowTooltip(false);
				}
				UICamera.Notify(UICamera.mSel, "OnInput", text);
			}
		}
		else
		{
			UICamera.inputHasFocus = false;
		}
		if (UICamera.mSel != null)
		{
			this.ProcessOthers();
		}
		if (this.useMouse && UICamera.mHover != null)
		{
			float axis = Input.GetAxis(this.scrollAxisName);
			if (axis != 0f)
			{
				UICamera.Notify(UICamera.mHover, "OnScroll", axis);
			}
			if (UICamera.showTooltips && this.mTooltipTime != 0f && (this.mTooltipTime < Time.realtimeSinceStartup || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)))
			{
				this.mTooltip = UICamera.mHover;
				this.ShowTooltip(true);
			}
		}
		UICamera.current = null;
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0004F73C File Offset: 0x0004D93C
	public void ProcessMouse()
	{
		bool flag = this.useMouse && Time.timeScale < 0.9f;
		if (!flag)
		{
			for (int i = 0; i < 3; i++)
			{
				if (Input.GetMouseButton(i) || Input.GetMouseButtonUp(i))
				{
					flag = true;
					break;
				}
			}
		}
		UICamera.mMouse[0].pos = Input.mousePosition;
		UICamera.mMouse[0].delta = UICamera.mMouse[0].pos - UICamera.lastTouchPosition;
		bool flag2 = UICamera.mMouse[0].pos != UICamera.lastTouchPosition;
		UICamera.lastTouchPosition = UICamera.mMouse[0].pos;
		if (flag)
		{
			UICamera.hoveredObject = ((!UICamera.Raycast(Input.mousePosition, out UICamera.lastHit)) ? UICamera.fallThrough : UICamera.lastHit.collider.gameObject);
			if (UICamera.hoveredObject == null)
			{
				UICamera.hoveredObject = UICamera.genericEventHandler;
			}
			UICamera.mMouse[0].current = UICamera.hoveredObject;
		}
		for (int j = 1; j < 3; j++)
		{
			UICamera.mMouse[j].pos = UICamera.mMouse[0].pos;
			UICamera.mMouse[j].delta = UICamera.mMouse[0].delta;
			UICamera.mMouse[j].current = UICamera.mMouse[0].current;
		}
		bool flag3 = false;
		for (int k = 0; k < 3; k++)
		{
			if (Input.GetMouseButton(k))
			{
				flag3 = true;
				break;
			}
		}
		if (flag3)
		{
			this.mTooltipTime = 0f;
		}
		else if (this.useMouse && flag2 && (!this.stickyTooltip || UICamera.mHover != UICamera.mMouse[0].current))
		{
			if (this.mTooltipTime != 0f)
			{
				this.mTooltipTime = Time.realtimeSinceStartup + this.tooltipDelay;
			}
			else if (this.mTooltip != null)
			{
				this.ShowTooltip(false);
			}
		}
		if (this.useMouse && !flag3 && UICamera.mHover != null && UICamera.mHover != UICamera.mMouse[0].current)
		{
			if (this.mTooltip != null)
			{
				this.ShowTooltip(false);
			}
			UICamera.Highlight(UICamera.mHover, false);
			UICamera.mHover = null;
		}
		if (this.useMouse)
		{
			for (int l = 0; l < 3; l++)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(l);
				bool mouseButtonUp = Input.GetMouseButtonUp(l);
				UICamera.currentTouch = UICamera.mMouse[l];
				UICamera.currentTouchID = -1 - l;
				if (mouseButtonDown)
				{
					UICamera.currentTouch.pressedCam = UICamera.currentCamera;
				}
				else if (UICamera.currentTouch.pressed != null)
				{
					UICamera.currentCamera = UICamera.currentTouch.pressedCam;
				}
				this.ProcessTouch(mouseButtonDown, mouseButtonUp);
			}
			UICamera.currentTouch = null;
		}
		if (this.useMouse && !flag3 && UICamera.mHover != UICamera.mMouse[0].current)
		{
			this.mTooltipTime = Time.realtimeSinceStartup + this.tooltipDelay;
			UICamera.mHover = UICamera.mMouse[0].current;
			UICamera.Highlight(UICamera.mHover, true);
		}
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0004FACC File Offset: 0x0004DCCC
	public void ProcessTouches()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			UICamera.currentTouchID = ((!this.allowMultiTouch) ? 1 : touch.fingerId);
			UICamera.currentTouch = UICamera.GetTouch(UICamera.currentTouchID);
			bool flag = touch.phase == TouchPhase.Began || UICamera.currentTouch.touchBegan;
			bool flag2 = touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended;
			UICamera.currentTouch.touchBegan = false;
			if (flag)
			{
				UICamera.currentTouch.delta = Vector2.zero;
			}
			else
			{
				UICamera.currentTouch.delta = touch.position - UICamera.currentTouch.pos;
			}
			UICamera.currentTouch.pos = touch.position;
			UICamera.hoveredObject = ((!UICamera.Raycast(UICamera.currentTouch.pos, out UICamera.lastHit)) ? UICamera.fallThrough : UICamera.lastHit.collider.gameObject);
			if (UICamera.hoveredObject == null)
			{
				UICamera.hoveredObject = UICamera.genericEventHandler;
			}
			UICamera.currentTouch.current = UICamera.hoveredObject;
			UICamera.lastTouchPosition = UICamera.currentTouch.pos;
			if (flag)
			{
				UICamera.currentTouch.pressedCam = UICamera.currentCamera;
			}
			else if (UICamera.currentTouch.pressed != null)
			{
				UICamera.currentCamera = UICamera.currentTouch.pressedCam;
			}
			if (touch.tapCount > 1)
			{
				UICamera.currentTouch.clickTime = Time.realtimeSinceStartup;
			}
			this.ProcessTouch(flag, flag2);
			if (flag2)
			{
				UICamera.RemoveTouch(UICamera.currentTouchID);
			}
			UICamera.currentTouch = null;
			if (!this.allowMultiTouch)
			{
				break;
			}
		}
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0004FCAC File Offset: 0x0004DEAC
	public void ProcessOthers()
	{
		UICamera.currentTouchID = -100;
		UICamera.currentTouch = UICamera.mController;
		UICamera.inputHasFocus = UICamera.mSel != null && UICamera.mSel.GetComponent<UIInput>() != null;
		if (this.submitKey0 == KeyCode.None || !Input.GetKeyDown(this.submitKey0))
		{
			bool flag = this.submitKey1 != KeyCode.None && Input.GetKeyDown(this.submitKey1);
		}
		if (this.submitKey0 == KeyCode.None || !Input.GetKeyUp(this.submitKey0))
		{
			bool flag2 = this.submitKey1 != KeyCode.None && Input.GetKeyUp(this.submitKey1);
		}
		int num = 0;
		int num2 = 0;
		if (this.useKeyboard)
		{
			if (UICamera.inputHasFocus)
			{
				num += UICamera.GetDirection(KeyCode.UpArrow, KeyCode.DownArrow);
				num2 += UICamera.GetDirection(KeyCode.RightArrow, KeyCode.LeftArrow);
			}
			else
			{
				num += UICamera.GetDirection(KeyCode.W, KeyCode.UpArrow, KeyCode.S, KeyCode.DownArrow);
				num2 += UICamera.GetDirection(KeyCode.D, KeyCode.RightArrow, KeyCode.A, KeyCode.LeftArrow);
			}
		}
		if (this.useController)
		{
			if (!string.IsNullOrEmpty(this.verticalAxisName))
			{
				num += UICamera.GetDirection(this.verticalAxisName);
			}
			if (!string.IsNullOrEmpty(this.horizontalAxisName))
			{
				num2 += UICamera.GetDirection(this.horizontalAxisName);
			}
		}
		if (num != 0)
		{
			UICamera.Notify(UICamera.mSel, "OnKey", (num <= 0) ? KeyCode.DownArrow : KeyCode.UpArrow);
		}
		if (num2 != 0)
		{
			UICamera.Notify(UICamera.mSel, "OnKey", (num2 <= 0) ? KeyCode.LeftArrow : KeyCode.RightArrow);
		}
		if (this.useKeyboard && Input.GetKeyDown(KeyCode.Tab))
		{
			UICamera.Notify(UICamera.mSel, "OnKey", KeyCode.Tab);
		}
		if (this.cancelKey0 != KeyCode.None && Input.GetKeyDown(this.cancelKey0))
		{
			UICamera.Notify(UICamera.mSel, "OnKey", KeyCode.Escape);
		}
		if (this.cancelKey1 != KeyCode.None && Input.GetKeyDown(this.cancelKey1))
		{
			UICamera.Notify(UICamera.mSel, "OnKey", KeyCode.Escape);
		}
		UICamera.currentTouch = null;
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0004FF0C File Offset: 0x0004E10C
	public void ProcessTouch(bool pressed, bool unpressed)
	{
		bool flag = UICamera.currentTouch == UICamera.mMouse[0];
		float num = ((!flag) ? this.touchDragThreshold : this.mouseDragThreshold);
		float num2 = ((!flag) ? Mathf.Max(this.touchClickThreshold, (float)Screen.height * 0.1f) : this.mouseClickThreshold);
		if (pressed)
		{
			if (this.mTooltip != null)
			{
				this.ShowTooltip(false);
			}
			UICamera.currentTouch.pressStarted = true;
			UICamera.Notify(UICamera.currentTouch.pressed, "OnPress", false);
			UICamera.currentTouch.pressed = UICamera.currentTouch.current;
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.Always;
			UICamera.currentTouch.totalDelta = Vector2.zero;
			UICamera.currentTouch.dragStarted = false;
			UICamera.Notify(UICamera.currentTouch.pressed, "OnPress", true);
			if (UICamera.currentTouch.pressed != UICamera.mSel)
			{
				if (this.mTooltip != null)
				{
					this.ShowTooltip(false);
				}
				UICamera.selectedObject = null;
			}
		}
		else
		{
			if (!this.stickyPress && !unpressed && UICamera.currentTouch.pressStarted && UICamera.currentTouch.pressed != UICamera.hoveredObject)
			{
				UICamera.Notify(UICamera.currentTouch.pressed, "OnPress", false);
				UICamera.currentTouch.pressed = UICamera.hoveredObject;
				UICamera.Notify(UICamera.currentTouch.pressed, "OnPress", true);
			}
			if (UICamera.currentTouch.pressed != null)
			{
				float num3 = UICamera.currentTouch.delta.magnitude;
				if (num3 != 0f)
				{
					UICamera.currentTouch.totalDelta += UICamera.currentTouch.delta;
					num3 = UICamera.currentTouch.totalDelta.magnitude;
					if (!UICamera.currentTouch.dragStarted && num < num3)
					{
						UICamera.currentTouch.dragStarted = true;
						UICamera.currentTouch.delta = UICamera.currentTouch.totalDelta;
					}
					if (UICamera.currentTouch.dragStarted)
					{
						if (this.mTooltip != null)
						{
							this.ShowTooltip(false);
						}
						bool flag2 = UICamera.currentTouch.clickNotification == UICamera.ClickNotification.None;
						UICamera.Notify(UICamera.currentTouch.pressed, "OnDrag", UICamera.currentTouch.delta);
						if (flag2)
						{
							UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
						}
						else if (UICamera.currentTouch.clickNotification == UICamera.ClickNotification.BasedOnDelta && num2 < num3)
						{
							UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
						}
					}
				}
			}
		}
		if (unpressed)
		{
			UICamera.currentTouch.pressStarted = false;
			if (this.mTooltip != null)
			{
				this.ShowTooltip(false);
			}
			if (UICamera.currentTouch.pressed != null)
			{
				UICamera.Notify(UICamera.currentTouch.pressed, "OnPress", false);
				if (this.useMouse && UICamera.currentTouch.pressed == UICamera.mHover)
				{
					UICamera.Notify(UICamera.currentTouch.pressed, "OnHover", true);
				}
				if (UICamera.currentTouch.pressed == UICamera.currentTouch.current || (UICamera.currentTouch.clickNotification != UICamera.ClickNotification.None && UICamera.currentTouch.totalDelta.magnitude < num))
				{
					if (UICamera.currentTouch.pressed != UICamera.mSel)
					{
						UICamera.mSel = UICamera.currentTouch.pressed;
						UICamera.Notify(UICamera.currentTouch.pressed, "OnSelect", true);
					}
					else
					{
						UICamera.mSel = UICamera.currentTouch.pressed;
					}
					if (UICamera.currentTouch.clickNotification != UICamera.ClickNotification.None)
					{
						float realtimeSinceStartup = Time.realtimeSinceStartup;
						UICamera.Notify(UICamera.currentTouch.pressed, "OnClick", null);
						if (UICamera.currentTouch.clickTime + 0.35f > realtimeSinceStartup)
						{
							UICamera.Notify(UICamera.currentTouch.pressed, "OnDoubleClick", null);
						}
						UICamera.currentTouch.clickTime = realtimeSinceStartup;
					}
				}
				else
				{
					UICamera.Notify(UICamera.currentTouch.current, "OnDrop", UICamera.currentTouch.pressed);
				}
			}
			UICamera.currentTouch.dragStarted = false;
			UICamera.currentTouch.pressed = null;
		}
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x000503A8 File Offset: 0x0004E5A8
	public void ShowTooltip(bool val)
	{
		this.mTooltipTime = 0f;
		UICamera.Notify(this.mTooltip, "OnTooltip", val);
		if (!val)
		{
			this.mTooltip = null;
		}
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x000503E4 File Offset: 0x0004E5E4
	public static void ForceFullScreen(bool isTrue)
	{
	}

	// Token: 0x04000AEB RID: 2795
	public bool debug;

	// Token: 0x04000AEC RID: 2796
	public bool useMouse = true;

	// Token: 0x04000AED RID: 2797
	public bool useTouch = true;

	// Token: 0x04000AEE RID: 2798
	public bool allowMultiTouch = true;

	// Token: 0x04000AEF RID: 2799
	public bool useKeyboard = true;

	// Token: 0x04000AF0 RID: 2800
	public bool useController = true;

	// Token: 0x04000AF1 RID: 2801
	public bool stickyPress = true;

	// Token: 0x04000AF2 RID: 2802
	public LayerMask eventReceiverMask = -1;

	// Token: 0x04000AF3 RID: 2803
	public bool clipRaycasts = true;

	// Token: 0x04000AF4 RID: 2804
	public float tooltipDelay = 1f;

	// Token: 0x04000AF5 RID: 2805
	public bool stickyTooltip = true;

	// Token: 0x04000AF6 RID: 2806
	public float mouseDragThreshold = 4f;

	// Token: 0x04000AF7 RID: 2807
	public float mouseClickThreshold = 10f;

	// Token: 0x04000AF8 RID: 2808
	public float touchDragThreshold = 40f;

	// Token: 0x04000AF9 RID: 2809
	public float touchClickThreshold = 40f;

	// Token: 0x04000AFA RID: 2810
	public float rangeDistance = -1f;

	// Token: 0x04000AFB RID: 2811
	public string scrollAxisName = "Mouse ScrollWheel";

	// Token: 0x04000AFC RID: 2812
	public string verticalAxisName = "Vertical";

	// Token: 0x04000AFD RID: 2813
	public string horizontalAxisName = "Horizontal";

	// Token: 0x04000AFE RID: 2814
	public KeyCode submitKey0 = KeyCode.Return;

	// Token: 0x04000AFF RID: 2815
	public KeyCode submitKey1 = KeyCode.JoystickButton0;

	// Token: 0x04000B00 RID: 2816
	public KeyCode cancelKey0 = KeyCode.Escape;

	// Token: 0x04000B01 RID: 2817
	public KeyCode cancelKey1 = KeyCode.JoystickButton1;

	// Token: 0x04000B02 RID: 2818
	public static UICamera.OnCustomInput onCustomInput;

	// Token: 0x04000B03 RID: 2819
	public static bool showTooltips = true;

	// Token: 0x04000B04 RID: 2820
	public static Vector2 lastTouchPosition = Vector2.zero;

	// Token: 0x04000B05 RID: 2821
	public static RaycastHit lastHit;

	// Token: 0x04000B06 RID: 2822
	public static UICamera current = null;

	// Token: 0x04000B07 RID: 2823
	public static Camera currentCamera = null;

	// Token: 0x04000B08 RID: 2824
	public static int currentTouchID = -1;

	// Token: 0x04000B09 RID: 2825
	public static UICamera.MouseOrTouch currentTouch = null;

	// Token: 0x04000B0A RID: 2826
	public static bool inputHasFocus = false;

	// Token: 0x04000B0B RID: 2827
	public static GameObject genericEventHandler;

	// Token: 0x04000B0C RID: 2828
	public static GameObject fallThrough;

	// Token: 0x04000B0D RID: 2829
	private static List<UICamera> mList = new List<UICamera>();

	// Token: 0x04000B0E RID: 2830
	private static List<UICamera.Highlighted> mHighlighted = new List<UICamera.Highlighted>();

	// Token: 0x04000B0F RID: 2831
	private static GameObject mSel = null;

	// Token: 0x04000B10 RID: 2832
	private static UICamera.MouseOrTouch[] mMouse = new UICamera.MouseOrTouch[]
	{
		new UICamera.MouseOrTouch(),
		new UICamera.MouseOrTouch(),
		new UICamera.MouseOrTouch()
	};

	// Token: 0x04000B11 RID: 2833
	private static GameObject mHover;

	// Token: 0x04000B12 RID: 2834
	private static UICamera.MouseOrTouch mController = new UICamera.MouseOrTouch();

	// Token: 0x04000B13 RID: 2835
	private static float mNextEvent = 0f;

	// Token: 0x04000B14 RID: 2836
	private static Dictionary<int, UICamera.MouseOrTouch> mTouches = new Dictionary<int, UICamera.MouseOrTouch>();

	// Token: 0x04000B15 RID: 2837
	private GameObject mTooltip;

	// Token: 0x04000B16 RID: 2838
	private Camera mCam;

	// Token: 0x04000B17 RID: 2839
	private LayerMask mLayerMask;

	// Token: 0x04000B18 RID: 2840
	private float mTooltipTime;

	// Token: 0x04000B19 RID: 2841
	private bool mIsEditor;

	// Token: 0x04000B1A RID: 2842
	public static GameObject hoveredObject;

	// Token: 0x0200025B RID: 603
	public enum ClickNotification
	{
		// Token: 0x04000B1D RID: 2845
		None,
		// Token: 0x04000B1E RID: 2846
		Always,
		// Token: 0x04000B1F RID: 2847
		BasedOnDelta
	}

	// Token: 0x0200025C RID: 604
	public class MouseOrTouch
	{
		// Token: 0x04000B20 RID: 2848
		public Vector2 pos;

		// Token: 0x04000B21 RID: 2849
		public Vector2 delta;

		// Token: 0x04000B22 RID: 2850
		public Vector2 totalDelta;

		// Token: 0x04000B23 RID: 2851
		public Camera pressedCam;

		// Token: 0x04000B24 RID: 2852
		public GameObject current;

		// Token: 0x04000B25 RID: 2853
		public GameObject pressed;

		// Token: 0x04000B26 RID: 2854
		public float clickTime;

		// Token: 0x04000B27 RID: 2855
		public UICamera.ClickNotification clickNotification = UICamera.ClickNotification.Always;

		// Token: 0x04000B28 RID: 2856
		public bool touchBegan = true;

		// Token: 0x04000B29 RID: 2857
		public bool pressStarted;

		// Token: 0x04000B2A RID: 2858
		public bool dragStarted;
	}

	// Token: 0x0200025D RID: 605
	private class Highlighted
	{
		// Token: 0x04000B2B RID: 2859
		public GameObject go;

		// Token: 0x04000B2C RID: 2860
		public int counter;
	}

	// Token: 0x02000318 RID: 792
	// (Invoke) Token: 0x0600163E RID: 5694
	public delegate void OnCustomInput();
}
