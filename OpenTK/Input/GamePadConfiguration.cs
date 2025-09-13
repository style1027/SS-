using System;
using System.Collections.Generic;

namespace OpenTK.Input
{
	// Token: 0x02000B01 RID: 2817
	internal sealed class GamePadConfiguration
	{
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06005977 RID: 22903 RVA: 0x000F2C8C File Offset: 0x000F0E8C
		// (set) Token: 0x06005978 RID: 22904 RVA: 0x000F2C94 File Offset: 0x000F0E94
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
			private set
			{
				this.guid = value;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06005979 RID: 22905 RVA: 0x000F2CA0 File Offset: 0x000F0EA0
		// (set) Token: 0x0600597A RID: 22906 RVA: 0x000F2CA8 File Offset: 0x000F0EA8
		public string Name
		{
			get
			{
				return this.name;
			}
			private set
			{
				this.name = value;
			}
		}

		// Token: 0x0600597B RID: 22907 RVA: 0x000F2CB4 File Offset: 0x000F0EB4
		public GamePadConfiguration(string configuration)
		{
			this.ParseConfiguration(configuration);
		}

		// Token: 0x0600597C RID: 22908 RVA: 0x000F2CD0 File Offset: 0x000F0ED0
		public List<GamePadConfigurationItem>.Enumerator GetEnumerator()
		{
			return this.configuration_items.GetEnumerator();
		}

		// Token: 0x0600597D RID: 22909 RVA: 0x000F2CE0 File Offset: 0x000F0EE0
		private void ParseConfiguration(string configuration)
		{
			if (string.IsNullOrEmpty(configuration))
			{
				throw new ArgumentNullException();
			}
			string[] array = configuration.Split(GamePadConfiguration.ConfigurationSeparator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 3)
			{
				throw new ArgumentException();
			}
			this.Guid = new Guid(array[0]);
			this.Name = array[1];
			for (int i = 2; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[]
				{
					':'
				});
				GamePadConfigurationTarget target = GamePadConfiguration.ParseTarget(array2[0]);
				GamePadConfigurationSource source = GamePadConfiguration.ParseSource(array2[1]);
				this.configuration_items.Add(new GamePadConfigurationItem(source, target));
			}
		}

		// Token: 0x0600597E RID: 22910 RVA: 0x000F2D7C File Offset: 0x000F0F7C
		private static GamePadConfigurationTarget ParseTarget(string target)
		{
			switch (target)
			{
			case "a":
				return new GamePadConfigurationTarget(Buttons.A);
			case "b":
				return new GamePadConfigurationTarget(Buttons.B);
			case "x":
				return new GamePadConfigurationTarget(Buttons.X);
			case "y":
				return new GamePadConfigurationTarget(Buttons.Y);
			case "start":
				return new GamePadConfigurationTarget(Buttons.Start);
			case "back":
				return new GamePadConfigurationTarget(Buttons.Back);
			case "guide":
				return new GamePadConfigurationTarget(Buttons.Home);
			case "leftshoulder":
				return new GamePadConfigurationTarget(Buttons.LeftShoulder);
			case "rightshoulder":
				return new GamePadConfigurationTarget(Buttons.RightShoulder);
			case "leftstick":
				return new GamePadConfigurationTarget(Buttons.LeftStick);
			case "rightstick":
				return new GamePadConfigurationTarget(Buttons.RightStick);
			case "dpup":
				return new GamePadConfigurationTarget(Buttons.DPadUp);
			case "dpdown":
				return new GamePadConfigurationTarget(Buttons.DPadDown);
			case "dpleft":
				return new GamePadConfigurationTarget(Buttons.DPadLeft);
			case "dpright":
				return new GamePadConfigurationTarget(Buttons.DPadRight);
			case "leftx":
				return new GamePadConfigurationTarget(GamePadAxes.LeftX);
			case "lefty":
				return new GamePadConfigurationTarget(GamePadAxes.LeftY);
			case "rightx":
				return new GamePadConfigurationTarget(GamePadAxes.RightX);
			case "righty":
				return new GamePadConfigurationTarget(GamePadAxes.RightY);
			case "lefttrigger":
				return new GamePadConfigurationTarget(GamePadAxes.LeftTrigger);
			case "righttrigger":
				return new GamePadConfigurationTarget(GamePadAxes.RightTrigger);
			}
			return default(GamePadConfigurationTarget);
		}

		// Token: 0x0600597F RID: 22911 RVA: 0x000F2FE8 File Offset: 0x000F11E8
		private static GamePadConfigurationSource ParseSource(string item)
		{
			if (string.IsNullOrEmpty(item))
			{
				return default(GamePadConfigurationSource);
			}
			char c = item[0];
			switch (c)
			{
			case 'a':
				return new GamePadConfigurationSource(GamePadConfiguration.ParseAxis(item));
			case 'b':
				return new GamePadConfigurationSource(GamePadConfiguration.ParseButton(item));
			default:
				if (c != 'h')
				{
					throw new InvalidOperationException("[Input] Invalid GamePad configuration value");
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x06005980 RID: 22912 RVA: 0x000F3050 File Offset: 0x000F1250
		private static JoystickAxis ParseAxis(string item)
		{
			JoystickAxis joystickAxis = JoystickAxis.Axis0;
			int num = int.Parse(item.Substring(1));
			return joystickAxis + num;
		}

		// Token: 0x06005981 RID: 22913 RVA: 0x000F3070 File Offset: 0x000F1270
		private static JoystickButton ParseButton(string item)
		{
			JoystickButton joystickButton = JoystickButton.Button0;
			int num = int.Parse(item.Substring(1));
			return joystickButton + num;
		}

		// Token: 0x0400B4B8 RID: 46264
		private static readonly char[] ConfigurationSeparator = new char[]
		{
			','
		};

		// Token: 0x0400B4B9 RID: 46265
		private Guid guid;

		// Token: 0x0400B4BA RID: 46266
		private string name;

		// Token: 0x0400B4BB RID: 46267
		private readonly List<GamePadConfigurationItem> configuration_items = new List<GamePadConfigurationItem>();
	}
}
