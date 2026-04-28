using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000170 RID: 368
	public abstract class Manager : IDisposable
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00031234 File Offset: 0x0002F434
		protected Hub Hub
		{
			get
			{
				return Hub.Instance;
			}
		}

		// Token: 0x06000ABE RID: 2750
		public abstract void Initialize(Config config);

		// Token: 0x06000ABF RID: 2751 RVA: 0x0003123C File Offset: 0x0002F43C
		protected Coroutine StartCoroutine(IEnumerator fn)
		{
			return this.Hub.StartCoroutine(fn);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0003124C File Offset: 0x0002F44C
		public virtual void OnLoggedIn()
		{
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00031250 File Offset: 0x0002F450
		public virtual void OnEnteredBackground()
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00031254 File Offset: 0x0002F454
		public virtual void OnEnteredForeground()
		{
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00031258 File Offset: 0x0002F458
		public virtual void Async(string message, object payload)
		{
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0003125C File Offset: 0x0002F45C
		public virtual void Dispose()
		{
		}
	}
}
