using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000295 RID: 661
	public interface ISerializable
	{
		// Token: 0x06001371 RID: 4977
		uint GetSize();

		// Token: 0x06001372 RID: 4978
		void Deserialize(BinaryReader reader);
	}
}
