using System;
using UnityEngine;

// Token: 0x02000261 RID: 609
public abstract class UIFontBase : MonoBehaviour
{
	// Token: 0x1700029E RID: 670
	// (get) Token: 0x060011C2 RID: 4546
	// (set) Token: 0x060011C3 RID: 4547
	public abstract Material material { get; set; }

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x060011C4 RID: 4548
	// (set) Token: 0x060011C5 RID: 4549
	public abstract float pixelSize { get; set; }

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x060011C6 RID: 4550
	public abstract int size { get; }

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x060011C7 RID: 4551
	public abstract bool premultipliedAlpha { get; }

	// Token: 0x060011C8 RID: 4552
	public abstract Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011C9 RID: 4553
	public abstract string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011CA RID: 4554
	public abstract void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply);

	// Token: 0x060011CB RID: 4555
	public abstract string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle);

	// Token: 0x060011CC RID: 4556 RVA: 0x00052D44 File Offset: 0x00050F44
	public static bool CheckIfRelated(UIFontBase a, UIFontBase b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x00052D90 File Offset: 0x00050F90
	public virtual bool References(UIFontBase font)
	{
		return !(font == null) && (font == this || font.material == this.material);
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x00052DD4 File Offset: 0x00050FD4
	public virtual void MarkAsDirty()
	{
		UILabel[] array = NGUITools.FindActive<UILabel>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UILabel uilabel = array[i];
			if (uilabel.enabled && NGUITools.GetActive(uilabel.gameObject) && UIFontBase.CheckIfRelated(this, uilabel.font))
			{
				uilabel.MarkAsChanged();
			}
			i++;
		}
	}

	// Token: 0x04000B42 RID: 2882
	public bool onlyUppercase;

	// Token: 0x02000262 RID: 610
	public enum Alignment
	{
		// Token: 0x04000B44 RID: 2884
		Left,
		// Token: 0x04000B45 RID: 2885
		Center,
		// Token: 0x04000B46 RID: 2886
		Right
	}

	// Token: 0x02000263 RID: 611
	public enum SymbolStyle
	{
		// Token: 0x04000B48 RID: 2888
		None,
		// Token: 0x04000B49 RID: 2889
		Uncolored,
		// Token: 0x04000B4A RID: 2890
		Colored
	}
}
