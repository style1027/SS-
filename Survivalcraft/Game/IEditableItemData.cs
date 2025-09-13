using System;

namespace Game
{
	// Token: 0x020002E8 RID: 744
	public interface IEditableItemData
	{
		// Token: 0x06001979 RID: 6521
		IEditableItemData Copy();

		// Token: 0x0600197A RID: 6522
		void LoadString(string data);

		// Token: 0x0600197B RID: 6523
		string SaveString();
	}
}
