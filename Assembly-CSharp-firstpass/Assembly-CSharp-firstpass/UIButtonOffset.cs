using System;
using UnityEngine;

// Token: 0x02000207 RID: 519
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x06000F2A RID: 3882 RVA: 0x000400F0 File Offset: 0x0003E2F0
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x00040100 File Offset: 0x0003E300
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x0004012C File Offset: 0x0003E32C
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.position = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x00040178 File Offset: 0x0003E378
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mPos = this.tweenTarget.localPosition;
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x000401B4 File Offset: 0x0003E3B4
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mPos : (this.mPos + this.hover)) : (this.mPos + this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x00040230 File Offset: 0x0003E430
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mPos : (this.mPos + this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040008AF RID: 2223
	public Transform tweenTarget;

	// Token: 0x040008B0 RID: 2224
	public Vector3 hover = Vector3.zero;

	// Token: 0x040008B1 RID: 2225
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x040008B2 RID: 2226
	public float duration = 0.2f;

	// Token: 0x040008B3 RID: 2227
	private Vector3 mPos;

	// Token: 0x040008B4 RID: 2228
	private bool mStarted;

	// Token: 0x040008B5 RID: 2229
	private bool mHighlighted;
}
