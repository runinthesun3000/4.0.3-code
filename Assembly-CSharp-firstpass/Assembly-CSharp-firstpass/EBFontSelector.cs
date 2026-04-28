using System;
using EB;
using UnityEngine;

// Token: 0x020000BB RID: 187
public class EBFontSelector : UIFontBase
{
	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
	private UIFontBase _font
	{
		get
		{
			this.SelectFont();
			return this._selected;
		}
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x0001D6F0 File Offset: 0x0001B8F0
	private void SelectFont()
	{
		Language language = ((!Application.isPlaying) ? Language.English : Localizer.Current);
		if (this._selected && language == this._selectedLanguage)
		{
			return;
		}
		this._selectedLanguage = language;
		foreach (EBFontSelector.FontOption fontOption in this.Fonts)
		{
			if (fontOption.language == language)
			{
				global::EB.Debug.Log("Loading: " + fontOption.fontPath, new object[0]);
				this._selected = Assets.Load<UIFontBase>(fontOption.fontPath, false);
				return;
			}
		}
		foreach (EBFontSelector.FontOption fontOption2 in this.Fonts)
		{
			if (fontOption2.language == Language.Unknown)
			{
				global::EB.Debug.Log("Loading Default: " + fontOption2.fontPath, new object[0]);
				this._selected = Assets.Load<UIFontBase>(fontOption2.fontPath, false);
				return;
			}
		}
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.CalculatePrintedSize(text, encoding, symbolStyle);
		}
		return Vector2.zero;
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x0001D828 File Offset: 0x0001BA28
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this._font)
		{
			this._font.Print(text, color, verts, uvs, cols, encoding, symbolStyle, alignment, lineWidth, premultiply);
		}
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x0001D864 File Offset: 0x0001BA64
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.WrapText(text, maxWidth, maxLineCount, encoding, symbolStyle);
		}
		return text;
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x0001D898 File Offset: 0x0001BA98
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		if (this._font)
		{
			return this._font.GetEndOfLineThatFits(text, maxWidth, encoding, symbolStyle);
		}
		return string.Empty;
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001D8CC File Offset: 0x0001BACC
	// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
	public override Material material
	{
		get
		{
			if (this._font)
			{
				return this._font.material;
			}
			return null;
		}
		set
		{
			if (this._font)
			{
				this._font.material = this.material;
			}
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001D928 File Offset: 0x0001BB28
	// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001D958 File Offset: 0x0001BB58
	public override float pixelSize
	{
		get
		{
			if (this._font)
			{
				return this._font.pixelSize;
			}
			return 1f;
		}
		set
		{
			if (this._font)
			{
				this._font.pixelSize = value;
			}
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001D978 File Offset: 0x0001BB78
	public override int size
	{
		get
		{
			if (this._font)
			{
				return this._font.size;
			}
			return 1;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
	public override bool premultipliedAlpha
	{
		get
		{
			return this._font && this._font.premultipliedAlpha;
		}
	}

	// Token: 0x04000376 RID: 886
	private UIFontBase _selected;

	// Token: 0x04000377 RID: 887
	private Language _selectedLanguage;

	// Token: 0x04000378 RID: 888
	public EBFontSelector.FontOption[] Fonts = new EBFontSelector.FontOption[0];

	// Token: 0x020000BC RID: 188
	[global::System.Serializable]
	public class FontOption
	{
		// Token: 0x04000379 RID: 889
		public Language language;

		// Token: 0x0400037A RID: 890
		public string fontPath = string.Empty;
	}
}
