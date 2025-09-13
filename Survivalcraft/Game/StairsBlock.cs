using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000107 RID: 263
	public abstract class StairsBlock : Block, IPaintableBlock
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0001ED74 File Offset: 0x0001CF74
		public StairsBlock(int coloredTextureSlot)
		{
			this.m_coloredTextureSlot = coloredTextureSlot;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001EDCC File Offset: 0x0001CFCC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Stairs", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Stairs", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("StairsOuterCorner", true).ParentBone);
			Matrix boneAbsoluteTransform3 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("StairsInnerCorner", true).ParentBone);
			for (int i = 0; i < 24; i++)
			{
				int rotation = StairsBlock.GetRotation(i);
				bool isUpsideDown = StairsBlock.GetIsUpsideDown(i);
				StairsBlock.CornerType cornerType = StairsBlock.GetCornerType(i);
				Matrix j = (!isUpsideDown) ? (Matrix.CreateRotationY((float)rotation * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationY((float)rotation * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, -0.5f, 0.5f) * Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, 0.5f, 0f));
				BlockMesh blockMesh = new BlockMesh();
				switch (cornerType)
				{
				case StairsBlock.CornerType.None:
					blockMesh.AppendModelMeshPart(model.FindMesh("Stairs", true).MeshParts[0], boneAbsoluteTransform * j, false, isUpsideDown, false, false, Color.White);
					break;
				case StairsBlock.CornerType.OneQuarter:
					blockMesh.AppendModelMeshPart(model.FindMesh("StairsOuterCorner", true).MeshParts[0], boneAbsoluteTransform2 * j, false, isUpsideDown, false, false, Color.White);
					break;
				case StairsBlock.CornerType.ThreeQuarters:
					blockMesh.AppendModelMeshPart(model.FindMesh("StairsInnerCorner", true).MeshParts[0], boneAbsoluteTransform3 * j, false, isUpsideDown, false, false, Color.White);
					break;
				}
				float num = (float)(isUpsideDown ? rotation : (-(float)rotation));
				blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(-0.03125f, -0.03125f, 0f) * Matrix.CreateRotationZ(num * 3.1415927f / 2f) * Matrix.CreateTranslation(0.03125f, 0.03125f, 0f), 16);
				blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(-0.03125f, -0.03125f, 0f) * Matrix.CreateRotationZ((0f - num) * 3.1415927f / 2f) * Matrix.CreateTranslation(0.03125f, 0.03125f, 0f), 32);
				if (isUpsideDown)
				{
					blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(-0.03125f, -0.03125f, 0f) * Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0.03125f, 0.03125f, 0f), -1);
				}
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].GenerateSidesData();
				this.m_uncoloredBlockMeshes[i] = new BlockMesh();
				this.m_uncoloredBlockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_uncoloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_uncoloredBlockMeshes[i].GenerateSidesData();
			}
			this.m_standaloneUncoloredBlockMesh.AppendModelMeshPart(model.FindMesh("Stairs", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneUncoloredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.AppendModelMeshPart(model.FindMesh("Stairs", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			this.m_collisionBoxes[0] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 0.5f, 1f))
			};
			this.m_collisionBoxes[1] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0f), new Vector3(1f, 0.5f, 1f))
			};
			this.m_collisionBoxes[2] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[3] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[4] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0.5f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[5] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0.5f, 0f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[6] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[7] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[8] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0.5f, 0f), new Vector3(1f, 1f, 0.5f))
			};
			this.m_collisionBoxes[9] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1f, 0.5f))
			};
			this.m_collisionBoxes[10] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0.5f), new Vector3(0.5f, 1f, 1f))
			};
			this.m_collisionBoxes[11] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0.5f, 0.5f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[12] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0f), new Vector3(1f, 0.5f, 0.5f))
			};
			this.m_collisionBoxes[13] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 0.5f, 0.5f))
			};
			this.m_collisionBoxes[14] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(0.5f, 0.5f, 1f))
			};
			this.m_collisionBoxes[15] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0.5f), new Vector3(1f, 0.5f, 1f))
			};
			this.m_collisionBoxes[16] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 0.5f)),
				new BoundingBox(new Vector3(0.5f, 0.5f, 0.5f), new Vector3(1f, 1f, 1f))
			};
			this.m_collisionBoxes[17] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0.5f), new Vector3(0.5f, 1f, 1f))
			};
			this.m_collisionBoxes[18] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0.5f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1f, 0.5f))
			};
			this.m_collisionBoxes[19] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0.5f, 0.5f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0.5f, 0f), new Vector3(1f, 1f, 0.5f))
			};
			this.m_collisionBoxes[20] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 0.5f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0.5f), new Vector3(1f, 0.5f, 1f))
			};
			this.m_collisionBoxes[21] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 0.5f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(0.5f, 0.5f, 1f))
			};
			this.m_collisionBoxes[22] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 0.5f, 0.5f))
			};
			this.m_collisionBoxes[23] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f)),
				new BoundingBox(new Vector3(0f, 0f, 0.5f), new Vector3(1f, 0.5f, 1f)),
				new BoundingBox(new Vector3(0.5f, 0f, 0f), new Vector3(1f, 0.5f, 0.5f))
			};
			base.Initialize();
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001FF3E File Offset: 0x0001E13E
		public override IEnumerable<int> GetCreativeValues()
		{
			StairsBlock.<GetCreativeValues>d__9 <GetCreativeValues>d__ = new StairsBlock.<GetCreativeValues>d__9(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001FF50 File Offset: 0x0001E150
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int data = Terrain.ExtractData(value);
			bool isUpsideDown = StairsBlock.GetIsUpsideDown(data);
			if (face == 4)
			{
				return !isUpsideDown;
			}
			if (face == 5)
			{
				return isUpsideDown;
			}
			StairsBlock.CornerType cornerType = StairsBlock.GetCornerType(data);
			if (cornerType == StairsBlock.CornerType.None)
			{
				int rotation2 = StairsBlock.GetRotation(data);
				return face != (rotation2 + 2 & 3);
			}
			if (cornerType != StairsBlock.CornerType.OneQuarter)
			{
				int rotation3 = StairsBlock.GetRotation(data);
				return face != (rotation3 + 1 & 3) && face != (rotation3 + 2 & 3);
			}
			return true;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001FFC0 File Offset: 0x0001E1C0
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int? color = StairsBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateShadedMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[StairsBlock.GetVariant(data)], SubsystemPalette.GetColor(generator, color), null, null, geometry.SubsetOpaque);
				return;
			}
			generator.GenerateShadedMeshVertices(this, x, y, z, this.m_uncoloredBlockMeshes[StairsBlock.GetVariant(data)], Color.White, null, null, geometry.SubsetOpaque);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00020048 File Offset: 0x0001E248
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = Vector3.Dot(forward, Vector3.UnitZ);
			float num2 = Vector3.Dot(forward, Vector3.UnitX);
			float num3 = Vector3.Dot(forward, -Vector3.UnitZ);
			float num4 = Vector3.Dot(forward, -Vector3.UnitX);
			int rotation = 0;
			if (num == MathUtils.Max(num, num2, num3, num4))
			{
				rotation = 2;
			}
			else if (num2 == MathUtils.Max(num, num2, num3, num4))
			{
				rotation = 3;
			}
			else if (num3 == MathUtils.Max(num, num2, num3, num4))
			{
				rotation = 0;
			}
			else if (num4 == MathUtils.Max(num, num2, num3, num4))
			{
				rotation = 1;
			}
			bool isUpsideDown = raycastResult.CellFace.Face == 5;
			int data = Terrain.ExtractData(value);
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, StairsBlock.SetIsUpsideDown(StairsBlock.SetRotation(data, rotation), isUpsideDown)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00020150 File Offset: 0x0001E350
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int data = Terrain.ExtractData(value);
			return this.m_collisionBoxes[StairsBlock.GetVariant(data)];
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00020174 File Offset: 0x0001E374
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = StairsBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneUncoloredBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000201CC File Offset: 0x0001E3CC
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = StairsBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000201F4 File Offset: 0x0001E3F4
		public override string GetCategory(int value)
		{
			if (StairsBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00020224 File Offset: 0x0001E424
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int data = Terrain.ExtractData(oldValue);
			int data2 = StairsBlock.SetColor(0, StairsBlock.GetColor(data));
			int value = Terrain.MakeBlockValue(this.BlockIndex, 0, data2);
			dropValues.Add(new BlockDropValue
			{
				Value = value,
				Count = 1
			});
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00020278 File Offset: 0x0001E478
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = StairsBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, base.GetFaceTextureSlot(0, value));
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000202D3 File Offset: 0x0001E4D3
		public virtual int? GetPaintColor(int value)
		{
			return StairsBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000202E0 File Offset: 0x0001E4E0
		public virtual int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			return Terrain.MakeBlockValue(this.BlockIndex, 0, StairsBlock.SetColor(Terrain.ExtractData(value), color));
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000202FA File Offset: 0x0001E4FA
		public static Point3 RotationToDirection(int rotation)
		{
			return CellFace.FaceToPoint3((rotation + 2) % 4);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00020306 File Offset: 0x0001E506
		public static int GetRotation(int data)
		{
			return data & 3;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002030B File Offset: 0x0001E50B
		public static int SetRotation(int data, int rotation)
		{
			return (data & -4) | (rotation & 3);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00020315 File Offset: 0x0001E515
		public static bool GetIsUpsideDown(int data)
		{
			return (data & 4) != 0;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0002031D File Offset: 0x0001E51D
		public static int SetIsUpsideDown(int data, bool isUpsideDown)
		{
			if (isUpsideDown)
			{
				return data | 4;
			}
			return data & -5;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0002032A File Offset: 0x0001E52A
		public static StairsBlock.CornerType GetCornerType(int data)
		{
			return (StairsBlock.CornerType)(data >> 3 & 3);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00020331 File Offset: 0x0001E531
		public static int SetCornerType(int data, StairsBlock.CornerType cornerType)
		{
			return (data & -25) | (int)((int)(cornerType & (StairsBlock.CornerType)3) << 3);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00020340 File Offset: 0x0001E540
		public static int? GetColor(int data)
		{
			if ((data & 32) != 0)
			{
				return new int?(data >> 6 & 15);
			}
			return null;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00020368 File Offset: 0x0001E568
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -993) | 32 | (color.Value & 15) << 6;
			}
			return data & -993;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00020392 File Offset: 0x0001E592
		public static int GetVariant(int data)
		{
			return data & 31;
		}

		// Token: 0x04000275 RID: 629
		public BlockMesh m_standaloneUncoloredBlockMesh = new BlockMesh();

		// Token: 0x04000276 RID: 630
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x04000277 RID: 631
		public BlockMesh[] m_uncoloredBlockMeshes = new BlockMesh[24];

		// Token: 0x04000278 RID: 632
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[24];

		// Token: 0x04000279 RID: 633
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[24][];

		// Token: 0x0400027A RID: 634
		public int m_coloredTextureSlot;

		// Token: 0x0200050C RID: 1292
		public enum CornerType
		{
			// Token: 0x04001D1D RID: 7453
			None,
			// Token: 0x04001D1E RID: 7454
			OneQuarter,
			// Token: 0x04001D1F RID: 7455
			ThreeQuarters
		}
	}
}
