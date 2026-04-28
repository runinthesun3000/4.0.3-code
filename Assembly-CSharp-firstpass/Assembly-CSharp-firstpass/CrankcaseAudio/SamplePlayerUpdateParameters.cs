using System;

namespace CrankcaseAudio
{
	// Token: 0x020002BB RID: 699
	public struct SamplePlayerUpdateParameters
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x000604DC File Offset: 0x0005E6DC
		public static SamplePlayerUpdateParameters Default
		{
			get
			{
				return new SamplePlayerUpdateParameters
				{
					Volume = 1f,
					DuckScale = 1f,
					Pitch = 1f
				};
			}
		}

		// Token: 0x04000DC0 RID: 3520
		public float Volume;

		// Token: 0x04000DC1 RID: 3521
		public float DuckScale;

		// Token: 0x04000DC2 RID: 3522
		public float Pitch;
	}
}
