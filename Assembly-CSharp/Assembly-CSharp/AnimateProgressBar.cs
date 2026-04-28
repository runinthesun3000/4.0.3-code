using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000308 RID: 776
public class AnimateProgressBar : MonoBehaviour
{
	// Token: 0x0600178D RID: 6029 RVA: 0x000A259C File Offset: 0x000A079C
	public static AnimateProgressBar.ProgressBarAnimation Do(UISlicedSprite sprite, float startValue, float endValue, float duration, float delay, bool animate = true, AudioEmitter emitter = null)
	{
		if (AnimateProgressBar._animateProgressBarGameObj == null)
		{
			AnimateProgressBar._animateProgressBarGameObj = new GameObject("ProgressBarAnimation");
			AnimateProgressBar._animateProgressBarGameObj.AddComponent<AnimateProgressBar>();
		}
		AnimateProgressBar.ProgressBarAnimation progressBarAnimation = new AnimateProgressBar.ProgressBarAnimation();
		progressBarAnimation.sprite = sprite;
		progressBarAnimation.startValue = startValue;
		progressBarAnimation.currentValue = startValue;
		progressBarAnimation.endValue = endValue;
		progressBarAnimation.startTime = Time.time + delay;
		progressBarAnimation.stepAmount = (endValue - startValue) / duration;
		AnimateProgressBar._animationList.Add(progressBarAnimation);
		if (!animate)
		{
			AnimateProgressBar.Finish(progressBarAnimation);
		}
		if (emitter != null)
		{
			emitter.m_AudioEvent.m_Loop = true;
			emitter.Play();
			progressBarAnimation.emitter = emitter;
		}
		return progressBarAnimation;
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x000A2654 File Offset: 0x000A0854
	public static void Finish(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.currentValue = theAnim.endValue;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
		if (theAnim.emitter != null)
		{
			theAnim.emitter.Stop();
		}
		AnimateProgressBar._animationList.Remove(theAnim);
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x000A26D0 File Offset: 0x000A08D0
	public static void FinishAll()
	{
		while (AnimateProgressBar._animationList.Count != 0)
		{
			AnimateProgressBar.Finish(AnimateProgressBar._animationList[0]);
		}
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x000A2704 File Offset: 0x000A0904
	private void Update()
	{
		foreach (AnimateProgressBar.ProgressBarAnimation progressBarAnimation in AnimateProgressBar._animationList)
		{
			if (progressBarAnimation != null)
			{
				if (Time.time >= progressBarAnimation.startTime)
				{
					if (progressBarAnimation.currentValue > progressBarAnimation.endValue)
					{
						if (progressBarAnimation.emitter != null)
						{
							progressBarAnimation.emitter.Stop();
						}
						progressBarAnimation.currentValue = progressBarAnimation.endValue;
						this.UpdateProgressBar(progressBarAnimation);
						AnimateProgressBar._animationList.Remove(progressBarAnimation);
						break;
					}
					this.UpdateProgressBar(progressBarAnimation);
					progressBarAnimation.currentValue += progressBarAnimation.stepAmount * Time.deltaTime;
					if (progressBarAnimation.emitter != null)
					{
						float num = progressBarAnimation.currentValue / (progressBarAnimation.endValue - progressBarAnimation.startValue);
						float num2 = 1f;
						float num3 = 0.1f;
						float num4 = num * num3 + num2;
						progressBarAnimation.emitter.SetPitchScalar(num4);
					}
				}
			}
		}
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x000A2838 File Offset: 0x000A0A38
	private void UpdateProgressBar(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
	}

	// Token: 0x0400181A RID: 6170
	private static List<AnimateProgressBar.ProgressBarAnimation> _animationList = new List<AnimateProgressBar.ProgressBarAnimation>();

	// Token: 0x0400181B RID: 6171
	private static GameObject _animateProgressBarGameObj = null;

	// Token: 0x0400181C RID: 6172
	private AudioEvent _sound;

	// Token: 0x02000309 RID: 777
	public class ProgressBarAnimation
	{
		// Token: 0x0400181D RID: 6173
		public UISlicedSprite sprite;

		// Token: 0x0400181E RID: 6174
		public float startValue;

		// Token: 0x0400181F RID: 6175
		public float currentValue;

		// Token: 0x04001820 RID: 6176
		public float endValue;

		// Token: 0x04001821 RID: 6177
		public float startTime;

		// Token: 0x04001822 RID: 6178
		public float currentTime;

		// Token: 0x04001823 RID: 6179
		public float stepAmount;

		// Token: 0x04001824 RID: 6180
		public AudioEmitter emitter;
	}
}
