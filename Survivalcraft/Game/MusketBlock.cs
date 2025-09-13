using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000C0 RID: 192
	public class MusketBlock : Block
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x00018A04 File Offset: 0x00016C04
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Musket", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Musket", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Hammer", true).ParentBone);
			this.m_standaloneBlockMeshUnloaded = new BlockMesh();
			this.m_standaloneBlockMeshUnloaded.AppendModelMeshPart(model.FindMesh("Musket", true).MeshParts[0], boneAbsoluteTransform, false, false, false, false, Color.White);
			this.m_standaloneBlockMeshUnloaded.AppendModelMeshPart(model.FindMesh("Hammer", true).MeshParts[0], boneAbsoluteTransform2, false, false, false, false, Color.White);
			this.m_standaloneBlockMeshLoaded = new BlockMesh();
			this.m_standaloneBlockMeshLoaded.AppendModelMeshPart(model.FindMesh("Musket", true).MeshParts[0], boneAbsoluteTransform, false, false, false, false, Color.White);
			this.m_standaloneBlockMeshLoaded.AppendModelMeshPart(model.FindMesh("Hammer", true).MeshParts[0], Matrix.CreateRotationX(0.7f) * boneAbsoluteTransform2, false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00018B32 File Offset: 0x00016D32
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00018B34 File Offset: 0x00016D34
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			if (MusketBlock.GetHammerState(Terrain.ExtractData(value)))
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshLoaded, color, 2f * size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshUnloaded, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00018B84 File Offset: 0x00016D84
		public override bool IsSwapAnimationNeeded(int oldValue, int newValue)
		{
			if (Terrain.ExtractContents(oldValue) != 212)
			{
				return true;
			}
			int data = Terrain.ExtractData(oldValue);
			return MusketBlock.SetHammerState(Terrain.ExtractData(newValue), true) != MusketBlock.SetHammerState(data, true);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00018BBF File Offset: 0x00016DBF
		public override int GetDamage(int value)
		{
			return Terrain.ExtractData(value) >> 8 & 255;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00018BD0 File Offset: 0x00016DD0
		public override int SetDamage(int value, int damage)
		{
			int num = Terrain.ExtractData(value);
			num &= -65281;
			num |= MathUtils.Clamp(damage, 0, 255) << 8;
			return Terrain.ReplaceData(value, num);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00018C04 File Offset: 0x00016E04
		public static MusketBlock.LoadState GetLoadState(int data)
		{
			return (MusketBlock.LoadState)(data & 3);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00018C09 File Offset: 0x00016E09
		public static int SetLoadState(int data, MusketBlock.LoadState loadState)
		{
			return (data & -4) | (int)(loadState & MusketBlock.LoadState.Loaded);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00018C13 File Offset: 0x00016E13
		public static bool GetHammerState(int data)
		{
			return (data & 4) != 0;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00018C1B File Offset: 0x00016E1B
		public static int SetHammerState(int data, bool state)
		{
			return (data & -5) | ((((state > false) ? 1 : 0) << 2) ? 1 : 0);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00018C28 File Offset: 0x00016E28
		public static BulletBlock.BulletType? GetBulletType(int data)
		{
			int num = data >> 4 & 15;
			if (num != 0)
			{
				return new BulletBlock.BulletType?((BulletBlock.BulletType)(num - 1));
			}
			return null;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00018C54 File Offset: 0x00016E54
		public static int SetBulletType(int data, BulletBlock.BulletType? bulletType)
		{
			int num = (int)((bulletType != null) ? (bulletType.Value + 1) : BulletBlock.BulletType.MusketBall);
			return (data & -241) | (num & 15) << 4;
		}

		// Token: 0x040001EA RID: 490
		public const int Index = 212;

		// Token: 0x040001EB RID: 491
		public BlockMesh m_standaloneBlockMeshUnloaded;

		// Token: 0x040001EC RID: 492
		public BlockMesh m_standaloneBlockMeshLoaded;

		// Token: 0x020004FD RID: 1277
		public enum LoadState
		{
			// Token: 0x04001CD7 RID: 7383
			Empty,
			// Token: 0x04001CD8 RID: 7384
			Gunpowder,
			// Token: 0x04001CD9 RID: 7385
			Wad,
			// Token: 0x04001CDA RID: 7386
			Loaded
		}
	}
}
