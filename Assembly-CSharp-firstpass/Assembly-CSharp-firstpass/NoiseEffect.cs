using System;
using EB;
using UnityEngine;

// Token: 0x020002FA RID: 762
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Noise")]
[ExecuteInEditMode]
public class NoiseEffect : MonoBehaviour
{
	// Token: 0x060015CA RID: 5578 RVA: 0x0006C6E0 File Offset: 0x0006A8E0
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shaderRGB == null || this.shaderYUV == null)
		{
			global::EB.Debug.Log("Noise shaders are not set up! Disabling noise effect.", new object[0]);
			base.enabled = false;
		}
		else if (!this.shaderRGB.isSupported)
		{
			base.enabled = false;
		}
		else if (!this.shaderYUV.isSupported)
		{
			this.rgbFallback = true;
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x060015CB RID: 5579 RVA: 0x0006C770 File Offset: 0x0006A970
	protected Material material
	{
		get
		{
			if (this.m_MaterialRGB == null)
			{
				this.m_MaterialRGB = new Material(this.shaderRGB);
				this.m_MaterialRGB.hideFlags = HideFlags.HideAndDontSave;
			}
			if (this.m_MaterialYUV == null && !this.rgbFallback)
			{
				this.m_MaterialYUV = new Material(this.shaderYUV);
				this.m_MaterialYUV.hideFlags = HideFlags.HideAndDontSave;
			}
			return (this.rgbFallback || this.monochrome) ? this.m_MaterialRGB : this.m_MaterialYUV;
		}
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x0006C810 File Offset: 0x0006AA10
	protected void OnDisable()
	{
		if (this.m_MaterialRGB)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialRGB);
		}
		if (this.m_MaterialYUV)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialYUV);
		}
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x0006C854 File Offset: 0x0006AA54
	private void SanitizeParameters()
	{
		this.grainIntensityMin = Mathf.Clamp(this.grainIntensityMin, 0f, 5f);
		this.grainIntensityMax = Mathf.Clamp(this.grainIntensityMax, 0f, 5f);
		this.scratchIntensityMin = Mathf.Clamp(this.scratchIntensityMin, 0f, 5f);
		this.scratchIntensityMax = Mathf.Clamp(this.scratchIntensityMax, 0f, 5f);
		this.scratchFPS = Mathf.Clamp(this.scratchFPS, 1f, 30f);
		this.scratchJitter = Mathf.Clamp(this.scratchJitter, 0f, 1f);
		this.grainSize = Mathf.Clamp(this.grainSize, 0.1f, 50f);
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x0006C920 File Offset: 0x0006AB20
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.SanitizeParameters();
		if (this.scratchTimeLeft <= 0f)
		{
			this.scratchTimeLeft = global::UnityEngine.Random.value * 2f / this.scratchFPS;
			this.scratchX = global::UnityEngine.Random.value;
			this.scratchY = global::UnityEngine.Random.value;
		}
		this.scratchTimeLeft -= global::UnityEngine.Time.deltaTime;
		Material material = this.material;
		material.SetTexture("_GrainTex", this.grainTexture);
		material.SetTexture("_ScratchTex", this.scratchTexture);
		float num = 1f / this.grainSize;
		material.SetVector("_GrainOffsetScale", new Vector4(global::UnityEngine.Random.value, global::UnityEngine.Random.value, (float)Screen.width / (float)this.grainTexture.width * num, (float)Screen.height / (float)this.grainTexture.height * num));
		material.SetVector("_ScratchOffsetScale", new Vector4(this.scratchX + global::UnityEngine.Random.value * this.scratchJitter, this.scratchY + global::UnityEngine.Random.value * this.scratchJitter, (float)Screen.width / (float)this.scratchTexture.width, (float)Screen.height / (float)this.scratchTexture.height));
		material.SetVector("_Intensity", new Vector4(global::UnityEngine.Random.Range(this.grainIntensityMin, this.grainIntensityMax), global::UnityEngine.Random.Range(this.scratchIntensityMin, this.scratchIntensityMax), 0f, 0f));
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x04000F7A RID: 3962
	public bool monochrome = true;

	// Token: 0x04000F7B RID: 3963
	private bool rgbFallback;

	// Token: 0x04000F7C RID: 3964
	public float grainIntensityMin = 0.1f;

	// Token: 0x04000F7D RID: 3965
	public float grainIntensityMax = 0.2f;

	// Token: 0x04000F7E RID: 3966
	public float grainSize = 2f;

	// Token: 0x04000F7F RID: 3967
	public float scratchIntensityMin = 0.05f;

	// Token: 0x04000F80 RID: 3968
	public float scratchIntensityMax = 0.25f;

	// Token: 0x04000F81 RID: 3969
	public float scratchFPS = 10f;

	// Token: 0x04000F82 RID: 3970
	public float scratchJitter = 0.01f;

	// Token: 0x04000F83 RID: 3971
	public Texture grainTexture;

	// Token: 0x04000F84 RID: 3972
	public Texture scratchTexture;

	// Token: 0x04000F85 RID: 3973
	public Shader shaderRGB;

	// Token: 0x04000F86 RID: 3974
	public Shader shaderYUV;

	// Token: 0x04000F87 RID: 3975
	private Material m_MaterialRGB;

	// Token: 0x04000F88 RID: 3976
	private Material m_MaterialYUV;

	// Token: 0x04000F89 RID: 3977
	private float scratchTimeLeft;

	// Token: 0x04000F8A RID: 3978
	private float scratchX;

	// Token: 0x04000F8B RID: 3979
	private float scratchY;
}
