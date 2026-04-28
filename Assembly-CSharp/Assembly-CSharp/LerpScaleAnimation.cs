using System;
using EB;
using UnityEngine;

// Token: 0x02000315 RID: 789
public class LerpScaleAnimation : MonoBehaviour
{
	// Token: 0x1400000A RID: 10
	// (add) Token: 0x060017D0 RID: 6096 RVA: 0x000A3C9C File Offset: 0x000A1E9C
	// (remove) Token: 0x060017D1 RID: 6097 RVA: 0x000A3CB8 File Offset: 0x000A1EB8
	public event global::EB.Action animationComplete;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x060017D2 RID: 6098 RVA: 0x000A3CD4 File Offset: 0x000A1ED4
	// (remove) Token: 0x060017D3 RID: 6099 RVA: 0x000A3CF0 File Offset: 0x000A1EF0
	public event global::EB.Action animationStart;

	// Token: 0x060017D4 RID: 6100 RVA: 0x000A3D0C File Offset: 0x000A1F0C
	private void Awake()
	{
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x000A3D10 File Offset: 0x000A1F10
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpScaleAnimation.State.WaitingToMove;
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x000A3D24 File Offset: 0x000A1F24
	public void Update()
	{
		switch (this.state)
		{
		case LerpScaleAnimation.State.Stopped:
			return;
		case LerpScaleAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation || this.disabledForPerformance)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpScaleAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpScaleAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration || this.disabledForPerformance)
			{
				this.state = LerpScaleAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localScale = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localScale = vector;
			}
			break;
		}
	}

	// Token: 0x04001875 RID: 6261
	public bool turnOffForLowQualityDevices;

	// Token: 0x04001876 RID: 6262
	public float timeToBeginAnimation;

	// Token: 0x04001877 RID: 6263
	public float animationDuration;

	// Token: 0x04001878 RID: 6264
	public Vector3 startPoint;

	// Token: 0x04001879 RID: 6265
	public Vector3 endPoint;

	// Token: 0x0400187A RID: 6266
	private float progress;

	// Token: 0x0400187B RID: 6267
	private LerpScaleAnimation.State state;

	// Token: 0x0400187C RID: 6268
	private bool disabledForPerformance;

	// Token: 0x02000316 RID: 790
	public enum State
	{
		// Token: 0x04001880 RID: 6272
		Stopped,
		// Token: 0x04001881 RID: 6273
		WaitingToMove,
		// Token: 0x04001882 RID: 6274
		Moving
	}
}
