using System;
using UnityEngine;

// Token: 0x020002F7 RID: 759
[RequireComponent(typeof(Camera))]
[AddComponentMenu("")]
public class ImageEffectBase : MonoBehaviour
{
	// Token: 0x060015BE RID: 5566 RVA: 0x0006C38C File Offset: 0x0006A58C
	protected virtual void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (!this.shader || !this.shader.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x060015BF RID: 5567 RVA: 0x0006C3D4 File Offset: 0x0006A5D4
	protected Material material
	{
		get
		{
			if (this.m_Material == null)
			{
				this.m_Material = new Material(this.shader);
				this.m_Material.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_Material;
		}
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x0006C40C File Offset: 0x0006A60C
	protected virtual void OnDisable()
	{
		if (this.m_Material)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_Material);
		}
	}

	// Token: 0x04000F75 RID: 3957
	public Shader shader;

	// Token: 0x04000F76 RID: 3958
	private Material m_Material;
}
