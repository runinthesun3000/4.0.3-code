using System;
using EB;
using UnityEngine;

// Token: 0x0200030F RID: 783
public class LerpAlphaAnimation : MonoBehaviour
{
	// Token: 0x14000004 RID: 4
	// (add) Token: 0x060017AD RID: 6061 RVA: 0x000A36C0 File Offset: 0x000A18C0
	// (remove) Token: 0x060017AE RID: 6062 RVA: 0x000A36DC File Offset: 0x000A18DC
	public event global::EB.Action animationComplete;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x060017AF RID: 6063 RVA: 0x000A36F8 File Offset: 0x000A18F8
	// (remove) Token: 0x060017B0 RID: 6064 RVA: 0x000A3714 File Offset: 0x000A1914
	public event global::EB.Action animationStart;

	// Token: 0x060017B1 RID: 6065 RVA: 0x000A3730 File Offset: 0x000A1930
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAlphaAnimation.State.WaitingToMove;
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x000A3744 File Offset: 0x000A1944
	public void StopAnimation()
	{
		this.state = LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x000A3750 File Offset: 0x000A1950
	public bool IsAnimating()
	{
		return this.state != LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x000A3760 File Offset: 0x000A1960
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x000A3770 File Offset: 0x000A1970
	private void Awake()
	{
		this.widget = Util.FindComponent<UIWidget>(base.gameObject);
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x000A3784 File Offset: 0x000A1984
	public void Update()
	{
		switch (this.state)
		{
		case LerpAlphaAnimation.State.Stopped:
			return;
		case LerpAlphaAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAlphaAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAlphaAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAlphaAnimation.State.Stopped;
				this.progress = 0f;
				float num = this.endPoint;
				this.widget.alpha = num;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				float num = Mathf.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				this.widget.alpha = num;
			}
			break;
		}
	}

	// Token: 0x04001850 RID: 6224
	public float timeToBeginAnimation;

	// Token: 0x04001851 RID: 6225
	public float animationDuration;

	// Token: 0x04001852 RID: 6226
	public float startPoint;

	// Token: 0x04001853 RID: 6227
	public float endPoint;

	// Token: 0x04001854 RID: 6228
	private float progress;

	// Token: 0x04001855 RID: 6229
	private LerpAlphaAnimation.State state;

	// Token: 0x04001856 RID: 6230
	private UIWidget widget;

	// Token: 0x02000310 RID: 784
	public enum State
	{
		// Token: 0x0400185A RID: 6234
		Stopped,
		// Token: 0x0400185B RID: 6235
		WaitingToMove,
		// Token: 0x0400185C RID: 6236
		Moving
	}
}
