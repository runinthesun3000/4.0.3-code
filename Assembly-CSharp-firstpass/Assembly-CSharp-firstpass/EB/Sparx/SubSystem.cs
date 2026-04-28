using System;

namespace EB.Sparx
{
	// Token: 0x02000188 RID: 392
	public abstract class SubSystem : Manager
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00033150 File Offset: 0x00031350
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00033158 File Offset: 0x00031358
		public SubSystemState State { get; set; }

		// Token: 0x06000B90 RID: 2960
		public abstract void Connect();

		// Token: 0x06000B91 RID: 2961
		public abstract void Disconnect(bool isLogout);

		// Token: 0x06000B92 RID: 2962 RVA: 0x00033164 File Offset: 0x00031364
		protected void FatalError(string error)
		{
			Debug.LogError("SubSystem Error: {0}", new object[] { error });
			this.State = SubSystemState.Error;
			base.Hub.FatalError(error);
		}
	}
}
