using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200030A RID: 778
public class AnimateText : MonoBehaviour
{
	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06001795 RID: 6037 RVA: 0x000A289C File Offset: 0x000A0A9C
	// (set) Token: 0x06001796 RID: 6038 RVA: 0x000A28A4 File Offset: 0x000A0AA4
	public global::EB.Action<UILabel> OnAnimationFinishedDelegate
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

	// Token: 0x06001797 RID: 6039 RVA: 0x000A28B0 File Offset: 0x000A0AB0
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, null, null, stringId, formatting, duration, delay, del, emitter);
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x000A28D4 File Offset: 0x000A0AD4
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, prefix, suffix, null, formatting, duration, delay, del, emitter);
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x000A28F8 File Offset: 0x000A0AF8
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		if (AnimateText._animateTextGameObject == null)
		{
			AnimateText._animateTextGameObject = new GameObject("TextAnimation");
			AnimateText._animateTextGameObject.AddComponent<AnimateText>();
		}
		AnimateText.TextAnimation textAnimation = new AnimateText.TextAnimation();
		textAnimation.label = label;
		textAnimation.startValue = startValue;
		textAnimation.currentValue = startValue;
		textAnimation.endValue = endValue;
		textAnimation.startTime = global::UnityEngine.Time.time + delay;
		textAnimation.endTime = textAnimation.startTime + duration;
		textAnimation.OnAnimationFinishedDelegate = del;
		textAnimation.suffix = suffix;
		textAnimation.formatting = formatting;
		textAnimation.emitter = emitter;
		textAnimation.stringId = stringId;
		if (prefix != null)
		{
			textAnimation.prefix = prefix;
		}
		else
		{
			textAnimation.prefix = string.Empty;
		}
		if (suffix != null)
		{
			textAnimation.suffix = suffix;
		}
		else
		{
			textAnimation.suffix = string.Empty;
		}
		AnimateText.animationList.Add(textAnimation);
		return textAnimation;
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x000A29E0 File Offset: 0x000A0BE0
	private void Update()
	{
		foreach (object obj in AnimateText.animationList)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			if (textAnimation != null)
			{
				if (textAnimation.label == null)
				{
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.endTime)
				{
					textAnimation.currentValue = textAnimation.endValue;
					AnimateText.UpdateLabel(textAnimation);
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.startTime)
				{
					textAnimation.OnAnimationUpdate();
					float num = (global::UnityEngine.Time.time - textAnimation.startTime) / (textAnimation.endTime - textAnimation.startTime);
					textAnimation.currentValue = textAnimation.startValue * (1f - num) + textAnimation.endValue * num;
					AnimateText.UpdateLabel(textAnimation);
					if (textAnimation.emitter != null && !textAnimation.emitter.GetIsPlaying())
					{
						textAnimation.emitter.m_AudioEvent.m_Loop = true;
						textAnimation.emitter.Play();
					}
				}
			}
		}
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x000A2B40 File Offset: 0x000A0D40
	private static void UpdateLabel(AnimateText.TextAnimation theAnim)
	{
		switch (theAnim.formatting)
		{
		case AnimateText.Formatting.Int:
			theAnim.label.text = theAnim.prefix + Localizer.FormatNumber(theAnim.currentValue, true) + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsOneDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.0") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsTwoDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.00") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsThreeDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.000") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.MinutesOneDecimal:
		{
			int num = (int)(theAnim.currentValue / 60f);
			float num2 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num.ToString("0"),
				":",
				num2.ToString("00.0"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesTwoDecimal:
		{
			int num3 = (int)(theAnim.currentValue / 60f);
			float num4 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num3.ToString("0"),
				":",
				num4.ToString("00.00"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesThreeDecimal:
		{
			int num5 = (int)(theAnim.currentValue / 60f);
			float num6 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num5.ToString("0"),
				":",
				num6.ToString("00.000"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.CustomFormat:
			theAnim.label.text = string.Format(theAnim.prefix, theAnim.currentValue);
			return;
		}
		global::EB.Debug.LogError("Unsupported format: {0}", new object[] { theAnim.formatting });
	}

	// Token: 0x04001825 RID: 6181
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001826 RID: 6182
	private static GameObject _animateTextGameObject;

	// Token: 0x04001827 RID: 6183
	private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

	// Token: 0x0200030B RID: 779
	public enum Formatting
	{
		// Token: 0x04001829 RID: 6185
		Int,
		// Token: 0x0400182A RID: 6186
		OneDecimal,
		// Token: 0x0400182B RID: 6187
		TwoDecimal,
		// Token: 0x0400182C RID: 6188
		ThreeDecimal,
		// Token: 0x0400182D RID: 6189
		SecondsOneDecimal,
		// Token: 0x0400182E RID: 6190
		SecondsTwoDecimal,
		// Token: 0x0400182F RID: 6191
		SecondsThreeDecimal,
		// Token: 0x04001830 RID: 6192
		MinutesOneDecimal,
		// Token: 0x04001831 RID: 6193
		MinutesTwoDecimal,
		// Token: 0x04001832 RID: 6194
		MinutesThreeDecimal,
		// Token: 0x04001833 RID: 6195
		CustomFormat
	}

	// Token: 0x0200030C RID: 780
	public class TextAnimation
	{
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x000A31B0 File Offset: 0x000A13B0
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x000A31B8 File Offset: 0x000A13B8
		public global::EB.Action<UILabel> OnAnimationFinishedDelegate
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

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x000A31C4 File Offset: 0x000A13C4
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x000A31CC File Offset: 0x000A13CC
		public global::EB.Action<UILabel> OnAnimationStartedDelegate
		{
			get
			{
				return this._onAnimationStartedDelegate;
			}
			set
			{
				this._onAnimationStartedDelegate = value;
			}
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000A31D8 File Offset: 0x000A13D8
		public void End()
		{
			this.currentValue = this.endValue;
			AnimateText.UpdateLabel(this);
			AnimateText.animationList.Remove(this);
			this.OnFinish();
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x000A3200 File Offset: 0x000A1400
		public void OnFinish()
		{
			if (this.OnAnimationFinishedDelegate != null)
			{
				this.OnAnimationFinishedDelegate(this.label);
			}
			if (this.emitter != null)
			{
				this.emitter.Stop();
			}
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000A3248 File Offset: 0x000A1448
		public void OnAnimationUpdate()
		{
			if (!this.animationStarted)
			{
				this.animationStarted = true;
				if (this.OnAnimationStartedDelegate != null)
				{
					this.OnAnimationStartedDelegate(this.label);
				}
			}
		}

		// Token: 0x04001834 RID: 6196
		public UILabel label;

		// Token: 0x04001835 RID: 6197
		public float startValue;

		// Token: 0x04001836 RID: 6198
		public float currentValue;

		// Token: 0x04001837 RID: 6199
		public float endValue;

		// Token: 0x04001838 RID: 6200
		public float startTime;

		// Token: 0x04001839 RID: 6201
		public float currentTime;

		// Token: 0x0400183A RID: 6202
		public float endTime;

		// Token: 0x0400183B RID: 6203
		public string prefix;

		// Token: 0x0400183C RID: 6204
		public string suffix;

		// Token: 0x0400183D RID: 6205
		public string stringId;

		// Token: 0x0400183E RID: 6206
		public AnimateText.Formatting formatting;

		// Token: 0x0400183F RID: 6207
		private bool animationStarted;

		// Token: 0x04001840 RID: 6208
		private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

		// Token: 0x04001841 RID: 6209
		private global::EB.Action<UILabel> _onAnimationStartedDelegate;

		// Token: 0x04001842 RID: 6210
		public AudioEmitter emitter;
	}
}
