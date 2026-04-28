using System;
using EB;
using UnityEngine;

// Token: 0x02000319 RID: 793
public class StampAnimation : MonoBehaviour
{
	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x060017E7 RID: 6119 RVA: 0x000A418C File Offset: 0x000A238C
	// (set) Token: 0x060017E8 RID: 6120 RVA: 0x000A4194 File Offset: 0x000A2394
	public global::EB.Action<EZAnimation> OnAnimationFinishedDelegate
	{
		get
		{
			return this._onAnimationFinishedDelegate;
		}
		set
		{
			this._onAnimationFinishedDelegate = value;
		}
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000A41A0 File Offset: 0x000A23A0
	private void Awake()
	{
		this._initialScale = base.transform.localScale;
		base.transform.localScale *= this._initialSizeMultiplier;
		this._started = false;
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x000A41E4 File Offset: 0x000A23E4
	public void Begin(float timeScale = 1f, bool onceOnly = false)
	{
		if (!this._started)
		{
			if (onceOnly)
			{
				this._started = true;
			}
			this._timeScale = timeScale;
			base.transform.localScale *= this._initialSizeMultiplier;
			NGUITools.SetActive(base.gameObject, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnMinSize);
			this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale * this._minimumSizeMultiplier, new EZAnimation.Interpolator(EZAnimation.linear), this._downScaleDuration * this._timeScale, 0f, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x000A4290 File Offset: 0x000A2490
	private void OnDestroy()
	{
		if (this._anim != null)
		{
			this._anim.Stop();
		}
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x000A42A8 File Offset: 0x000A24A8
	private void OnMinSize(EZAnimation anim)
	{
		this._anim = AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, this._initialScale, new EZAnimation.Interpolator(EZAnimation.linear), this._bounceDuration * this._timeScale, 0f, null, this._onAnimationFinishedDelegate);
	}

	// Token: 0x04001894 RID: 6292
	public float _downScaleDuration = 0.6f;

	// Token: 0x04001895 RID: 6293
	public float _bounceDuration = 0.15f;

	// Token: 0x04001896 RID: 6294
	public float _initialSizeMultiplier = 1.5f;

	// Token: 0x04001897 RID: 6295
	public float _minimumSizeMultiplier = 0.95f;

	// Token: 0x04001898 RID: 6296
	private Vector3 _initialScale;

	// Token: 0x04001899 RID: 6297
	private float _timeScale;

	// Token: 0x0400189A RID: 6298
	private EZAnimation _anim;

	// Token: 0x0400189B RID: 6299
	private global::EB.Action<EZAnimation> _onAnimationFinishedDelegate;

	// Token: 0x0400189C RID: 6300
	private bool _started;
}
