using System;
using EB;
using UnityEngine;

// Token: 0x02000267 RID: 615
[AddComponentMenu("NGUI/UI/Label")]
[ExecuteInEditMode]
public class UILabel : UIWidget
{
	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x060011E3 RID: 4579 RVA: 0x00053B2C File Offset: 0x00051D2C
	// (set) Token: 0x060011E4 RID: 4580 RVA: 0x00053BC4 File Offset: 0x00051DC4
	private bool hasChanged
	{
		get
		{
			return this.mShouldBeProcessed || this.mLastText != this.text || this.mLastWidth != this.mMaxLineWidth || this.mLastEncoding != this.mEncoding || this.mLastCount != this.mMaxLineCount || this.mLastPass != this.mPassword || this.mLastShow != this.mShowLastChar || this.mLastEffect != this.mEffectStyle;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
			}
			else
			{
				this.mShouldBeProcessed = false;
				this.mLastText = this.text;
				this.mLastWidth = this.mMaxLineWidth;
				this.mLastEncoding = this.mEncoding;
				this.mLastCount = this.mMaxLineCount;
				this.mLastPass = this.mPassword;
				this.mLastShow = this.mShowLastChar;
				this.mLastEffect = this.mEffectStyle;
			}
		}
	}

	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x060011E5 RID: 4581 RVA: 0x00053C48 File Offset: 0x00051E48
	// (set) Token: 0x060011E6 RID: 4582 RVA: 0x00053C50 File Offset: 0x00051E50
	public UIFontBase font
	{
		get
		{
			return this.mFont;
		}
		set
		{
			if (this.mFont != value)
			{
				this.mFont = value;
				this.material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.mChanged = true;
				this.hasChanged = true;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00053CB4 File Offset: 0x00051EB4
	// (set) Token: 0x060011E8 RID: 4584 RVA: 0x00053CBC File Offset: 0x00051EBC
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			if (Application.isPlaying && value != null && value.StartsWith("ID_"))
			{
				this._id = value;
				value = Localizer.GetString(value);
				if (this.font.onlyUppercase)
				{
					value = value.ToUpper();
				}
			}
			else
			{
				this._id = string.Empty;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(this.mText))
				{
					this.mText = string.Empty;
				}
				this.hasChanged = true;
			}
			else if (this.mText != value)
			{
				this.mText = value;
				this.ProcessText();
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00053D78 File Offset: 0x00051F78
	// (set) Token: 0x060011EA RID: 4586 RVA: 0x00053D80 File Offset: 0x00051F80
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x060011EB RID: 4587 RVA: 0x00053DAC File Offset: 0x00051FAC
	// (set) Token: 0x060011EC RID: 4588 RVA: 0x00053DB4 File Offset: 0x00051FB4
	public UIFontBase.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060011ED RID: 4589 RVA: 0x00053DD0 File Offset: 0x00051FD0
	// (set) Token: 0x060011EE RID: 4590 RVA: 0x00053DD8 File Offset: 0x00051FD8
	public int lineWidth
	{
		get
		{
			return this.mMaxLineWidth;
		}
		set
		{
			if (this.mMaxLineWidth != value)
			{
				this.mMaxLineWidth = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x060011EF RID: 4591 RVA: 0x00053DF4 File Offset: 0x00051FF4
	// (set) Token: 0x060011F0 RID: 4592 RVA: 0x00053E04 File Offset: 0x00052004
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = ((!value) ? 1 : 0);
				this.hasChanged = true;
				if (value)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00053E40 File Offset: 0x00052040
	// (set) Token: 0x060011F2 RID: 4594 RVA: 0x00053E48 File Offset: 0x00052048
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.hasChanged = true;
				if (value == 1)
				{
					this.mPassword = false;
				}
			}
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00053E84 File Offset: 0x00052084
	// (set) Token: 0x060011F4 RID: 4596 RVA: 0x00053E8C File Offset: 0x0005208C
	public bool password
	{
		get
		{
			return this.mPassword;
		}
		set
		{
			if (this.mPassword != value)
			{
				if (value)
				{
					this.mMaxLineCount = 1;
					this.mEncoding = false;
				}
				this.mPassword = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00053EC8 File Offset: 0x000520C8
	// (set) Token: 0x060011F6 RID: 4598 RVA: 0x00053ED0 File Offset: 0x000520D0
	public bool showLastPasswordChar
	{
		get
		{
			return this.mShowLastChar;
		}
		set
		{
			if (this.mShowLastChar != value)
			{
				this.mShowLastChar = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00053EEC File Offset: 0x000520EC
	// (set) Token: 0x060011F8 RID: 4600 RVA: 0x00053EF4 File Offset: 0x000520F4
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00053F10 File Offset: 0x00052110
	// (set) Token: 0x060011FA RID: 4602 RVA: 0x00053F18 File Offset: 0x00052118
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (!this.mEffectColor.Equals(value))
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.hasChanged = true;
				}
			}
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060011FB RID: 4603 RVA: 0x00053F4C File Offset: 0x0005214C
	// (set) Token: 0x060011FC RID: 4604 RVA: 0x00053F54 File Offset: 0x00052154
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.hasChanged = true;
			}
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x060011FD RID: 4605 RVA: 0x00053F78 File Offset: 0x00052178
	public string processedText
	{
		get
		{
			if (this.mLastScale != base.cachedTransform.localScale)
			{
				this.mLastScale = base.cachedTransform.localScale;
				this.mShouldBeProcessed = true;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x060011FE RID: 4606 RVA: 0x00053FD0 File Offset: 0x000521D0
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mFont != null)) ? null : this.mFont.material);
				this.material = material;
			}
			return material;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x060011FF RID: 4607 RVA: 0x0005401C File Offset: 0x0005221C
	public override Vector2 relativeSize
	{
		get
		{
			if (this.mFont == null)
			{
				return Vector3.one;
			}
			if (this.hasChanged)
			{
				this.ProcessText();
			}
			return this.mSize;
		}
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00054064 File Offset: 0x00052264
	protected override void OnStart()
	{
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		if (Application.isPlaying && this.text.StartsWith("ID_"))
		{
			this.text = this.text;
		}
		this.mPremultiply = this.font != null && this.font.material != null && this.font.material.shader.name.Contains("Premultiplied");
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x00054130 File Offset: 0x00052330
	public override void MarkAsChanged()
	{
		this.hasChanged = true;
		base.MarkAsChanged();
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x00054140 File Offset: 0x00052340
	private void ProcessText()
	{
		this.mChanged = true;
		this.hasChanged = false;
		this.mLastText = this.mText;
		this.mProcessedText = this.mText.Replace("\\n", "\n");
		if (this.mPassword)
		{
			string text = string.Empty;
			if (this.mShowLastChar)
			{
				int i = 0;
				int num = this.mProcessedText.Length - 1;
				while (i < num)
				{
					text += "*";
					i++;
				}
				if (this.mProcessedText.Length > 0)
				{
					text += this.mProcessedText[this.mProcessedText.Length - 1];
				}
			}
			else
			{
				int j = 0;
				int length = this.mProcessedText.Length;
				while (j < length)
				{
					text += "*";
					j++;
				}
			}
			this.mProcessedText = this.mFont.WrapText(text, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, false, UIFontBase.SymbolStyle.None);
		}
		else if (this.mMaxLineWidth > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, (float)this.mMaxLineWidth / base.cachedTransform.localScale.x, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		else if (this.mMaxLineCount > 0)
		{
			this.mProcessedText = this.mFont.WrapText(this.mProcessedText, 100000f, this.mMaxLineCount, this.mEncoding, this.mSymbols);
		}
		this.mSize = (string.IsNullOrEmpty(this.mProcessedText) ? Vector2.one : this.mFont.CalculatePrintedSize(this.mProcessedText, this.mEncoding, this.mSymbols));
		float x = base.cachedTransform.localScale.x;
		this.mSize.x = Mathf.Max(this.mSize.x, (!(this.mFont != null) || x <= 1f) ? 1f : ((float)this.lineWidth / x));
		this.mSize.y = Mathf.Max(this.mSize.y, 1f);
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x000543C0 File Offset: 0x000525C0
	public void MakePositionPerfect()
	{
		float pixelSize = this.font.pixelSize;
		Vector3 localScale = base.cachedTransform.localScale;
		if (this.mFont.size == Mathf.RoundToInt(localScale.x / pixelSize) && this.mFont.size == Mathf.RoundToInt(localScale.y / pixelSize) && base.cachedTransform.localRotation == Quaternion.identity)
		{
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)Mathf.FloorToInt(localPosition.x / pixelSize);
			localPosition.y = (float)Mathf.CeilToInt(localPosition.y / pixelSize);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
			{
				localPosition.x += 0.5f;
			}
			if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
			{
				localPosition.y -= 0.5f;
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			if (base.cachedTransform.localPosition != localPosition)
			{
				base.cachedTransform.localPosition = localPosition;
			}
		}
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00054580 File Offset: 0x00052780
	public override void MakePixelPerfect()
	{
		if (this.mFont != null)
		{
			float pixelSize = this.font.pixelSize;
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)this.mFont.size * pixelSize;
			localScale.y = localScale.x;
			localScale.z = 1f;
			Vector2 vector = this.relativeSize * localScale.x;
			int num = Mathf.RoundToInt(vector.x / pixelSize);
			int num2 = Mathf.RoundToInt(vector.y / pixelSize);
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)(Mathf.CeilToInt(localPosition.x / pixelSize * 4f) >> 2);
			localPosition.y = (float)(Mathf.CeilToInt(localPosition.y / pixelSize * 4f) >> 2);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			if (base.cachedTransform.localRotation == Quaternion.identity)
			{
				if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
				{
					localPosition.x += 0.5f;
				}
				if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
				{
					localPosition.y -= 0.5f;
				}
			}
			localPosition.x *= pixelSize;
			localPosition.y *= pixelSize;
			base.cachedTransform.localPosition = localPosition;
			base.cachedTransform.localScale = localScale;
		}
		else
		{
			base.MakePixelPerfect();
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00054754 File Offset: 0x00052954
	private void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= base.alpha * this.mPanel.alpha;
		Color32 color2 = ((!this.font.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		for (int i = start; i < end; i++)
		{
			verts.Add(verts.buffer[i]);
			uvs.Add(uvs.buffer[i]);
			cols.Add(cols.buffer[i]);
			Vector3 vector = verts.buffer[i];
			vector.x += x;
			vector.y += y;
			verts.buffer[i] = vector;
			cols.buffer[i] = color2;
		}
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x0005485C File Offset: 0x00052A5C
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (this.mFont == null)
		{
			return;
		}
		this.MakePositionPerfect();
		UIWidget.Pivot pivot = base.pivot;
		int num = verts.size;
		Color color = base.color;
		if (Localizer.ShowStatuses && !string.IsNullOrEmpty(this._id))
		{
			Color color2 = color;
			color = Localizer.GetColor(this._id);
			color.a = color2.a;
		}
		color.a *= this.mPanel.alpha;
		if (this.font.premultipliedAlpha)
		{
			color = NGUITools.ApplyPMA(color);
		}
		if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Left, 0, this.mPremultiply);
		}
		else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Right, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		else
		{
			this.mFont.Print(this.processedText, color, verts, uvs, cols, this.mEncoding, this.mSymbols, UIFontBase.Alignment.Center, Mathf.RoundToInt(this.relativeSize.x * (float)this.mFont.size), this.mPremultiply);
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			if (localScale.x == 0f || localScale.y == 0f)
			{
				return;
			}
			int num2 = verts.size;
			float num3 = 1f / (float)this.mFont.size;
			float num4 = num3 * this.mEffectDistance.x;
			float num5 = num3 * this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, num2, num4, -num5);
			if (this.effectStyle == UILabel.Effect.Outline)
			{
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, num4, num5);
				num = num2;
				num2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, num2, -num4, -num5);
			}
		}
	}

	// Token: 0x04000B6A RID: 2922
	[HideInInspector]
	[SerializeField]
	private UIFontBase mFont;

	// Token: 0x04000B6B RID: 2923
	[HideInInspector]
	[SerializeField]
	private string mText = string.Empty;

	// Token: 0x04000B6C RID: 2924
	[SerializeField]
	[HideInInspector]
	private int mMaxLineWidth;

	// Token: 0x04000B6D RID: 2925
	[HideInInspector]
	[SerializeField]
	private bool mEncoding = true;

	// Token: 0x04000B6E RID: 2926
	[SerializeField]
	[HideInInspector]
	private int mMaxLineCount;

	// Token: 0x04000B6F RID: 2927
	[HideInInspector]
	[SerializeField]
	private bool mPassword;

	// Token: 0x04000B70 RID: 2928
	[SerializeField]
	[HideInInspector]
	private bool mShowLastChar;

	// Token: 0x04000B71 RID: 2929
	[SerializeField]
	[HideInInspector]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04000B72 RID: 2930
	[SerializeField]
	[HideInInspector]
	private Color mEffectColor = Color.black;

	// Token: 0x04000B73 RID: 2931
	[SerializeField]
	[HideInInspector]
	private UIFontBase.SymbolStyle mSymbols = UIFontBase.SymbolStyle.Uncolored;

	// Token: 0x04000B74 RID: 2932
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04000B75 RID: 2933
	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	// Token: 0x04000B76 RID: 2934
	[HideInInspector]
	[SerializeField]
	private bool mMultiline = true;

	// Token: 0x04000B77 RID: 2935
	private bool mShouldBeProcessed = true;

	// Token: 0x04000B78 RID: 2936
	private string mProcessedText;

	// Token: 0x04000B79 RID: 2937
	private Vector3 mLastScale = Vector3.one;

	// Token: 0x04000B7A RID: 2938
	private string mLastText = string.Empty;

	// Token: 0x04000B7B RID: 2939
	private int mLastWidth;

	// Token: 0x04000B7C RID: 2940
	private bool mLastEncoding = true;

	// Token: 0x04000B7D RID: 2941
	private int mLastCount;

	// Token: 0x04000B7E RID: 2942
	private bool mLastPass;

	// Token: 0x04000B7F RID: 2943
	private bool mLastShow;

	// Token: 0x04000B80 RID: 2944
	private UILabel.Effect mLastEffect;

	// Token: 0x04000B81 RID: 2945
	private Vector3 mSize = Vector3.zero;

	// Token: 0x04000B82 RID: 2946
	private bool mPremultiply;

	// Token: 0x04000B83 RID: 2947
	private string _id = string.Empty;

	// Token: 0x02000268 RID: 616
	public enum Effect
	{
		// Token: 0x04000B85 RID: 2949
		None,
		// Token: 0x04000B86 RID: 2950
		Shadow,
		// Token: 0x04000B87 RID: 2951
		Outline
	}
}
