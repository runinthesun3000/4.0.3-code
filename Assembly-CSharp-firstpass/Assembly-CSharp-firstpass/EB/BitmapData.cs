using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200006F RID: 111
	internal class BitmapData
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00012F1C File Offset: 0x0001111C
		public BitmapData(Texture2D texture, float scale)
		{
			this._text = texture;
			this.height = Mathf.RoundToInt((float)texture.height * scale);
			this.width = Mathf.RoundToInt((float)texture.width * scale);
			this._invWidth = 1f / (float)this.width;
			this._invHeight = 1f / (float)this.height;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00012F84 File Offset: 0x00011184
		public Color getPixelColor(int x, int y)
		{
			float num = Mathf.Clamp01((float)x * this._invWidth);
			float num2 = Mathf.Clamp01((float)y * this._invHeight);
			return this._text.GetPixelBilinear(num, num2);
		}

		// Token: 0x04000216 RID: 534
		public int width;

		// Token: 0x04000217 RID: 535
		public int height;

		// Token: 0x04000218 RID: 536
		private Texture2D _text;

		// Token: 0x04000219 RID: 537
		private float _scale;

		// Token: 0x0400021A RID: 538
		private float _invWidth;

		// Token: 0x0400021B RID: 539
		private float _invHeight;
	}
}
