using System;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000049 RID: 73
	internal class PngChunkICCP : PngChunkSingle
	{
		// Token: 0x06000323 RID: 803 RVA: 0x0001209A File Offset: 0x0001029A
		public PngChunkICCP(ImageInfo info) : base("iCCP", info)
		{
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000120AC File Offset: 0x000102AC
		public override PngChunk.ChunkOrderingConstraint GetOrderingConstraint()
		{
			return PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000120C0 File Offset: 0x000102C0
		public override ChunkRaw CreateRawChunk()
		{
			ChunkRaw chunkRaw = base.createEmptyChunk(this.profileName.Length + this.compressedProfile.Length + 2, true);
			Array.Copy(ChunkHelper.ToBytes(this.profileName), 0, chunkRaw.Data, 0, this.profileName.Length);
			chunkRaw.Data[this.profileName.Length] = 0;
			chunkRaw.Data[this.profileName.Length + 1] = 0;
			Array.Copy(this.compressedProfile, 0, chunkRaw.Data, this.profileName.Length + 2, this.compressedProfile.Length);
			return chunkRaw;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00012168 File Offset: 0x00010368
		public override void ParseFromRaw(ChunkRaw chunk)
		{
			int num = ChunkHelper.PosNullByte(chunk.Data);
			this.profileName = PngHelperInternal.charsetLatin1.GetString(chunk.Data, 0, num);
			bool flag = (chunk.Data[num + 1] & byte.MaxValue) > 0;
			if (flag)
			{
				throw new Exception("bad compression for ChunkTypeICCP");
			}
			int num2 = chunk.Data.Length - (num + 2);
			this.compressedProfile = new byte[num2];
			Array.Copy(chunk.Data, num + 2, this.compressedProfile, 0, num2);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000121F0 File Offset: 0x000103F0
		public override void CloneDataFromRead(PngChunk other)
		{
			PngChunkICCP pngChunkICCP = (PngChunkICCP)other;
			this.profileName = pngChunkICCP.profileName;
			this.compressedProfile = new byte[pngChunkICCP.compressedProfile.Length];
			Array.Copy(pngChunkICCP.compressedProfile, this.compressedProfile, this.compressedProfile.Length);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0001223E File Offset: 0x0001043E
		public void SetProfileNameAndContent(string name, string profile)
		{
			this.SetProfileNameAndContent(name, ChunkHelper.ToBytes(this.profileName));
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00012254 File Offset: 0x00010454
		public void SetProfileNameAndContent(string name, byte[] profile)
		{
			this.profileName = name;
			this.compressedProfile = ChunkHelper.compressBytes(profile, true);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0001226C File Offset: 0x0001046C
		public string GetProfileName()
		{
			return this.profileName;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00012284 File Offset: 0x00010484
		public byte[] GetProfile()
		{
			return ChunkHelper.compressBytes(this.compressedProfile, false);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000122A4 File Offset: 0x000104A4
		public string GetProfileAsString()
		{
			return ChunkHelper.ToString(this.GetProfile());
		}

		// Token: 0x040001B8 RID: 440
		public const string ID = "iCCP";

		// Token: 0x040001B9 RID: 441
		private string profileName;

		// Token: 0x040001BA RID: 442
		private byte[] compressedProfile;
	}
}
