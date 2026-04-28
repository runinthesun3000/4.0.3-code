using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001A0 RID: 416
	public class Player
	{
		// Token: 0x06000C75 RID: 3189 RVA: 0x00036590 File Offset: 0x00034790
		public Player(Id uid, uint connId)
		{
			this.UserId = uid;
			this.PlayerId = connId;
			this.Attributes = new Hashtable();
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x000365BC File Offset: 0x000347BC
		public Player(object obj)
		{
			this.Attributes = new Hashtable();
			this.UserId = new Id(Dot.Find("uid", obj));
			this.PlayerId = Dot.UInteger("id", obj, this.PlayerId);
			this.Update(obj);
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x00036610 File Offset: 0x00034810
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00036618 File Offset: 0x00034818
		public Id UserId { get; private set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x00036624 File Offset: 0x00034824
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0003662C File Offset: 0x0003482C
		public uint PlayerId { get; private set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00036638 File Offset: 0x00034838
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00036640 File Offset: 0x00034840
		public Hashtable Attributes { get; private set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0003664C File Offset: 0x0003484C
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00036654 File Offset: 0x00034854
		public int Index { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00036660 File Offset: 0x00034860
		public bool IsHost
		{
			get
			{
				return this.Index == 0;
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0003666C File Offset: 0x0003486C
		public void Update(object obj)
		{
			this.Attributes = Dot.Object("attributes", obj, this.Attributes);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00036688 File Offset: 0x00034888
		public override string ToString()
		{
			return Debug.Format("[Player: Id={0}, ConnId={1}, Index={2}, Attributes={3}]", new object[] { this.UserId, this.PlayerId, this.Index, this.Attributes });
		}
	}
}
