using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000144 RID: 324
public class SparxAppiraterManager : MonoBehaviour
{
	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x0002BA8C File Offset: 0x00029C8C
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x0002BA94 File Offset: 0x00029C94
	public AppiraterListener Listener { get; set; }

	// Token: 0x0600092B RID: 2347 RVA: 0x0002BAA0 File Offset: 0x00029CA0
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0002BAB0 File Offset: 0x00029CB0
	private void OnDisplay(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDisplay();
		}
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0002BAC8 File Offset: 0x00029CC8
	private void OnDeclined(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDeclined();
		}
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0002BAE0 File Offset: 0x00029CE0
	private void OnRated(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRated();
		}
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0002BAF8 File Offset: 0x00029CF8
	private void OnRemind(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRemind();
		}
	}
}
