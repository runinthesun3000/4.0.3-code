using System;
using UnityEngine;

// Token: 0x02000209 RID: 521
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x06000F3B RID: 3899 RVA: 0x000405A0 File Offset: 0x0003E7A0
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x000405B0 File Offset: 0x0003E7B0
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x000405DC File Offset: 0x0003E7DC
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.rotation = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x00040628 File Offset: 0x0003E828
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mRot = this.tweenTarget.localRotation;
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x00040664 File Offset: 0x0003E864
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))) : (this.mRot * Quaternion.Euler(this.pressed))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x000406EC File Offset: 0x0003E8EC
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040008C3 RID: 2243
	public Transform tweenTarget;

	// Token: 0x040008C4 RID: 2244
	public Vector3 hover = Vector3.zero;

	// Token: 0x040008C5 RID: 2245
	public Vector3 pressed = Vector3.zero;

	// Token: 0x040008C6 RID: 2246
	public float duration = 0.2f;

	// Token: 0x040008C7 RID: 2247
	private Quaternion mRot;

	// Token: 0x040008C8 RID: 2248
	private bool mStarted;

	// Token: 0x040008C9 RID: 2249
	private bool mHighlighted;
}
