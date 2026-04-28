using System;
using UnityEngine;

// Token: 0x02000277 RID: 631
[AddComponentMenu("NGUI/UI/Texture")]
[ExecuteInEditMode]
public class UITexture : UIWidget
{
	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x0600127D RID: 4733 RVA: 0x00058834 File Offset: 0x00056A34
	// (set) Token: 0x0600127E RID: 4734 RVA: 0x0005883C File Offset: 0x00056A3C
	public Rect uvRect
	{
		get
		{
			return this.mRect;
		}
		set
		{
			if (this.mRect != value)
			{
				this.mRect = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x0600127F RID: 4735 RVA: 0x0005885C File Offset: 0x00056A5C
	// (set) Token: 0x06001280 RID: 4736 RVA: 0x000588C0 File Offset: 0x00056AC0
	public Shader shader
	{
		get
		{
			if (this.mShader == null)
			{
				Material material = this.material;
				if (material != null)
				{
					this.mShader = material.shader;
				}
				if (this.mShader == null)
				{
					this.mShader = Shader.Find("Unlit/Texture");
				}
			}
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				this.mShader = value;
				Material material = this.material;
				if (material != null)
				{
					material.shader = value;
				}
				this.mPMA = -1;
			}
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06001281 RID: 4737 RVA: 0x00058908 File Offset: 0x00056B08
	public bool hasDynamicMaterial
	{
		get
		{
			return this.mDynamicMat != null;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06001282 RID: 4738 RVA: 0x00058918 File Offset: 0x00056B18
	public override bool keepMaterial
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06001283 RID: 4739 RVA: 0x0005891C File Offset: 0x00056B1C
	// (set) Token: 0x06001284 RID: 4740 RVA: 0x000589CC File Offset: 0x00056BCC
	public override Material material
	{
		get
		{
			if (!this.mCreatingMat && this.mMat == null)
			{
				this.mCreatingMat = true;
				if (this.mainTexture != null)
				{
					if (this.mShader == null)
					{
						this.mShader = Shader.Find("Unlit/Texture");
					}
					this.mDynamicMat = new Material(this.mShader);
					this.mDynamicMat.hideFlags = HideFlags.DontSave;
					this.mDynamicMat.mainTexture = this.mainTexture;
					base.material = this.mDynamicMat;
					this.mPMA = 0;
				}
				this.mCreatingMat = false;
			}
			return this.mMat;
		}
		set
		{
			if (this.mDynamicMat != value && this.mDynamicMat != null)
			{
				NGUITools.Destroy(this.mDynamicMat);
				this.mDynamicMat = null;
			}
			base.material = value;
			this.mPMA = -1;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06001285 RID: 4741 RVA: 0x00058A1C File Offset: 0x00056C1C
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06001286 RID: 4742 RVA: 0x00058A8C File Offset: 0x00056C8C
	// (set) Token: 0x06001287 RID: 4743 RVA: 0x00058ABC File Offset: 0x00056CBC
	public override Texture mainTexture
	{
		get
		{
			return (!(this.mTexture != null)) ? base.mainTexture : this.mTexture;
		}
		set
		{
			if (this.mPanel != null && this.mMat != null)
			{
				this.mPanel.RemoveWidget(this);
			}
			if (this.mMat == null)
			{
				this.mDynamicMat = new Material(this.shader);
				this.mDynamicMat.hideFlags = HideFlags.DontSave;
				this.mMat = this.mDynamicMat;
			}
			this.mPanel = null;
			this.mTex = value;
			this.mTexture = value;
			this.mMat.mainTexture = value;
			if (base.enabled)
			{
				base.CreatePanel();
			}
		}
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x00058B64 File Offset: 0x00056D64
	private void OnDestroy()
	{
		NGUITools.Destroy(this.mDynamicMat);
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x00058B74 File Offset: 0x00056D74
	public override void MakePixelPerfect()
	{
		Texture mainTexture = this.mainTexture;
		if (mainTexture != null)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)mainTexture.width * this.uvRect.width;
			localScale.y = (float)mainTexture.height * this.uvRect.height;
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		base.MakePixelPerfect();
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x00058BF8 File Offset: 0x00056DF8
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000BF0 RID: 3056
	[SerializeField]
	[HideInInspector]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000BF1 RID: 3057
	[SerializeField]
	[HideInInspector]
	private Shader mShader;

	// Token: 0x04000BF2 RID: 3058
	[HideInInspector]
	[SerializeField]
	private Texture mTexture;

	// Token: 0x04000BF3 RID: 3059
	private Material mDynamicMat;

	// Token: 0x04000BF4 RID: 3060
	private bool mCreatingMat;

	// Token: 0x04000BF5 RID: 3061
	private int mPMA = -1;
}
