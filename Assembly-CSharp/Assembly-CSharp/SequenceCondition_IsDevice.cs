using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000133 RID: 307
[MenuItem(Path = "Conditions/Is Device")]
public class SequenceCondition_IsDevice : Condition
{
	// Token: 0x060006EC RID: 1772 RVA: 0x00029B98 File Offset: 0x00027D98
	public override bool Update()
	{
		switch (this._device)
		{
		case 0:
			this.IsDevice.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
			return true;
		case 1:
			if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				this.IsDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			else
			{
				this.IsNotDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			return true;
		case 2:
			this.IsDevice.Invoke();
			return !this.OnlyCheckOnce;
		case 4:
			if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SonyDeviceKeyName.ToUpper()))
			{
				this.IsDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			else
			{
				this.IsNotDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			return true;
		}
		this.IsNotDevice.Invoke();
		if (this.OnlyCheckOnce)
		{
			return false;
		}
		return true;
	}

	// Token: 0x0400069B RID: 1691
	[Property(MapTo = typeof(CarDB.VISUAL_UPGRADE_DEVICE_TYPE))]
	public int _device;

	// Token: 0x0400069C RID: 1692
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x0400069D RID: 1693
	[Trigger]
	public Trigger IsDevice = new Trigger();

	// Token: 0x0400069E RID: 1694
	[Trigger]
	public Trigger IsNotDevice = new Trigger();
}
