using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003A7 RID: 935
	public static class VrManager
	{
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x00118BDA File Offset: 0x00116DDA
		public static bool IsVrAvailable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x00118BDD File Offset: 0x00116DDD
		public static bool IsVrStarted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001ECA RID: 7882 RVA: 0x00118BE0 File Offset: 0x00116DE0
		public static RenderTarget2D VrRenderTarget
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x00118BE4 File Offset: 0x00116DE4
		public static Matrix HmdMatrix
		{
			get
			{
				return default(Matrix);
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x00118BFC File Offset: 0x00116DFC
		public static Matrix HmdMatrixInverted
		{
			get
			{
				return default(Matrix);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x00118C14 File Offset: 0x00116E14
		public static Vector3 HmdMatrixYpr
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x00118C2C File Offset: 0x00116E2C
		public static Matrix HmdLastMatrix
		{
			get
			{
				return default(Matrix);
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x00118C44 File Offset: 0x00116E44
		public static Matrix HmdLastMatrixInverted
		{
			get
			{
				return default(Matrix);
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x00118C5C File Offset: 0x00116E5C
		public static Vector3 HmdLastMatrixYpr
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x00118C74 File Offset: 0x00116E74
		public static Vector2 HeadMove
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x00118C8C File Offset: 0x00116E8C
		public static Vector2 WalkingVelocity
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00118CA2 File Offset: 0x00116EA2
		public static void Initialize()
		{
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x00118CA4 File Offset: 0x00116EA4
		public static void StartVr()
		{
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00118CA6 File Offset: 0x00116EA6
		public static void StopVr()
		{
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x00118CA8 File Offset: 0x00116EA8
		public static void WaitGetPoses()
		{
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x00118CAA File Offset: 0x00116EAA
		public static void SubmitEyeTexture(VrEye eye, Texture2D texture)
		{
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x00118CAC File Offset: 0x00116EAC
		public static Matrix GetEyeToHeadTransform(VrEye eye)
		{
			return default(Matrix);
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x00118CC4 File Offset: 0x00116EC4
		public static Matrix GetProjectionMatrix(VrEye eye, float near, float far)
		{
			return default(Matrix);
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x00118CDA File Offset: 0x00116EDA
		public static bool IsControllerPresent(VrController controller)
		{
			return false;
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x00118CE0 File Offset: 0x00116EE0
		public static Matrix GetControllerMatrix(VrController controller)
		{
			return default(Matrix);
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x00118CF8 File Offset: 0x00116EF8
		public static Vector2 GetStickPosition(VrController controller, float deadZone = 0f)
		{
			return default(Vector2);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x00118D10 File Offset: 0x00116F10
		public static Vector2? GetTouchpadPosition(VrController controller, float deadZone = 0f)
		{
			return new Vector2?(default(Vector2));
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x00118D2B File Offset: 0x00116F2B
		public static float GetTriggerPosition(VrController controller, float deadZone = 0f)
		{
			return 0f;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x00118D32 File Offset: 0x00116F32
		public static bool IsButtonDown(VrController controller, VrControllerButton button)
		{
			return false;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x00118D35 File Offset: 0x00116F35
		public static bool IsButtonDownOnce(VrController controller, VrControllerButton button)
		{
			return false;
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x00118D38 File Offset: 0x00116F38
		public static TouchInput? GetTouchInput(VrController controller)
		{
			return null;
		}
	}
}
