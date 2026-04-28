using System;
using EB;
using UnityEngine;

// Token: 0x02000311 RID: 785
public class LerpAnimation : MonoBehaviour
{
	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060017B8 RID: 6072 RVA: 0x000A389C File Offset: 0x000A1A9C
	// (remove) Token: 0x060017B9 RID: 6073 RVA: 0x000A38B8 File Offset: 0x000A1AB8
	public event global::EB.Action animationComplete;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x060017BA RID: 6074 RVA: 0x000A38D4 File Offset: 0x000A1AD4
	// (remove) Token: 0x060017BB RID: 6075 RVA: 0x000A38F0 File Offset: 0x000A1AF0
	public event global::EB.Action animationStart;

	// Token: 0x060017BC RID: 6076 RVA: 0x000A390C File Offset: 0x000A1B0C
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAnimation.State.WaitingToMove;
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x000A3920 File Offset: 0x000A1B20
	public void StopAnimation()
	{
		this.state = LerpAnimation.State.Stopped;
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x000A392C File Offset: 0x000A1B2C
	public bool IsAnimating()
	{
		return this.state != LerpAnimation.State.Stopped;
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x000A393C File Offset: 0x000A1B3C
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x000A394C File Offset: 0x000A1B4C
	public void Update()
	{
		switch (this.state)
		{
		case LerpAnimation.State.Stopped:
			return;
		case LerpAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localPosition = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localPosition = vector;
			}
			break;
		}
	}

	// Token: 0x0400185D RID: 6237
	public float timeToBeginAnimation;

	// Token: 0x0400185E RID: 6238
	public float animationDuration;

	// Token: 0x0400185F RID: 6239
	public Vector3 startPoint;

	// Token: 0x04001860 RID: 6240
	public Vector3 endPoint;

	// Token: 0x04001861 RID: 6241
	private float progress;

	// Token: 0x04001862 RID: 6242
	private LerpAnimation.State state;

	// Token: 0x02000312 RID: 786
	public enum State
	{
		// Token: 0x04001866 RID: 6246
		Stopped,
		// Token: 0x04001867 RID: 6247
		WaitingToMove,
		// Token: 0x04001868 RID: 6248
		Moving
	}
}
