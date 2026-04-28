using System;
using UnityEngine;

// Token: 0x02000199 RID: 409
public class PauseUVScroll : MonoBehaviour, IPausable
{
	// Token: 0x060008D2 RID: 2258 RVA: 0x00035078 File Offset: 0x00033278
	private void Start()
	{
		this.Register();
		this._uvScroll = base.GetComponent<UVScroll>();
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0003508C File Offset: 0x0003328C
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x00035094 File Offset: 0x00033294
	public void Pause()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(true);
		}
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x000350B4 File Offset: 0x000332B4
	public void Resume()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(false);
		}
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x000350D4 File Offset: 0x000332D4
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x000350DC File Offset: 0x000332DC
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000866 RID: 2150
	private UVScroll _uvScroll;
}
