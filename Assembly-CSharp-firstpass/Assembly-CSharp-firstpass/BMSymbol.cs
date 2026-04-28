using System;

// Token: 0x02000233 RID: 563
[Serializable]
public class BMSymbol
{
	// Token: 0x1700024D RID: 589
	// (get) Token: 0x0600102C RID: 4140 RVA: 0x00047668 File Offset: 0x00045868
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x040009F9 RID: 2553
	public string sequence;

	// Token: 0x040009FA RID: 2554
	public int x;

	// Token: 0x040009FB RID: 2555
	public int y;

	// Token: 0x040009FC RID: 2556
	public int width;

	// Token: 0x040009FD RID: 2557
	public int height;

	// Token: 0x040009FE RID: 2558
	private int mLength;
}
