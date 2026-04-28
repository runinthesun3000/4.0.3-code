using System;
using EB;
using UnityEngine;

// Token: 0x020002F5 RID: 757
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Glow")]
[ExecuteInEditMode]
public class GlowEffect : MonoBehaviour
{
	// Token: 0x17000351 RID: 849
	// (get) Token: 0x060015B2 RID: 5554 RVA: 0x0006BF30 File Offset: 0x0006A130
	protected Material compositeMaterial
	{
		get
		{
			if (this.m_CompositeMaterial == null)
			{
				this.m_CompositeMaterial = new Material(this.compositeShader);
				this.m_CompositeMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_CompositeMaterial;
		}
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x060015B3 RID: 5555 RVA: 0x0006BF68 File Offset: 0x0006A168
	protected Material blurMaterial
	{
		get
		{
			if (this.m_BlurMaterial == null)
			{
				this.m_BlurMaterial = new Material(this.blurShader);
				this.m_BlurMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_BlurMaterial;
		}
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x060015B4 RID: 5556 RVA: 0x0006BFA0 File Offset: 0x0006A1A0
	protected Material downsampleMaterial
	{
		get
		{
			if (this.m_DownsampleMaterial == null)
			{
				this.m_DownsampleMaterial = new Material(this.downsampleShader);
				this.m_DownsampleMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_DownsampleMaterial;
		}
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x0006BFD8 File Offset: 0x0006A1D8
	protected void OnDisable()
	{
		if (this.m_CompositeMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterial);
		}
		if (this.m_BlurMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_BlurMaterial);
		}
		if (this.m_DownsampleMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_DownsampleMaterial);
		}
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x0006C038 File Offset: 0x0006A238
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.downsampleShader == null)
		{
			global::EB.Debug.Log("No downsample shader assigned! Disabling glow.", new object[0]);
			base.enabled = false;
		}
		else
		{
			if (!this.blurMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.compositeMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.downsampleMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x0006C0D8 File Offset: 0x0006A2D8
	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		float num = 0.5f + (float)iteration * this.blurSpread;
		Graphics.BlitMultiTap(source, dest, this.blurMaterial, new Vector2[]
		{
			new Vector2(num, num),
			new Vector2(-num, num),
			new Vector2(num, -num),
			new Vector2(-num, -num)
		});
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x0006C158 File Offset: 0x0006A358
	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		this.downsampleMaterial.color = new Color(this.glowTint.r, this.glowTint.g, this.glowTint.b, this.glowTint.a / 4f);
		Graphics.Blit(source, dest, this.downsampleMaterial);
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x0006C1B4 File Offset: 0x0006A3B4
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.glowIntensity = Mathf.Clamp(this.glowIntensity, 0f, 10f);
		this.blurIterations = Mathf.Clamp(this.blurIterations, 0, 30);
		this.blurSpread = Mathf.Clamp(this.blurSpread, 0.5f, 1f);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		this.DownSample4x(source, temporary);
		float num = Mathf.Clamp01((this.glowIntensity - 1f) / 4f);
		this.blurMaterial.color = new Color(1f, 1f, 1f, 0.25f + num);
		bool flag = true;
		for (int i = 0; i < this.blurIterations; i++)
		{
			if (flag)
			{
				this.FourTapCone(temporary, temporary2, i);
			}
			else
			{
				this.FourTapCone(temporary2, temporary, i);
			}
			flag = !flag;
		}
		Graphics.Blit(source, destination);
		if (flag)
		{
			this.BlitGlow(temporary, destination);
		}
		else
		{
			this.BlitGlow(temporary2, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x0006C2F0 File Offset: 0x0006A4F0
	public void BlitGlow(RenderTexture source, RenderTexture dest)
	{
		this.compositeMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(this.glowIntensity));
		Graphics.Blit(source, dest, this.compositeMaterial);
	}

	// Token: 0x04000F69 RID: 3945
	public float glowIntensity = 1.5f;

	// Token: 0x04000F6A RID: 3946
	public int blurIterations = 3;

	// Token: 0x04000F6B RID: 3947
	public float blurSpread = 0.7f;

	// Token: 0x04000F6C RID: 3948
	public Color glowTint = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000F6D RID: 3949
	public Shader compositeShader;

	// Token: 0x04000F6E RID: 3950
	private Material m_CompositeMaterial;

	// Token: 0x04000F6F RID: 3951
	public Shader blurShader;

	// Token: 0x04000F70 RID: 3952
	private Material m_BlurMaterial;

	// Token: 0x04000F71 RID: 3953
	public Shader downsampleShader;

	// Token: 0x04000F72 RID: 3954
	private Material m_DownsampleMaterial;
}
