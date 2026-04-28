using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000274 RID: 628
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x06001274 RID: 4724 RVA: 0x000583B8 File Offset: 0x000565B8
	public void Clear()
	{
		this.mParagraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x000583CC File Offset: 0x000565CC
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x000583D8 File Offset: 0x000565D8
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.mParagraphs.Count < this.maxEntries)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		if (this.textLabel != null && this.textLabel.font != null)
		{
			paragraph.lines = this.textLabel.font.WrapText(paragraph.text, this.maxWidth / this.textLabel.transform.localScale.y, this.textLabel.maxLineCount, this.textLabel.supportEncoding, this.textLabel.symbolStyle).Split(this.mSeparator);
			this.mTotalLines = 0;
			int i = 0;
			int count = this.mParagraphs.Count;
			while (i < count)
			{
				this.mTotalLines += this.mParagraphs[i].lines.Length;
				i++;
			}
		}
		if (updateVisible)
		{
			this.UpdateVisibleText();
		}
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x00058514 File Offset: 0x00056714
	private void Awake()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.textLabel != null)
		{
			this.textLabel.lineWidth = 0;
		}
		Collider collider = base.collider;
		if (collider != null)
		{
			if (this.maxHeight <= 0f)
			{
				this.maxHeight = collider.bounds.size.y / base.transform.lossyScale.y;
			}
			if (this.maxWidth <= 0f)
			{
				this.maxWidth = collider.bounds.size.x / base.transform.lossyScale.x;
			}
		}
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x000585F4 File Offset: 0x000567F4
	private void OnSelect(bool selected)
	{
		this.mSelected = selected;
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x00058600 File Offset: 0x00056800
	protected void UpdateVisibleText()
	{
		if (this.textLabel != null)
		{
			UIFontBase font = this.textLabel.font;
			if (font != null)
			{
				int num = 0;
				int num2 = ((this.maxHeight <= 0f) ? 100000 : Mathf.FloorToInt(this.maxHeight / this.textLabel.cachedTransform.localScale.y));
				int num3 = Mathf.RoundToInt(this.mScroll);
				if (num2 + num3 > this.mTotalLines)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2);
					this.mScroll = (float)num3;
				}
				if (this.style == UITextList.Style.Chat)
				{
					num3 = Mathf.Max(0, this.mTotalLines - num2 - num3);
				}
				StringBuilder stringBuilder = new StringBuilder();
				int i = 0;
				int count = this.mParagraphs.Count;
				while (i < count)
				{
					UITextList.Paragraph paragraph = this.mParagraphs[i];
					int j = 0;
					int num4 = paragraph.lines.Length;
					while (j < num4)
					{
						string text = paragraph.lines[j];
						if (num3 > 0)
						{
							num3--;
						}
						else
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append("\n");
							}
							stringBuilder.Append(text);
							num++;
							if (num >= num2)
							{
								break;
							}
						}
						j++;
					}
					if (num >= num2)
					{
						break;
					}
					i++;
				}
				this.textLabel.text = stringBuilder.ToString();
			}
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x00058790 File Offset: 0x00056990
	private void OnScroll(float val)
	{
		if (this.mSelected && this.supportScrollWheel)
		{
			val *= ((this.style != UITextList.Style.Chat) ? (-10f) : 10f);
			this.mScroll = Mathf.Max(0f, this.mScroll + val);
			this.UpdateVisibleText();
		}
	}

	// Token: 0x04000BE0 RID: 3040
	public UITextList.Style style;

	// Token: 0x04000BE1 RID: 3041
	public UILabel textLabel;

	// Token: 0x04000BE2 RID: 3042
	public float maxWidth;

	// Token: 0x04000BE3 RID: 3043
	public float maxHeight;

	// Token: 0x04000BE4 RID: 3044
	public int maxEntries = 50;

	// Token: 0x04000BE5 RID: 3045
	public bool supportScrollWheel = true;

	// Token: 0x04000BE6 RID: 3046
	protected char[] mSeparator = new char[] { '\n' };

	// Token: 0x04000BE7 RID: 3047
	protected List<UITextList.Paragraph> mParagraphs = new List<UITextList.Paragraph>();

	// Token: 0x04000BE8 RID: 3048
	protected float mScroll;

	// Token: 0x04000BE9 RID: 3049
	protected bool mSelected;

	// Token: 0x04000BEA RID: 3050
	protected int mTotalLines;

	// Token: 0x02000275 RID: 629
	public enum Style
	{
		// Token: 0x04000BEC RID: 3052
		Text,
		// Token: 0x04000BED RID: 3053
		Chat
	}

	// Token: 0x02000276 RID: 630
	protected class Paragraph
	{
		// Token: 0x04000BEE RID: 3054
		public string text;

		// Token: 0x04000BEF RID: 3055
		public string[] lines;
	}
}
