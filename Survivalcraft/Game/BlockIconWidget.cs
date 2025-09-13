using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003C3 RID: 963
	public class BlockIconWidget : Widget
	{
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x001237E3 File Offset: 0x001219E3
		// (set) Token: 0x0600200C RID: 8204 RVA: 0x001237EB File Offset: 0x001219EB
		public DrawBlockEnvironmentData DrawBlockEnvironmentData { get; set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x001237F4 File Offset: 0x001219F4
		// (set) Token: 0x0600200E RID: 8206 RVA: 0x001237FC File Offset: 0x001219FC
		public Vector2 Size { get; set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x00123805 File Offset: 0x00121A05
		// (set) Token: 0x06002010 RID: 8208 RVA: 0x0012380D File Offset: 0x00121A0D
		public float Depth { get; set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06002011 RID: 8209 RVA: 0x00123816 File Offset: 0x00121A16
		// (set) Token: 0x06002012 RID: 8210 RVA: 0x0012381E File Offset: 0x00121A1E
		public Color Color { get; set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06002013 RID: 8211 RVA: 0x00123827 File Offset: 0x00121A27
		// (set) Token: 0x06002014 RID: 8212 RVA: 0x0012382F File Offset: 0x00121A2F
		public Matrix? CustomViewMatrix { get; set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06002015 RID: 8213 RVA: 0x00123838 File Offset: 0x00121A38
		// (set) Token: 0x06002016 RID: 8214 RVA: 0x00123840 File Offset: 0x00121A40
		public int Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				if (this.m_value == 0 || value != this.m_value)
				{
					this.m_value = value;
					Block block = BlocksManager.Blocks[this.Contents];
					this.m_viewMatrix = Matrix.CreateLookAt(block.GetIconViewOffset(this.Value, this.DrawBlockEnvironmentData), new Vector3(0f, 0f, 0f), Vector3.UnitY);
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x001238A8 File Offset: 0x00121AA8
		// (set) Token: 0x06002018 RID: 8216 RVA: 0x001238B5 File Offset: 0x00121AB5
		public int Contents
		{
			get
			{
				return Terrain.ExtractContents(this.Value);
			}
			set
			{
				this.Value = Terrain.ReplaceContents(this.Value, value);
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x001238C9 File Offset: 0x00121AC9
		// (set) Token: 0x0600201A RID: 8218 RVA: 0x001238D6 File Offset: 0x00121AD6
		public int Light
		{
			get
			{
				return Terrain.ExtractLight(this.Value);
			}
			set
			{
				this.Value = Terrain.ReplaceLight(this.Value, value);
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x001238EA File Offset: 0x00121AEA
		// (set) Token: 0x0600201C RID: 8220 RVA: 0x001238F7 File Offset: 0x00121AF7
		public int Data
		{
			get
			{
				return Terrain.ExtractData(this.Value);
			}
			set
			{
				this.Value = Terrain.ReplaceData(this.Value, value);
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x0600201D RID: 8221 RVA: 0x0012390B File Offset: 0x00121B0B
		// (set) Token: 0x0600201E RID: 8222 RVA: 0x00123913 File Offset: 0x00121B13
		public float Scale { get; set; }

		// Token: 0x0600201F RID: 8223 RVA: 0x0012391C File Offset: 0x00121B1C
		public BlockIconWidget()
		{
			this.DrawBlockEnvironmentData = new DrawBlockEnvironmentData();
			this.Size = new Vector2(float.PositiveInfinity);
			this.IsHitTestVisible = false;
			this.Light = 15;
			this.Depth = 1f;
			this.Color = Color.White;
			this.Scale = 1f;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x0012397C File Offset: 0x00121B7C
		public override void Draw(Widget.DrawContext dc)
		{
			Block obj = BlocksManager.Blocks[this.Contents];
			if (this.DrawBlockEnvironmentData.SubsystemTerrain == null)
			{
				Texture2D defaultBlocksTexture = BlocksTexturesManager.DefaultBlocksTexture;
			}
			else
			{
				Texture2D animatedBlocksTexture = this.DrawBlockEnvironmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture;
			}
			Viewport viewport = Display.Viewport;
			float num = MathUtils.Min(base.ActualSize.X, base.ActualSize.Y) * this.Scale;
			Matrix i = Matrix.CreateOrthographic(3.6f, 3.6f, -10f - 1f * this.Depth, 10f - 1f * this.Depth);
			Matrix m2 = MatrixUtils.CreateScaleTranslation(num, 0f - num, base.ActualSize.X / 2f, base.ActualSize.Y / 2f) * base.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)viewport.Width, -2f / (float)viewport.Height, -1f, 1f);
			this.DrawBlockEnvironmentData.DrawBlockMode = DrawBlockMode.UI;
			this.DrawBlockEnvironmentData.ViewProjectionMatrix = new Matrix?(((this.CustomViewMatrix != null) ? this.CustomViewMatrix.Value : this.m_viewMatrix) * i * m2);
			float iconViewScale = BlocksManager.Blocks[this.Contents].GetIconViewScale(this.Value, this.DrawBlockEnvironmentData);
			Matrix matrix = (this.CustomViewMatrix != null) ? Matrix.Identity : Matrix.CreateTranslation(BlocksManager.Blocks[this.Contents].GetIconBlockOffset(this.Value, this.DrawBlockEnvironmentData));
			obj.DrawBlock(dc.PrimitivesRenderer3D, this.Value, base.GlobalColorTransform, iconViewScale, ref matrix, this.DrawBlockEnvironmentData);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00123B56 File Offset: 0x00121D56
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.DesiredSize = this.Size;
		}

		// Token: 0x04001648 RID: 5704
		public Matrix m_viewMatrix;

		// Token: 0x04001649 RID: 5705
		public int m_value;
	}
}
