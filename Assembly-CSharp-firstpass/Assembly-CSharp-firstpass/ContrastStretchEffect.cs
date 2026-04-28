using System;
using UnityEngine;

// Token: 0x020002F3 RID: 755
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Contrast Stretch")]
public class ContrastStretchEffect : MonoBehaviour
{
	// Token: 0x1700034D RID: 845
	// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0006BAD4 File Offset: 0x00069CD4
	protected Material materialLum
	{
		get
		{
			if (this.m_materialLum == null)
			{
				this.m_materialLum = new Material(this.shaderLum);
				this.m_materialLum.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialLum;
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0006BB0C File Offset: 0x00069D0C
	protected Material materialReduce
	{
		get
		{
			if (this.m_materialReduce == null)
			{
				this.m_materialReduce = new Material(this.shaderReduce);
				this.m_materialReduce.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialReduce;
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0006BB44 File Offset: 0x00069D44
	protected Material materialAdapt
	{
		get
		{
			if (this.m_materialAdapt == null)
			{
				this.m_materialAdapt = new Material(this.shaderAdapt);
				this.m_materialAdapt.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialAdapt;
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x060015A9 RID: 5545 RVA: 0x0006BB7C File Offset: 0x00069D7C
	protected Material materialApply
	{
		get
		{
			if (this.m_materialApply == null)
			{
				this.m_materialApply = new Material(this.shaderApply);
				this.m_materialApply.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_materialApply;
		}
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0006BBB4 File Offset: 0x00069DB4
	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (!this.shaderAdapt.isSupported || !this.shaderApply.isSupported || !this.shaderLum.isSupported || !this.shaderReduce.isSupported)
		{
			base.enabled = false;
			return;
		}
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x0006BC1C File Offset: 0x00069E1C
	private void OnEnable()
	{
		for (int i = 0; i < 2; i++)
		{
			if (!this.adaptRenderTex[i])
			{
				this.adaptRenderTex[i] = new RenderTexture(1, 1, 32);
				this.adaptRenderTex[i].hideFlags = HideFlags.HideAndDontSave;
			}
		}
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x0006BC70 File Offset: 0x00069E70
	private void OnDisable()
	{
		for (int i = 0; i < 2; i++)
		{
			global::UnityEngine.Object.DestroyImmediate(this.adaptRenderTex[i]);
			this.adaptRenderTex[i] = null;
		}
		if (this.m_materialLum)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialLum);
		}
		if (this.m_materialReduce)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialReduce);
		}
		if (this.m_materialAdapt)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialAdapt);
		}
		if (this.m_materialApply)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_materialApply);
		}
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x0006BD14 File Offset: 0x00069F14
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		RenderTexture renderTexture = RenderTexture.GetTemporary(source.width / 1, source.height / 1);
		Graphics.Blit(source, renderTexture, this.materialLum);
		while (renderTexture.width > 1 || renderTexture.height > 1)
		{
			int num = renderTexture.width / 2;
			if (num < 1)
			{
				num = 1;
			}
			int num2 = renderTexture.height / 2;
			if (num2 < 1)
			{
				num2 = 1;
			}
			RenderTexture temporary = RenderTexture.GetTemporary(num, num2);
			Graphics.Blit(renderTexture, temporary, this.materialReduce);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		this.CalculateAdaptation(renderTexture);
		this.materialApply.SetTexture("_AdaptTex", this.adaptRenderTex[this.curAdaptIndex]);
		Graphics.Blit(source, destination, this.materialApply);
		RenderTexture.ReleaseTemporary(renderTexture);
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0006BDE4 File Offset: 0x00069FE4
	private void CalculateAdaptation(Texture curTexture)
	{
		int num = this.curAdaptIndex;
		this.curAdaptIndex = (this.curAdaptIndex + 1) % 2;
		float num2 = 1f - Mathf.Pow(1f - this.adaptationSpeed, 30f * Time.deltaTime);
		num2 = Mathf.Clamp(num2, 0.01f, 1f);
		this.materialAdapt.SetTexture("_CurTex", curTexture);
		this.materialAdapt.SetVector("_AdaptParams", new Vector4(num2, this.limitMinimum, this.limitMaximum, 0f));
		Graphics.Blit(this.adaptRenderTex[num], this.adaptRenderTex[this.curAdaptIndex], this.materialAdapt);
	}

	// Token: 0x04000F5B RID: 3931
	public float adaptationSpeed = 0.02f;

	// Token: 0x04000F5C RID: 3932
	public float limitMinimum = 0.2f;

	// Token: 0x04000F5D RID: 3933
	public float limitMaximum = 0.6f;

	// Token: 0x04000F5E RID: 3934
	private RenderTexture[] adaptRenderTex = new RenderTexture[2];

	// Token: 0x04000F5F RID: 3935
	private int curAdaptIndex;

	// Token: 0x04000F60 RID: 3936
	public Shader shaderLum;

	// Token: 0x04000F61 RID: 3937
	private Material m_materialLum;

	// Token: 0x04000F62 RID: 3938
	public Shader shaderReduce;

	// Token: 0x04000F63 RID: 3939
	private Material m_materialReduce;

	// Token: 0x04000F64 RID: 3940
	public Shader shaderAdapt;

	// Token: 0x04000F65 RID: 3941
	private Material m_materialAdapt;

	// Token: 0x04000F66 RID: 3942
	public Shader shaderApply;

	// Token: 0x04000F67 RID: 3943
	private Material m_materialApply;
}
