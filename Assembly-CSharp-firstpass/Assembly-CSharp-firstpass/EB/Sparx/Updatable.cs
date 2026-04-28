using System;

namespace EB.Sparx
{
	// Token: 0x0200018C RID: 396
	public interface Updatable
	{
		// Token: 0x06000BB2 RID: 2994
		void Update();

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000BB3 RID: 2995
		bool UpdateOffline { get; }
	}
}
