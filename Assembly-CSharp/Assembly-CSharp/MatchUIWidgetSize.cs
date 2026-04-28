using System;
using EB;
using UnityEngine;

// Token: 0x0200031A RID: 794
[ExecuteInEditMode]
public class MatchUIWidgetSize : MonoBehaviour
{
	// Token: 0x060017EE RID: 6126 RVA: 0x000A4308 File Offset: 0x000A2508
	private void Awake()
	{
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x000A4324 File Offset: 0x000A2524
	private void Update()
	{
		if (!Application.isPlaying && this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
		{
			this.resizeMe = base.GetComponent<UIWidget>();
		}
		if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget && this.resizeMe == null)
		{
			return;
		}
		if (this.widgetToMatch == null)
		{
			return;
		}
		if (this.widgetToMatch != this.prevWidgetToMatch)
		{
			this.prevWidgetToMatch = this.widgetToMatch;
			if (this.widgetToMatch is UILabel)
			{
				this.labelToMatch = this.widgetToMatch as UILabel;
			}
			else
			{
				this.labelToMatch = null;
			}
			this.Resize();
		}
		else if (this.widgetToMatch.HasChanged() || !Application.isPlaying)
		{
			this.Resize();
		}
		else if (this.labelToMatch != null && this.lastMatchedText != this.labelToMatch.text)
		{
			this.lastMatchedText = this.labelToMatch.text;
			this.Resize();
		}
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x000A4444 File Offset: 0x000A2644
	public void Resize()
	{
		if (this.labelToMatch != null)
		{
			this.ResizeToMatchLabel();
		}
		else
		{
			this.ResizeToMatchWidget();
		}
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x000A4474 File Offset: 0x000A2674
	private int GetHeight(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000A44CC File Offset: 0x000A26CC
	private int GetWidth(UIWidget w)
	{
		float num = 0f;
		if (w != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform, w.cachedTransform);
			num = bounds.max.y - bounds.min.y;
		}
		return Mathf.RoundToInt(num);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x000A4524 File Offset: 0x000A2724
	private void ResizeToMatchWidget()
	{
		if (this.resizeMe != null && this.widgetToMatch != null)
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.resizeMe.cachedTransform, this.widgetToMatch.cachedTransform);
			Vector2 vector = new Vector2(bounds.max.x - bounds.min.x, bounds.max.y - bounds.min.y);
			this.ResizeToMatch(vector);
		}
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000A45C0 File Offset: 0x000A27C0
	private void ResizeToMatchLabel()
	{
		Vector2 labelTextSize = UIUtils.GetLabelTextSize(this.labelToMatch, true);
		this.ResizeToMatch(labelTextSize);
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000A45E4 File Offset: 0x000A27E4
	private void ResizeToMatch(Vector2 targetSize)
	{
		if (this.matchDirection == MatchUIWidgetSize.MatchDirection.Vertical)
		{
			int num = Mathf.RoundToInt(targetSize.y);
			if (this.minSize > 0)
			{
				num = Mathf.Max(this.minSize, num);
			}
			if (this.maxSize > 0)
			{
				num = Mathf.Min(this.maxSize, num);
			}
			if (this.tileSize > 1)
			{
				num += this.tileSize - num % this.tileSize;
			}
			num += this.offset;
			int num2;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num2 = this.GetHeight(this.resizeMe);
			}
			else
			{
				num2 = Mathf.RoundToInt(base.transform.localScale.y);
			}
			if (num2 != num)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale = this.resizeMe.cachedTransform.localScale;
					localScale.y = (float)num;
					this.resizeMe.cachedTransform.localScale = localScale;
				}
				else
				{
					Vector3 localScale2 = base.transform.localScale;
					localScale2.y = (float)num;
					base.transform.localScale = localScale2;
				}
			}
		}
		else
		{
			int num3 = Mathf.RoundToInt(targetSize.x);
			if (this.minSize > 0)
			{
				num3 = Mathf.Max(this.minSize, num3);
			}
			if (this.maxSize > 0)
			{
				num3 = Mathf.Min(this.maxSize, num3);
			}
			if (this.tileSize > 1)
			{
				num3 += this.tileSize - num3 % this.tileSize;
			}
			num3 += this.offset;
			int num4;
			if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
			{
				num4 = this.GetWidth(this.resizeMe);
			}
			else
			{
				num4 = Mathf.RoundToInt(base.transform.localScale.x);
			}
			if (num4 != num3)
			{
				if (this.whatToResize == MatchUIWidgetSize.WhatToResize.UIWidget)
				{
					Vector3 localScale3 = this.resizeMe.cachedTransform.localScale;
					localScale3.x = (float)num3;
					this.resizeMe.cachedTransform.localScale = localScale3;
				}
				else
				{
					Vector3 localScale4 = base.transform.localScale;
					localScale4.x = (float)num3;
					base.transform.localScale = localScale4;
				}
			}
		}
	}

	// Token: 0x0400189D RID: 6301
	public UIWidget widgetToMatch;

	// Token: 0x0400189E RID: 6302
	public MatchUIWidgetSize.MatchDirection matchDirection;

	// Token: 0x0400189F RID: 6303
	public MatchUIWidgetSize.WhatToResize whatToResize;

	// Token: 0x040018A0 RID: 6304
	public int offset;

	// Token: 0x040018A1 RID: 6305
	public int minSize;

	// Token: 0x040018A2 RID: 6306
	public int maxSize;

	// Token: 0x040018A3 RID: 6307
	public int tileSize;

	// Token: 0x040018A4 RID: 6308
	private UIWidget prevWidgetToMatch;

	// Token: 0x040018A5 RID: 6309
	private UILabel labelToMatch;

	// Token: 0x040018A6 RID: 6310
	private UIWidget resizeMe;

	// Token: 0x040018A7 RID: 6311
	private string lastMatchedText = string.Empty;

	// Token: 0x0200031B RID: 795
	public enum MatchDirection
	{
		// Token: 0x040018A9 RID: 6313
		Horizontal,
		// Token: 0x040018AA RID: 6314
		Vertical
	}

	// Token: 0x0200031C RID: 796
	public enum WhatToResize
	{
		// Token: 0x040018AC RID: 6316
		UIWidget,
		// Token: 0x040018AD RID: 6317
		Transform
	}
}
