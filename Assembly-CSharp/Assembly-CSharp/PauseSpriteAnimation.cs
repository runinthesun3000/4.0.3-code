using System;
using UnityEngine;

// Token: 0x02000197 RID: 407
public class PauseSpriteAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008C4 RID: 2244 RVA: 0x00034F90 File Offset: 0x00033190
	private void Start()
	{
		this.Register();
		this._spriteAnimation = base.GetComponent<SpriteAnimation>();
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x00034FA4 File Offset: 0x000331A4
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x00034FAC File Offset: 0x000331AC
	public void Pause()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(true);
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x00034FCC File Offset: 0x000331CC
	public void Resume()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(false);
		}
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x00034FEC File Offset: 0x000331EC
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x00034FF4 File Offset: 0x000331F4
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000864 RID: 2148
	private SpriteAnimation _spriteAnimation;
}
