using System;

namespace MessagePack
{
	/// <summary>
	/// Special behavior for running on the mono runtime.
	/// </summary>
	// Token: 0x02000024 RID: 36
	internal struct MonoProtection
	{
		/// <summary>
		/// Gets a value indicating whether the mono runtime is executing this code.
		/// </summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00009590 File Offset: 0x00007790
		internal static bool IsRunningOnMono
		{
			get
			{
				return Type.GetType("Mono.Runtime") != null;
			}
		}

		/// <summary>
		/// The method to call within the expression of a <c>using</c> statement whose block surrounds all Ref.Emit code.
		/// </summary>
		/// <returns>The value to be disposed of to exit the Ref.Emit lock.</returns>
		/// <remarks>
		/// This is a no-op except when running on Mono.
		/// <see href="https://github.com/mono/mono/issues/20369#issuecomment-690316456">Mono's implementation of Ref.Emit is not thread-safe</see> so we have to lock around all use of it
		/// when using that runtime.
		/// </remarks>
		// Token: 0x0600017C RID: 380 RVA: 0x000095A4 File Offset: 0x000077A4
		internal static MonoProtectionDisposal EnterRefEmitLock()
		{
			if (!MonoProtection.IsRunningOnMono)
			{
				return default(MonoProtectionDisposal);
			}
			return new MonoProtectionDisposal(MonoProtection.RefEmitLock);
		}

		/// <summary>
		/// A lock that we enter on mono when generating dynamic types.
		/// </summary>
		// Token: 0x040000B6 RID: 182
		private static readonly object RefEmitLock = new object();
	}
}
