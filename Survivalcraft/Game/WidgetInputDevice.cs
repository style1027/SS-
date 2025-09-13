using System;

namespace Game
{
	// Token: 0x02000405 RID: 1029
	[Flags]
	public enum WidgetInputDevice
	{
		// Token: 0x040018A9 RID: 6313
		None = 0,
		// Token: 0x040018AA RID: 6314
		Keyboard = 1,
		// Token: 0x040018AB RID: 6315
		Mouse = 2,
		// Token: 0x040018AC RID: 6316
		Touch = 4,
		// Token: 0x040018AD RID: 6317
		GamePad1 = 8,
		// Token: 0x040018AE RID: 6318
		GamePad2 = 16,
		// Token: 0x040018AF RID: 6319
		GamePad3 = 32,
		// Token: 0x040018B0 RID: 6320
		GamePad4 = 64,
		// Token: 0x040018B1 RID: 6321
		Gamepads = 120,
		// Token: 0x040018B2 RID: 6322
		VrControllers = 128,
		// Token: 0x040018B3 RID: 6323
		All = 255
	}
}
