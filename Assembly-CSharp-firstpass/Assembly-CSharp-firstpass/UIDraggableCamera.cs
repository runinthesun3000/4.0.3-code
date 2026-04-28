using System;
using EB;
using UnityEngine;

// Token: 0x02000216 RID: 534
[AddComponentMenu("NGUI/Interaction/Draggable Camera")]
[RequireComponent(typeof(Camera))]
public class UIDraggableCamera : IgnoreTimeScale
{
	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00041EE0 File Offset: 0x000400E0
	// (set) Token: 0x06000F7D RID: 3965 RVA: 0x00041EE8 File Offset: 0x000400E8
	public Vector2 currentMomentum
	{
		get
		{
			return this.mMomentum;
		}
		set
		{
			this.mMomentum = value;
		}
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x00041EF4 File Offset: 0x000400F4
	private void Awake()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		if (this.rootForBounds == null)
		{
			global::EB.Debug.LogError(NGUITools.GetHierarchy(base.gameObject) + " needs the 'Root For Bounds' parameter to be set", new object[] { this });
			base.enabled = false;
		}
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x00041F58 File Offset: 0x00040158
	private void Start()
	{
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x00041F6C File Offset: 0x0004016C
	private Vector3 CalculateConstrainOffset()
	{
		if (this.rootForBounds == null || this.rootForBounds.childCount == 0)
		{
			return Vector3.zero;
		}
		Vector3 vector = new Vector3(this.mCam.rect.xMin * (float)Screen.width, this.mCam.rect.yMin * (float)Screen.height, 0f);
		Vector3 vector2 = new Vector3(this.mCam.rect.xMax * (float)Screen.width, this.mCam.rect.yMax * (float)Screen.height, 0f);
		vector = this.mCam.ScreenToWorldPoint(vector);
		vector2 = this.mCam.ScreenToWorldPoint(vector2);
		Vector2 vector3 = new Vector2(this.mBounds.min.x, this.mBounds.min.y);
		Vector2 vector4 = new Vector2(this.mBounds.max.x, this.mBounds.max.y);
		return NGUIMath.ConstrainRect(vector3, vector4, vector, vector2);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x000420B4 File Offset: 0x000402B4
	public bool ConstrainToBounds(bool immediate)
	{
		if (this.mTrans != null && this.rootForBounds != null)
		{
			Vector3 vector = this.CalculateConstrainOffset();
			if (vector.magnitude > 0f)
			{
				if (immediate)
				{
					this.mTrans.position -= vector;
				}
				else
				{
					SpringPosition springPosition = SpringPosition.Begin(base.gameObject, this.mTrans.position - vector, 13f);
					springPosition.ignoreTimeScale = true;
					springPosition.worldSpace = true;
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x00042150 File Offset: 0x00040350
	public void Press(bool isPressed)
	{
		if (isPressed)
		{
			this.mDragStarted = false;
		}
		if (this.rootForBounds != null)
		{
			this.mPressed = isPressed;
			if (isPressed)
			{
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				this.mMomentum = Vector2.zero;
				this.mScroll = 0f;
				SpringPosition component = base.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else if (this.dragEffect == UIDragObject.DragEffect.MomentumAndSpring)
			{
				this.ConstrainToBounds(false);
			}
		}
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x000421E4 File Offset: 0x000403E4
	public void Drag(Vector2 delta)
	{
		if (this.smoothDragStart && !this.mDragStarted)
		{
			this.mDragStarted = true;
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
		if (this.mRoot != null)
		{
			delta *= this.mRoot.pixelSizeAdjustment;
		}
		Vector2 vector = Vector2.Scale(delta, -this.scale);
		this.mTrans.localPosition += vector;
		this.mMomentum = Vector2.Lerp(this.mMomentum, this.mMomentum + vector * (0.01f * this.momentumAmount), 0.67f);
		if (this.dragEffect != UIDragObject.DragEffect.MomentumAndSpring && this.ConstrainToBounds(true))
		{
			this.mMomentum = Vector2.zero;
			this.mScroll = 0f;
		}
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x000422D0 File Offset: 0x000404D0
	public void Scroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Mathf.Sign(this.mScroll) != Mathf.Sign(delta))
			{
				this.mScroll = 0f;
			}
			this.mScroll += delta * this.scrollWheelFactor;
		}
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x00042330 File Offset: 0x00040530
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this.mPressed)
		{
			SpringPosition component = base.GetComponent<SpringPosition>();
			if (component != null)
			{
				component.enabled = false;
			}
			this.mScroll = 0f;
		}
		else
		{
			this.mMomentum += this.scale * (this.mScroll * 20f);
			this.mScroll = NGUIMath.SpringLerp(this.mScroll, 0f, 20f, num);
			if (this.mMomentum.magnitude > 0.01f)
			{
				this.mTrans.localPosition += NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
				this.mBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.rootForBounds);
				if (!this.ConstrainToBounds(this.dragEffect == UIDragObject.DragEffect.None))
				{
					SpringPosition component2 = base.GetComponent<SpringPosition>();
					if (component2 != null)
					{
						component2.enabled = false;
					}
				}
				return;
			}
			this.mScroll = 0f;
		}
		NGUIMath.SpringDampen(ref this.mMomentum, 9f, num);
	}

	// Token: 0x04000913 RID: 2323
	public Transform rootForBounds;

	// Token: 0x04000914 RID: 2324
	public Vector2 scale = Vector2.one;

	// Token: 0x04000915 RID: 2325
	public float scrollWheelFactor;

	// Token: 0x04000916 RID: 2326
	public UIDragObject.DragEffect dragEffect = UIDragObject.DragEffect.MomentumAndSpring;

	// Token: 0x04000917 RID: 2327
	public bool smoothDragStart = true;

	// Token: 0x04000918 RID: 2328
	public float momentumAmount = 35f;

	// Token: 0x04000919 RID: 2329
	private Camera mCam;

	// Token: 0x0400091A RID: 2330
	private Transform mTrans;

	// Token: 0x0400091B RID: 2331
	private bool mPressed;

	// Token: 0x0400091C RID: 2332
	private Vector2 mMomentum = Vector2.zero;

	// Token: 0x0400091D RID: 2333
	private Bounds mBounds;

	// Token: 0x0400091E RID: 2334
	private float mScroll;

	// Token: 0x0400091F RID: 2335
	private UIRoot mRoot;

	// Token: 0x04000920 RID: 2336
	private bool mDragStarted;
}
