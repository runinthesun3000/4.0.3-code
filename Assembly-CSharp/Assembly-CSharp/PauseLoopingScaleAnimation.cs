using System;
using UnityEngine;

// Token: 0x02000193 RID: 403
public class PauseLoopingScaleAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008AC RID: 2220 RVA: 0x00034D40 File Offset: 0x00032F40
	private void Start()
	{
		this.Register();
		this._loopingScaleAnimation = base.GetComponent<LoopingScaleAnimation>();
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x00034D54 File Offset: 0x00032F54
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x00034D5C File Offset: 0x00032F5C
	public void Pause()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(true);
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x00034D7C File Offset: 0x00032F7C
	public void Resume()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(false);
		}
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x00034D9C File Offset: 0x00032F9C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x00034DA4 File Offset: 0x00032FA4
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000861 RID: 2145
	private LoopingScaleAnimation _loopingScaleAnimation;
}
