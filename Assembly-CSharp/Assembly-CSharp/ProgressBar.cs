using System;
using UnityEngine;

// Token: 0x02000323 RID: 803
public class ProgressBar : MonoBehaviour
{
	// Token: 0x0600181D RID: 6173 RVA: 0x000A53D8 File Offset: 0x000A35D8
	public void Awake()
	{
		if (this._secondBarSprite != null)
		{
			this._secondBarSprite.gameObject.transform.localPosition = this._firstBarSprite.gameObject.transform.localPosition;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x0600181E RID: 6174 RVA: 0x000A5420 File Offset: 0x000A3620
	public float FirstBarCurValue
	{
		get
		{
			return this._firstBarCurValue;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x0600181F RID: 6175 RVA: 0x000A5428 File Offset: 0x000A3628
	public float SecondBarCurValue
	{
		get
		{
			return this._secondBarCurValue;
		}
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x000A5430 File Offset: 0x000A3630
	public void SetFirstBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == this._firstBarCurValue)
		{
			return;
		}
		if (this._firstBarAnim != null)
		{
			AnimateProgressBar.Finish(this._firstBarAnim);
		}
		this._firstBarAnim = AnimateProgressBar.Do(this._firstBarSprite, this._firstBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, this._emitter);
		this._firstBarCurValue = newValue;
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x000A5498 File Offset: 0x000A3698
	public void SetSecondBarValue(float newValue, float duration, float delay, bool animate = true)
	{
		if (newValue == 0f)
		{
			this._secondBarCurValue = newValue;
			this._secondBarSprite.transform.localScale = new Vector3(0f, this._secondBarSprite.transform.localScale.y, this._secondBarSprite.transform.localScale.z);
		}
		if (newValue == this._secondBarCurValue)
		{
			return;
		}
		if (this._secondBarAnim != null)
		{
			AnimateProgressBar.Finish(this._secondBarAnim);
		}
		this._secondBarAnim = AnimateProgressBar.Do(this._secondBarSprite, this._secondBarCurValue + this.startOffset, newValue + this.startOffset, duration, delay, animate, null);
		this._secondBarCurValue = newValue;
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x000A5558 File Offset: 0x000A3758
	public void RepositionSecondBar(float firstBarScale)
	{
		float num = this._firstBarSprite.gameObject.transform.localPosition.x + firstBarScale - this.secondBarStartOffset;
		if (num < this._firstBarSprite.gameObject.transform.localPosition.x)
		{
			num = this._firstBarSprite.gameObject.transform.localPosition.x;
		}
		this._secondBarSprite.gameObject.transform.localPosition = new Vector3(num, this._secondBarSprite.gameObject.transform.localPosition.y, this._secondBarSprite.gameObject.transform.localPosition.z);
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x000A5624 File Offset: 0x000A3824
	public void ResetAll()
	{
		this.ResetFirstBar();
		this.ResetSecondBar();
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x000A5634 File Offset: 0x000A3834
	public void ResetFirstBar()
	{
		this.ResetBar(ref this._firstBarSprite, ref this._firstBarCurValue);
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x000A5648 File Offset: 0x000A3848
	public void ResetSecondBar()
	{
		this.ResetBar(ref this._secondBarSprite, ref this._secondBarCurValue);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x000A565C File Offset: 0x000A385C
	private void ResetBar(ref UISlicedSprite sprite, ref float currentValue)
	{
		currentValue = 0f;
		sprite.transform.localScale = new Vector3(0f, sprite.transform.localScale.y, sprite.transform.localScale.z);
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x000A56B0 File Offset: 0x000A38B0
	public void OnDestroy()
	{
		AnimateProgressBar.FinishAll();
	}

	// Token: 0x040018D4 RID: 6356
	public UISlicedSprite _firstBarSprite;

	// Token: 0x040018D5 RID: 6357
	public UISlicedSprite _secondBarSprite;

	// Token: 0x040018D6 RID: 6358
	public float startOffset = 50f;

	// Token: 0x040018D7 RID: 6359
	public float secondBarStartOffset = 34f;

	// Token: 0x040018D8 RID: 6360
	private float _firstBarCurValue;

	// Token: 0x040018D9 RID: 6361
	private float _secondBarCurValue;

	// Token: 0x040018DA RID: 6362
	public AudioEmitter _emitter;

	// Token: 0x040018DB RID: 6363
	private AnimateProgressBar.ProgressBarAnimation _firstBarAnim;

	// Token: 0x040018DC RID: 6364
	private AnimateProgressBar.ProgressBarAnimation _secondBarAnim;
}
