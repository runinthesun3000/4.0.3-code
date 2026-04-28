using System;

namespace CrankcaseAudio
{
	// Token: 0x020002AD RID: 685
	public class FirstGearClutch : IState
	{
		// Token: 0x060013DB RID: 5083 RVA: 0x0005F3EC File Offset: 0x0005D5EC
		public FirstGearClutch(EngineSimulator sim)
		{
			this.mpSim = sim;
			this.meClutchState = FirstGearClutch.ClutchState.Rev;
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0005F424 File Offset: 0x0005D624
		public void Init()
		{
			this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, this.mpSim.mEngineSimulationControlData.ClutchRPMSpike, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, Curve.eCurveType.CURVE_TYPE_S_CURVE);
			this.mClutchLoad.Init(this.mpSim.mSimulationOutputData.Load, 1f, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, Curve.eCurveType.CURVE_TYPE_LINEAR);
			this.meClutchState = FirstGearClutch.ClutchState.Rev;
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0005F4A8 File Offset: 0x0005D6A8
		public void Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			FirstGearClutch.ClutchState clutchState = this.meClutchState;
			if (clutchState != FirstGearClutch.ClutchState.Rev)
			{
				if (clutchState == FirstGearClutch.ClutchState.Merge)
				{
					this.mpSim.mSimulationOutputData.Load = updateParams.Throttle;
					this.mpSim.mSimulationOutputData.Rpm = this.mClutchRPM.Update(deltaTime, updateParams.Rpm);
					if (this.mClutchRPM.IsFinished())
					{
						this.mpSim.ChangeState(this.mpSim.mStates.mDrivingState);
					}
				}
			}
			else
			{
				this.mpSim.mSimulationOutputData.Rpm = this.mClutchRPM.Update(deltaTime);
				this.mpSim.mSimulationOutputData.Load = this.mClutchLoad.Update(deltaTime);
				if (updateParams.Throttle < 0.2f)
				{
					this.meClutchState = FirstGearClutch.ClutchState.Merge;
					float num = (this.mpSim.mEngineSimulationControlData.ClutchRPMSpike - updateParams.Rpm) / this.mpSim.mEngineSimulationControlData.ClutchRPMSpike;
					float num2 = Utils.Lerp(0f, this.mpSim.mEngineSimulationControlData.ClutchRPMSpikeDuration, num);
					this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, updateParams.Rpm, num2, Curve.eCurveType.CURVE_TYPE_S_CURVE);
				}
				else if (this.mClutchRPM.IsFinished())
				{
					this.meClutchState = FirstGearClutch.ClutchState.Merge;
					this.mClutchRPM.Init(this.mpSim.mSimulationOutputData.Rpm, updateParams.Rpm, this.mpSim.mEngineSimulationControlData.ClutchRPMMergeTime, Curve.eCurveType.CURVE_TYPE_S_CURVE);
				}
			}
		}

		// Token: 0x04000D73 RID: 3443
		private EngineSimulator mpSim;

		// Token: 0x04000D74 RID: 3444
		private FirstGearClutch.ClutchState meClutchState;

		// Token: 0x04000D75 RID: 3445
		private Interpolation mClutchRPM = new Interpolation();

		// Token: 0x04000D76 RID: 3446
		private Interpolation mClutchLoad = new Interpolation();

		// Token: 0x020002AE RID: 686
		private enum ClutchState
		{
			// Token: 0x04000D78 RID: 3448
			Rev,
			// Token: 0x04000D79 RID: 3449
			Merge
		}
	}
}
