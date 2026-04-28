using System;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x0200002F RID: 47
	internal class NoopProxy : AndroidJavaProxy
	{
		// Token: 0x060001AF RID: 431 RVA: 0x000081FC File Offset: 0x000063FC
		internal NoopProxy(string javaInterfaceClass)
			: base(javaInterfaceClass)
		{
			this.mInterfaceClass = javaInterfaceClass;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000820C File Offset: 0x0000640C
		public override AndroidJavaObject Invoke(string methodName, object[] args)
		{
			Logger.d("NoopProxy for " + this.mInterfaceClass + " got call to " + methodName);
			return null;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000822C File Offset: 0x0000642C
		public override AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs)
		{
			Logger.d("NoopProxy for " + this.mInterfaceClass + " got call to " + methodName);
			return null;
		}

		// Token: 0x040000DA RID: 218
		private string mInterfaceClass;
	}
}
