using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200006D RID: 109
	public class FireworksBlock : Block
	{
		// Token: 0x06000288 RID: 648 RVA: 0x00011FDC File Offset: 0x000101DC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Fireworks", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Body", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Fins", true).ParentBone);
			for (int i = 0; i < 64; i++)
			{
				int num = i / 8;
				int num2 = i % 8;
				Color color = FireworksBlock.FireworksColors[num2];
				color *= 0.75f;
				color.A = byte.MaxValue;
				Matrix boneAbsoluteTransform3 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(FireworksBlock.HeadNames[num], true).ParentBone);
				this.m_headBlockMeshes[i] = new BlockMesh();
				this.m_headBlockMeshes[i].AppendModelMeshPart(model.FindMesh(FireworksBlock.HeadNames[num], true).MeshParts[0], boneAbsoluteTransform3 * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, color);
			}
			for (int j = 0; j < 2; j++)
			{
				float num3 = 0.5f + (float)j * 0.5f;
				Matrix k = Matrix.CreateScale(new Vector3(num3, 1f, num3));
				this.m_bodyBlockMeshes[j] = new BlockMesh();
				this.m_bodyBlockMeshes[j].AppendModelMeshPart(model.FindMesh("Body", true).MeshParts[0], boneAbsoluteTransform * k * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, Color.White);
			}
			for (int l = 0; l < 2; l++)
			{
				this.m_finsBlockMeshes[l] = new BlockMesh();
				this.m_finsBlockMeshes[l].AppendModelMeshPart(model.FindMesh("Fins", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, (l == 0) ? Color.White : new Color(224, 0, 0));
			}
			base.Initialize();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000121FB File Offset: 0x000103FB
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00012200 File Offset: 0x00010400
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			int color2 = FireworksBlock.GetColor(data);
			FireworksBlock.Shape shape = FireworksBlock.GetShape(data);
			int altitude = FireworksBlock.GetAltitude(data);
			bool flickering = FireworksBlock.GetFlickering(data);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_headBlockMeshes[(int)(shape * (FireworksBlock.Shape)8 + color2)], color, 2f * size, ref matrix, environmentData);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_bodyBlockMeshes[altitude], color, 2f * size, ref matrix, environmentData);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_finsBlockMeshes[(flickering > false) ? 1 : 0], color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0001228C File Offset: 0x0001048C
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int color = FireworksBlock.GetColor(data);
			FireworksBlock.Shape shape = FireworksBlock.GetShape(data);
			int altitude = FireworksBlock.GetAltitude(data);
			bool flickering = FireworksBlock.GetFlickering(data);
			string fireworks = LanguageControl.GetFireworks("Other", "1");
			object[] array = new object[4];
			array[0] = LanguageControl.GetFireworks("FireworksColorDisplayNames", color.ToString());
			array[1] = (flickering ? LanguageControl.GetFireworks("Other", "2") : null);
			int num = 2;
			string name = "ShapeDisplayNames";
			int num2 = (int)shape;
			array[num] = LanguageControl.GetFireworks(name, num2.ToString());
			array[3] = ((altitude == 0) ? LanguageControl.GetFireworks("Other", "3") : LanguageControl.GetFireworks("Other", "4"));
			return string.Format(fireworks, array);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00012341 File Offset: 0x00010541
		public override IEnumerable<int> GetCreativeValues()
		{
			return new FireworksBlock.<GetCreativeValues>d__11(-2);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001234A File Offset: 0x0001054A
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			return new FireworksBlock.<GetProceduralCraftingRecipes>d__12(-2);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00012353 File Offset: 0x00010553
		public static FireworksBlock.Shape GetShape(int data)
		{
			return (FireworksBlock.Shape)(data & 7);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00012358 File Offset: 0x00010558
		public static int SetShape(int data, FireworksBlock.Shape shape)
		{
			return (data & -8) | (int)(shape & FireworksBlock.Shape.FlatTrails);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00012362 File Offset: 0x00010562
		public static int GetAltitude(int data)
		{
			return data >> 3 & 1;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00012369 File Offset: 0x00010569
		public static int SetAltitude(int data, int altitude)
		{
			return (data & -9) | (altitude & 1) << 3;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00012375 File Offset: 0x00010575
		public static bool GetFlickering(int data)
		{
			return (data >> 4 & 1) != 0;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0001237F File Offset: 0x0001057F
		public static int SetFlickering(int data, bool flickering)
		{
			return (data & -17) | ((((flickering > false) ? 1 : 0) << 4) ? 1 : 0);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0001238C File Offset: 0x0001058C
		public static int GetColor(int data)
		{
			return data >> 5 & 7;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00012393 File Offset: 0x00010593
		public static int SetColor(int data, int color)
		{
			return (data & -225) | (color & 7) << 5;
		}

		// Token: 0x0400014C RID: 332
		public const int Index = 215;

		// Token: 0x0400014D RID: 333
		public BlockMesh[] m_headBlockMeshes = new BlockMesh[64];

		// Token: 0x0400014E RID: 334
		public BlockMesh[] m_bodyBlockMeshes = new BlockMesh[2];

		// Token: 0x0400014F RID: 335
		public BlockMesh[] m_finsBlockMeshes = new BlockMesh[2];

		// Token: 0x04000150 RID: 336
		public static readonly string[] HeadNames = new string[]
		{
			"HeadConeSmall",
			"HeadConeLarge",
			"HeadCylinderSmall",
			"HeadCylinderLarge",
			"HeadSphere",
			"HeadDiamondSmall",
			"HeadDiamondLarge",
			"HeadCylinderFlat"
		};

		// Token: 0x04000151 RID: 337
		public static readonly Color[] FireworksColors = new Color[]
		{
			new Color(255, 255, 255),
			new Color(85, 255, 255),
			new Color(255, 85, 85),
			new Color(85, 85, 255),
			new Color(255, 255, 85),
			new Color(85, 255, 85),
			new Color(255, 170, 0),
			new Color(255, 85, 255)
		};

		// Token: 0x020004F1 RID: 1265
		public enum Shape
		{
			// Token: 0x04001C9C RID: 7324
			SmallBurst,
			// Token: 0x04001C9D RID: 7325
			LargeBurst,
			// Token: 0x04001C9E RID: 7326
			Circle,
			// Token: 0x04001C9F RID: 7327
			Disc,
			// Token: 0x04001CA0 RID: 7328
			Ball,
			// Token: 0x04001CA1 RID: 7329
			ShortTrails,
			// Token: 0x04001CA2 RID: 7330
			LongTrails,
			// Token: 0x04001CA3 RID: 7331
			FlatTrails
		}
	}
}
