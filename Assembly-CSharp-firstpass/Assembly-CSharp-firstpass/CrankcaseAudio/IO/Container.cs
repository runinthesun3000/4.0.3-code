using System;
using System.IO;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000296 RID: 662
	public class Container
	{
		// Token: 0x06001374 RID: 4980 RVA: 0x0005C238 File Offset: 0x0005A438
		public void DeserializeChild(BinaryReader reader, uint offset, ISerializable child)
		{
			long position = reader.BaseStream.Position;
			reader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			child.Deserialize(reader);
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0005C278 File Offset: 0x0005A478
		public byte[] GetData(BinaryReader reader, uint offset, int size)
		{
			long position = reader.BaseStream.Position;
			reader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			byte[] array = reader.ReadBytes(size);
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return array;
		}
	}
}
