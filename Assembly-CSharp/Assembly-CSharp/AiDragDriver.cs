using System;
using EB;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class AiDragDriver : MonoBehaviour
{
	// Token: 0x0600020A RID: 522 RVA: 0x0000CA98 File Offset: 0x0000AC98
	private void Start()
	{
		this.Initialize();
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x0600020B RID: 523 RVA: 0x0000CAA0 File Offset: 0x0000ACA0
	// (set) Token: 0x0600020C RID: 524 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
	private void Update()
	{
		if (!RaceManager.Instance.RaceStarted)
		{
			return;
		}
		this.ShiftIfNeeded();
		this.ApplyNOS();
		this.ApplyDoubleNOS();
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x0600020E RID: 526 RVA: 0x0000CAE4 File Offset: 0x0000ACE4
	// (set) Token: 0x0600020F RID: 527 RVA: 0x0000CAEC File Offset: 0x0000ACEC
	public bool UseNOS
	{
		get
		{
			return this._useNOS;
		}
		set
		{
			this._useNOS = value;
		}
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
	public void Initialize()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._launchController = base.gameObject.GetComponent<LaunchController>();
		GameObject @object = Util.GetObject(base.gameObject, "Collider", true);
		if (@object == null)
		{
			global::EB.Debug.LogError(base.gameObject.name + " does not have Collider on it!", new object[0]);
		}
		@object.tag = "AI";
		this._gearToUseNOS = this.GetGearToUseNOS();
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000CB7C File Offset: 0x0000AD7C
	public void ShiftIfNeeded()
	{
		if (this._launchController != null && this._launchController.Skidding)
		{
			return;
		}
		if (this._carEngine.EBraking)
		{
			if (!this._carEngine.AutoShift)
			{
				this._carEngine.AutoShift = true;
			}
			return;
		}
		if (this._carEngine.AutoShift)
		{
			this._carEngine.AutoShift = false;
		}
		float num = this._carEngine.PerfectShiftRPM;
		if (num == 0f)
		{
			num = this._carEngine.RPMRedZone;
		}
		switch (this._difficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyNoviceShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.EASY:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyEasyShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyMediumShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
		{
			float num2 = 0f;
			if (Application.isPlaying)
			{
				num2 = Tuning.Instance.DifficultyHardShiftRPM;
			}
			if (this._carEngine.RPM >= num - num2)
			{
				this._carEngine.ShiftUp();
			}
			break;
		}
		}
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000CD00 File Offset: 0x0000AF00
	public void ApplyNOS()
	{
		if (!this._useNOS)
		{
			return;
		}
		if (this._carEngine.Gear == this._gearToUseNOS)
		{
			this._carEngine.ApplyNOS();
			this._useNOS = false;
		}
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000CD44 File Offset: 0x0000AF44
	public void ApplyDoubleNOS()
	{
		bool enableAiDoubleNOS = RaceManager.Instance.EnableAiDoubleNOS;
		if (this._useNOS || !this._useDoubleNOS || !enableAiDoubleNOS)
		{
			return;
		}
		if (this._carEngine.Gear >= this._gearToUseNOS && !this._carEngine.CarNOS.UsingNOS)
		{
			this._carEngine.ApplyDoubleNOS();
			this._useDoubleNOS = false;
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
	private int GetGearToUseNOS()
	{
		for (int i = 0; i < this._carEngine.CarNOS._NosGearRatio.Length; i++)
		{
			if (this._carEngine.CarNOS._NosGearRatio[i] == 1f)
			{
				return i;
			}
		}
		global::EB.Debug.LogError("At least one gear to NOS ratio needs to be set to 1 for " + base.gameObject.transform.parent.parent.name, new object[0]);
		return 2;
	}

	// Token: 0x0400014B RID: 331
	private CarEngine _carEngine;

	// Token: 0x0400014C RID: 332
	private LaunchController _launchController;

	// Token: 0x0400014D RID: 333
	private bool _useNOS = true;

	// Token: 0x0400014E RID: 334
	private bool _useDoubleNOS = true;

	// Token: 0x0400014F RID: 335
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.HARD;

	// Token: 0x04000150 RID: 336
	private int _gearToUseNOS = 2;
}
