using System;

namespace CrankcaseAudio
{
	// Token: 0x020002A9 RID: 681
	public interface IState
	{
		// Token: 0x060013D4 RID: 5076
		void Update(EngineSimulationUpdateParams updateParams, float dT);
	}
}
