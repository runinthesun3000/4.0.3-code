using System;
using UnityEngine;

// Token: 0x0200020A RID: 522
[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class UIButtonScale : MonoBehaviour
{
	// Token: 0x06000F42 RID: 3906 RVA: 0x000407A4 File Offset: 0x0003E9A4
	private void Start()
	{
		this.Init();
		this.mStarted = true;
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x000407B4 File Offset: 0x0003E9B4
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x000407E0 File Offset: 0x0003E9E0
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenScale component = this.tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.scale = this.mScale;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0004082C File Offset: 0x0003EA2C
	private void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.transform;
		}
		this.mScale = this.tweenTarget.localScale;
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x00040868 File Offset: 0x0003EA68
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mScale : Vector3.Scale(this.mScale, this.hover)) : Vector3.Scale(this.mScale, this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x000408E4 File Offset: 0x0003EAE4
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mScale : Vector3.Scale(this.mScale, this.hover)).method = UITweener.Method.EaseInOut;
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x040008CA RID: 2250
	public Transform tweenTarget;

	// Token: 0x040008CB RID: 2251
	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x040008CC RID: 2252
	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	// Token: 0x040008CD RID: 2253
	public float duration = 0.2f;

	// Token: 0x040008CE RID: 2254
	private Vector3 mScale;

	// Token: 0x040008CF RID: 2255
	private bool mStarted;

	// Token: 0x040008D0 RID: 2256
	private bool mHighlighted;
}
