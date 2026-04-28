using System;
using EB;
using UnityEngine;

// Token: 0x02000226 RID: 550
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Slider")]
public class UISlider : IgnoreTimeScale
{
	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06000FEF RID: 4079 RVA: 0x00045C90 File Offset: 0x00043E90
	// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x00045C98 File Offset: 0x00043E98
	public float sliderValue
	{
		get
		{
			return this.mStepValue;
		}
		set
		{
			this.Set(value, false);
		}
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x00045CA4 File Offset: 0x00043EA4
	private void Init()
	{
		this.mInitDone = true;
		if (this.foreground != null)
		{
			this.mFGWidget = this.foreground.GetComponent<UIWidget>();
			this.mFGFilled = ((!(this.mFGWidget != null)) ? null : (this.mFGWidget as UIFilledSprite));
			this.mFGTrans = this.foreground.transform;
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.foreground.localScale;
			}
		}
		else if (this.mCol != null)
		{
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.mCol.size;
			}
		}
		else
		{
			global::EB.Debug.LogWarning("UISlider expected to find a foreground object or a box collider to work with", new object[] { this });
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x00045D98 File Offset: 0x00043F98
	private void Awake()
	{
		this.mTrans = base.transform;
		this.mCol = base.collider as BoxCollider;
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x00045DB8 File Offset: 0x00043FB8
	private void Start()
	{
		this.Init();
		if (Application.isPlaying && this.thumb != null && this.thumb.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.thumb.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressThumb));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragThumb));
		}
		this.Set(this.rawValue, true);
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x00045E60 File Offset: 0x00044060
	private void OnPress(bool pressed)
	{
		if (pressed && UICamera.currentTouchID != -100)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x00045E7C File Offset: 0x0004407C
	private void OnDrag(Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x00045E84 File Offset: 0x00044084
	private void OnPressThumb(GameObject go, bool pressed)
	{
		if (pressed)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x00045E94 File Offset: 0x00044094
	private void OnDragThumb(GameObject go, Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x00045E9C File Offset: 0x0004409C
	private void OnKey(KeyCode key)
	{
		float num = (((float)this.numberOfSteps <= 1f) ? 0.125f : (1f / (float)(this.numberOfSteps - 1)));
		if (this.direction == UISlider.Direction.Horizontal)
		{
			if (key == KeyCode.LeftArrow)
			{
				this.Set(this.rawValue - num, false);
			}
			else if (key == KeyCode.RightArrow)
			{
				this.Set(this.rawValue + num, false);
			}
		}
		else if (key == KeyCode.DownArrow)
		{
			this.Set(this.rawValue - num, false);
		}
		else if (key == KeyCode.UpArrow)
		{
			this.Set(this.rawValue + num, false);
		}
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x00045F58 File Offset: 0x00044158
	private void UpdateDrag()
	{
		if (this.mCol == null || UICamera.currentCamera == null || UICamera.currentTouch == null)
		{
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos);
		Plane plane = new Plane(this.mTrans.rotation * Vector3.back, this.mTrans.position);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		Vector3 vector = this.mTrans.localPosition + this.mCol.center - this.mCol.extents;
		Vector3 vector2 = this.mTrans.localPosition - vector;
		Vector3 vector3 = this.mTrans.InverseTransformPoint(ray.GetPoint(num));
		Vector3 vector4 = vector3 + vector2;
		this.Set((this.direction != UISlider.Direction.Horizontal) ? (vector4.y / this.mCol.size.y) : (vector4.x / this.mCol.size.x), false);
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x0004609C File Offset: 0x0004429C
	private void Set(float input, bool force)
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		float num = Mathf.Clamp01(input);
		if (num < 0.001f)
		{
			num = 0f;
		}
		this.rawValue = num;
		if (this.numberOfSteps > 1)
		{
			num = Mathf.Round(num * (float)(this.numberOfSteps - 1)) / (float)(this.numberOfSteps - 1);
		}
		if (force || this.mStepValue != num)
		{
			this.mStepValue = num;
			Vector3 vector = this.fullSize;
			if (this.direction == UISlider.Direction.Horizontal)
			{
				vector.x *= this.mStepValue;
			}
			else
			{
				vector.y *= this.mStepValue;
			}
			if (this.mFGFilled != null)
			{
				this.mFGFilled.fillAmount = this.mStepValue;
			}
			else if (this.foreground != null)
			{
				this.mFGTrans.localScale = vector;
				if (this.mFGWidget != null)
				{
					if (num > 0.001f)
					{
						this.mFGWidget.enabled = true;
						this.mFGWidget.MarkAsChanged();
					}
					else
					{
						this.mFGWidget.enabled = false;
					}
				}
			}
			if (this.thumb != null)
			{
				Vector3 localPosition = this.thumb.localPosition;
				if (this.mFGFilled != null)
				{
					if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Horizontal)
					{
						localPosition.x = ((!this.mFGFilled.invert) ? vector.x : (this.fullSize.x - vector.x));
					}
					else if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Vertical)
					{
						localPosition.y = ((!this.mFGFilled.invert) ? vector.y : (this.fullSize.y - vector.y));
					}
					else
					{
						global::EB.Debug.LogWarning("Slider thumb is only supported with Horizontal or Vertical fill direction", new object[] { this });
					}
				}
				else if (this.direction == UISlider.Direction.Horizontal)
				{
					localPosition.x = vector.x;
				}
				else
				{
					localPosition.y = vector.y;
				}
				this.thumb.localPosition = localPosition;
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName) && Application.isPlaying)
			{
				UISlider.current = this;
				this.eventReceiver.SendMessage(this.functionName, this.mStepValue, SendMessageOptions.DontRequireReceiver);
				UISlider.current = null;
			}
			if (this.onValueChange != null)
			{
				this.onValueChange(this.mStepValue);
			}
		}
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x0004636C File Offset: 0x0004456C
	public void ForceUpdate()
	{
		this.Set(this.rawValue, true);
	}

	// Token: 0x0400099E RID: 2462
	public static UISlider current;

	// Token: 0x0400099F RID: 2463
	public Transform foreground;

	// Token: 0x040009A0 RID: 2464
	public Transform thumb;

	// Token: 0x040009A1 RID: 2465
	public UISlider.Direction direction;

	// Token: 0x040009A2 RID: 2466
	public Vector2 fullSize = Vector2.zero;

	// Token: 0x040009A3 RID: 2467
	public GameObject eventReceiver;

	// Token: 0x040009A4 RID: 2468
	public string functionName = "OnSliderChange";

	// Token: 0x040009A5 RID: 2469
	public UISlider.OnValueChange onValueChange;

	// Token: 0x040009A6 RID: 2470
	public int numberOfSteps;

	// Token: 0x040009A7 RID: 2471
	[HideInInspector]
	[SerializeField]
	private float rawValue = 1f;

	// Token: 0x040009A8 RID: 2472
	private float mStepValue = 1f;

	// Token: 0x040009A9 RID: 2473
	private BoxCollider mCol;

	// Token: 0x040009AA RID: 2474
	private Transform mTrans;

	// Token: 0x040009AB RID: 2475
	private Transform mFGTrans;

	// Token: 0x040009AC RID: 2476
	private UIWidget mFGWidget;

	// Token: 0x040009AD RID: 2477
	private UIFilledSprite mFGFilled;

	// Token: 0x040009AE RID: 2478
	private bool mInitDone;

	// Token: 0x02000227 RID: 551
	public enum Direction
	{
		// Token: 0x040009B0 RID: 2480
		Horizontal,
		// Token: 0x040009B1 RID: 2481
		Vertical
	}

	// Token: 0x0200030B RID: 779
	// (Invoke) Token: 0x0600160A RID: 5642
	public delegate void OnValueChange(float val);
}
