using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020001A0 RID: 416
	public static class ScreensManager
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x0006DF49 File Offset: 0x0006C149
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x0006DF50 File Offset: 0x0006C150
		public static ContainerWidget RootWidget { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0006DF58 File Offset: 0x0006C158
		public static bool IsAnimating
		{
			get
			{
				return ScreensManager.m_animationData != null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0006DF62 File Offset: 0x0006C162
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x0006DF69 File Offset: 0x0006C169
		public static Screen CurrentScreen { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0006DF71 File Offset: 0x0006C171
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x0006DF78 File Offset: 0x0006C178
		public static Screen PreviousScreen { get; set; }

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000ABB RID: 2747 RVA: 0x0006DF80 File Offset: 0x0006C180
		// (remove) Token: 0x06000ABC RID: 2748 RVA: 0x0006DFB4 File Offset: 0x0006C1B4
		public static event Action OnEnterScreen;

		// Token: 0x06000ABD RID: 2749 RVA: 0x0006DFE8 File Offset: 0x0006C1E8
		public static T FindScreen<T>(string name) where T : Screen
		{
			Screen value;
			ScreensManager.m_screens.TryGetValue(name, out value);
			return (T)((object)value);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0006E00C File Offset: 0x0006C20C
		public static T FindScreen<T>() where T : Screen
		{
			foreach (Screen s in ScreensManager.m_screens.Values)
			{
				if (s.GetType() == typeof(T))
				{
					return (T)((object)s);
				}
			}
			return default(T);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0006E088 File Offset: 0x0006C288
		public static void AddScreen(string name, Screen screen)
		{
			ScreensManager.m_screens.Add(name, screen);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0006E096 File Offset: 0x0006C296
		public static void SwitchScreen(string name, params object[] parameters)
		{
			ScreensManager.SwitchScreen(string.IsNullOrEmpty(name) ? null : ScreensManager.FindScreen<Screen>(name), parameters);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0006E0B0 File Offset: 0x0006C2B0
		public static void SwitchScreen(Screen screen, params object[] parameters)
		{
			if (screen == ScreensManager.CurrentScreen)
			{
				return;
			}
			if (ScreensManager.m_animationData != null)
			{
				ScreensManager.EndAnimation();
			}
			ScreensManager.m_animationData = new ScreensManager.AnimationData
			{
				NewScreen = screen,
				OldScreen = ScreensManager.CurrentScreen,
				Parameters = parameters,
				Speed = ((ScreensManager.CurrentScreen == null) ? float.MaxValue : 4f)
			};
			if (ScreensManager.CurrentScreen != null)
			{
				ScreensManager.RootWidget.IsUpdateEnabled = false;
				ScreensManager.CurrentScreen.Input.Clear();
			}
			ScreensManager.PreviousScreen = ScreensManager.CurrentScreen;
			ScreensManager.CurrentScreen = screen;
			ScreensManager.UpdateAnimation();
			if (ScreensManager.CurrentScreen != null)
			{
				Log.Verbose("Entered screen \"" + ScreensManager.GetScreenName(ScreensManager.CurrentScreen) + "\"");
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0006E169 File Offset: 0x0006C369
		public static void Initialize()
		{
			ScreensManager.RootWidget = new CanvasWidget();
			ScreensManager.RootWidget.WidgetsHierarchyInput = new WidgetInput(WidgetInputDevice.All);
			ScreensManager.InitScreens();
			ScreensManager.SwitchScreen("Loading", Array.Empty<object>());
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0006E1A0 File Offset: 0x0006C3A0
		public static void InitScreens()
		{
			LoadingScreen loadingScreen = new LoadingScreen();
			ScreensManager.AddScreen("Loading", loadingScreen);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0006E1BE File Offset: 0x0006C3BE
		public static void Update()
		{
			if (ScreensManager.m_animationData != null)
			{
				ScreensManager.UpdateAnimation();
			}
			Widget.UpdateWidgetsHierarchy(ScreensManager.RootWidget);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0006E1D6 File Offset: 0x0006C3D6
		public static void Draw()
		{
			Utilities.Dispose<RenderTarget2D>(ref ScreensManager.m_uiRenderTarget);
			ScreensManager.LayoutAndDrawWidgets();
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0006E1E8 File Offset: 0x0006C3E8
		public static void UpdateAnimation()
		{
			float num = MathUtils.Min(Time.FrameDuration, 0.1f);
			float factor = ScreensManager.m_animationData.Factor;
			ScreensManager.m_animationData.Factor = MathUtils.Min(ScreensManager.m_animationData.Factor + ScreensManager.m_animationData.Speed * num, 1f);
			if (ScreensManager.m_animationData.Factor < 0.5f)
			{
				if (ScreensManager.m_animationData.OldScreen != null)
				{
					float num2 = 2f * (0.5f - ScreensManager.m_animationData.Factor);
					float scale = 1f;
					ScreensManager.m_animationData.OldScreen.ColorTransform = new Color(num2, num2, num2, num2);
					ScreensManager.m_animationData.OldScreen.RenderTransform = Matrix.CreateTranslation((0f - ScreensManager.m_animationData.OldScreen.ActualSize.X) / 2f, (0f - ScreensManager.m_animationData.OldScreen.ActualSize.Y) / 2f, 0f) * Matrix.CreateScale(scale) * Matrix.CreateTranslation(ScreensManager.m_animationData.OldScreen.ActualSize.X / 2f, ScreensManager.m_animationData.OldScreen.ActualSize.Y / 2f, 0f);
				}
			}
			else if (factor < 0.5f)
			{
				if (ScreensManager.m_animationData.OldScreen != null)
				{
					ScreensManager.m_animationData.OldScreen.Leave();
					ScreensManager.RootWidget.Children.Remove(ScreensManager.m_animationData.OldScreen);
				}
				if (ScreensManager.m_animationData.NewScreen != null)
				{
					ScreensManager.RootWidget.Children.Insert(0, ScreensManager.m_animationData.NewScreen);
					ScreensManager.m_animationData.NewScreen.Enter(ScreensManager.m_animationData.Parameters);
					Action onEnterScreen = ScreensManager.OnEnterScreen;
					if (onEnterScreen != null)
					{
						onEnterScreen();
					}
					ScreensManager.m_animationData.NewScreen.ColorTransform = Color.Transparent;
					ScreensManager.RootWidget.IsUpdateEnabled = true;
				}
			}
			else if (ScreensManager.m_animationData.NewScreen != null)
			{
				float num3 = 2f * (ScreensManager.m_animationData.Factor - 0.5f);
				float scale2 = 1f;
				ScreensManager.m_animationData.NewScreen.ColorTransform = new Color(num3, num3, num3, num3);
				ScreensManager.m_animationData.NewScreen.RenderTransform = Matrix.CreateTranslation((0f - ScreensManager.m_animationData.NewScreen.ActualSize.X) / 2f, (0f - ScreensManager.m_animationData.NewScreen.ActualSize.Y) / 2f, 0f) * Matrix.CreateScale(scale2) * Matrix.CreateTranslation(ScreensManager.m_animationData.NewScreen.ActualSize.X / 2f, ScreensManager.m_animationData.NewScreen.ActualSize.Y / 2f, 0f);
			}
			if (ScreensManager.m_animationData.Factor >= 1f)
			{
				ScreensManager.EndAnimation();
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0006E4FC File Offset: 0x0006C6FC
		public static void EndAnimation()
		{
			if (ScreensManager.m_animationData.NewScreen != null)
			{
				ScreensManager.m_animationData.NewScreen.ColorTransform = Color.White;
				ScreensManager.m_animationData.NewScreen.RenderTransform = Matrix.CreateScale(1f);
			}
			ScreensManager.m_animationData = null;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0006E548 File Offset: 0x0006C748
		public static string GetScreenName(Screen screen)
		{
			string key = ScreensManager.m_screens.FirstOrDefault((KeyValuePair<string, Screen> kvp) => kvp.Value == screen).Key;
			if (key == null)
			{
				return string.Empty;
			}
			return key;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0006E58C File Offset: 0x0006C78C
		public static void AnimateVrQuad()
		{
			if (Time.FrameIndex >= 5)
			{
				float num = 6f;
				Matrix hmdMatrix = Matrix.Identity;
				Vector3 vector = hmdMatrix.Translation + num * (Vector3.Normalize(hmdMatrix.Forward * new Vector3(1f, 0f, 1f)) + new Vector3(0f, 0.1f, 0f));
				if (ScreensManager.m_vrQuadPosition == Vector3.Zero)
				{
					ScreensManager.m_vrQuadPosition = vector;
				}
				if (Vector3.Distance(ScreensManager.m_vrQuadPosition, vector) > 0f)
				{
					Vector3 v = vector * new Vector3(1f, 0f, 1f) - ScreensManager.m_vrQuadPosition * new Vector3(1f, 0f, 1f);
					Vector3 v2 = vector * new Vector3(0f, 1f, 0f) - ScreensManager.m_vrQuadPosition * new Vector3(0f, 1f, 0f);
					float num2 = v.Length();
					float num3 = v2.Length();
					ScreensManager.m_vrQuadPosition += v * MathUtils.Min(0.75f * MathUtils.Pow(MathUtils.Max(num2 - 0.15f * num, 0f), 0.33f) * Time.FrameDuration, 1f);
					ScreensManager.m_vrQuadPosition += v2 * MathUtils.Min(1.5f * MathUtils.Pow(MathUtils.Max(num3 - 0.05f * num, 0f), 0.33f) * Time.FrameDuration, 1f);
				}
				Vector2 vector2 = new Vector2((float)ScreensManager.m_uiRenderTarget.Width / (float)ScreensManager.m_uiRenderTarget.Height, 1f);
				vector2 /= MathUtils.Max(vector2.X, vector2.Y);
				vector2 *= 7.5f;
				ScreensManager.m_vrQuadMatrix.Forward = Vector3.Normalize(hmdMatrix.Translation - ScreensManager.m_vrQuadPosition);
				ScreensManager.m_vrQuadMatrix.Right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, ScreensManager.m_vrQuadMatrix.Forward)) * vector2.X;
				ScreensManager.m_vrQuadMatrix.Up = Vector3.Normalize(Vector3.Cross(ScreensManager.m_vrQuadMatrix.Forward, ScreensManager.m_vrQuadMatrix.Right)) * vector2.Y;
				ScreensManager.m_vrQuadMatrix.Translation = ScreensManager.m_vrQuadPosition - 0.5f * (ScreensManager.m_vrQuadMatrix.Right + ScreensManager.m_vrQuadMatrix.Up);
				ScreensManager.RootWidget.WidgetsHierarchyInput.VrQuadMatrix = new Matrix?(ScreensManager.m_vrQuadMatrix);
			}
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0006E86C File Offset: 0x0006CA6C
		public static void DrawVrQuad()
		{
			ScreensManager.QueueQuad(ScreensManager.m_pr3.TexturedBatch(ScreensManager.m_uiRenderTarget, false, 0, DepthStencilState.Default, RasterizerState.CullNoneScissor, BlendState.Opaque, SamplerState.LinearClamp), ScreensManager.m_vrQuadMatrix.Translation, ScreensManager.m_vrQuadMatrix.Right, ScreensManager.m_vrQuadMatrix.Up, Color.White);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0006E8C8 File Offset: 0x0006CAC8
		public static void DrawVrBackground()
		{
			Matrix hmdMatrix = Matrix.Identity;
			TexturedBatch3D batch = ScreensManager.m_pr3.TexturedBatch(ContentManager.Get<Texture2D>("Textures/Star", null), false, 0, null, null, null, null);
			ScreensManager.Random.Seed(0);
			for (int i = 0; i < 1500; i++)
			{
				float f = MathUtils.Pow(ScreensManager.Random.Float(0f, 1f), 6f);
				Color rGB = (MathUtils.Lerp(0.05f, 0.4f, f) * Color.White).RGB;
				int num = 6;
				Vector3 vector = ScreensManager.Random.Vector3(500f);
				Vector3 vector2 = Vector3.Normalize(Vector3.Cross(vector, Vector3.UnitY)) * (float)num;
				Vector3 up = Vector3.Normalize(Vector3.Cross(vector2, vector)) * (float)num;
				ScreensManager.QueueQuad(batch, vector + hmdMatrix.Translation, vector2, up, rGB);
			}
			TexturedBatch3D batch2 = ScreensManager.m_pr3.TexturedBatch(ContentManager.Get<Texture2D>("Textures/Blocks", null), true, 1, null, null, null, SamplerState.PointClamp);
			for (int j = -8; j <= 8; j++)
			{
				for (int k = -8; k <= 8; k++)
				{
					float num2 = 1f;
					float num3 = 1f;
					Vector3 vector3 = new Vector3(((float)j - 0.5f) * num2, 0f, ((float)k - 0.5f) * num2) + new Vector3(MathUtils.Round(hmdMatrix.Translation.X), 0f, MathUtils.Round(hmdMatrix.Translation.Z));
					float num4 = Vector3.Distance(vector3, hmdMatrix.Translation);
					float num5 = MathUtils.Lerp(1f, 0f, MathUtils.Saturate(num4 / 7f));
					if (num5 > 0f)
					{
						ScreensManager.QueueQuad(batch2, vector3, new Vector3(num3, 0f, 0f), new Vector3(0f, 0f, num3), Color.Gray * num5, new Vector2(0.1875f, 0.25f), new Vector2(0.25f, 0.3125f));
					}
				}
			}
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0006EAFC File Offset: 0x0006CCFC
		public static void LayoutAndDrawWidgets()
		{
			if (ScreensManager.m_animationData != null)
			{
				Display.Clear(new Color?(Color.Black), new float?(1f), new int?(0));
			}
			float num = 850f / MathUtils.Clamp(SettingsManager.UIScale, 0.5f, 1.2f) * ScreensManager.DebugUiScale;
			Vector2 vector = new Vector2((float)Display.Viewport.Width, (float)Display.Viewport.Height);
			float num2 = vector.X / num;
			Vector2 availableSize = new Vector2(num, num / vector.X * vector.Y);
			float num3 = num * 9f / 16f;
			if (vector.Y / num2 < num3)
			{
				num2 = vector.Y / num3;
				availableSize = new Vector2(num3 / vector.Y * vector.X, num3);
			}
			ScreensManager.RootWidget.LayoutTransform = Matrix.CreateScale(num2, num2, 1f);
			if (SettingsManager.UpsideDownLayout)
			{
				ScreensManager.RootWidget.LayoutTransform *= new Matrix(-1f, 0f, 0f, 0f, 0f, -1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);
			}
			Widget.LayoutWidgetsHierarchy(ScreensManager.RootWidget, availableSize);
			Widget.DrawWidgetsHierarchy(ScreensManager.RootWidget);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0006EC68 File Offset: 0x0006CE68
		public static void QueueQuad(FlatBatch3D batch, Vector3 corner, Vector3 right, Vector3 up, Color color)
		{
			Vector3 p = corner + right;
			Vector3 p2 = corner + right + up;
			Vector3 p3 = corner + up;
			batch.QueueQuad(corner, p, p2, p3, color);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0006EC9F File Offset: 0x0006CE9F
		public static void QueueQuad(TexturedBatch3D batch, Vector3 center, Vector3 right, Vector3 up, Color color)
		{
			ScreensManager.QueueQuad(batch, center, right, up, color, new Vector2(0f, 0f), new Vector2(1f, 1f));
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0006ECCC File Offset: 0x0006CECC
		public static void QueueQuad(TexturedBatch3D batch, Vector3 corner, Vector3 right, Vector3 up, Color color, Vector2 tc1, Vector2 tc2)
		{
			Vector3 p = corner + right;
			Vector3 p2 = corner + right + up;
			Vector3 p3 = corner + up;
			batch.QueueQuad(corner, p, p2, p3, new Vector2(tc1.X, tc2.Y), new Vector2(tc2.X, tc2.Y), new Vector2(tc2.X, tc1.Y), new Vector2(tc1.X, tc1.Y), color);
		}

		// Token: 0x040006A6 RID: 1702
		public static Dictionary<string, Screen> m_screens = new Dictionary<string, Screen>();

		// Token: 0x040006A7 RID: 1703
		public static ScreensManager.AnimationData m_animationData;

		// Token: 0x040006A8 RID: 1704
		public static PrimitivesRenderer2D m_pr2 = new PrimitivesRenderer2D();

		// Token: 0x040006A9 RID: 1705
		public static PrimitivesRenderer3D m_pr3 = new PrimitivesRenderer3D();

		// Token: 0x040006AA RID: 1706
		public static Game.Random Random = new Game.Random(0);

		// Token: 0x040006AB RID: 1707
		public static RenderTarget2D m_uiRenderTarget;

		// Token: 0x040006AC RID: 1708
		public static Vector3 m_vrQuadPosition;

		// Token: 0x040006AD RID: 1709
		public static Matrix m_vrQuadMatrix;

		// Token: 0x040006AE RID: 1710
		public static float DebugUiScale = 1f;

		// Token: 0x020005B2 RID: 1458
		public class AnimationData
		{
			// Token: 0x04001F19 RID: 7961
			public Screen OldScreen;

			// Token: 0x04001F1A RID: 7962
			public Screen NewScreen;

			// Token: 0x04001F1B RID: 7963
			public float Factor;

			// Token: 0x04001F1C RID: 7964
			public float Speed;

			// Token: 0x04001F1D RID: 7965
			public object[] Parameters;
		}
	}
}
