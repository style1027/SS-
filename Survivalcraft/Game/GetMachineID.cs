using System;
using Microsoft.Win32;

namespace Game
{
	// Token: 0x0200014B RID: 331
	public static class GetMachineID
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x00025D8B File Offset: 0x00023F8B
		public static string GetAndroidID()
		{
			return GetMachineID.AndroidID;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00025D94 File Offset: 0x00023F94
		public static string GetMachineGuid()
		{
			string result;
			try
			{
				string location = "SOFTWARE\\Microsoft\\Cryptography";
				string name = "MachineGuid";
				using (RegistryKey localMachineX64View = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
				{
					using (RegistryKey rk = localMachineX64View.OpenSubKey(location))
					{
						object machineGuid = rk.GetValue(name);
						result = machineGuid.ToString();
					}
				}
			}
			catch
			{
				result = Guid.NewGuid().ToString();
			}
			return result;
		}

		// Token: 0x0400030F RID: 783
		public static string AndroidID;
	}
}
