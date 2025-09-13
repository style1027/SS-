using System;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200018D RID: 397
	public class GameScreen : Screen
	{
		// Token: 0x06000A04 RID: 2564 RVA: 0x00067108 File Offset: 0x00065308
		public GameScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/GameScreen", null);
			base.LoadContents(this, node);
			base.IsDrawRequired = true;
			Window.Deactivated += delegate()
			{
				GameManager.SaveProject(true, false);
			};
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0006715A File Offset: 0x0006535A
		public override void Enter(object[] parameters)
		{
			if (GameManager.Project != null)
			{
				GameManager.Project.FindSubsystem<SubsystemAudio>(true).Unmute();
			}
			MusicManager.CurrentMix = MusicManager.Mix.None;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00067179 File Offset: 0x00065379
		public override void Leave()
		{
			if (GameManager.Project != null)
			{
				GameManager.Project.FindSubsystem<SubsystemAudio>(true).Mute();
				GameManager.SaveProject(true, true);
			}
			this.ShowHideCursors(true);
			MusicManager.CurrentMix = MusicManager.Mix.Menu;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000671A8 File Offset: 0x000653A8
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				double realTime = Time.RealTime;
				if (realTime - this.m_lastAutosaveTime > 120.0)
				{
					this.m_lastAutosaveTime = realTime;
					GameManager.SaveProject(false, true);
				}
				GameManager.UpdateProject();
			}
			this.ShowHideCursors(GameManager.Project == null || DialogsManager.HasDialogs(this) || DialogsManager.HasDialogs(base.RootWidget) || ScreensManager.CurrentScreen != this);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00067218 File Offset: 0x00065418
		public override void Draw(Widget.DrawContext dc)
		{
			if (!ScreensManager.IsAnimating && SettingsManager.ResolutionMode == ResolutionMode.High)
			{
				Display.Clear(new Color?(Color.Black), new float?(1f), new int?(0));
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00067248 File Offset: 0x00065448
		public void ShowHideCursors(bool show)
		{
			base.Input.IsMouseCursorVisible = show;
			base.Input.IsPadCursorVisible = show;
			base.Input.IsVrCursorVisible = show;
		}

		// Token: 0x04000613 RID: 1555
		public double m_lastAutosaveTime;
	}
}
