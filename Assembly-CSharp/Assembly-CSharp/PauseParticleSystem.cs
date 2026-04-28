using System;
using UnityEngine;

// Token: 0x02000196 RID: 406
public class PauseParticleSystem : MonoBehaviour, IPausable
{
	// Token: 0x060008BD RID: 2237 RVA: 0x00034EE0 File Offset: 0x000330E0
	private void Start()
	{
		this.Register();
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x00034EE8 File Offset: 0x000330E8
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x00034EF0 File Offset: 0x000330F0
	public void Pause()
	{
		if (base.particleSystem != null)
		{
			if (base.particleSystem.isPlaying)
			{
				this.isPlaying = true;
				base.particleSystem.Pause(true);
			}
			else
			{
				this.isPlaying = false;
			}
		}
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x00034F40 File Offset: 0x00033140
	public void Resume()
	{
		if (base.particleSystem != null && this.isPlaying)
		{
			base.particleSystem.Play(true);
		}
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x00034F78 File Offset: 0x00033178
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00034F80 File Offset: 0x00033180
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000863 RID: 2147
	private bool isPlaying;
}
