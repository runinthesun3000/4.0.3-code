using System;

namespace EB.Sparx
{
	// Token: 0x0200013A RID: 314
	public interface AppiraterListener
	{
		// Token: 0x060008EB RID: 2283
		void OnDisplay();

		// Token: 0x060008EC RID: 2284
		void OnRated();

		// Token: 0x060008ED RID: 2285
		void OnDeclined();

		// Token: 0x060008EE RID: 2286
		void OnRemind();
	}
}
