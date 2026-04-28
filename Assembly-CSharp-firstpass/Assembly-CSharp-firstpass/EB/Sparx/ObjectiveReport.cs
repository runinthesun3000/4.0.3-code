using System;

namespace EB.Sparx
{
	// Token: 0x02000172 RID: 370
	public class ObjectiveReport
	{
		// Token: 0x06000AD3 RID: 2771 RVA: 0x00031338 File Offset: 0x0002F538
		public ObjectiveReport(string category, string id, int increment)
		{
			this.Category = category;
			this.Id = id;
			this.Increment = increment;
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x00031360 File Offset: 0x0002F560
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Category) && !string.IsNullOrEmpty(this.Id) && this.Increment > 0;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0003139C File Offset: 0x0002F59C
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x000313A4 File Offset: 0x0002F5A4
		public string Category { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000313B0 File Offset: 0x0002F5B0
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x000313B8 File Offset: 0x0002F5B8
		public string Id { get; private set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x000313C4 File Offset: 0x0002F5C4
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x000313CC File Offset: 0x0002F5CC
		public int Increment { get; private set; }

		// Token: 0x06000ADB RID: 2779 RVA: 0x000313D8 File Offset: 0x0002F5D8
		public void IncrementCount()
		{
			this.Increment++;
		}
	}
}
