using System;
using EB;
using UnityEngine;

// Token: 0x02000317 RID: 791
public class LoopingAnimation : MonoBehaviour
{
	// Token: 0x060017D8 RID: 6104 RVA: 0x000A3EA8 File Offset: 0x000A20A8
	private void Start()
	{
		this.AnimateArrow(null);
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x000A3EB4 File Offset: 0x000A20B4
	private void StartAnimation()
	{
		this._animating = true;
		this.AnimateArrow(null);
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x000A3EC4 File Offset: 0x000A20C4
	private void StopAnimation()
	{
		this._animating = false;
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x000A3ED0 File Offset: 0x000A20D0
	private void ForceStopAnimation()
	{
		this._animating = false;
		this._arrowAnimDirection = 1f;
		if (this._curAnimation != null)
		{
			this._curAnimation.End();
		}
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x000A3F08 File Offset: 0x000A2108
	private void AnimateArrow(EZAnimation anim)
	{
		if (!this._animating && this._arrowAnimDirection == 1f)
		{
			return;
		}
		this._curAnimation = AnimatePosition.Do(base.gameObject, this._animMode, this._destination * this._arrowAnimDirection, this._animationType, this._duration, this._delay, null, new global::EB.Action<EZAnimation>(this.AnimateArrow));
		this._arrowAnimDirection *= -1f;
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x000A3F8C File Offset: 0x000A218C
	private void OnDestroy()
	{
		this.ForceStopAnimation();
	}

	// Token: 0x04001883 RID: 6275
	public EZAnimation.ANIM_MODE _animMode;

	// Token: 0x04001884 RID: 6276
	public EZAnimation.Interpolator _animationType = new EZAnimation.Interpolator(EZAnimation.sinusInOut);

	// Token: 0x04001885 RID: 6277
	public Vector3 _destination = new Vector3(0f, 100f, 0f);

	// Token: 0x04001886 RID: 6278
	public float _duration = 1f;

	// Token: 0x04001887 RID: 6279
	public float _delay;

	// Token: 0x04001888 RID: 6280
	private float _arrowAnimDirection = 1f;

	// Token: 0x04001889 RID: 6281
	private bool _animating = true;

	// Token: 0x0400188A RID: 6282
	private AnimatePosition _curAnimation;
}
