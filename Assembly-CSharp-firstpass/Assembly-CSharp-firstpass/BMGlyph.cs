using System;
using System.Collections.Generic;

// Token: 0x02000232 RID: 562
[Serializable]
public class BMGlyph
{
	// Token: 0x06001028 RID: 4136 RVA: 0x000474B4 File Offset: 0x000456B4
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x0004750C File Offset: 0x0004570C
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00047588 File Offset: 0x00045788
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x040009EF RID: 2543
	public int index;

	// Token: 0x040009F0 RID: 2544
	public int x;

	// Token: 0x040009F1 RID: 2545
	public int y;

	// Token: 0x040009F2 RID: 2546
	public int width;

	// Token: 0x040009F3 RID: 2547
	public int height;

	// Token: 0x040009F4 RID: 2548
	public int offsetX;

	// Token: 0x040009F5 RID: 2549
	public int offsetY;

	// Token: 0x040009F6 RID: 2550
	public int advance;

	// Token: 0x040009F7 RID: 2551
	public int channel;

	// Token: 0x040009F8 RID: 2552
	public List<int> kerning;
}
