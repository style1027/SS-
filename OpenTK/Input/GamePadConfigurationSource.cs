using System;

namespace OpenTK.Input
{
	// Token: 0x02000B04 RID: 2820
	internal struct GamePadConfigurationSource
	{
		// Token: 0x0600598B RID: 22923 RVA: 0x000F313C File Offset: 0x000F133C
		public GamePadConfigurationSource(JoystickAxis axis)
		{
			this = default(GamePadConfigurationSource);
			this.Type = ConfigurationType.Axis;
			this.Axis = axis;
		}

		// Token: 0x0600598C RID: 22924 RVA: 0x000F3154 File Offset: 0x000F1354
		public GamePadConfigurationSource(JoystickButton button)
		{
			this = default(GamePadConfigurationSource);
			this.Type = ConfigurationType.Button;
			this.Button = button;
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600598D RID: 22925 RVA: 0x000F316C File Offset: 0x000F136C
		// (set) Token: 0x0600598E RID: 22926 RVA: 0x000F3174 File Offset: 0x000F1374
		public ConfigurationType Type
		{
			get
			{
				return this.map_type;
			}
			private set
			{
				this.map_type = value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600598F RID: 22927 RVA: 0x000F3180 File Offset: 0x000F1380
		// (set) Token: 0x06005990 RID: 22928 RVA: 0x000F3190 File Offset: 0x000F1390
		public JoystickAxis Axis
		{
			get
			{
				return this.map_axis.Value;
			}
			private set
			{
				this.map_axis = new JoystickAxis?(value);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06005991 RID: 22929 RVA: 0x000F31A0 File Offset: 0x000F13A0
		// (set) Token: 0x06005992 RID: 22930 RVA: 0x000F31B0 File Offset: 0x000F13B0
		public JoystickButton Button
		{
			get
			{
				return this.map_button.Value;
			}
			private set
			{
				this.map_button = new JoystickButton?(value);
			}
		}

		// Token: 0x0400B4C3 RID: 46275
		private ConfigurationType map_type;

		// Token: 0x0400B4C4 RID: 46276
		private JoystickButton? map_button;

		// Token: 0x0400B4C5 RID: 46277
		private JoystickAxis? map_axis;
	}
}
