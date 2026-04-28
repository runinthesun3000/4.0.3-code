using System;
using EB;
using UnityEngine;

// Token: 0x02000270 RID: 624
[AddComponentMenu("NGUI/UI/Sprite (Basic)")]
[ExecuteInEditMode]
public class UISprite : UIWidget
{
	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06001252 RID: 4690 RVA: 0x000573C0 File Offset: 0x000555C0
	public Rect outerUV
	{
		get
		{
			this.UpdateUVs(false);
			return this.mOuterUV;
		}
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06001253 RID: 4691 RVA: 0x000573D0 File Offset: 0x000555D0
	// (set) Token: 0x06001254 RID: 4692 RVA: 0x000573D8 File Offset: 0x000555D8
	public UIAtlas atlas
	{
		get
		{
			return this.mAtlas;
		}
		set
		{
			if (this.mAtlas != value)
			{
				this.mAtlas = value;
				this.mSpriteSet = false;
				this.mSprite = null;
				this.material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				if (string.IsNullOrEmpty(this.mSpriteName) && this.mAtlas != null && this.mAtlas.spriteList.Count > 0)
				{
					this.SetAtlasSprite(this.mAtlas.spriteList[0]);
					this.mSpriteName = this.mSprite.name;
				}
				if (!string.IsNullOrEmpty(this.mSpriteName))
				{
					string text = this.mSpriteName;
					this.mSpriteName = string.Empty;
					this.spriteName = text;
					this.mChanged = true;
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06001255 RID: 4693 RVA: 0x000574CC File Offset: 0x000556CC
	// (set) Token: 0x06001256 RID: 4694 RVA: 0x000574D4 File Offset: 0x000556D4
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(this.mSpriteName))
				{
					return;
				}
				this.mSpriteName = string.Empty;
				this.mSprite = null;
				this.mChanged = true;
			}
			else if (this.mSpriteName != value)
			{
				this.mSpriteName = value;
				this.mSprite = null;
				this.mChanged = true;
				if (this.isValid)
				{
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06001257 RID: 4695 RVA: 0x00057554 File Offset: 0x00055754
	public bool isValid
	{
		get
		{
			return this.GetAtlasSprite() != null;
		}
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x00057564 File Offset: 0x00055764
	public UIAtlas.Sprite GetAtlasSprite()
	{
		if (!this.mSpriteSet)
		{
			this.mSprite = null;
		}
		if (this.mSprite == null && this.mAtlas != null)
		{
			if (!string.IsNullOrEmpty(this.mSpriteName))
			{
				UIAtlas.Sprite sprite = this.mAtlas.GetSprite(this.mSpriteName);
				if (sprite == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite);
			}
			if (this.mSprite == null && this.mAtlas.spriteList.Count > 0)
			{
				UIAtlas.Sprite sprite2 = this.mAtlas.spriteList[0];
				if (sprite2 == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite2);
				if (this.mSprite == null)
				{
					global::EB.Debug.LogError(this.mAtlas.name + " seems to have a null sprite!", new object[0]);
					return null;
				}
				this.mSpriteName = this.mSprite.name;
			}
			if (this.mSprite != null)
			{
				this.material = this.mAtlas.spriteMaterial;
			}
		}
		return this.mSprite;
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x00057674 File Offset: 0x00055874
	protected void SetAtlasSprite(UIAtlas.Sprite sp)
	{
		this.mChanged = true;
		this.mSpriteSet = true;
		if (sp != null)
		{
			this.mSprite = sp;
			this.mSpriteName = this.mSprite.name;
		}
		else
		{
			this.mSpriteName = ((this.mSprite == null) ? string.Empty : this.mSprite.name);
			this.mSprite = sp;
		}
	}

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x0600125A RID: 4698 RVA: 0x000576E0 File Offset: 0x000558E0
	public override Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.isValid)
			{
				UIWidget.Pivot pivot = base.pivot;
				if (pivot == UIWidget.Pivot.Top || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Bottom)
				{
					zero.x = (-1f - this.mSprite.paddingRight + this.mSprite.paddingLeft) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.x = -1f - this.mSprite.paddingRight;
				}
				else
				{
					zero.x = this.mSprite.paddingLeft;
				}
				if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Right)
				{
					zero.y = (1f + this.mSprite.paddingBottom - this.mSprite.paddingTop) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.BottomLeft || pivot == UIWidget.Pivot.Bottom || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.y = 1f + this.mSprite.paddingBottom;
				}
				else
				{
					zero.y = -this.mSprite.paddingTop;
				}
			}
			return zero;
		}
	}

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x0600125B RID: 4699 RVA: 0x00057818 File Offset: 0x00055A18
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				this.mSprite = null;
				this.material = material;
				if (material != null)
				{
					this.UpdateUVs(true);
				}
			}
			return material;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x0600125C RID: 4700 RVA: 0x00057880 File Offset: 0x00055A80
	public virtual Vector4 border
	{
		get
		{
			return Vector4.zero;
		}
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00057888 File Offset: 0x00055A88
	public virtual void UpdateUVs(bool force)
	{
		if (this.isValid && (force || this.mOuter != this.mSprite.outer))
		{
			Texture mainTexture = this.mainTexture;
			if (mainTexture != null)
			{
				this.mOuter = this.mSprite.outer;
				this.mOuterUV = this.mOuter;
				if (this.mAtlas.coordinates == UIAtlas.Coordinates.Pixels)
				{
					this.mOuterUV = NGUIMath.ConvertToTexCoords(this.mOuterUV, mainTexture.width, mainTexture.height);
				}
				this.mChanged = true;
			}
		}
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x00057928 File Offset: 0x00055B28
	public override void MakePixelPerfect()
	{
		if (!this.isValid)
		{
			return;
		}
		Texture mainTexture = this.mainTexture;
		Vector3 localScale = base.cachedTransform.localScale;
		if (mainTexture != null)
		{
			Rect rect = NGUIMath.ConvertToPixels(this.outerUV, mainTexture.width, mainTexture.height, true);
			float pixelSize = this.atlas.pixelSize;
			localScale.x = (float)Mathf.RoundToInt(rect.width * pixelSize) * Mathf.Sign(localScale.x);
			localScale.y = (float)Mathf.RoundToInt(rect.height * pixelSize) * Mathf.Sign(localScale.y);
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		int num = Mathf.RoundToInt(Mathf.Abs(localScale.x) * (1f + this.mSprite.paddingLeft + this.mSprite.paddingRight));
		int num2 = Mathf.RoundToInt(Mathf.Abs(localScale.y) * (1f + this.mSprite.paddingTop + this.mSprite.paddingBottom));
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)(Mathf.CeilToInt(localPosition.x * 4f) >> 2);
		localPosition.y = (float)(Mathf.CeilToInt(localPosition.y * 4f) >> 2);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x += 0.5f;
		}
		if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y += 0.5f;
		}
		base.cachedTransform.localPosition = localPosition;
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x00057B30 File Offset: 0x00055D30
	protected override void OnStart()
	{
		if (this.mAtlas != null)
		{
			this.UpdateUVs(true);
		}
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x00057B4C File Offset: 0x00055D4C
	public override bool OnUpdate()
	{
		if (this.mLastName != this.mSpriteName)
		{
			this.mSprite = null;
			this.mChanged = true;
			this.mLastName = this.mSpriteName;
			this.UpdateUVs(false);
			return true;
		}
		this.UpdateUVs(false);
		return false;
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x00057B9C File Offset: 0x00055D9C
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Vector2 vector = new Vector2(this.mOuterUV.xMin, this.mOuterUV.yMin);
		Vector2 vector2 = new Vector2(this.mOuterUV.xMax, this.mOuterUV.yMax);
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(vector2);
		uvs.Add(new Vector2(vector2.x, vector.y));
		uvs.Add(vector);
		uvs.Add(new Vector2(vector.x, vector2.y));
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.atlas.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000BC3 RID: 3011
	[SerializeField]
	[HideInInspector]
	private UIAtlas mAtlas;

	// Token: 0x04000BC4 RID: 3012
	[HideInInspector]
	[SerializeField]
	private string mSpriteName;

	// Token: 0x04000BC5 RID: 3013
	protected UIAtlas.Sprite mSprite;

	// Token: 0x04000BC6 RID: 3014
	protected Rect mOuter;

	// Token: 0x04000BC7 RID: 3015
	protected Rect mOuterUV;

	// Token: 0x04000BC8 RID: 3016
	private bool mSpriteSet;

	// Token: 0x04000BC9 RID: 3017
	private string mLastName = string.Empty;
}
