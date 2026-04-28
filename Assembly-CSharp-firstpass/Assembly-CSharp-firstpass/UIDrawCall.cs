using System;
using EB;
using UnityEngine;

// Token: 0x0200023C RID: 572
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	// Token: 0x17000255 RID: 597
	// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0004A320 File Offset: 0x00048520
	// (set) Token: 0x060010A7 RID: 4263 RVA: 0x0004A328 File Offset: 0x00048528
	public bool depthPass
	{
		get
		{
			return this.mDepthPass;
		}
		set
		{
			if (this.mDepthPass != value)
			{
				this.mDepthPass = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0004A344 File Offset: 0x00048544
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

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0004A36C File Offset: 0x0004856C
	// (set) Token: 0x060010AA RID: 4266 RVA: 0x0004A374 File Offset: 0x00048574
	public Material material
	{
		get
		{
			return this.mSharedMat;
		}
		set
		{
			this.mSharedMat = value;
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x060010AB RID: 4267 RVA: 0x0004A380 File Offset: 0x00048580
	public int triangles
	{
		get
		{
			Mesh mesh = ((!this.mEven) ? this.mMesh1 : this.mMesh0);
			return (!(mesh != null)) ? 0 : (mesh.vertexCount >> 1);
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x060010AC RID: 4268 RVA: 0x0004A3C4 File Offset: 0x000485C4
	// (set) Token: 0x060010AD RID: 4269 RVA: 0x0004A3CC File Offset: 0x000485CC
	public UIDrawCall.Clipping clipping
	{
		get
		{
			return this.mClipping;
		}
		set
		{
			if (this.mClipping != value)
			{
				this.mClipping = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x060010AE RID: 4270 RVA: 0x0004A3E8 File Offset: 0x000485E8
	// (set) Token: 0x060010AF RID: 4271 RVA: 0x0004A3F0 File Offset: 0x000485F0
	public Vector4 clipRange
	{
		get
		{
			return this.mClipRange;
		}
		set
		{
			this.mClipRange = value;
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0004A3FC File Offset: 0x000485FC
	// (set) Token: 0x060010B1 RID: 4273 RVA: 0x0004A404 File Offset: 0x00048604
	public Vector2 clipSoftness
	{
		get
		{
			return this.mClipSoft;
		}
		set
		{
			this.mClipSoft = value;
		}
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x0004A410 File Offset: 0x00048610
	private Mesh GetMesh(ref bool rebuildIndices, int vertexCount)
	{
		this.mEven = !this.mEven;
		if (this.mEven)
		{
			if (this.mMesh0 == null)
			{
				this.mMesh0 = new Mesh();
				this.mMesh0.hideFlags = HideFlags.DontSave;
				this.mMesh0.name = "Mesh0 for " + this.mSharedMat.name;
				rebuildIndices = true;
			}
			else if (rebuildIndices || this.mMesh0.vertexCount != vertexCount)
			{
				rebuildIndices = true;
				this.mMesh0.Clear();
			}
			return this.mMesh0;
		}
		if (this.mMesh1 == null)
		{
			this.mMesh1 = new Mesh();
			this.mMesh1.hideFlags = HideFlags.DontSave;
			this.mMesh1.name = "Mesh1 for " + this.mSharedMat.name;
			rebuildIndices = true;
		}
		else if (rebuildIndices || this.mMesh1.vertexCount != vertexCount)
		{
			rebuildIndices = true;
			this.mMesh1.Clear();
		}
		return this.mMesh1;
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x0004A530 File Offset: 0x00048730
	private void UpdateMaterials()
	{
		bool flag = this.mClipping != UIDrawCall.Clipping.None;
		if (flag)
		{
			Shader shader = null;
			if (this.mClipping != UIDrawCall.Clipping.None)
			{
				string text = this.mSharedMat.shader.name;
				text = text.Replace(" (AlphaClip)", string.Empty);
				text = text.Replace(" (SoftClip)", string.Empty);
				if (this.mClipping == UIDrawCall.Clipping.HardClip || this.mClipping == UIDrawCall.Clipping.AlphaClip)
				{
					shader = Shader.Find(text + " (AlphaClip)");
				}
				else if (this.mClipping == UIDrawCall.Clipping.SoftClip)
				{
					shader = Shader.Find(text + " (SoftClip)");
				}
				if (shader == null)
				{
					this.mClipping = UIDrawCall.Clipping.None;
				}
			}
			if (shader != null)
			{
				if (this.mClippedMat == null)
				{
					this.mClippedMat = new Material(this.mSharedMat);
					this.mClippedMat.hideFlags = HideFlags.DontSave;
				}
				this.mClippedMat.shader = shader;
				this.mClippedMat.mainTexture = this.mSharedMat.mainTexture;
			}
			else if (this.mClippedMat != null)
			{
				NGUITools.Destroy(this.mClippedMat);
				this.mClippedMat = null;
			}
		}
		else if (this.mClippedMat != null)
		{
			NGUITools.Destroy(this.mClippedMat);
			this.mClippedMat = null;
		}
		if (this.mDepthPass)
		{
			if (this.mDepthMat == null)
			{
				Shader shader2 = Shader.Find("Unlit/Depth Cutout");
				this.mDepthMat = new Material(shader2);
				this.mDepthMat.hideFlags = HideFlags.DontSave;
			}
			this.mDepthMat.mainTexture = this.mSharedMat.mainTexture;
		}
		else if (this.mDepthMat != null)
		{
			NGUITools.Destroy(this.mDepthMat);
			this.mDepthMat = null;
		}
		Material material = ((!(this.mClippedMat != null)) ? this.mSharedMat : this.mClippedMat);
		if (this.mDepthMat != null)
		{
			if (this.mRen.sharedMaterials != null && this.mRen.sharedMaterials.Length == 2 && this.mRen.sharedMaterials[1] == material)
			{
				return;
			}
			this.mRen.sharedMaterials = new Material[] { this.mDepthMat, material };
		}
		else if (this.mRen.sharedMaterial != material)
		{
			this.mRen.sharedMaterials = new Material[] { material };
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0004A7E4 File Offset: 0x000489E4
	public void Set(BetterList<Vector3> verts, BetterList<Vector3> norms, BetterList<Vector4> tans, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		int size = verts.size;
		if (size > 0 && size == uvs.size && size == cols.size && size % 4 == 0)
		{
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.AddComponent<MeshFilter>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.AddComponent<MeshRenderer>();
				this.UpdateMaterials();
			}
			else if (this.mClippedMat != null && this.mClippedMat.mainTexture != this.mSharedMat.mainTexture)
			{
				this.UpdateMaterials();
			}
			if (verts.size < 65000)
			{
				int num = (size >> 1) * 3;
				bool flag = this.mIndices == null || this.mIndices.Length != num;
				if (this.mVerts == null || size != this.mVerts.Length)
				{
					this.mVerts = new Vector3[size];
					this.mColors = new Color32[size];
					this.mUVs = new Vector2[size];
				}
				if (norms != null && (this.mNormals == null || norms.size != this.mNormals.Length))
				{
					this.mNormals = new Vector3[norms.size];
				}
				if (tans != null && (this.mTans == null || tans.size != this.mTans.Length))
				{
					this.mTans = new Vector4[tans.size];
				}
				if (flag)
				{
					this.mIndices = new int[num];
					int num2 = 0;
					for (int i = 0; i < size; i += 4)
					{
						this.mIndices[num2++] = i;
						this.mIndices[num2++] = i + 1;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 3;
						this.mIndices[num2++] = i;
					}
				}
				Mesh mesh = this.GetMesh(ref flag, verts.size);
				Array.Copy(verts.buffer, 0, this.mVerts, 0, this.mVerts.Length);
				Array.Copy(uvs.buffer, 0, this.mUVs, 0, this.mUVs.Length);
				Array.Copy(cols.buffer, 0, this.mColors, 0, this.mColors.Length);
				mesh.vertices = this.mVerts;
				mesh.colors32 = this.mColors;
				mesh.uv = this.mUVs;
				if (norms != null)
				{
					Array.Copy(norms.buffer, 0, this.mNormals, 0, this.mNormals.Length);
					mesh.normals = this.mNormals;
				}
				if (tans != null)
				{
					Array.Copy(tans.buffer, 0, this.mTans, 0, this.mTans.Length);
					mesh.tangents = this.mTans;
				}
				if (flag)
				{
					mesh.triangles = this.mIndices;
				}
				mesh.RecalculateBounds();
				this.mFilter.mesh = mesh;
			}
			else
			{
				if (this.mFilter.mesh != null)
				{
					this.mFilter.mesh.Clear();
				}
				global::EB.Debug.LogError("Too many vertices on one panel: " + verts.size, new object[0]);
			}
		}
		else
		{
			if (this.mFilter.mesh != null)
			{
				this.mFilter.mesh.Clear();
			}
			global::EB.Debug.LogError("UIWidgets must fill the buffer with 4 vertices per quad. Found " + size, new object[0]);
		}
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0004ABEC File Offset: 0x00048DEC
	private void OnWillRenderObject()
	{
		if (this.mReset)
		{
			this.mReset = false;
			this.UpdateMaterials();
		}
		if (this.mClippedMat != null)
		{
			this.mClippedMat.mainTextureOffset = new Vector2(-this.mClipRange.x / this.mClipRange.z, -this.mClipRange.y / this.mClipRange.w);
			this.mClippedMat.mainTextureScale = new Vector2(1f / this.mClipRange.z, 1f / this.mClipRange.w);
			Vector2 vector = new Vector2(1000f, 1000f);
			if (this.mClipSoft.x > 0f)
			{
				vector.x = this.mClipRange.z / this.mClipSoft.x;
			}
			if (this.mClipSoft.y > 0f)
			{
				vector.y = this.mClipRange.w / this.mClipSoft.y;
			}
			this.mClippedMat.SetVector("_ClipSharpness", vector);
		}
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0004AD24 File Offset: 0x00048F24
	private void OnDestroy()
	{
		NGUITools.DestroyImmediate(this.mMesh0);
		NGUITools.DestroyImmediate(this.mMesh1);
		NGUITools.DestroyImmediate(this.mClippedMat);
		NGUITools.DestroyImmediate(this.mDepthMat);
	}

	// Token: 0x04000A1A RID: 2586
	private Transform mTrans;

	// Token: 0x04000A1B RID: 2587
	private Material mSharedMat;

	// Token: 0x04000A1C RID: 2588
	private Mesh mMesh0;

	// Token: 0x04000A1D RID: 2589
	private Mesh mMesh1;

	// Token: 0x04000A1E RID: 2590
	private MeshFilter mFilter;

	// Token: 0x04000A1F RID: 2591
	private MeshRenderer mRen;

	// Token: 0x04000A20 RID: 2592
	private UIDrawCall.Clipping mClipping;

	// Token: 0x04000A21 RID: 2593
	private Vector4 mClipRange;

	// Token: 0x04000A22 RID: 2594
	private Vector2 mClipSoft;

	// Token: 0x04000A23 RID: 2595
	private Material mClippedMat;

	// Token: 0x04000A24 RID: 2596
	private Material mDepthMat;

	// Token: 0x04000A25 RID: 2597
	private int[] mIndices;

	// Token: 0x04000A26 RID: 2598
	private Vector3[] mVerts;

	// Token: 0x04000A27 RID: 2599
	private Vector2[] mUVs;

	// Token: 0x04000A28 RID: 2600
	private Color32[] mColors;

	// Token: 0x04000A29 RID: 2601
	private Vector3[] mNormals;

	// Token: 0x04000A2A RID: 2602
	private Vector4[] mTans;

	// Token: 0x04000A2B RID: 2603
	private bool mDepthPass;

	// Token: 0x04000A2C RID: 2604
	private bool mReset = true;

	// Token: 0x04000A2D RID: 2605
	private bool mEven = true;

	// Token: 0x0200023D RID: 573
	public enum Clipping
	{
		// Token: 0x04000A2F RID: 2607
		None,
		// Token: 0x04000A30 RID: 2608
		HardClip,
		// Token: 0x04000A31 RID: 2609
		AlphaClip,
		// Token: 0x04000A32 RID: 2610
		SoftClip
	}
}
