using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002BA RID: 698
	public class PhysicsSimulation
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x00060244 File Offset: 0x0005E444
		public PhysicsSimulation(VehiclePhysicsControlData data)
		{
			this.mVehiclePhysicsControlData = data;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00060260 File Offset: 0x0005E460
		public EngineSimulationUpdateParams Update(PhysicsUpdateParams param, float deltaTime)
		{
			this.mUpdateParams = param;
			this.mElapsedTime += deltaTime;
			this.ApplyForces(deltaTime);
			return this.mPhysicsParams;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00060290 File Offset: 0x0005E490
		private float GetDownShiftRPM(float velocity, int gear)
		{
			float num = 0f;
			if (this.mPhysicsParams.Gear > 1)
			{
				num = velocity * this.mVehiclePhysicsControlData.GearRatios[gear - 2] / 50f;
			}
			return num;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x000602D0 File Offset: 0x0005E4D0
		private void ApplyForces(float deltaTime)
		{
			float num = this.mUpdateParams.Throttle * (1f - this.mUpdateParams.Brake);
			float brake = this.mUpdateParams.Brake;
			this.mPhysicsParams.Throttle = num;
			float num2 = this.mVehiclePhysicsControlData.EngineTorque * num * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1];
			float num3 = brake * this.mVehiclePhysicsControlData.BrakingHorsePower;
			float num4 = 0.015f * this.mPhysicsParams.Velocity * this.mPhysicsParams.Velocity;
			float num5 = 1f * this.mVehiclePhysicsControlData.Weight;
			float num6 = num2 - num3 - num4 - num5;
			float num7 = this.mPhysicsParams.Velocity + num6 / this.mVehiclePhysicsControlData.Weight * deltaTime;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			float num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			if (num8 > 0.97f && this.mPhysicsParams.Gear != 5)
			{
				this.mPhysicsParams.Gear = this.mPhysicsParams.Gear + 1;
				num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			}
			if (this.mPhysicsParams.Gear >= 2 && 0.94f > this.GetDownShiftRPM(num7, this.mPhysicsParams.Gear))
			{
				this.mPhysicsParams.Gear = this.mPhysicsParams.Gear - 1;
				num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			}
			if (num8 <= 1f || this.mPhysicsParams.Gear != 5)
			{
				this.mPhysicsParams.Velocity = num7;
				this.mPhysicsParams.Rpm = num8;
			}
		}

		// Token: 0x04000DB6 RID: 3510
		private const float KEngineGearRatio = 50f;

		// Token: 0x04000DB7 RID: 3511
		private const float kWindResistancePerVelocity = 0.015f;

		// Token: 0x04000DB8 RID: 3512
		private const float kFrictionResistance = 1f;

		// Token: 0x04000DB9 RID: 3513
		private const float KUpShiftingRPM = 0.97f;

		// Token: 0x04000DBA RID: 3514
		private const float KDownShiftRPM = 0.94f;

		// Token: 0x04000DBB RID: 3515
		private const float KThrottleInterpolationTime = 0.05f;

		// Token: 0x04000DBC RID: 3516
		private PhysicsUpdateParams mUpdateParams;

		// Token: 0x04000DBD RID: 3517
		private EngineSimulationUpdateParams mPhysicsParams = EngineSimulationUpdateParams.Default;

		// Token: 0x04000DBE RID: 3518
		private VehiclePhysicsControlData mVehiclePhysicsControlData;

		// Token: 0x04000DBF RID: 3519
		private float mElapsedTime;
	}
}
