using System;

namespace EB
{
	// Token: 0x02000096 RID: 150
	public interface ISerializable
	{
		// Token: 0x0600050F RID: 1295
		object Serialize();

		// Token: 0x06000510 RID: 1296
		void Deserialize(object src);
	}
}
