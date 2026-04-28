using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000012 RID: 18
	public interface OnStateLoadedListener
	{
		// Token: 0x0600007F RID: 127
		void OnStateLoaded(bool success, int slot, byte[] data);

		// Token: 0x06000080 RID: 128
		byte[] OnStateConflict(int slot, byte[] localData, byte[] serverData);

		// Token: 0x06000081 RID: 129
		void OnStateSaved(bool success, int slot);
	}
}
