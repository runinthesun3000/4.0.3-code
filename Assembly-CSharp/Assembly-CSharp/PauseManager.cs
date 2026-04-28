using System;
using System.Collections.Generic;

// Token: 0x02000195 RID: 405
public class PauseManager
{
	// Token: 0x060008B8 RID: 2232 RVA: 0x00034DC0 File Offset: 0x00032FC0
	public static void Register(IPausable pausableObject)
	{
		if (!PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Add(pausableObject);
		}
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x00034DE0 File Offset: 0x00032FE0
	public static void Unregister(IPausable pausableObject)
	{
		if (PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Remove(pausableObject);
		}
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x00034E00 File Offset: 0x00033000
	public static void PauseAll()
	{
		DirectorInformation.Paused = true;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Pause();
		}
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00034E6C File Offset: 0x0003306C
	public static void ResumeAll()
	{
		DirectorInformation.Paused = false;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Resume();
		}
	}

	// Token: 0x04000862 RID: 2146
	public static List<IPausable> _pausableObjects = new List<IPausable>();
}
