using System;
using UnityEngine;

// Token: 0x02000224 RID: 548
[AddComponentMenu("NGUI/Interaction/Scroll Bar")]
[ExecuteInEditMode]
public class UIScrollBar : MonoBehaviour
{
	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0004520C File Offset: 0x0004340C
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00045234 File Offset: 0x00043434
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = NGUITools.FindCameraForLayer(base.gameObject.layer);
			}
			return this.mCam;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x00045264 File Offset: 0x00043464
	// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0004526C File Offset: 0x0004346C
	public UISprite background
	{
		get
		{
			return this.mBG;
		}
		set
		{
			if (this.mBG != value)
			{
				this.mBG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00045290 File Offset: 0x00043490
	// (set) Token: 0x06000FDA RID: 4058 RVA: 0x00045298 File Offset: 0x00043498
	public UISprite foreground
	{
		get
		{
			return this.mFG;
		}
		set
		{
			if (this.mFG != value)
			{
				this.mFG = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06000FDB RID: 4059 RVA: 0x000452BC File Offset: 0x000434BC
	// (set) Token: 0x06000FDC RID: 4060 RVA: 0x000452C4 File Offset: 0x000434C4
	public UIScrollBar.Direction direction
	{
		get
		{
			return this.mDir;
		}
		set
		{
			if (this.mDir != value)
			{
				this.mDir = value;
				this.mIsDirty = true;
				if (this.mBG != null)
				{
					Transform cachedTransform = this.mBG.cachedTransform;
					Vector3 localScale = cachedTransform.localScale;
					if ((this.mDir == UIScrollBar.Direction.Vertical && localScale.x > localScale.y) || (this.mDir == UIScrollBar.Direction.Horizontal && localScale.x < localScale.y))
					{
						float x = localScale.x;
						localScale.x = localScale.y;
						localScale.y = x;
						cachedTransform.localScale = localScale;
						this.ForceUpdate();
						if (this.mBG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mBG.gameObject);
						}
						if (this.mFG.collider != null)
						{
							NGUITools.AddWidgetCollider(this.mFG.gameObject);
						}
					}
				}
			}
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06000FDD RID: 4061 RVA: 0x000453C8 File Offset: 0x000435C8
	// (set) Token: 0x06000FDE RID: 4062 RVA: 0x000453D0 File Offset: 0x000435D0
	public bool inverted
	{
		get
		{
			return this.mInverted;
		}
		set
		{
			if (this.mInverted != value)
			{
				this.mInverted = value;
				this.mIsDirty = true;
			}
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000FDF RID: 4063 RVA: 0x000453EC File Offset: 0x000435EC
	// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x000453F4 File Offset: 0x000435F4
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mScroll != num)
			{
				this.mScroll = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0004543C File Offset: 0x0004363C
	// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x00045444 File Offset: 0x00043644
	public float barSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mSize != num)
			{
				this.mSize = num;
				this.mIsDirty = true;
				if (this.onChange != null)
				{
					this.onChange(this);
				}
			}
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0004548C File Offset: 0x0004368C
	// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x000454D8 File Offset: 0x000436D8
	public float alpha
	{
		get
		{
			if (this.mFG != null)
			{
				return this.mFG.alpha;
			}
			if (this.mBG != null)
			{
				return this.mBG.alpha;
			}
			return 0f;
		}
		set
		{
			if (this.mFG != null)
			{
				this.mFG.alpha = value;
				NGUITools.SetActiveSelf(this.mFG.gameObject, this.mFG.alpha > 0.001f);
			}
			if (this.mBG != null)
			{
				this.mBG.alpha = value;
				NGUITools.SetActiveSelf(this.mBG.gameObject, this.mBG.alpha > 0.001f);
			}
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00045564 File Offset: 0x00043764
	private void CenterOnPos(Vector2 localPos)
	{
		if (this.mBG == null || this.mFG == null)
		{
			return;
		}
		Bounds bounds = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mBG);
		Bounds bounds2 = NGUIMath.CalculateRelativeInnerBounds(this.cachedTransform, this.mFG);
		if (this.mDir == UIScrollBar.Direction.Horizontal)
		{
			float num = bounds.size.x - bounds2.size.x;
			float num2 = num * 0.5f;
			float num3 = bounds.center.x - num2;
			float num4 = ((num <= 0f) ? 0f : ((localPos.x - num3) / num));
			this.scrollValue = ((!this.mInverted) ? num4 : (1f - num4));
		}
		else
		{
			float num5 = bounds.size.y - bounds2.size.y;
			float num6 = num5 * 0.5f;
			float num7 = bounds.center.y - num6;
			float num8 = ((num5 <= 0f) ? 0f : (1f - (localPos.y - num7) / num5));
			this.scrollValue = ((!this.mInverted) ? num8 : (1f - num8));
		}
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x000456D8 File Offset: 0x000438D8
	private void Reposition(Vector2 screenPos)
	{
		Transform cachedTransform = this.cachedTransform;
		Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
		Ray ray = this.cachedCamera.ScreenPointToRay(screenPos);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		this.CenterOnPos(cachedTransform.InverseTransformPoint(ray.GetPoint(num)));
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00045744 File Offset: 0x00043944
	private void OnPressBackground(GameObject go, bool isPressed)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
		if (!isPressed && this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00045784 File Offset: 0x00043984
	private void OnDragBackground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(UICamera.lastTouchPosition);
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x0004579C File Offset: 0x0004399C
	private void OnPressForeground(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.mCam = UICamera.currentCamera;
			Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.mFG.cachedTransform);
			this.mScreenPos = this.mCam.WorldToScreenPoint(bounds.center);
		}
		else if (this.onDragFinished != null)
		{
			this.onDragFinished();
		}
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x00045804 File Offset: 0x00043A04
	private void OnDragForeground(GameObject go, Vector2 delta)
	{
		this.mCam = UICamera.currentCamera;
		this.Reposition(this.mScreenPos + UICamera.currentTouch.totalDelta);
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x00045838 File Offset: 0x00043A38
	private void Start()
	{
		if (this.background != null && this.background.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressBackground));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragBackground));
		}
		if (this.foreground != null && this.foreground.collider != null)
		{
			UIEventListener uieventListener4 = UIEventListener.Get(this.foreground.gameObject);
			UIEventListener uieventListener5 = uieventListener4;
			uieventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener5.onPress, new UIEventListener.BoolDelegate(this.OnPressForeground));
			UIEventListener uieventListener6 = uieventListener4;
			uieventListener6.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener6.onDrag, new UIEventListener.VectorDelegate(this.OnDragForeground));
		}
		this.ForceUpdate();
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x00045944 File Offset: 0x00043B44
	private void Update()
	{
		if (this.mIsDirty)
		{
			this.ForceUpdate();
		}
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00045958 File Offset: 0x00043B58
	public void ForceUpdate()
	{
		this.mIsDirty = false;
		if (this.mBG != null && this.mFG != null)
		{
			this.mSize = Mathf.Clamp01(this.mSize);
			this.mScroll = Mathf.Clamp01(this.mScroll);
			Vector4 border = this.mBG.border;
			Vector4 border2 = this.mFG.border;
			Vector2 vector = new Vector2(Mathf.Max(0f, this.mBG.cachedTransform.localScale.x - border.x - border.z), Mathf.Max(0f, this.mBG.cachedTransform.localScale.y - border.y - border.w));
			float num = ((!this.mInverted) ? this.mScroll : (1f - this.mScroll));
			if (this.mDir == UIScrollBar.Direction.Horizontal)
			{
				Vector2 vector2 = new Vector2(vector.x * this.mSize, vector.y);
				this.mFG.pivot = UIWidget.Pivot.Left;
				this.mBG.pivot = UIWidget.Pivot.Left;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(border.x - border2.x + (vector.x - vector2.x) * num, 0f, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector2.x + border2.x + border2.z, vector2.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
			else
			{
				Vector2 vector3 = new Vector2(vector.x, vector.y * this.mSize);
				this.mFG.pivot = UIWidget.Pivot.Top;
				this.mBG.pivot = UIWidget.Pivot.Top;
				this.mBG.cachedTransform.localPosition = Vector3.zero;
				this.mFG.cachedTransform.localPosition = new Vector3(0f, -border.y + border2.y - (vector.y - vector3.y) * num, 0f);
				this.mFG.cachedTransform.localScale = new Vector3(vector3.x + border2.x + border2.z, vector3.y + border2.y + border2.w, 1f);
				if (num < 0.999f && num > 0.001f)
				{
					this.mFG.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0400098F RID: 2447
	[SerializeField]
	[HideInInspector]
	private UISprite mBG;

	// Token: 0x04000990 RID: 2448
	[SerializeField]
	[HideInInspector]
	private UISprite mFG;

	// Token: 0x04000991 RID: 2449
	[HideInInspector]
	[SerializeField]
	private UIScrollBar.Direction mDir;

	// Token: 0x04000992 RID: 2450
	[SerializeField]
	[HideInInspector]
	private bool mInverted;

	// Token: 0x04000993 RID: 2451
	[HideInInspector]
	[SerializeField]
	private float mScroll;

	// Token: 0x04000994 RID: 2452
	[HideInInspector]
	[SerializeField]
	private float mSize = 1f;

	// Token: 0x04000995 RID: 2453
	private Transform mTrans;

	// Token: 0x04000996 RID: 2454
	private bool mIsDirty;

	// Token: 0x04000997 RID: 2455
	private Camera mCam;

	// Token: 0x04000998 RID: 2456
	private Vector2 mScreenPos = Vector2.zero;

	// Token: 0x04000999 RID: 2457
	public UIScrollBar.OnScrollBarChange onChange;

	// Token: 0x0400099A RID: 2458
	public UIScrollBar.OnDragFinished onDragFinished;

	// Token: 0x02000225 RID: 549
	public enum Direction
	{
		// Token: 0x0400099C RID: 2460
		Horizontal,
		// Token: 0x0400099D RID: 2461
		Vertical
	}

	// Token: 0x02000309 RID: 777
	// (Invoke) Token: 0x06001602 RID: 5634
	public delegate void OnScrollBarChange(UIScrollBar sb);

	// Token: 0x0200030A RID: 778
	// (Invoke) Token: 0x06001606 RID: 5638
	public delegate void OnDragFinished();
}
