using System;
using UnityEngine;

// Token: 0x0200026F RID: 623
[AddComponentMenu("NGUI/UI/Sprite (Sliced)")]
[ExecuteInEditMode]
public class UISlicedSprite : UISprite
{
	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06001249 RID: 4681 RVA: 0x00056948 File Offset: 0x00054B48
	public Rect innerUV
	{
		get
		{
			this.UpdateUVs(false);
			return this.mInnerUV;
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x0600124A RID: 4682 RVA: 0x00056958 File Offset: 0x00054B58
	// (set) Token: 0x0600124B RID: 4683 RVA: 0x00056960 File Offset: 0x00054B60
	public bool fillCenter
	{
		get
		{
			return this.mFillCenter;
		}
		set
		{
			if (this.mFillCenter != value)
			{
				this.mFillCenter = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x0600124C RID: 4684 RVA: 0x0005697C File Offset: 0x00054B7C
	public override Vector4 border
	{
		get
		{
			UIAtlas.Sprite atlasSprite = base.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return Vector2.zero;
			}
			Rect rect = atlasSprite.outer;
			Rect rect2 = atlasSprite.inner;
			Texture mainTexture = this.mainTexture;
			if (base.atlas.coordinates == UIAtlas.Coordinates.TexCoords && mainTexture != null)
			{
				rect = NGUIMath.ConvertToPixels(rect, mainTexture.width, mainTexture.height, true);
				rect2 = NGUIMath.ConvertToPixels(rect2, mainTexture.width, mainTexture.height, true);
			}
			return new Vector4(rect2.xMin - rect.xMin, rect2.yMin - rect.yMin, rect.xMax - rect2.xMax, rect.yMax - rect2.yMax) * base.atlas.pixelSize;
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x0600124D RID: 4685 RVA: 0x00056A4C File Offset: 0x00054C4C
	public override Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			UIWidget.Pivot pivot = base.pivot;
			if (pivot == UIWidget.Pivot.Top || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Bottom)
			{
				zero.x = -0.5f;
			}
			else if (pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.BottomRight)
			{
				zero.x = -1f;
			}
			if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Right)
			{
				zero.y = 0.5f;
			}
			else if (pivot == UIWidget.Pivot.BottomLeft || pivot == UIWidget.Pivot.Bottom || pivot == UIWidget.Pivot.BottomRight)
			{
				zero.y = 1f;
			}
			return zero;
		}
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x00056AF8 File Offset: 0x00054CF8
	public override void UpdateUVs(bool force)
	{
		if (base.cachedTransform.localScale != this.mScale)
		{
			this.mScale = base.cachedTransform.localScale;
			this.mChanged = true;
		}
		if (base.isValid && (force || this.mInner != this.mSprite.inner || this.mOuter != this.mSprite.outer))
		{
			Texture mainTexture = this.mainTexture;
			if (mainTexture != null)
			{
				this.mInner = this.mSprite.inner;
				this.mOuter = this.mSprite.outer;
				this.mInnerUV = this.mInner;
				this.mOuterUV = this.mOuter;
				if (base.atlas.coordinates == UIAtlas.Coordinates.Pixels)
				{
					this.mOuterUV = NGUIMath.ConvertToTexCoords(this.mOuterUV, mainTexture.width, mainTexture.height);
					this.mInnerUV = NGUIMath.ConvertToTexCoords(this.mInnerUV, mainTexture.width, mainTexture.height);
				}
			}
		}
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00056C18 File Offset: 0x00054E18
	public override void MakePixelPerfect()
	{
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)Mathf.RoundToInt(localPosition.x);
		localPosition.y = (float)Mathf.RoundToInt(localPosition.y);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		base.cachedTransform.localPosition = localPosition;
		Vector3 localScale = base.cachedTransform.localScale;
		localScale.x = (float)(Mathf.RoundToInt(localScale.x * 0.5f) << 1);
		localScale.y = (float)(Mathf.RoundToInt(localScale.y * 0.5f) << 1);
		localScale.z = 1f;
		base.cachedTransform.localScale = localScale;
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x00056CD8 File Offset: 0x00054ED8
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (this.mOuterUV == this.mInnerUV)
		{
			base.OnFill(verts, uvs, cols);
			return;
		}
		Vector2[] array = new Vector2[4];
		Vector2[] array2 = new Vector2[4];
		Texture mainTexture = this.mainTexture;
		array[0] = Vector2.zero;
		array[1] = Vector2.zero;
		array[2] = new Vector2(1f, -1f);
		array[3] = new Vector2(1f, -1f);
		if (mainTexture != null)
		{
			float pixelSize = base.atlas.pixelSize;
			float num = (this.mInnerUV.xMin - this.mOuterUV.xMin) * pixelSize;
			float num2 = (this.mOuterUV.xMax - this.mInnerUV.xMax) * pixelSize;
			float num3 = (this.mInnerUV.yMax - this.mOuterUV.yMax) * pixelSize;
			float num4 = (this.mOuterUV.yMin - this.mInnerUV.yMin) * pixelSize;
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = Mathf.Max(0f, localScale.x);
			localScale.y = Mathf.Max(0f, localScale.y);
			Vector2 vector = new Vector2(localScale.x / (float)mainTexture.width, localScale.y / (float)mainTexture.height);
			Vector2 vector2 = new Vector2(num / vector.x, num3 / vector.y);
			Vector2 vector3 = new Vector2(num2 / vector.x, num4 / vector.y);
			UIWidget.Pivot pivot = base.pivot;
			if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
			{
				array[0].x = Mathf.Min(0f, 1f - (vector3.x + vector2.x));
				array[1].x = array[0].x + vector2.x;
				array[2].x = array[0].x + Mathf.Max(vector2.x, 1f - vector3.x);
				array[3].x = array[0].x + Mathf.Max(vector2.x + vector3.x, 1f);
			}
			else
			{
				array[1].x = vector2.x;
				array[2].x = Mathf.Max(vector2.x, 1f - vector3.x);
				array[3].x = Mathf.Max(vector2.x + vector3.x, 1f);
			}
			if (pivot == UIWidget.Pivot.Bottom || pivot == UIWidget.Pivot.BottomLeft || pivot == UIWidget.Pivot.BottomRight)
			{
				array[0].y = Mathf.Max(0f, -1f - (vector3.y + vector2.y));
				array[1].y = array[0].y + vector2.y;
				array[2].y = array[0].y + Mathf.Min(vector2.y, -1f - vector3.y);
				array[3].y = array[0].y + Mathf.Min(vector2.y + vector3.y, -1f);
			}
			else
			{
				array[1].y = vector2.y;
				array[2].y = Mathf.Min(vector2.y, -1f - vector3.y);
				array[3].y = Mathf.Min(vector2.y + vector3.y, -1f);
			}
			array2[0] = new Vector2(this.mOuterUV.xMin, this.mOuterUV.yMax);
			array2[1] = new Vector2(this.mInnerUV.xMin, this.mInnerUV.yMax);
			array2[2] = new Vector2(this.mInnerUV.xMax, this.mInnerUV.yMin);
			array2[3] = new Vector2(this.mOuterUV.xMax, this.mOuterUV.yMin);
		}
		else
		{
			for (int i = 0; i < 4; i++)
			{
				array2[i] = Vector2.zero;
			}
		}
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!base.atlas.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		for (int j = 0; j < 3; j++)
		{
			int num5 = j + 1;
			for (int k = 0; k < 3; k++)
			{
				if (this.mFillCenter || j != 1 || k != 1)
				{
					int num6 = k + 1;
					verts.Add(new Vector3(array[num5].x, array[k].y, 0f));
					verts.Add(new Vector3(array[num5].x, array[num6].y, 0f));
					verts.Add(new Vector3(array[j].x, array[num6].y, 0f));
					verts.Add(new Vector3(array[j].x, array[k].y, 0f));
					uvs.Add(new Vector2(array2[num5].x, array2[k].y));
					uvs.Add(new Vector2(array2[num5].x, array2[num6].y));
					uvs.Add(new Vector2(array2[j].x, array2[num6].y));
					uvs.Add(new Vector2(array2[j].x, array2[k].y));
					cols.Add(color2);
					cols.Add(color2);
					cols.Add(color2);
					cols.Add(color2);
				}
			}
		}
	}

	// Token: 0x04000BBF RID: 3007
	[SerializeField]
	[HideInInspector]
	private bool mFillCenter = true;

	// Token: 0x04000BC0 RID: 3008
	protected Rect mInner;

	// Token: 0x04000BC1 RID: 3009
	protected Rect mInnerUV;

	// Token: 0x04000BC2 RID: 3010
	protected Vector3 mScale = Vector3.one;
}
