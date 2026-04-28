using System;

namespace CrankcaseAudio
{
	// Token: 0x020002AA RID: 682
	public class DrivingState : IState
	{
		// Token: 0x060013D5 RID: 5077 RVA: 0x0005EAE4 File Offset: 0x0005CCE4
		public DrivingState(EngineSimulator sim)
		{
			this.mpSim = sim;
			this.mbIdling = true;
			this.mThrottleOffElapsed = 1f;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0005EB08 File Offset: 0x0005CD08
		public void Update(EngineSimulationUpdateParams updateParams, float deltaTime)
		{
			bool flag = false;
			if (!this.GetShiftState(ref flag))
			{
				Clamp.Restrict(ref this.mpSim.mSimulationOutputData.Load, updateParams.Throttle, 0.25f, -0.25f);
				this.mpSim.mSimulationOutputData.VolumeScale = 1f;
				this.mpSim.mSimulationOutputData.Rpm = updateParams.Rpm;
				this.mpSim.PopShouldBePlaying = false;
				if (updateParams.Throttle < 0.3f)
				{
					this.mThrottleOffElapsed += deltaTime;
					if (this.mThrottleOffElapsed < this.mpSim.mEngineSimulationControlData.PopDuration)
					{
						this.mpSim.PopShouldBePlaying = true;
					}
				}
				else
				{
					this.mThrottleOffElapsed = 0f;
				}
				if (this.mpSim.mUpdateParams.Rpm < 0.05f && this.mThrottleOffElapsed >= 1f)
				{
					this.mIdleElapsed += deltaTime;
					this.mbIdling = true;
				}
				else
				{
					if (this.mbIdling && updateParams.Throttle > 0.3f)
					{
						this.mpSim.mStates.mGearClutchState.Init();
						this.mpSim.ChangeState(this.mpSim.mStates.mGearClutchState);
					}
					this.mbIdling = false;
					this.mIdleElapsed = 0f;
				}
				return;
			}
			this.mpSim.mStates.mShiftingState.Init(flag);
			this.mpSim.ChangeState(this.mpSim.mStates.mShiftingState);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x0005ECAC File Offset: 0x0005CEAC
		private bool GetShiftState(ref bool upShift)
		{
			if (this.mpSim.mUpdateParams.Gear > this.mpSim.mPreviousUpdateParams.Gear)
			{
				upShift = true;
				return true;
			}
			if (this.mpSim.mUpdateParams.Gear < this.mpSim.mPreviousUpdateParams.Gear)
			{
				upShift = false;
				return true;
			}
			return false;
		}

		// Token: 0x04000D5F RID: 3423
		private const float MAX_THROTTLE_PER_FRAME = 0.25f;

		// Token: 0x04000D60 RID: 3424
		private EngineSimulator mpSim;

		// Token: 0x04000D61 RID: 3425
		private float mThrottleOffElapsed;

		// Token: 0x04000D62 RID: 3426
		private float mIdleElapsed;

		// Token: 0x04000D63 RID: 3427
		private bool mbIdling;
	}
}
