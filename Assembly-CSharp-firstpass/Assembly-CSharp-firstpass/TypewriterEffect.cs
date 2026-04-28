using System;
using System.Globalization;
using UnityEngine;

// Token: 0x020001FC RID: 508
[RequireComponent(typeof(UILabel))]
[AddComponentMenu("NGUI/Examples/Typewriter Effect")]
public class TypewriterEffect : MonoBehaviour
{
	// Token: 0x06000EFB RID: 3835 RVA: 0x0003F1C0 File Offset: 0x0003D3C0
	private void Update()
	{
		if (!this.destroyMe && !this.destroyed)
		{
			if (this.mLabel == null)
			{
				this.mLabel = base.GetComponent<UILabel>();
				this.mLabel.symbolStyle = UIFontBase.SymbolStyle.None;
				this.mText = this.mLabel.font.WrapText(this.mLabel.text, (float)this.mLabel.lineWidth / this.mLabel.cachedTransform.localScale.x, this.mLabel.maxLineCount, false, UIFontBase.SymbolStyle.None);
			}
			if (this.mOffset < this.mText.Length)
			{
				if (this.mNextChar <= Time.time)
				{
					this.charsPerSecond = Mathf.Max(1, this.charsPerSecond);
					float num = 1f / (float)this.charsPerSecond;
					char c = this.mText[this.mOffset];
					if (c == '.' || c == '\n' || c == '!' || c == '?')
					{
						num *= 4f;
					}
					this.mNextChar = Time.time + num;
					int num2 = 1;
					if (num < Time.deltaTime)
					{
						num2 = Mathf.Max(1, Mathf.RoundToInt(Time.deltaTime / num));
					}
					this.mOffset += num2;
					string text = this.mText.Substring(0, Mathf.Min(this.mOffset, this.mText.Length));
					if (text[text.Length - 1].Equals('\\'))
					{
						int num3 = (int)this.mText[text.Length];
						if (this.mText[text.Length].Equals('n'))
						{
							this.mOffset++;
						}
					}
					if (this.mLabel.supportEncoding)
					{
						int num4 = text.LastIndexOf('[');
						if (num4 >= 0)
						{
							int num5 = text.LastIndexOf(']');
							int num6 = this.mText.IndexOf(']', num4);
							if (num6 - num4 <= 7 && (num5 == -1 || num5 < num4))
							{
								if (num6 - num4 == 7)
								{
									string text2 = this.mText.Substring(num4 + 1, 6);
									int num7 = 0;
									if (int.TryParse(text2, NumberStyles.HexNumber, NumberFormatInfo.CurrentInfo, out num7))
									{
										this.mOffset = num6 + 1;
									}
								}
								else if (num6 - num4 == 2)
								{
									string text3 = this.mText.Substring(num4, 3);
									if (text3.Equals("[-]"))
									{
										this.mOffset = num6 + 1;
									}
								}
							}
						}
					}
					this.mLabel.text = this.mText.Substring(0, Mathf.Min(this.mOffset, this.mText.Length));
				}
			}
			else
			{
				this.destroyMe = true;
			}
		}
		if (this.destroyMe && !this.destroyed)
		{
			this.destroyed = true;
			global::UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0003F4D0 File Offset: 0x0003D6D0
	public void Complete()
	{
		if (!string.IsNullOrEmpty(this.mText) && this.mOffset < this.mText.Length && this.mLabel != null)
		{
			this.mLabel.text = this.mText;
			this.mOffset = this.mText.Length;
		}
		this.destroyMe = true;
	}

	// Token: 0x0400087F RID: 2175
	public int charsPerSecond = 40;

	// Token: 0x04000880 RID: 2176
	private UILabel mLabel;

	// Token: 0x04000881 RID: 2177
	private string mText;

	// Token: 0x04000882 RID: 2178
	private int mOffset;

	// Token: 0x04000883 RID: 2179
	private float mNextChar;

	// Token: 0x04000884 RID: 2180
	private bool destroyMe;

	// Token: 0x04000885 RID: 2181
	private bool destroyed;
}
