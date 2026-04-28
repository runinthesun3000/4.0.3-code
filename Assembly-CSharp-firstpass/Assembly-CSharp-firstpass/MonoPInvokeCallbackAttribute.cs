using System;

// Token: 0x02000097 RID: 151
public class MonoPInvokeCallbackAttribute : Attribute
{
	// Token: 0x06000511 RID: 1297 RVA: 0x00018D5C File Offset: 0x00016F5C
	public MonoPInvokeCallbackAttribute(Type t)
	{
		this.type = t;
	}

	// Token: 0x040002CE RID: 718
	protected Type type;
}
