using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020000BD RID: 189
public class UnityFont : UIFontBase
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001DA24 File Offset: 0x0001BC24
	// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001DA44 File Offset: 0x0001BC44
	public override Material material
	{
		get
		{
			if (this.font != null)
			{
				return this.font.material;
			}
			return null;
		}
		set
		{
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001DA48 File Offset: 0x0001BC48
	// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001DA50 File Offset: 0x0001BC50
	public override float pixelSize
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001DA54 File Offset: 0x0001BC54
	public override int size
	{
		get
		{
			return this.fontSize;
		}
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060005FA RID: 1530 RVA: 0x0001DA5C File Offset: 0x0001BC5C
	public override bool premultipliedAlpha
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x0001DA60 File Offset: 0x0001BC60
	private static void SetupCallback(Font font)
	{
		if (font.textureRebuildCallback == null)
		{
			font.material.shader = Shader.Find("Unlit/Transparent Colored Font");
			font.textureRebuildCallback = delegate
			{
				foreach (UnityFont unityFont in UnityFont._fonts)
				{
					if (unityFont && unityFont.font == font)
					{
						unityFont.MarkAsDirty();
					}
				}
			};
		}
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x0001DABC File Offset: 0x0001BCBC
	private void SetupCallback()
	{
		if (!UnityFont._fonts.Contains(this))
		{
			UnityFont._fonts.Add(this);
			UnityFont.SetupCallback(this.font);
		}
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0001DAF0 File Offset: 0x0001BCF0
	public override Vector2 CalculatePrintedSize(string text, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		this.SetupCallback();
		Vector2 zero = Vector2.zero;
		if (this.font != null && text != null && text.Length > 0)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = ((float)this.size + this.lineSpace) / (float)this.fontSize;
			bool flag = true;
			int i = 0;
			int length = text.Length;
			while (i < length)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (num > num3)
					{
						num3 = num;
					}
					num = 0f;
					num2 += num4;
				}
				else
				{
					if (encoding && c == '[')
					{
						int num5 = NGUITools.ParseSymbol(text, i, this.mColors, false);
						if (num5 > 0)
						{
							i += num5 - 1;
							goto IL_0178;
						}
					}
					CharacterInfo characterInfo;
					if (c == ' ')
					{
						num += this.spaceWidth / (float)this.fontSize;
					}
					else if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
					{
						float num6 = characterInfo.vert.x / (float)characterInfo.size;
						float num7 = num6 + characterInfo.vert.width / (float)characterInfo.size;
						num += num7;
					}
					else if (this.font.HasCharacter(c))
					{
						this.font.RequestCharactersInTexture(text, this.fontSize, this.fontStyle);
						flag = false;
					}
				}
				IL_0178:
				i++;
			}
			if (!flag)
			{
			}
			zero.x = ((num <= num3) ? num3 : num);
			zero.y = num2 + num4;
		}
		return zero;
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
	private void Align(BetterList<Vector3> verts, int indexOffset, UIFontBase.Alignment alignment, float x, float lineWidth)
	{
		if (alignment != UIFontBase.Alignment.Left && this.fontSize > 0)
		{
			lineWidth /= (float)this.fontSize;
			float num = ((alignment != UIFontBase.Alignment.Right) ? ((lineWidth - x) * 0.5f) : (lineWidth - x));
			for (int i = indexOffset; i < verts.size; i++)
			{
				Vector3 vector = verts.buffer[i];
				vector.x += num;
				verts.buffer[i] = vector;
			}
		}
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x0001DD44 File Offset: 0x0001BF44
	public override void Print(string text, Color32 color, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, bool encoding, UIFontBase.SymbolStyle symbolStyle, UIFontBase.Alignment alignment, int lineWidth, bool premultiply)
	{
		if (this.font != null && text != null && text.Length > 0)
		{
			this.mColors.Clear();
			this.mColors.Add(color);
			bool flag = true;
			int num = verts.size;
			float num2 = 0f;
			float num3 = this.yOffset;
			int i = 0;
			int length = text.Length;
			while (i < length)
			{
				char c = text[i];
				if (c == '\n')
				{
					if (alignment != UIFontBase.Alignment.Left)
					{
						this.Align(verts, num, alignment, num2, (float)lineWidth);
						num = verts.size;
					}
					num2 = 0f;
					num3 -= ((float)this.fontSize + this.lineSpace) / (float)this.fontSize;
				}
				else
				{
					if (encoding && c == '[')
					{
						int num4 = NGUITools.ParseSymbol(text, i, this.mColors, premultiply);
						if (num4 > 0)
						{
							color = this.mColors[this.mColors.Count - 1];
							i += num4 - 1;
							goto IL_033F;
						}
					}
					CharacterInfo characterInfo;
					if (c == ' ')
					{
						num2 += this.spaceWidth / (float)this.fontSize;
					}
					else if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
					{
						Rect uv = characterInfo.uv;
						float num5 = characterInfo.vert.y / (float)characterInfo.size;
						float num6 = num5 + characterInfo.vert.height / (float)characterInfo.size;
						float num7 = characterInfo.vert.x / (float)characterInfo.size;
						float num8 = characterInfo.vert.width / (float)characterInfo.size;
						float num9 = num7 + num8;
						Vector3 vector = new Vector3(num2 + num7, num3 + num6, 0f);
						Vector2 vector2 = new Vector2(uv.x, uv.y);
						Vector3 vector3 = new Vector3(num2 + num7, num3 + num5, 0f);
						Vector2 vector4 = new Vector2(uv.x, uv.y + uv.height);
						Vector3 vector5 = new Vector3(num2 + num9, num3 + num6, 0f);
						Vector2 vector6 = new Vector2(uv.x + uv.width, uv.y);
						Vector3 vector7 = new Vector3(num2 + num9, num3 + num5, 0f);
						Vector2 vector8 = new Vector2(uv.x + uv.width, uv.y + uv.height);
						verts.Add(vector7);
						verts.Add(vector5);
						verts.Add(vector);
						verts.Add(vector3);
						if (characterInfo.flipped)
						{
							uvs.Add(vector8);
							uvs.Add(vector4);
							uvs.Add(vector2);
							uvs.Add(vector6);
						}
						else
						{
							uvs.Add(vector8);
							uvs.Add(vector6);
							uvs.Add(vector2);
							uvs.Add(vector4);
						}
						cols.Add(color);
						cols.Add(color);
						cols.Add(color);
						cols.Add(color);
						num2 += num9;
					}
					else if (this.font.HasCharacter(c))
					{
						flag = false;
					}
				}
				IL_033F:
				i++;
			}
			if (alignment != UIFontBase.Alignment.Left && num < verts.size)
			{
				this.Align(verts, num, alignment, num2, (float)lineWidth);
			}
			if (!flag)
			{
			}
		}
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x0001E0C8 File Offset: 0x0001C2C8
	public override string WrapText(string text, float maxWidth, int maxLineCount, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		int num = Mathf.RoundToInt(maxWidth * (float)this.size);
		if (num < 1)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length * 2);
		int length = text.Length;
		int num2 = num;
		int num3 = 0;
		int num4 = 0;
		int i = 0;
		bool flag = true;
		bool flag2 = maxLineCount != 1;
		int num5 = 1;
		while (i < length)
		{
			char c = text[i];
			if (c == '\n')
			{
				if (!flag2 || num5 == maxLineCount)
				{
					break;
				}
				num2 = num;
				if (num4 < i)
				{
					stringBuilder.Append(text.Substring(num4, i - num4 + 1));
				}
				else
				{
					stringBuilder.Append(c);
				}
				flag = true;
				num5++;
				num4 = i + 1;
				num3 = 0;
			}
			else
			{
				if (c == ' ' && num3 != 32 && num4 < i)
				{
					stringBuilder.Append(text.Substring(num4, i - num4 + 1));
					flag = false;
					num4 = i + 1;
					num3 = (int)c;
				}
				if (encoding && c == '[' && i + 2 < length)
				{
					if (text[i + 1] == '-' && text[i + 2] == ']')
					{
						i += 2;
						goto IL_02DA;
					}
					if (i + 7 < length && text[i + 7] == ']' && NGUITools.EncodeColor(NGUITools.ParseColor(text, i + 1)) == text.Substring(i + 1, 6).ToUpper())
					{
						i += 7;
						goto IL_02DA;
					}
				}
				int num6 = 0;
				CharacterInfo characterInfo;
				if (this.font.GetCharacterInfo(c, out characterInfo, this.fontSize, this.fontStyle))
				{
					num6 += (int)(characterInfo.vert.x + characterInfo.vert.width);
				}
				else
				{
					if (c != ' ')
					{
						goto IL_02DA;
					}
					num6 = (int)this.spaceWidth;
				}
				num2 -= num6;
				if (num2 < 0)
				{
					if (flag || !flag2 || num5 == maxLineCount)
					{
						stringBuilder.Append(text.Substring(num4, Mathf.Max(0, i - num4)));
						if (!flag2 || num5 == maxLineCount)
						{
							num4 = i;
							break;
						}
						UIFont.EndLine(ref stringBuilder);
						flag = true;
						num5++;
						if (c == ' ')
						{
							num4 = i + 1;
							num2 = num;
						}
						else
						{
							num4 = i;
							num2 = num - num6;
						}
						num3 = 0;
					}
					else
					{
						while (num4 < length && text[num4] == ' ')
						{
							num4++;
						}
						flag = true;
						num2 = num;
						i = num4 - 1;
						num3 = 0;
						if (!flag2 || num5 == maxLineCount)
						{
							break;
						}
						num5++;
						UIFont.EndLine(ref stringBuilder);
					}
				}
				else
				{
					num3 = (int)c;
				}
			}
			IL_02DA:
			i++;
		}
		if (num4 < i)
		{
			stringBuilder.Append(text.Substring(num4, i - num4));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x0001E3E0 File Offset: 0x0001C5E0
	public override string GetEndOfLineThatFits(string text, float maxWidth, bool encoding, UIFontBase.SymbolStyle symbolStyle)
	{
		return text;
	}

	// Token: 0x0400037B RID: 891
	public Font font;

	// Token: 0x0400037C RID: 892
	public int fontSize = 32;

	// Token: 0x0400037D RID: 893
	public float lineSpace = 2f;

	// Token: 0x0400037E RID: 894
	public float spaceWidth = 2f;

	// Token: 0x0400037F RID: 895
	public float yOffset;

	// Token: 0x04000380 RID: 896
	public FontStyle fontStyle;

	// Token: 0x04000381 RID: 897
	private List<Color> mColors = new List<Color>();

	// Token: 0x04000382 RID: 898
	private static List<UnityFont> _fonts = new List<UnityFont>();
}
