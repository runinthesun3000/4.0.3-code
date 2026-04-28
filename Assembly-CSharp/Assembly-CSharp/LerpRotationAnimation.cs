using System;
using EB;
using UnityEngine;

// Token: 0x02000313 RID: 787
public class LerpRotationAnimation : MonoBehaviour
{
	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060017C2 RID: 6082 RVA: 0x000A3A64 File Offset: 0x000A1C64
	// (remove) Token: 0x060017C3 RID: 6083 RVA: 0x000A3A80 File Offset: 0x000A1C80
	public event global::EB.Action animationComplete;

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x060017C4 RID: 6084 RVA: 0x000A3A9C File Offset: 0x000A1C9C
	// (remove) Token: 0x060017C5 RID: 6085 RVA: 0x000A3AB8 File Offset: 0x000A1CB8
	public event global::EB.Action animationStart;

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x060017C7 RID: 6087 RVA: 0x000A3AFC File Offset: 0x000A1CFC
	// (set) Token: 0x060017C6 RID: 6086 RVA: 0x000A3AD4 File Offset: 0x000A1CD4
	public Vector3 startPoint
	{
		get
		{
			return this.startPointQuat.eulerAngles;
		}
		set
		{
			this.startPointQuat = default(Quaternion);
			this.startPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060017C9 RID: 6089 RVA: 0x000A3B34 File Offset: 0x000A1D34
	// (set) Token: 0x060017C8 RID: 6088 RVA: 0x000A3B0C File Offset: 0x000A1D0C
	public Vector3 endPoint
	{
		get
		{
			return this.endPointQuat.eulerAngles;
		}
		set
		{
			this.endPointQuat = default(Quaternion);
			this.endPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x000A3B44 File Offset: 0x000A1D44
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpRotationAnimation.State.WaitingToMove;
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x000A3B58 File Offset: 0x000A1D58
	public void StopAnimation()
	{
		this.state = LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x000A3B64 File Offset: 0x000A1D64
	public bool IsAnimating()
	{
		return this.state != LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x000A3B74 File Offset: 0x000A1D74
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x000A3B84 File Offset: 0x000A1D84
	public void Update()
	{
		switch (this.state)
		{
		case LerpRotationAnimation.State.Stopped:
			return;
		case LerpRotationAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpRotationAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpRotationAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpRotationAnimation.State.Stopped;
				this.progress = 0f;
				Quaternion quaternion = this.endPointQuat;
				base.transform.localRotation = quaternion;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Quaternion quaternion = Quaternion.Lerp(this.startPointQuat, this.endPointQuat, this.progress / this.animationDuration);
				base.transform.localRotation = quaternion;
			}
			break;
		}
	}

	// Token: 0x04001869 RID: 6249
	public float timeToBeginAnimation;

	// Token: 0x0400186A RID: 6250
	public float animationDuration;

	// Token: 0x0400186B RID: 6251
	private Quaternion startPointQuat;

	// Token: 0x0400186C RID: 6252
	private Quaternion endPointQuat;

	// Token: 0x0400186D RID: 6253
	private float progress;

	// Token: 0x0400186E RID: 6254
	private LerpRotationAnimation.State state;

	// Token: 0x02000314 RID: 788
	public enum State
	{
		// Token: 0x04001872 RID: 6258
		Stopped,
		// Token: 0x04001873 RID: 6259
		WaitingToMove,
		// Token: 0x04001874 RID: 6260
		Moving
	}
}
