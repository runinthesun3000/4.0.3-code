using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000210 RID: 528
[ExecuteInEditMode]
public class HolidayLightAnimator : MonoBehaviour
{
	// Token: 0x06000DC8 RID: 3528 RVA: 0x000513B4 File Offset: 0x0004F5B4
	private void Start()
	{
		if (this.channels == null)
		{
			this.channels = new List<HolidayLightAnimator.Channel>(4);
			for (int i = 0; i < 4; i++)
			{
				this.channels.Add(new HolidayLightAnimator.Channel());
			}
			this.crossfadeTime = 0.5f;
		}
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00051408 File Offset: 0x0004F608
	public void Init()
	{
		this.currentAnimationIndex = new int[4];
		this.currentAnimationDuration = new float[4];
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x00051424 File Offset: 0x0004F624
	private Color UpdateChannel(int c, float dT)
	{
		HolidayLightAnimator.Channel channel = this.channels[c];
		if (channel == null || channel.animations == null || channel.animations.Count == 0)
		{
			return Color.white;
		}
		if (this.currentAnimationIndex[c] >= channel.animations.Count)
		{
			this.currentAnimationIndex[c] = 0;
		}
		HolidayLightAnimator.Animation animation = channel.animations[this.currentAnimationIndex[c]];
		this.currentAnimationDuration[c] += dT;
		if (this.currentAnimationDuration[c] > animation.duration + this.crossfadeTime)
		{
			this.currentAnimationIndex[c] = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			animation = channel.animations[this.currentAnimationIndex[c]];
			this.currentAnimationDuration[c] = 0f;
			return animation.color;
		}
		if (this.currentAnimationDuration[c] > animation.duration && channel.animations.Count > 1)
		{
			int num = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			HolidayLightAnimator.Animation animation2 = channel.animations[num];
			return Color.Lerp(animation.color, animation2.color, (this.currentAnimationDuration[c] - animation.duration) / this.crossfadeTime);
		}
		return animation.color;
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x00051584 File Offset: 0x0004F784
	public void DoUpdate()
	{
		if (this.channels == null || this.channels.Count < 4)
		{
			return;
		}
		float smoothDeltaTime = Time.smoothDeltaTime;
		Color color = this.UpdateChannel(0, smoothDeltaTime);
		Color color2 = this.UpdateChannel(1, smoothDeltaTime);
		Color color3 = this.UpdateChannel(2, smoothDeltaTime);
		Color color4 = this.UpdateChannel(3, smoothDeltaTime);
		Color color5 = new Color(color.r, color2.r, color3.r, color4.r);
		Color color6 = new Color(color.g, color2.g, color3.g, color4.g);
		Color color7 = new Color(color.b, color2.b, color3.b, color4.b);
		Color color8 = new Color(color.a, color2.a, color3.a, color4.a);
		Shader.SetGlobalVector("holidayLightColorR", color5);
		Shader.SetGlobalVector("holidayLightColorG", color6);
		Shader.SetGlobalVector("holidayLightColorB", color7);
		Shader.SetGlobalVector("holidayLightColorA", color8);
	}

	// Token: 0x04000CAB RID: 3243
	public List<HolidayLightAnimator.Channel> channels;

	// Token: 0x04000CAC RID: 3244
	public float crossfadeTime;

	// Token: 0x04000CAD RID: 3245
	private int[] currentAnimationIndex;

	// Token: 0x04000CAE RID: 3246
	private float[] currentAnimationDuration;

	// Token: 0x02000211 RID: 529
	[Serializable]
	public class Animation
	{
		// Token: 0x04000CAF RID: 3247
		public Color color = Color.white;

		// Token: 0x04000CB0 RID: 3248
		public float duration = 3f;
	}

	// Token: 0x02000212 RID: 530
	[Serializable]
	public class Channel
	{
		// Token: 0x06000DCD RID: 3533 RVA: 0x000516CC File Offset: 0x0004F8CC
		public Channel()
		{
			this.animations = new List<HolidayLightAnimator.Animation>();
		}

		// Token: 0x04000CB1 RID: 3249
		public List<HolidayLightAnimator.Animation> animations;
	}
}
