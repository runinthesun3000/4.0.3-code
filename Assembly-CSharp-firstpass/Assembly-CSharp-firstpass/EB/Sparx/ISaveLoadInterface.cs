using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200017F RID: 383
	public interface ISaveLoadInterface
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000B59 RID: 2905
		string Key { get; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000B5A RID: 2906
		bool PostLoadSaveRequired { get; }

		// Token: 0x06000B5B RID: 2907
		IEnumerator Save(Id userId, Hashtable data);

		// Token: 0x06000B5C RID: 2908
		IEnumerator Load(Id userId, Hashtable data);

		// Token: 0x06000B5D RID: 2909
		IEnumerator PostLoad(Id userId);
	}
}
