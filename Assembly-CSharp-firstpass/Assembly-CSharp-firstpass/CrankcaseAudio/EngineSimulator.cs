using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002B0 RID: 688
	public class EngineSimulator
	{
		// Token: 0x060013DF RID: 5087 RVA: 0x0005F680 File Offset: 0x0005D880
		public EngineSimulator(AccelDecelModelFileHeader file)
		{
			this.File = file;
			this.mEngineSimulationControlData = file.mEngineSimulationControlData;
			this.mNextUpdateParams = default(EngineSimulationUpdateParams);
			this.mUpdateParams = default(EngineSimulationUpdateParams);
			this.mPreviousUpdateParams = default(EngineSimulationUpdateParams);
			this.Reset();
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0005F6E4 File Offset: 0x0005D8E4
		public void ChangeState(IState state)
		{
			this.pCurrentState = state;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0005F6F0 File Offset: 0x0005D8F0
		private void Reset()
		{
			this.mStates = new States(this);
			this.PopShouldBePlaying = false;
			this.mElapsedTime = 0f;
			this.ChangeState(this.mStates.mDrivingState);
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0005F724 File Offset: 0x0005D924
		public AccelDecelModelUpdateParams Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			this.mNextUpdateParams = updateParams;
			this.mElapsedTime += deltaTime;
			this.mPreviousUpdateParams = this.mUpdateParams;
			this.mUpdateParams = this.mNextUpdateParams;
			this.mSimulationOutputData.VisualRPM = this.mSimulationOutputData.Rpm;
			if (this.pCurrentState != null)
			{
				this.pCurrentState.Update(this.mUpdateParams, deltaTime);
			}
			AccelDecelModelUpdateParams @default = AccelDecelModelUpdateParams.Default;
			@default.Volume *= this.mSimulationOutputData.VolumeScale;
			@default.Volume *= this.mUpdateParams.Volume;
			@default.Load = this.mSimulationOutputData.Load;
			@default.DisableSmoothness = this.mSimulationOutputData.DisableSmoothness;
			float minFrequency = this.File.AccelRamp.MinFrequency;
			float maxFrequency = this.File.AccelRamp.MaxFrequency;
			@default.Frequency = (maxFrequency - minFrequency) * this.mSimulationOutputData.Rpm + minFrequency;
			return @default;
		}

		// Token: 0x04000D7D RID: 3453
		public EngineSimulationUpdateParams mNextUpdateParams;

		// Token: 0x04000D7E RID: 3454
		public EngineSimulationUpdateParams mUpdateParams;

		// Token: 0x04000D7F RID: 3455
		public EngineSimulationUpdateParams mPreviousUpdateParams;

		// Token: 0x04000D80 RID: 3456
		public SimulationOutputData mSimulationOutputData = SimulationOutputData.Default;

		// Token: 0x04000D81 RID: 3457
		public States mStates;

		// Token: 0x04000D82 RID: 3458
		public bool PopShouldBePlaying;

		// Token: 0x04000D83 RID: 3459
		public readonly EngineSimulationControlData mEngineSimulationControlData;

		// Token: 0x04000D84 RID: 3460
		public readonly AccelDecelModelFileHeader File;

		// Token: 0x04000D85 RID: 3461
		private float mElapsedTime;

		// Token: 0x04000D86 RID: 3462
		private IState pCurrentState;
	}
}
