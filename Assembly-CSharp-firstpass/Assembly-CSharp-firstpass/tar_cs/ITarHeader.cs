using System;

namespace tar_cs
{
	// Token: 0x020002CB RID: 715
	public interface ITarHeader
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06001435 RID: 5173
		// (set) Token: 0x06001436 RID: 5174
		string FileName { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001437 RID: 5175
		// (set) Token: 0x06001438 RID: 5176
		int Mode { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001439 RID: 5177
		// (set) Token: 0x0600143A RID: 5178
		int UserId { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600143B RID: 5179
		// (set) Token: 0x0600143C RID: 5180
		string UserName { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600143D RID: 5181
		// (set) Token: 0x0600143E RID: 5182
		int GroupId { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600143F RID: 5183
		// (set) Token: 0x06001440 RID: 5184
		string GroupName { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001441 RID: 5185
		// (set) Token: 0x06001442 RID: 5186
		long SizeInBytes { get; set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001443 RID: 5187
		// (set) Token: 0x06001444 RID: 5188
		DateTime LastModification { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001445 RID: 5189
		int HeaderSize { get; }
	}
}
