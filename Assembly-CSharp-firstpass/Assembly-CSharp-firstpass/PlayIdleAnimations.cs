using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001F7 RID: 503
[AddComponentMenu("NGUI/Examples/Play Idle Animations")]
public class PlayIdleAnimations : MonoBehaviour
{
	// Token: 0x06000EEC RID: 3820 RVA: 0x0003EBE4 File Offset: 0x0003CDE4
	private void Start()
	{
		this.mAnim = base.GetComponentInChildren<Animation>();
		if (this.mAnim == null)
		{
			global::EB.Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has no Animation component", new object[0]);
			global::UnityEngine.Object.Destroy(this);
		}
		else
		{
			foreach (object obj in this.mAnim)
			{
				AnimationState animationState = (AnimationState)obj;
				if (animationState.clip.name == "idle")
				{
					animationState.layer = 0;
					this.mIdle = animationState.clip;
					this.mAnim.Play(this.mIdle.name);
				}
				else if (animationState.clip.name.StartsWith("idle"))
				{
					animationState.layer = 1;
					this.mBreaks.Add(animationState.clip);
				}
			}
			if (this.mBreaks.Count == 0)
			{
				global::UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0003ED28 File Offset: 0x0003CF28
	private void Update()
	{
		if (this.mNextBreak < global::UnityEngine.Time.time)
		{
			if (this.mBreaks.Count == 1)
			{
				AnimationClip animationClip = this.mBreaks[0];
				this.mNextBreak = global::UnityEngine.Time.time + animationClip.length + global::UnityEngine.Random.Range(5f, 15f);
				this.mAnim.CrossFade(animationClip.name);
			}
			else
			{
				int num = global::UnityEngine.Random.Range(0, this.mBreaks.Count - 1);
				if (this.mLastIndex == num)
				{
					num++;
					if (num >= this.mBreaks.Count)
					{
						num = 0;
					}
				}
				this.mLastIndex = num;
				AnimationClip animationClip2 = this.mBreaks[num];
				this.mNextBreak = global::UnityEngine.Time.time + animationClip2.length + global::UnityEngine.Random.Range(2f, 8f);
				this.mAnim.CrossFade(animationClip2.name);
			}
		}
	}

	// Token: 0x04000871 RID: 2161
	private Animation mAnim;

	// Token: 0x04000872 RID: 2162
	private AnimationClip mIdle;

	// Token: 0x04000873 RID: 2163
	private List<AnimationClip> mBreaks = new List<AnimationClip>();

	// Token: 0x04000874 RID: 2164
	private float mNextBreak;

	// Token: 0x04000875 RID: 2165
	private int mLastIndex;
}
