using System;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x02000069 RID: 105
	public static class FileSystem
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x00012B70 File Offset: 0x00010D70
		public static decimal GetAvailableSpaceInBytes(string PathOnDrive)
		{
			int num = 0;
			foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
			{
				if (PathOnDrive.StartsWith(driveInfo.Name) && driveInfo.Name.Length >= num)
				{
					num = driveInfo.Name.Length;
					AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.os.StatFs", new object[] { driveInfo.Name });
					int num2 = androidJavaObject.Call<int>("getAvailableBlocks", new object[0]);
					int num3 = androidJavaObject.Call<int>("getBlockSize", new object[0]);
					return num2 * num3;
				}
			}
			return 0m;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00012C30 File Offset: 0x00010E30
		public static decimal GetAvailableSpaceInBytes(DriveInfo drive)
		{
			return FileSystem.GetAvailableSpaceInBytes(drive.Name);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00012C40 File Offset: 0x00010E40
		public static DriveInfo[] GetDrives()
		{
			return DriveInfo.GetDrives();
		}
	}
}
