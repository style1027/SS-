using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000381 RID: 897
	public static class UserManager
	{
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x00113C0D File Offset: 0x00111E0D
		// (set) Token: 0x06001E07 RID: 7687 RVA: 0x00113C27 File Offset: 0x00111E27
		public static UserInfo ActiveUser
		{
			get
			{
				return UserManager.GetUser(SettingsManager.UserId) ?? UserManager.GetUsers().FirstOrDefault<UserInfo>();
			}
			set
			{
				SettingsManager.UserId = ((value != null) ? value.UniqueId : string.Empty);
			}
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x00113C40 File Offset: 0x00111E40
		static UserManager()
		{
			string text;
			try
			{
				string path = "app:/UserId.dat";
				if (!Storage.FileExists(path))
				{
					text = Guid.NewGuid().ToString();
					Storage.WriteAllText(path, text);
				}
				else
				{
					text = Storage.ReadAllText(path);
				}
			}
			catch (Exception)
			{
				text = Guid.NewGuid().ToString();
			}
			UserManager.m_users.Add(new UserInfo(text.ToString(), "Windows User"));
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x00113CCC File Offset: 0x00111ECC
		public static IEnumerable<UserInfo> GetUsers()
		{
			return new ReadOnlyList<UserInfo>(UserManager.m_users);
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x00113CE0 File Offset: 0x00111EE0
		public static UserInfo GetUser(string uniqueId)
		{
			return UserManager.GetUsers().FirstOrDefault((UserInfo u) => u.UniqueId == uniqueId);
		}

		// Token: 0x04001560 RID: 5472
		public static List<UserInfo> m_users = new List<UserInfo>();
	}
}
