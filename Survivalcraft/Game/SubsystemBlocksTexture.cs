using System;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B4 RID: 436
	public class SubsystemBlocksTexture : Subsystem
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0007487B File Offset: 0x00072A7B
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x00074883 File Offset: 0x00072A83
		public Texture2D BlocksTexture { get; set; }

		// Token: 0x06000B73 RID: 2931 RVA: 0x0007488C File Offset: 0x00072A8C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			Display.DeviceReset += this.Display_DeviceReset;
			this.LoadBlocksTexture();
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x000748A5 File Offset: 0x00072AA5
		public override void Dispose()
		{
			Display.DeviceReset -= this.Display_DeviceReset;
			this.DisposeBlocksTexture();
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000748C0 File Offset: 0x00072AC0
		public void LoadBlocksTexture()
		{
			SubsystemGameInfo subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.BlocksTexture = BlocksTexturesManager.LoadTexture(subsystemGameInfo.WorldSettings.BlocksTextureName);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000748F0 File Offset: 0x00072AF0
		public void DisposeBlocksTexture()
		{
			if (this.BlocksTexture != null && !ContentManager.IsContent(this.BlocksTexture))
			{
				this.BlocksTexture.Dispose();
				this.BlocksTexture = null;
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x00074919 File Offset: 0x00072B19
		public void Display_DeviceReset()
		{
			this.LoadBlocksTexture();
		}
	}
}
