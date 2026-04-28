using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000231 RID: 561
[Serializable]
public class BMFont
{
	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06001012 RID: 4114 RVA: 0x000470F4 File Offset: 0x000452F4
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0 || this.LegacyCheck();
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x06001013 RID: 4115 RVA: 0x00047110 File Offset: 0x00045310
	// (set) Token: 0x06001014 RID: 4116 RVA: 0x00047118 File Offset: 0x00045318
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06001015 RID: 4117 RVA: 0x00047124 File Offset: 0x00045324
	// (set) Token: 0x06001016 RID: 4118 RVA: 0x0004712C File Offset: 0x0004532C
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06001017 RID: 4119 RVA: 0x00047138 File Offset: 0x00045338
	// (set) Token: 0x06001018 RID: 4120 RVA: 0x00047140 File Offset: 0x00045340
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06001019 RID: 4121 RVA: 0x0004714C File Offset: 0x0004534C
	// (set) Token: 0x0600101A RID: 4122 RVA: 0x00047154 File Offset: 0x00045354
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x0600101B RID: 4123 RVA: 0x00047160 File Offset: 0x00045360
	public int glyphCount
	{
		get
		{
			return (!this.isValid) ? 0 : this.mSaved.Count;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x0600101C RID: 4124 RVA: 0x00047180 File Offset: 0x00045380
	// (set) Token: 0x0600101D RID: 4125 RVA: 0x00047188 File Offset: 0x00045388
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x0600101E RID: 4126 RVA: 0x00047194 File Offset: 0x00045394
	public List<BMSymbol> symbols
	{
		get
		{
			return this.mSymbols;
		}
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x0004719C File Offset: 0x0004539C
	public bool LegacyCheck()
	{
		if (this.mGlyphs != null && this.mGlyphs.Length > 0)
		{
			int i = 0;
			int num = this.mGlyphs.Length;
			while (i < num)
			{
				BMGlyph bmglyph = this.mGlyphs[i];
				if (bmglyph != null)
				{
					bmglyph.index = i;
					this.mSaved.Add(bmglyph);
					this.mDict.Add(i, bmglyph);
				}
				i++;
			}
			this.mGlyphs = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00047218 File Offset: 0x00045418
	private int GetArraySize(int index)
	{
		if (index < 256)
		{
			return 256;
		}
		if (index < 65536)
		{
			return 65536;
		}
		if (index < 262144)
		{
			return 262144;
		}
		return 0;
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x0004725C File Offset: 0x0004545C
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			if (this.mSaved.Count == 0)
			{
				this.LegacyCheck();
			}
			else
			{
				int i = 0;
				int count = this.mSaved.Count;
				while (i < count)
				{
					BMGlyph bmglyph2 = this.mSaved[i];
					this.mDict.Add(bmglyph2.index, bmglyph2);
					i++;
				}
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x00047314 File Offset: 0x00045514
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x00047320 File Offset: 0x00045520
	public BMSymbol GetSymbol(string sequence, bool createIfMissing)
	{
		int i = 0;
		int count = this.mSymbols.Count;
		while (i < count)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			if (bmsymbol.sequence == sequence)
			{
				return bmsymbol;
			}
			i++;
		}
		if (createIfMissing)
		{
			BMSymbol bmsymbol2 = new BMSymbol();
			bmsymbol2.sequence = sequence;
			this.mSymbols.Add(bmsymbol2);
			return bmsymbol2;
		}
		return null;
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00047390 File Offset: 0x00045590
	public BMSymbol MatchSymbol(string text, int offset, int textLength)
	{
		int count = this.mSymbols.Count;
		if (count == 0)
		{
			return null;
		}
		textLength -= offset;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bmsymbol = this.mSymbols[i];
			int length = bmsymbol.length;
			if (length != 0 && textLength >= length)
			{
				bool flag = true;
				for (int j = 0; j < length; j++)
				{
					if (text[offset + j] != bmsymbol.sequence[j])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return bmsymbol;
				}
			}
		}
		return null;
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00047438 File Offset: 0x00045638
	public void Clear()
	{
		this.mGlyphs = null;
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x00047458 File Offset: 0x00045658
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x040009E6 RID: 2534
	[HideInInspector]
	[SerializeField]
	private BMGlyph[] mGlyphs;

	// Token: 0x040009E7 RID: 2535
	[SerializeField]
	[HideInInspector]
	private int mSize;

	// Token: 0x040009E8 RID: 2536
	[SerializeField]
	[HideInInspector]
	private int mBase;

	// Token: 0x040009E9 RID: 2537
	[SerializeField]
	[HideInInspector]
	private int mWidth;

	// Token: 0x040009EA RID: 2538
	[SerializeField]
	[HideInInspector]
	private int mHeight;

	// Token: 0x040009EB RID: 2539
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x040009EC RID: 2540
	[SerializeField]
	[HideInInspector]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x040009ED RID: 2541
	[SerializeField]
	[HideInInspector]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	// Token: 0x040009EE RID: 2542
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
