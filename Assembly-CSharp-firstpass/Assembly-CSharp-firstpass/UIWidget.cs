using System;
using EB;
using UnityEngine;

// Token: 0x02000241 RID: 577
public abstract class UIWidget : MonoBehaviour
{
	// Token: 0x1700025F RID: 607
	// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0004B334 File Offset: 0x00049534
	public bool isVisible
	{
		get
		{
			return this.finalAlpha > 0.001f;
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0004B344 File Offset: 0x00049544
	// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0004B34C File Offset: 0x0004954C
	public Color color
	{
		get
		{
			return this.mColor;
		}
		set
		{
			if (!this.mColor.Equals(value))
			{
				this.mColor = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0004B380 File Offset: 0x00049580
	// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0004B390 File Offset: 0x00049590
	public float alpha
	{
		get
		{
			return this.mColor.a;
		}
		set
		{
			Color color = this.mColor;
			color.a = value;
			this.color = color;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0004B3B4 File Offset: 0x000495B4
	public float finalAlpha
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return (!(this.mPanel != null)) ? this.mColor.a : (this.mColor.a * this.mPanel.alpha);
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0004B410 File Offset: 0x00049610
	// (set) Token: 0x060010D7 RID: 4311 RVA: 0x0004B418 File Offset: 0x00049618
	public UIWidget.Pivot pivot
	{
		get
		{
			return this.mPivot;
		}
		set
		{
			if (this.mPivot != value)
			{
				this.mPivot = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x060010D8 RID: 4312 RVA: 0x0004B434 File Offset: 0x00049634
	// (set) Token: 0x060010D9 RID: 4313 RVA: 0x0004B43C File Offset: 0x0004963C
	public int depth
	{
		get
		{
			return this.mDepth;
		}
		set
		{
			if (this.mDepth != value)
			{
				this.mDepth = value;
				if (this.mPanel != null)
				{
					this.mPanel.MarkMaterialAsChanged(this.material, true);
				}
			}
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x060010DA RID: 4314 RVA: 0x0004B480 File Offset: 0x00049680
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060010DB RID: 4315 RVA: 0x0004B4A8 File Offset: 0x000496A8
	// (set) Token: 0x060010DC RID: 4316 RVA: 0x0004B4B0 File Offset: 0x000496B0
	public virtual Material material
	{
		get
		{
			return this.mMat;
		}
		set
		{
			if (this.mMat != value)
			{
				if (this.mMat != null && this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mMat = value;
				this.mTex = null;
				if (this.mMat != null)
				{
					this.CreatePanel();
				}
			}
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060010DD RID: 4317 RVA: 0x0004B528 File Offset: 0x00049728
	// (set) Token: 0x060010DE RID: 4318 RVA: 0x0004B5C8 File Offset: 0x000497C8
	public virtual Texture mainTexture
	{
		get
		{
			Material material = this.material;
			if (material != null)
			{
				if (material.mainTexture != null)
				{
					this.mTex = material.mainTexture;
				}
				else if (this.mTex != null)
				{
					if (this.mPanel != null)
					{
						this.mPanel.RemoveWidget(this);
					}
					this.mPanel = null;
					this.mMat.mainTexture = this.mTex;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
			return this.mTex;
		}
		set
		{
			Material material = this.material;
			if (material == null || material.mainTexture != value)
			{
				if (this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mTex = value;
				material = this.material;
				if (material != null)
				{
					material.mainTexture = value;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
		}
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0004B650 File Offset: 0x00049850
	public bool HasChanged()
	{
		return this.mChanged;
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0004B658 File Offset: 0x00049858
	// (set) Token: 0x060010E1 RID: 4321 RVA: 0x0004B678 File Offset: 0x00049878
	public UIPanel panel
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return this.mPanel;
		}
		set
		{
			this.mPanel = value;
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0004B684 File Offset: 0x00049884
	// (set) Token: 0x060010E3 RID: 4323 RVA: 0x0004B68C File Offset: 0x0004988C
	public int visibleFlag
	{
		get
		{
			return this.mVisibleFlag;
		}
		set
		{
			this.mVisibleFlag = value;
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0004B698 File Offset: 0x00049898
	public static int CompareFunc(UIWidget left, UIWidget right)
	{
		if (left.mDepth > right.mDepth)
		{
			return 1;
		}
		if (left.mDepth < right.mDepth)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x0004B6C4 File Offset: 0x000498C4
	public void MarkAsChangedLite()
	{
		this.mChanged = true;
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0004B6D0 File Offset: 0x000498D0
	public virtual void MarkAsChanged()
	{
		this.mChanged = true;
		if (this.mPanel != null && base.enabled && NGUITools.GetActive(base.gameObject) && !Application.isPlaying && this.material != null)
		{
			this.mPanel.AddWidget(this);
			this.CheckLayer();
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0004B740 File Offset: 0x00049940
	public void CreatePanel()
	{
		if (this.mPanel == null && base.enabled && NGUITools.GetActive(base.gameObject) && this.material != null)
		{
			this.mPanel = UIPanel.Find(this.cachedTransform);
			if (this.mPanel != null)
			{
				this.CheckLayer();
				this.mPanel.AddWidget(this);
				this.mChanged = true;
			}
		}
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0004B7C8 File Offset: 0x000499C8
	public void CheckLayer()
	{
		if (this.mPanel != null && this.mPanel.gameObject.layer != base.gameObject.layer)
		{
			global::EB.Debug.LogWarning("You can't place widgets on a layer different than the UIPanel that manages them.\nIf you want to move widgets to a different layer, parent them to a new panel instead.", new object[] { this });
			base.gameObject.layer = this.mPanel.gameObject.layer;
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0004B838 File Offset: 0x00049A38
	public void CheckParent()
	{
		if (this.mPanel != null)
		{
			bool flag = true;
			Transform transform = this.cachedTransform.parent;
			while (transform != null)
			{
				if (transform == this.mPanel.cachedTransform)
				{
					break;
				}
				if (!this.mPanel.WatchesTransform(transform))
				{
					flag = false;
					break;
				}
				transform = transform.parent;
			}
			if (!flag)
			{
				if (!this.keepMaterial || Application.isPlaying)
				{
					this.material = null;
				}
				this.mPanel = null;
				this.CreatePanel();
			}
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0004B8E0 File Offset: 0x00049AE0
	protected virtual void Awake()
	{
		this.mPlayMode = Application.isPlaying;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0004B8F0 File Offset: 0x00049AF0
	private void OnEnable()
	{
		this.mChanged = true;
		if (!this.keepMaterial)
		{
			this.mMat = null;
			this.mTex = null;
		}
		this.mPanel = null;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0004B91C File Offset: 0x00049B1C
	private void Start()
	{
		this.OnStart();
		this.CreatePanel();
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0004B92C File Offset: 0x00049B2C
	public void Update()
	{
		this.CheckLayer();
		if (this.mPanel == null)
		{
			this.CreatePanel();
		}
		Vector3 localScale = this.cachedTransform.localScale;
		if (localScale.z != 1f)
		{
			localScale.z = 1f;
			this.mTrans.localScale = localScale;
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x0004B98C File Offset: 0x00049B8C
	private void OnDisable()
	{
		if (!this.keepMaterial)
		{
			this.material = null;
		}
		else if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
		}
		this.mPanel = null;
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x0004B9D4 File Offset: 0x00049BD4
	private void OnDestroy()
	{
		if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
			this.mPanel = null;
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x0004BA08 File Offset: 0x00049C08
	public bool UpdateGeometry(ref Matrix4x4 worldToPanel, bool parentMoved, bool generateNormals)
	{
		if (this.material == null)
		{
			return false;
		}
		if (this.OnUpdate() || this.mChanged)
		{
			this.mChanged = false;
			this.mGeom.Clear();
			this.OnFill(this.mGeom.verts, this.mGeom.uvs, this.mGeom.cols);
			if (this.mGeom.hasVertices)
			{
				Vector3 vector = this.pivotOffset;
				Vector2 relativeSize = this.relativeSize;
				vector.x *= relativeSize.x;
				vector.y *= relativeSize.y;
				this.mGeom.ApplyOffset(vector);
				this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
			}
			return true;
		}
		if (this.mGeom.hasVertices && parentMoved)
		{
			this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
		}
		return false;
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0004BB30 File Offset: 0x00049D30
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		this.mGeom.WriteToBuffers(v, u, c, n, t);
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0004BB44 File Offset: 0x00049D44
	public virtual void MakePixelPerfect()
	{
		Vector3 localScale = this.cachedTransform.localScale;
		int num = Mathf.RoundToInt(localScale.x);
		int num2 = Mathf.RoundToInt(localScale.y);
		localScale.x = (float)num;
		localScale.y = (float)num2;
		localScale.z = 1f;
		Vector3 localPosition = this.cachedTransform.localPosition;
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (this.pivot == UIWidget.Pivot.Top || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x = Mathf.Floor(localPosition.x) + 0.5f;
		}
		else
		{
			localPosition.x = Mathf.Round(localPosition.x);
		}
		if (num2 % 2 == 1 && (this.pivot == UIWidget.Pivot.Left || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y = Mathf.Ceil(localPosition.y) - 0.5f;
		}
		else
		{
			localPosition.y = Mathf.Round(localPosition.y);
		}
		this.cachedTransform.localPosition = localPosition;
		this.cachedTransform.localScale = localScale;
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0004BC8C File Offset: 0x00049E8C
	public virtual Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.mPivot == UIWidget.Pivot.Top || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Bottom)
			{
				zero.x = -0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.TopRight || this.mPivot == UIWidget.Pivot.Right || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.x = -1f;
			}
			if (this.mPivot == UIWidget.Pivot.Left || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Right)
			{
				zero.y = 0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.BottomLeft || this.mPivot == UIWidget.Pivot.Bottom || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.y = 1f;
			}
			return zero;
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0004BD6C File Offset: 0x00049F6C
	public virtual Vector2 relativeSize
	{
		get
		{
			return Vector2.one;
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0004BD74 File Offset: 0x00049F74
	public virtual bool keepMaterial
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0004BD78 File Offset: 0x00049F78
	protected virtual void OnStart()
	{
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0004BD7C File Offset: 0x00049F7C
	public virtual bool OnUpdate()
	{
		return false;
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0004BD80 File Offset: 0x00049F80
	public virtual void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
	}

	// Token: 0x04000A4A RID: 2634
	[SerializeField]
	[HideInInspector]
	protected Material mMat;

	// Token: 0x04000A4B RID: 2635
	[SerializeField]
	[HideInInspector]
	protected Texture mTex;

	// Token: 0x04000A4C RID: 2636
	[SerializeField]
	[HideInInspector]
	private Color mColor = Color.white;

	// Token: 0x04000A4D RID: 2637
	[SerializeField]
	[HideInInspector]
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Center;

	// Token: 0x04000A4E RID: 2638
	[SerializeField]
	[HideInInspector]
	private int mDepth;

	// Token: 0x04000A4F RID: 2639
	protected Transform mTrans;

	// Token: 0x04000A50 RID: 2640
	protected UIPanel mPanel;

	// Token: 0x04000A51 RID: 2641
	protected bool mChanged = true;

	// Token: 0x04000A52 RID: 2642
	protected bool mPlayMode = true;

	// Token: 0x04000A53 RID: 2643
	private Vector3 mDiffPos;

	// Token: 0x04000A54 RID: 2644
	private Quaternion mDiffRot;

	// Token: 0x04000A55 RID: 2645
	private Vector3 mDiffScale;

	// Token: 0x04000A56 RID: 2646
	private int mVisibleFlag = -1;

	// Token: 0x04000A57 RID: 2647
	private UIGeometry mGeom = new UIGeometry();

	// Token: 0x02000242 RID: 578
	public enum Pivot
	{
		// Token: 0x04000A59 RID: 2649
		TopLeft,
		// Token: 0x04000A5A RID: 2650
		Top,
		// Token: 0x04000A5B RID: 2651
		TopRight,
		// Token: 0x04000A5C RID: 2652
		Left,
		// Token: 0x04000A5D RID: 2653
		Center,
		// Token: 0x04000A5E RID: 2654
		Right,
		// Token: 0x04000A5F RID: 2655
		BottomLeft,
		// Token: 0x04000A60 RID: 2656
		Bottom,
		// Token: 0x04000A61 RID: 2657
		BottomRight
	}
}
