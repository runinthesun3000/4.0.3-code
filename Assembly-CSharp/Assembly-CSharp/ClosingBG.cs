using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000259 RID: 601
public class ClosingBG : MonoBehaviour
{
	// Token: 0x06001016 RID: 4118 RVA: 0x00061208 File Offset: 0x0005F408
	private void Awake()
	{
		this._bgAbove = Util.GetObjectExactMatch(base.gameObject, "BGAbove");
		this._bgBelow = Util.GetObjectExactMatch(base.gameObject, "BGBelow");
		this._originalPositions.Add(this._bgAbove, this._bgAbove.transform.localPosition);
		this._originalPositions.Add(this._bgBelow, this._bgBelow.transform.localPosition);
		this._bgAbove.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._bgBelow.transform.localPosition = new Vector3(0f, 5000f, 0f);
		this._emitter = base.gameObject.AddComponent<AudioEmitter>();
		this._emitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x000612E8 File Offset: 0x0005F4E8
	private void Start()
	{
		this.Animate();
	}

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06001018 RID: 4120 RVA: 0x000612F0 File Offset: 0x0005F4F0
	public bool AnimationFinished
	{
		get
		{
			return this._animFinishedAbove && this._animFinishedBelow;
		}
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00061308 File Offset: 0x0005F508
	public void Animate()
	{
		float num = 0f;
		this._emitter.Play(this._bounceAudio);
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, 2000f, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -2000f, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), this._closeAnimDuration, num, null, null));
		float num2 = this._bounceAnimDuration / 1.5f;
		num += this._closeAnimDuration;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove], this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow], this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), num2, num, null, null));
		float num3 = this._bounceAnimDuration - num2;
		num += num2;
		this._animations.Add(AnimatePosition.Do(this._bgAbove, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgAbove] + new Vector3(0f, this._bounceDistance, 0f), this._originalPositions[this._bgAbove], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedAbove = true;
		})));
		this._animations.Add(AnimatePosition.Do(this._bgBelow, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._bgBelow] + new Vector3(0f, -this._bounceDistance, 0f), this._originalPositions[this._bgBelow], new EZAnimation.Interpolator(EZAnimation.sinusOut), num3, num, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._animFinishedBelow = true;
		})));
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x000615D0 File Offset: 0x0005F7D0
	public void FinishAnimations()
	{
		foreach (AnimatePosition animatePosition in this._animations)
		{
			animatePosition.End();
		}
		this._bgAbove.transform.localPosition = this._originalPositions[this._bgAbove];
		this._bgBelow.transform.localPosition = this._originalPositions[this._bgBelow];
	}

	// Token: 0x04001024 RID: 4132
	public float _closeAnimDuration;

	// Token: 0x04001025 RID: 4133
	public float _bounceAnimDuration;

	// Token: 0x04001026 RID: 4134
	public float _bounceDistance;

	// Token: 0x04001027 RID: 4135
	public AudioEvent _bounceAudio;

	// Token: 0x04001028 RID: 4136
	private GameObject _bgAbove;

	// Token: 0x04001029 RID: 4137
	private GameObject _bgBelow;

	// Token: 0x0400102A RID: 4138
	private AudioEmitter _emitter;

	// Token: 0x0400102B RID: 4139
	private bool _animFinishedAbove;

	// Token: 0x0400102C RID: 4140
	private bool _animFinishedBelow;

	// Token: 0x0400102D RID: 4141
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	// Token: 0x0400102E RID: 4142
	private List<AnimatePosition> _animations = new List<AnimatePosition>();
}
