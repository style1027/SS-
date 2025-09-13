using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020001A4 RID: 420
	public class SettingsControlsScreen : Screen
	{
		// Token: 0x06000AEE RID: 2798 RVA: 0x0006F70C File Offset: 0x0006D90C
		public SettingsControlsScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/SettingsControlsScreen", null);
			base.LoadContents(this, node);
			this.m_moveControlModeButton = this.Children.Find<ButtonWidget>("MoveControlMode", true);
			this.m_lookControlModeButton = this.Children.Find<ButtonWidget>("LookControlMode", true);
			this.m_leftHandedLayoutButton = this.Children.Find<ButtonWidget>("LeftHandedLayout", true);
			this.m_flipVerticalAxisButton = this.Children.Find<ButtonWidget>("FlipVerticalAxis", true);
			this.m_autoJumpButton = this.Children.Find<ButtonWidget>("AutoJump", true);
			this.m_horizontalCreativeFlightButton = this.Children.Find<ButtonWidget>("HorizontalCreativeFlight", true);
			this.m_horizontalCreativeFlightPanel = this.Children.Find<ContainerWidget>("HorizontalCreativeFlightPanel", true);
			this.m_moveSensitivitySlider = this.Children.Find<SliderWidget>("MoveSensitivitySlider", true);
			this.m_lookSensitivitySlider = this.Children.Find<SliderWidget>("LookSensitivitySlider", true);
			this.m_gamepadCursorSpeedSlider = this.Children.Find<SliderWidget>("GamepadCursorSpeedSlider", true);
			this.m_gamepadDeadZoneSlider = this.Children.Find<SliderWidget>("GamepadDeadZoneSlider", true);
			this.m_creativeDigTimeSlider = this.Children.Find<SliderWidget>("CreativeDigTimeSlider", true);
			this.m_creativeReachSlider = this.Children.Find<SliderWidget>("CreativeReachSlider", true);
			this.m_holdDurationSlider = this.Children.Find<SliderWidget>("HoldDurationSlider", true);
			this.m_dragDistanceSlider = this.Children.Find<SliderWidget>("DragDistanceSlider", true);
			this.m_horizontalCreativeFlightPanel.IsVisible = false;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0006F898 File Offset: 0x0006DA98
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (this.m_moveControlModeButton.IsClicked)
			{
				SettingsManager.MoveControlMode = (SettingsManager.MoveControlMode + 1) % (MoveControlMode)EnumUtils.GetEnumValues(typeof(MoveControlMode)).Count;
			}
			if (this.m_lookControlModeButton.IsClicked)
			{
				SettingsManager.LookControlMode = (SettingsManager.LookControlMode + 1) % (LookControlMode)EnumUtils.GetEnumValues(typeof(LookControlMode)).Count;
			}
			if (this.m_leftHandedLayoutButton.IsClicked)
			{
				SettingsManager.LeftHandedLayout = !SettingsManager.LeftHandedLayout;
			}
			if (this.m_flipVerticalAxisButton.IsClicked)
			{
				SettingsManager.FlipVerticalAxis = !SettingsManager.FlipVerticalAxis;
			}
			if (this.m_autoJumpButton.IsClicked)
			{
				SettingsManager.AutoJump = !SettingsManager.AutoJump;
			}
			if (this.m_horizontalCreativeFlightButton.IsClicked)
			{
				SettingsManager.HorizontalCreativeFlight = !SettingsManager.HorizontalCreativeFlight;
			}
			if (this.m_moveSensitivitySlider.IsSliding)
			{
				SettingsManager.MoveSensitivity = this.m_moveSensitivitySlider.Value;
			}
			if (this.m_lookSensitivitySlider.IsSliding)
			{
				SettingsManager.LookSensitivity = this.m_lookSensitivitySlider.Value;
			}
			if (this.m_gamepadCursorSpeedSlider.IsSliding)
			{
				SettingsManager.GamepadCursorSpeed = this.m_gamepadCursorSpeedSlider.Value;
			}
			if (this.m_gamepadDeadZoneSlider.IsSliding)
			{
				SettingsManager.GamepadDeadZone = this.m_gamepadDeadZoneSlider.Value;
			}
			if (this.m_creativeDigTimeSlider.IsSliding)
			{
				SettingsManager.CreativeDigTime = this.m_creativeDigTimeSlider.Value;
			}
			if (this.m_creativeReachSlider.IsSliding)
			{
				SettingsManager.CreativeReach = this.m_creativeReachSlider.Value;
			}
			if (this.m_holdDurationSlider.IsSliding)
			{
				SettingsManager.MinimumHoldDuration = this.m_holdDurationSlider.Value;
			}
			if (this.m_dragDistanceSlider.IsSliding)
			{
				SettingsManager.MinimumDragDistance = this.m_dragDistanceSlider.Value;
			}
			this.m_moveControlModeButton.Text = LanguageControl.Get(new string[]
			{
				"MoveControlMode",
				SettingsManager.MoveControlMode.ToString()
			});
			this.m_lookControlModeButton.Text = LanguageControl.Get(new string[]
			{
				"LookControlMode",
				SettingsManager.LookControlMode.ToString()
			});
			this.m_leftHandedLayoutButton.Text = (SettingsManager.LeftHandedLayout ? LanguageControl.Get(new string[]
			{
				"Usual",
				"on"
			}) : LanguageControl.Get(new string[]
			{
				"Usual",
				"off"
			}));
			this.m_flipVerticalAxisButton.Text = (SettingsManager.FlipVerticalAxis ? LanguageControl.Get(new string[]
			{
				"Usual",
				"on"
			}) : LanguageControl.Get(new string[]
			{
				"Usual",
				"off"
			}));
			this.m_autoJumpButton.Text = (SettingsManager.AutoJump ? LanguageControl.Get(new string[]
			{
				"Usual",
				"on"
			}) : LanguageControl.Get(new string[]
			{
				"Usual",
				"off"
			}));
			this.m_horizontalCreativeFlightButton.Text = (SettingsManager.HorizontalCreativeFlight ? LanguageControl.Get(new string[]
			{
				"Usual",
				"on"
			}) : LanguageControl.Get(new string[]
			{
				"Usual",
				"off"
			}));
			this.m_moveSensitivitySlider.Value = SettingsManager.MoveSensitivity;
			this.m_moveSensitivitySlider.Text = MathUtils.Round(SettingsManager.MoveSensitivity * 10f).ToString();
			this.m_lookSensitivitySlider.Value = SettingsManager.LookSensitivity;
			this.m_lookSensitivitySlider.Text = MathUtils.Round(SettingsManager.LookSensitivity * 10f).ToString();
			this.m_gamepadCursorSpeedSlider.Value = SettingsManager.GamepadCursorSpeed;
			this.m_gamepadCursorSpeedSlider.Text = string.Format("{0:0.0}x", SettingsManager.GamepadCursorSpeed);
			this.m_gamepadDeadZoneSlider.Value = SettingsManager.GamepadDeadZone;
			this.m_gamepadDeadZoneSlider.Text = string.Format("{0:0}%", SettingsManager.GamepadDeadZone * 100f);
			this.m_creativeDigTimeSlider.Value = SettingsManager.CreativeDigTime;
			this.m_creativeDigTimeSlider.Text = string.Format("{0}ms", MathUtils.Round(1000f * SettingsManager.CreativeDigTime));
			this.m_creativeReachSlider.Value = SettingsManager.CreativeReach;
			this.m_creativeReachSlider.Text = string.Format(LanguageControl.Get(SettingsControlsScreen.fName, 1), string.Format("{0:0.0} ", SettingsManager.CreativeReach));
			this.m_holdDurationSlider.Value = SettingsManager.MinimumHoldDuration;
			this.m_holdDurationSlider.Text = string.Format("{0}ms", MathUtils.Round(1000f * SettingsManager.MinimumHoldDuration));
			this.m_dragDistanceSlider.Value = SettingsManager.MinimumDragDistance;
			this.m_dragDistanceSlider.Text = string.Format("{0} ", MathUtils.Round(SettingsManager.MinimumDragDistance)) + LanguageControl.Get(SettingsControlsScreen.fName, 2);
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x040006CE RID: 1742
		public ButtonWidget m_moveControlModeButton;

		// Token: 0x040006CF RID: 1743
		public ButtonWidget m_lookControlModeButton;

		// Token: 0x040006D0 RID: 1744
		public ButtonWidget m_leftHandedLayoutButton;

		// Token: 0x040006D1 RID: 1745
		public ButtonWidget m_flipVerticalAxisButton;

		// Token: 0x040006D2 RID: 1746
		public ButtonWidget m_autoJumpButton;

		// Token: 0x040006D3 RID: 1747
		public ButtonWidget m_horizontalCreativeFlightButton;

		// Token: 0x040006D4 RID: 1748
		public ContainerWidget m_horizontalCreativeFlightPanel;

		// Token: 0x040006D5 RID: 1749
		public SliderWidget m_moveSensitivitySlider;

		// Token: 0x040006D6 RID: 1750
		public SliderWidget m_lookSensitivitySlider;

		// Token: 0x040006D7 RID: 1751
		public SliderWidget m_gamepadCursorSpeedSlider;

		// Token: 0x040006D8 RID: 1752
		public SliderWidget m_gamepadDeadZoneSlider;

		// Token: 0x040006D9 RID: 1753
		public SliderWidget m_creativeDigTimeSlider;

		// Token: 0x040006DA RID: 1754
		public SliderWidget m_creativeReachSlider;

		// Token: 0x040006DB RID: 1755
		public SliderWidget m_holdDurationSlider;

		// Token: 0x040006DC RID: 1756
		public SliderWidget m_dragDistanceSlider;

		// Token: 0x040006DD RID: 1757
		public static string fName = "SettingsControlsScreen";
	}
}
