using System;

namespace OpenTK.Input
{
	// Token: 0x02000B02 RID: 2818
	internal struct GamePadConfigurationTarget
	{
		// Token: 0x06005983 RID: 22915 RVA: 0x000F30B0 File Offset: 0x000F12B0
		public GamePadConfigurationTarget(Buttons button)
		{
			this = default(GamePadConfigurationTarget);
			this.Type = ConfigurationType.Button;
			this.map_button = new Buttons?(button);
		}

		// Token: 0x06005984 RID: 22916 RVA: 0x000F30CC File Offset: 0x000F12CC
		public GamePadConfigurationTarget(GamePadAxes axis)
		{
			this = default(GamePadConfigurationTarget);
			this.Type = ConfigurationType.Axis;
			this.map_axis = new GamePadAxes?(axis);
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06005985 RID: 22917 RVA: 0x000F30E8 File Offset: 0x000F12E8
		// (set) Token: 0x06005986 RID: 22918 RVA: 0x000F30F0 File Offset: 0x000F12F0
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06005987 RID: 22919 RVA: 0x000F30FC File Offset: 0x000F12FC
		// (set) Token: 0x06005988 RID: 22920 RVA: 0x000F310C File Offset: 0x000F130C
		public GamePadAxes Axis
		{
			get
			{
				return this.map_axis.Value;
			}
			private set
			{
				this.map_axis = new GamePadAxes?(value);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06005989 RID: 22921 RVA: 0x000F311C File Offset: 0x000F131C
		// (set) Token: 0x0600598A RID: 22922 RVA: 0x000F312C File Offset: 0x000F132C
		public Buttons Button
		{
			get
			{
				return this.map_button.Value;
			}
			private set
			{
				this.map_button = new Buttons?(value);
			}
		}

		// Token: 0x0400B4BC RID: 46268
		private ConfigurationType map_type;

		// Token: 0x0400B4BD RID: 46269
		private Buttons? map_button;

		// Token: 0x0400B4BE RID: 46270
		private GamePadAxes? map_axis;
	}
}
