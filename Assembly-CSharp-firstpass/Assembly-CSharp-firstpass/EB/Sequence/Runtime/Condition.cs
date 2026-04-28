using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010E RID: 270
	public abstract class Condition : Operation
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x000261D0 File Offset: 0x000243D0
		public override void OnInputChanged()
		{
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000261E4 File Offset: 0x000243E4
		public override void Init()
		{
			base.Init();
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00026200 File Offset: 0x00024400
		[Entry]
		public void Check()
		{
			this.Activate();
		}

		// Token: 0x040004D5 RID: 1237
		[Property]
		public bool AutoCheck = true;
	}
}
