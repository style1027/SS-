using System;

namespace MessagePack
{
	/// <summary>
	/// Identifies the various compression schemes which might be applied at the msgpack level.
	/// </summary>
	// Token: 0x0200001E RID: 30
	public enum MessagePackCompression
	{
		/// <summary>
		/// No compression is applied at the msgpack level.
		/// </summary>
		// Token: 0x040000A0 RID: 160
		None,
		/// <summary>
		/// Compresses an entire msgpack sequence as a single lz4 block format.
		/// This is the simple compression that achieves best compression ratio,
		/// at the cost of copying the entire sequence when necessary to get contiguous memory.
		/// </summary>
		/// <remarks>
		/// Uses msgpack type code ext99 and is compatible with v1 of this library.
		/// </remarks>
		/// <devremarks>
		/// See also ThisLibraryExtensionTypeCodes.Lz4Block.
		/// </devremarks>
		// Token: 0x040000A1 RID: 161
		Lz4Block,
		/// <summary>
		/// Compresses an entire msgpack sequence as a array of lz4 block format.
		/// This is compressed/decompressed in chunks that do not consume LOH,
		/// but the compression ratio is slightly sacrificed.
		/// </summary>
		/// <remarks>
		/// Uses msgpack type code ext98 in array.
		/// </remarks>
		/// <devremarks>
		/// See also ThisLibraryExtensionTypeCodes.Lz4BlockArray.
		/// </devremarks>
		// Token: 0x040000A2 RID: 162
		Lz4BlockArray
	}
}
