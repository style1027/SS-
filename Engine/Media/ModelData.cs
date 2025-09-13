using System;
using System.Collections.Generic;
using System.IO;

namespace Engine.Media
{
	// Token: 0x02000102 RID: 258
	public class ModelData
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x00031F50 File Offset: 0x00030150
		public static ModelFileFormat DetermineFileFormat(Stream stream)
		{
			bool flag = Collada.IsColladaStream(stream);
			if (flag)
			{
				return ModelFileFormat.Collada;
			}
			throw new InvalidOperationException("Unsupported model file format.");
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00031F7C File Offset: 0x0003017C
		public static ModelFileFormat DetermineFileFormat(string extension)
		{
			bool flag = extension.Equals(".dae", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				return ModelFileFormat.Collada;
			}
			throw new InvalidOperationException("Unsupported model file format.");
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00031FAC File Offset: 0x000301AC
		public static ModelData Load(Stream stream, ModelFileFormat format)
		{
			bool flag = format == ModelFileFormat.Collada;
			if (flag)
			{
				return Collada.Load(stream);
			}
			throw new InvalidOperationException("Unsupported model file format.");
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00031FD8 File Offset: 0x000301D8
		public static ModelData Load(string fileName, ModelFileFormat format)
		{
			ModelData result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = ModelData.Load(stream, format);
			}
			return result;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00032018 File Offset: 0x00030218
		public static ModelData Load(Stream stream)
		{
			PeekStream peekStream = new PeekStream(stream, 256);
			ModelFileFormat format = ModelData.DetermineFileFormat(peekStream.GetInitialBytesStream());
			return ModelData.Load(peekStream, format);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0003204C File Offset: 0x0003024C
		public static ModelData Load(string fileName)
		{
			ModelData result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = ModelData.Load(stream);
			}
			return result;
		}

		// Token: 0x040003E7 RID: 999
		public List<ModelBoneData> Bones = new List<ModelBoneData>();

		// Token: 0x040003E8 RID: 1000
		public List<ModelMeshData> Meshes = new List<ModelMeshData>();

		// Token: 0x040003E9 RID: 1001
		public List<ModelBuffersData> Buffers = new List<ModelBuffersData>();
	}
}
