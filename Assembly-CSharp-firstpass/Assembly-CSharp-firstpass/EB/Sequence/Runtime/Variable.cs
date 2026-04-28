using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000108 RID: 264
	public class Variable : Node
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00025F28 File Offset: 0x00024128
		public bool IsNull
		{
			get
			{
				return base.Id == 0;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00025F34 File Offset: 0x00024134
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00025F38 File Offset: 0x00024138
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00025F3C File Offset: 0x0002413C
		public T GetValue<T>()
		{
			object value = this.Value;
			if (value != null && value is T)
			{
				return (T)((object)value);
			}
			return default(T);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00025F74 File Offset: 0x00024174
		public override void GlobalValueChanged()
		{
			this.ValueChanged();
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00025F7C File Offset: 0x0002417C
		public void ValueChanged()
		{
			base.Parent.VariableChanged(this);
		}

		// Token: 0x040004CC RID: 1228
		public const string ValueLinkName = "Value";

		// Token: 0x040004CD RID: 1229
		public static Variable Null = new Variable();
	}
}
