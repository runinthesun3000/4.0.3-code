using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000109 RID: 265
	public abstract class Operation : Node
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00025F94 File Offset: 0x00024194
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00025F9C File Offset: 0x0002419C
		public bool IsActive { get; set; }

		// Token: 0x060007AB RID: 1963 RVA: 0x00025FA8 File Offset: 0x000241A8
		public virtual bool Activate()
		{
			if (!this.IsActive)
			{
				this.IsActive = true;
				base.Parent.AddToUpdate(this);
				return true;
			}
			return false;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00025FD8 File Offset: 0x000241D8
		public virtual bool Update()
		{
			return false;
		}
	}
}
