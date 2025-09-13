using System;

namespace MessagePack
{
	/// <summary>
	/// The extension type codes that this library defines for just this library.
	/// </summary>
	// Token: 0x0200002D RID: 45
	internal static class ThisLibraryExtensionTypeCodes
	{
		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000C9 RID: 201
		internal const sbyte UnityVector2 = 30;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CA RID: 202
		internal const sbyte UnityVector3 = 31;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CB RID: 203
		internal const sbyte UnityVector4 = 32;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CC RID: 204
		internal const sbyte UnityQuaternion = 33;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CD RID: 205
		internal const sbyte UnityColor = 34;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CE RID: 206
		internal const sbyte UnityBounds = 35;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000CF RID: 207
		internal const sbyte UnityRect = 36;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000D0 RID: 208
		internal const sbyte UnityInt = 37;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000D1 RID: 209
		internal const sbyte UnityFloat = 38;

		/// <summary>
		/// For Unity's UnsafeBlitFormatter.
		/// </summary>
		// Token: 0x040000D2 RID: 210
		internal const sbyte UnityDouble = 39;

		/// <summary>
		/// The LZ4 array block compression extension.
		/// </summary>
		// Token: 0x040000D3 RID: 211
		internal const sbyte Lz4BlockArray = 98;

		/// <summary>
		/// The LZ4 single block compression extension.
		/// </summary>
		// Token: 0x040000D4 RID: 212
		internal const sbyte Lz4Block = 99;

		/// <summary>
		/// For the <see cref="T:MessagePack.Formatters.TypelessFormatter" />.
		/// </summary>
		// Token: 0x040000D5 RID: 213
		internal const sbyte TypelessFormatter = 100;
	}
}
