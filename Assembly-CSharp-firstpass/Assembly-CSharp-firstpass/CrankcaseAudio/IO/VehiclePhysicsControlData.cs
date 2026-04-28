using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x02000299 RID: 665
	public class VehiclePhysicsControlData : ISerializable
	{
		// Token: 0x0600137D RID: 4989 RVA: 0x0005C394 File Offset: 0x0005A594
		public uint GetSize()
		{
			return 36U;
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0005C398 File Offset: 0x0005A598
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.Weight = reader.ReadSingle();
			this.EngineTorque = reader.ReadSingle();
			this.BrakingHorsePower = reader.ReadSingle();
			for (int i = 0; i < 5; i++)
			{
				this.GearRatios[i] = reader.ReadSingle();
			}
		}

		// Token: 0x04000CE0 RID: 3296
		private const int MaxNumberOfGear = 5;

		// Token: 0x04000CE1 RID: 3297
		public ushort EndianStatus;

		// Token: 0x04000CE2 RID: 3298
		public float Weight;

		// Token: 0x04000CE3 RID: 3299
		public float EngineTorque;

		// Token: 0x04000CE4 RID: 3300
		public float BrakingHorsePower;

		// Token: 0x04000CE5 RID: 3301
		public float[] GearRatios = new float[5];
	}
}
