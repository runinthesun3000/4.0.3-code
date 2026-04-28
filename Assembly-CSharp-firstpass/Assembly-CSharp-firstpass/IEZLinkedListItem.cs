using System;

// Token: 0x02000008 RID: 8
public interface IEZLinkedListItem<T>
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600002A RID: 42
	// (set) Token: 0x0600002B RID: 43
	T prev { get; set; }

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x0600002C RID: 44
	// (set) Token: 0x0600002D RID: 45
	T next { get; set; }
}
