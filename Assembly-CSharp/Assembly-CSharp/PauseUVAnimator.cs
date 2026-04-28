using System;
using UnityEngine;

// Token: 0x02000198 RID: 408
public class PauseUVAnimator : MonoBehaviour, IPausable
{
	// Token: 0x060008CB RID: 2251 RVA: 0x00035004 File Offset: 0x00033204
	private void Start()
	{
		this.Register();
		this._uvAnimator = base.GetComponent<UVAnimator>();
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00035018 File Offset: 0x00033218
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00035020 File Offset: 0x00033220
	public void Pause()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(true);
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00035040 File Offset: 0x00033240
	public void Resume()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(false);
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00035060 File Offset: 0x00033260
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x00035068 File Offset: 0x00033268
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000865 RID: 2149
	private UVAnimator _uvAnimator;
}
