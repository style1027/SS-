using System;
using Engine;

namespace Game
{
	// Token: 0x02000325 RID: 805
	public struct PlayerInput
	{
		// Token: 0x04001265 RID: 4709
		public Vector2 Look;

		// Token: 0x04001266 RID: 4710
		public Vector3 Move;

		// Token: 0x04001267 RID: 4711
		public Vector3 SneakMove;

		// Token: 0x04001268 RID: 4712
		public Vector3? VrMove;

		// Token: 0x04001269 RID: 4713
		public Vector2? VrLook;

		// Token: 0x0400126A RID: 4714
		public Vector2 CameraLook;

		// Token: 0x0400126B RID: 4715
		public Vector3 CameraMove;

		// Token: 0x0400126C RID: 4716
		public Vector3 CameraSneakMove;

		// Token: 0x0400126D RID: 4717
		public bool ToggleCreativeFly;

		// Token: 0x0400126E RID: 4718
		public bool ToggleSneak;

		// Token: 0x0400126F RID: 4719
		public bool ToggleMount;

		// Token: 0x04001270 RID: 4720
		public bool EditItem;

		// Token: 0x04001271 RID: 4721
		public bool Jump;

		// Token: 0x04001272 RID: 4722
		public int ScrollInventory;

		// Token: 0x04001273 RID: 4723
		public bool ToggleInventory;

		// Token: 0x04001274 RID: 4724
		public bool ToggleClothing;

		// Token: 0x04001275 RID: 4725
		public bool TakeScreenshot;

		// Token: 0x04001276 RID: 4726
		public bool SwitchCameraMode;

		// Token: 0x04001277 RID: 4727
		public bool TimeOfDay;

		// Token: 0x04001278 RID: 4728
		public bool Lighting;

		// Token: 0x04001279 RID: 4729
		public bool KeyboardHelp;

		// Token: 0x0400127A RID: 4730
		public bool GamepadHelp;

		// Token: 0x0400127B RID: 4731
		public bool CreateTeam;

		// Token: 0x0400127C RID: 4732
		public bool JoinTeam;

		// Token: 0x0400127D RID: 4733
		public bool LeaveTeam;

		// Token: 0x0400127E RID: 4734
		public bool TogglePlayerShowType;

		// Token: 0x0400127F RID: 4735
		public Ray3? Dig;

		// Token: 0x04001280 RID: 4736
		public Ray3? Hit;

		// Token: 0x04001281 RID: 4737
		public Ray3? Aim;

		// Token: 0x04001282 RID: 4738
		public Ray3? Interact;

		// Token: 0x04001283 RID: 4739
		public Ray3? PickBlockType;

		// Token: 0x04001284 RID: 4740
		public bool Drop;

		// Token: 0x04001285 RID: 4741
		public int? SelectInventorySlot;

		// Token: 0x04001286 RID: 4742
		public bool Precipitation;

		// Token: 0x04001287 RID: 4743
		public bool Fog;
	}
}
