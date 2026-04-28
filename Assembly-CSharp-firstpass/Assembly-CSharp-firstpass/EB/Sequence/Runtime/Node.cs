using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000106 RID: 262
	public class Node : IDisposable
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00025E70 File Offset: 0x00024070
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00025E78 File Offset: 0x00024078
		public Component Parent { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00025E84 File Offset: 0x00024084
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00025E8C File Offset: 0x0002408C
		public int Id { get; set; }

		// Token: 0x06000796 RID: 1942 RVA: 0x00025E98 File Offset: 0x00024098
		public virtual void Init()
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00025E9C File Offset: 0x0002409C
		public virtual void Dispose()
		{
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00025EA0 File Offset: 0x000240A0
		public virtual void OnInputChanged()
		{
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00025EA4 File Offset: 0x000240A4
		public virtual void GlobalValueChanged()
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00025EA8 File Offset: 0x000240A8
		public virtual void Serialize(BitStream bs)
		{
		}

		// Token: 0x040004C8 RID: 1224
		public static string kAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
	}
}
