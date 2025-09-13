using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MessagePack.Resolvers;

namespace MessagePack
{
	/// <summary>
	/// An immutable description of options for running the <see cref="T:MessagePack.MessagePackSerializer" />.
	/// </summary>
	// Token: 0x02000022 RID: 34
	public class MessagePackSerializerOptions
	{
		/// <summary>
		/// Gets a good default set of options that uses the <see cref="T:MessagePack.Resolvers.StandardResolver" /> and no compression.
		/// </summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00007BA0 File Offset: 0x00005DA0
		public static MessagePackSerializerOptions Standard
		{
			get
			{
				return MessagePackSerializerOptions.MessagePackSerializerOptionsDefaultSettingsLazyInitializationHelper.Standard;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializerOptions" /> class.
		/// </summary>
		// Token: 0x06000118 RID: 280 RVA: 0x00007BA8 File Offset: 0x00005DA8
		public MessagePackSerializerOptions(IFormatterResolver resolver)
		{
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			this.Resolver = resolver;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSerializerOptions" /> class
		/// with members initialized from an existing instance.
		/// </summary>
		/// <param name="copyFrom">The options to copy from.</param>
		// Token: 0x06000119 RID: 281 RVA: 0x00007BFC File Offset: 0x00005DFC
		protected MessagePackSerializerOptions(MessagePackSerializerOptions copyFrom)
		{
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			this.Resolver = copyFrom.Resolver;
			this.Compression = copyFrom.Compression;
			this.CompressionMinLength = copyFrom.CompressionMinLength;
			this.SuggestedContiguousMemorySize = copyFrom.SuggestedContiguousMemorySize;
			this.OldSpec = copyFrom.OldSpec;
			this.OmitAssemblyVersion = copyFrom.OmitAssemblyVersion;
			this.AllowAssemblyVersionMismatch = copyFrom.AllowAssemblyVersionMismatch;
			this.Security = copyFrom.Security;
			this.SequencePool = copyFrom.SequencePool;
		}

		/// <summary>
		/// Gets the resolver to use for complex types.
		/// </summary>
		/// <value>An instance of <see cref="T:MessagePack.IFormatterResolver" />. Never <c>null</c>.</value>
		/// <exception cref="T:System.ArgumentNullException">Thrown if an attempt is made to set this property to <c>null</c>.</exception>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007CB2 File Offset: 0x00005EB2
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00007CBA File Offset: 0x00005EBA
		public IFormatterResolver Resolver { get; private set; }

		/// <summary>
		/// Gets the compression scheme to apply to serialized sequences.
		/// </summary>
		/// <remarks>
		/// When set to something other than <see cref="F:MessagePack.MessagePackCompression.None" />,
		/// deserialization can still work on uncompressed sequences,
		/// and serialization may not compress if msgpack sequences are short enough that compression would not likely be advantageous.
		/// </remarks>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007CC3 File Offset: 0x00005EC3
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007CCB File Offset: 0x00005ECB
		public MessagePackCompression Compression { get; private set; }

		/// <summary>
		/// Gets the length a serialized msgpack result must equal or exceed before <see cref="P:MessagePack.MessagePackSerializerOptions.Compression" /> is applied.
		/// </summary>
		/// <value>The default value is 64.</value>
		/// <remarks>
		/// When compression is <em>not</em> applied due to a short serialized result, deserialization will still succeed
		/// even if <see cref="P:MessagePack.MessagePackSerializerOptions.Compression" /> is set to something other than <see cref="F:MessagePack.MessagePackCompression.None" />.
		/// </remarks>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007CD4 File Offset: 0x00005ED4
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00007CDC File Offset: 0x00005EDC
		public int CompressionMinLength { get; private set; } = 64;

		/// <summary>
		/// Gets the size of contiguous memory blocks in bytes that may be allocated for buffering purposes.
		/// </summary>
		/// <value>The default value is 1MB.</value>
		/// <remarks>
		/// Larger values may perform a bit faster, but may result in adding a runtime perf tax due to using the
		/// <see href="https://docs.microsoft.com/en-us/dotnet/standard/garbage-collection/large-object-heap">Large Object Heap</see>.
		/// </remarks>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00007CE5 File Offset: 0x00005EE5
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00007CED File Offset: 0x00005EED
		public int SuggestedContiguousMemorySize { get; private set; } = 1048576;

		/// <summary>
		/// Gets a value indicating whether to serialize with <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> set to some value
		/// causing messagepack spec compliance to be explicitly set to the old or new format.
		/// </summary>
		/// <value>
		/// A null value means the <see cref="T:MessagePack.MessagePackWriter" />'s default or previous setting will be used.
		/// A non-null value will be applied to the <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> property for the duration of a
		/// serialization and then reverted to its prior setting.
		/// </value>
		/// <remarks>
		/// Reading always supports both new and old spec.
		/// </remarks>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00007CF6 File Offset: 0x00005EF6
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00007CFE File Offset: 0x00005EFE
		public bool? OldSpec { get; private set; }

		/// <summary>
		/// Gets a value indicating whether serialization should omit assembly version, culture and public key token metadata when using the typeless formatter.
		/// </summary>
		/// <value>The default value is <c>false</c>.</value>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007D07 File Offset: 0x00005F07
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00007D0F File Offset: 0x00005F0F
		public bool OmitAssemblyVersion { get; private set; }

		/// <summary>
		/// Gets a value indicating whether deserialization may instantiate types from an assembly with a different version if a matching version cannot be found.
		/// </summary>
		/// <value>The default value is <c>false</c>.</value>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00007D18 File Offset: 0x00005F18
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007D20 File Offset: 0x00005F20
		public bool AllowAssemblyVersionMismatch { get; private set; }

		/// <summary>
		/// Gets the security-related options for deserializing messagepack sequences.
		/// </summary>
		/// <value>
		/// The default value is to use <see cref="F:MessagePack.MessagePackSecurity.TrustedData" />.
		/// </value>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00007D29 File Offset: 0x00005F29
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00007D31 File Offset: 0x00005F31
		public MessagePackSecurity Security { get; private set; } = MessagePackSecurity.TrustedData;

		/// <summary>
		/// Gets a thread-safe pool of reusable <see cref="T:Nerdbank.Streams.Sequence`1" /> objects.
		/// </summary>
		/// <value>The default value is the <see cref="F:MessagePack.SequencePool.Shared" /> instance.</value>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00007D3A File Offset: 0x00005F3A
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007D42 File Offset: 0x00005F42
		public SequencePool SequencePool { get; private set; } = SequencePool.Shared;

		/// <summary>
		/// Gets a type given a string representation of the type.
		/// </summary>
		/// <param name="typeName">The name of the type to load. This is typically the <see cref="P:System.Type.AssemblyQualifiedName" /> but may use the assembly's simple name.</param>
		/// <returns>The loaded type or <c>null</c> if no matching type could be found.</returns>
		// Token: 0x0600012C RID: 300 RVA: 0x00007D4C File Offset: 0x00005F4C
		public virtual Type LoadType(string typeName)
		{
			Type type = Type.GetType(typeName, false);
			if (type == null && this.AllowAssemblyVersionMismatch)
			{
				string text = MessagePackSerializerOptions.AssemblyNameVersionSelectorRegex.Replace(typeName, string.Empty);
				if (text != typeName)
				{
					type = Type.GetType(text, false);
				}
			}
			return type;
		}

		/// <summary>
		/// Checks whether a given type may be deserialized.
		/// </summary>
		/// <param name="type">The type to be instantiated.</param>
		/// <exception cref="T:System.TypeAccessException">Thrown if the <paramref name="type" /> is not allowed to be deserialized.</exception>
		/// <remarks>
		/// This method provides a means for an important security mitigation when using the Typeless formatter to prevent untrusted messagepack from
		/// deserializing objects that may be harmful if instantiated, disposed or finalized.
		/// The default implementation throws for only a few known dangerous types.
		/// Applications that deserialize from untrusted sources should override this method and throw if the type is not among the expected set.
		/// </remarks>
		// Token: 0x0600012D RID: 301 RVA: 0x00007D95 File Offset: 0x00005F95
		public virtual void ThrowIfDeserializingTypeIsDisallowed(Type type)
		{
			if (MessagePackSerializerOptions.DisallowedTypes.Contains(type.FullName))
			{
				throw new MessagePackSerializationException("Deserialization attempted to create the type " + type.FullName + " which is not allowed.");
			}
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.Resolver" /> property set to a new value.
		/// </summary>
		/// <param name="resolver">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.Resolver" />.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x00007DC4 File Offset: 0x00005FC4
		public MessagePackSerializerOptions WithResolver(IFormatterResolver resolver)
		{
			if (this.Resolver == resolver)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.Resolver = resolver;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.Compression" /> property set to a new value.
		/// </summary>
		/// <param name="compression">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.Compression" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x0600012F RID: 303 RVA: 0x00007DDE File Offset: 0x00005FDE
		public MessagePackSerializerOptions WithCompression(MessagePackCompression compression)
		{
			if (this.Compression == compression)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.Compression = compression;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.CompressionMinLength" /> property set to a new value.
		/// </summary>
		/// <param name="compressionMinLength">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.CompressionMinLength" /> property. Must be a positive integer.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000130 RID: 304 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public MessagePackSerializerOptions WithCompressionMinLength(int compressionMinLength)
		{
			if (this.CompressionMinLength == compressionMinLength)
			{
				return this;
			}
			if (compressionMinLength <= 0)
			{
				throw new ArgumentOutOfRangeException("compressionMinLength");
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.CompressionMinLength = compressionMinLength;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.SuggestedContiguousMemorySize" /> property set to a new value.
		/// </summary>
		/// <param name="suggestedContiguousMemorySize">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.SuggestedContiguousMemorySize" /> property. Must be at least 256.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000131 RID: 305 RVA: 0x00007E21 File Offset: 0x00006021
		public MessagePackSerializerOptions WithSuggestedContiguousMemorySize(int suggestedContiguousMemorySize)
		{
			if (this.SuggestedContiguousMemorySize == suggestedContiguousMemorySize)
			{
				return this;
			}
			if (suggestedContiguousMemorySize < 256)
			{
				throw new ArgumentOutOfRangeException("suggestedContiguousMemorySize", "This should be at least 256");
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.SuggestedContiguousMemorySize = suggestedContiguousMemorySize;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.OldSpec" /> property set to a new value.
		/// </summary>
		/// <param name="oldSpec">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.OldSpec" />.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000132 RID: 306 RVA: 0x00007E54 File Offset: 0x00006054
		public MessagePackSerializerOptions WithOldSpec(bool? oldSpec = true)
		{
			bool? oldSpec2 = this.OldSpec;
			bool? flag = oldSpec;
			if (oldSpec2.GetValueOrDefault() == flag.GetValueOrDefault() & oldSpec2 != null == (flag != null))
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.OldSpec = oldSpec;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.OmitAssemblyVersion" /> property set to a new value.
		/// </summary>
		/// <param name="omitAssemblyVersion">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.OmitAssemblyVersion" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000133 RID: 307 RVA: 0x00007E9C File Offset: 0x0000609C
		public MessagePackSerializerOptions WithOmitAssemblyVersion(bool omitAssemblyVersion)
		{
			if (this.OmitAssemblyVersion == omitAssemblyVersion)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.OmitAssemblyVersion = omitAssemblyVersion;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.AllowAssemblyVersionMismatch" /> property set to a new value.
		/// </summary>
		/// <param name="allowAssemblyVersionMismatch">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.AllowAssemblyVersionMismatch" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000134 RID: 308 RVA: 0x00007EB6 File Offset: 0x000060B6
		public MessagePackSerializerOptions WithAllowAssemblyVersionMismatch(bool allowAssemblyVersionMismatch)
		{
			if (this.AllowAssemblyVersionMismatch == allowAssemblyVersionMismatch)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.AllowAssemblyVersionMismatch = allowAssemblyVersionMismatch;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.Security" /> property set to a new value.
		/// </summary>
		/// <param name="security">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.Security" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x06000135 RID: 309 RVA: 0x00007ED0 File Offset: 0x000060D0
		public MessagePackSerializerOptions WithSecurity(MessagePackSecurity security)
		{
			if (security == null)
			{
				throw new ArgumentNullException("security");
			}
			if (this.Security == security)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.Security = security;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSerializerOptions.SequencePool" /> property set to a new value.
		/// </summary>
		/// <param name="pool">The new value for the <see cref="P:MessagePack.MessagePackSerializerOptions.SequencePool" /> property.</param>
		/// <returns>The new instance.</returns>
		// Token: 0x06000136 RID: 310 RVA: 0x00007EF8 File Offset: 0x000060F8
		public MessagePackSerializerOptions WithPool(SequencePool pool)
		{
			if (pool == null)
			{
				throw new ArgumentNullException("pool");
			}
			if (this.SequencePool == pool)
			{
				return this;
			}
			MessagePackSerializerOptions messagePackSerializerOptions = this.Clone();
			messagePackSerializerOptions.SequencePool = pool;
			return messagePackSerializerOptions;
		}

		/// <summary>
		/// Creates a clone of this instance with the same properties set.
		/// </summary>
		/// <returns>The cloned instance. Guaranteed to be a new instance.</returns>
		/// <exception cref="T:System.NotSupportedException">Thrown if this instance is a derived type that doesn't override this method.</exception>
		// Token: 0x06000137 RID: 311 RVA: 0x00007F20 File Offset: 0x00006120
		protected virtual MessagePackSerializerOptions Clone()
		{
			if (base.GetType() != typeof(MessagePackSerializerOptions))
			{
				throw new NotSupportedException("The derived type " + base.GetType().FullName + " did not override the Clone method as required.");
			}
			return new MessagePackSerializerOptions(this);
		}

		// Token: 0x040000A8 RID: 168
		internal static readonly Regex AssemblyNameVersionSelectorRegex = new Regex(", Version=\\d+.\\d+.\\d+.\\d+, Culture=[\\w-]+, PublicKeyToken=(?:null|[a-f0-9]{16})", RegexOptions.Compiled);

		/// <summary>
		/// A collection of known dangerous types that are not expected in a typical MessagePack stream,
		/// and thus are rejected by the default implementation of <see cref="M:MessagePack.MessagePackSerializerOptions.ThrowIfDeserializingTypeIsDisallowed(System.Type)" />.
		/// </summary>
		// Token: 0x040000A9 RID: 169
		private static readonly HashSet<string> DisallowedTypes = new HashSet<string>
		{
			"System.CodeDom.Compiler.TempFileCollection",
			"System.Management.IWbemClassObjectFreeThreaded"
		};

		// Token: 0x0200013F RID: 319
		private static class MessagePackSerializerOptionsDefaultSettingsLazyInitializationHelper
		{
			// Token: 0x04000272 RID: 626
			public static readonly MessagePackSerializerOptions Standard = new MessagePackSerializerOptions(StandardResolver.Instance);
		}
	}
}
