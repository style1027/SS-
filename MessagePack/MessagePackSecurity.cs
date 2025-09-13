using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using MessagePack.Internal;

namespace MessagePack
{
	/// <summary>
	/// Settings related to security, particularly relevant when deserializing data from untrusted sources.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public class MessagePackSecurity
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00007655 File Offset: 0x00005855
		private MessagePackSecurity()
		{
			this.objectFallbackEqualityComparer = new MessagePackSecurity.ObjectFallbackEqualityComparer(this);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackSecurity" /> class
		/// with properties copied from a provided template.
		/// </summary>
		/// <param name="copyFrom">The template to copy from.</param>
		// Token: 0x06000105 RID: 261 RVA: 0x00007674 File Offset: 0x00005874
		protected MessagePackSecurity(MessagePackSecurity copyFrom) : this()
		{
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			this.HashCollisionResistant = copyFrom.HashCollisionResistant;
			this.MaximumObjectGraphDepth = copyFrom.MaximumObjectGraphDepth;
		}

		/// <summary>
		/// Gets a value indicating whether data to be deserialized is untrusted and thus should not be allowed to create
		/// dictionaries or other hash-based collections unless the hashed type has a hash collision resistant implementation available.
		/// This can mitigate some denial of service attacks when deserializing untrusted code.
		/// </summary>
		/// <value>
		/// The value is <c>false</c> for <see cref="F:MessagePack.MessagePackSecurity.TrustedData" /> and <c>true</c> for <see cref="F:MessagePack.MessagePackSecurity.UntrustedData" />.
		/// </value>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000076A2 File Offset: 0x000058A2
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000076AA File Offset: 0x000058AA
		public bool HashCollisionResistant { get; private set; }

		/// <summary>
		/// Gets the maximum depth of an object graph that may be deserialized.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This value can be reduced to avoid a stack overflow that would crash the process when deserializing a msgpack sequence designed to cause deep recursion.
		/// A very short callstack on a thread with 1MB of total stack space might deserialize ~2000 nested arrays before crashing due to a stack overflow.
		/// Since stack space occupied may vary by the kind of object deserialized, a conservative value for this property to defend against stack overflow attacks might be 500.
		/// </para>
		/// </remarks>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000076B3 File Offset: 0x000058B3
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000076BB File Offset: 0x000058BB
		public int MaximumObjectGraphDepth { get; private set; } = int.MaxValue;

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSecurity.MaximumObjectGraphDepth" /> property set to a new value.
		/// </summary>
		/// <param name="maximumObjectGraphDepth">The new value for the <see cref="P:MessagePack.MessagePackSecurity.MaximumObjectGraphDepth" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x0600010A RID: 266 RVA: 0x000076C4 File Offset: 0x000058C4
		public MessagePackSecurity WithMaximumObjectGraphDepth(int maximumObjectGraphDepth)
		{
			if (this.MaximumObjectGraphDepth == maximumObjectGraphDepth)
			{
				return this;
			}
			MessagePackSecurity messagePackSecurity = this.Clone();
			messagePackSecurity.MaximumObjectGraphDepth = maximumObjectGraphDepth;
			return messagePackSecurity;
		}

		/// <summary>
		/// Gets a copy of these options with the <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> property set to a new value.
		/// </summary>
		/// <param name="hashCollisionResistant">The new value for the <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> property.</param>
		/// <returns>The new instance; or the original if the value is unchanged.</returns>
		// Token: 0x0600010B RID: 267 RVA: 0x000076DE File Offset: 0x000058DE
		public MessagePackSecurity WithHashCollisionResistant(bool hashCollisionResistant)
		{
			if (this.HashCollisionResistant == hashCollisionResistant)
			{
				return this;
			}
			MessagePackSecurity messagePackSecurity = this.Clone();
			messagePackSecurity.HashCollisionResistant = hashCollisionResistant;
			return messagePackSecurity;
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> that is suitable to use with a hash-based collection.
		/// </summary>
		/// <typeparam name="T">The type of key that will be hashed in the collection.</typeparam>
		/// <returns>The <see cref="T:System.Collections.Generic.IEqualityComparer`1" /> to use.</returns>
		/// <remarks>
		/// When <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> is active, this will be a collision resistant instance which may reject certain key types.
		/// When <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> is not active, this will be <see cref="P:System.Collections.Generic.EqualityComparer`1.Default" />.
		/// </remarks>
		// Token: 0x0600010C RID: 268 RVA: 0x000076F8 File Offset: 0x000058F8
		public IEqualityComparer<T> GetEqualityComparer<T>()
		{
			if (!this.HashCollisionResistant)
			{
				return EqualityComparer<T>.Default;
			}
			return this.GetHashCollisionResistantEqualityComparer<T>();
		}

		/// <summary>
		/// Gets an <see cref="T:System.Collections.IEqualityComparer" /> that is suitable to use with a hash-based collection.
		/// </summary>
		/// <returns>The <see cref="T:System.Collections.IEqualityComparer" /> to use.</returns>
		/// <remarks>
		/// When <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> is active, this will be a collision resistant instance which may reject certain key types.
		/// When <see cref="P:MessagePack.MessagePackSecurity.HashCollisionResistant" /> is not active, this will be <see cref="P:System.Collections.Generic.EqualityComparer`1.Default" />.
		/// </remarks>
		// Token: 0x0600010D RID: 269 RVA: 0x0000771C File Offset: 0x0000591C
		public IEqualityComparer GetEqualityComparer()
		{
			if (!this.HashCollisionResistant)
			{
				return EqualityComparer<object>.Default;
			}
			return this.GetHashCollisionResistantEqualityComparer();
		}

		/// <summary>
		/// Returns a hash collision resistant equality comparer.
		/// </summary>
		/// <typeparam name="T">The type of key that will be hashed in the collection.</typeparam>
		/// <returns>A hash collision resistant equality comparer.</returns>
		// Token: 0x0600010E RID: 270 RVA: 0x00007740 File Offset: 0x00005940
		protected virtual IEqualityComparer<T> GetHashCollisionResistantEqualityComparer<T>()
		{
			IEqualityComparer<T> equalityComparer;
			if (typeof(T).GetTypeInfo().IsEnum)
			{
				Type enumUnderlyingType = typeof(T).GetTypeInfo().GetEnumUnderlyingType();
				equalityComparer = ((enumUnderlyingType == typeof(sbyte)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : ((enumUnderlyingType == typeof(byte)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : ((enumUnderlyingType == typeof(short)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : ((enumUnderlyingType == typeof(ushort)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : ((enumUnderlyingType == typeof(int)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : ((enumUnderlyingType == typeof(uint)) ? MessagePackSecurity.CollisionResistantHasher<T>.Instance : null))))));
			}
			else
			{
				IEqualityComparer<T> equalityComparer2;
				if (!(typeof(T) == typeof(bool)))
				{
					if (!(typeof(T) == typeof(char)))
					{
						if (!(typeof(T) == typeof(sbyte)))
						{
							if (!(typeof(T) == typeof(byte)))
							{
								if (!(typeof(T) == typeof(short)))
								{
									if (!(typeof(T) == typeof(ushort)))
									{
										if (!(typeof(T) == typeof(int)))
										{
											if (!(typeof(T) == typeof(uint)))
											{
												equalityComparer2 = ((typeof(T) == typeof(long)) ? ((IEqualityComparer<T>)MessagePackSecurity.Int64EqualityComparer.Instance) : ((typeof(T) == typeof(ulong)) ? ((IEqualityComparer<T>)MessagePackSecurity.UInt64EqualityComparer.Instance) : ((typeof(T) == typeof(float)) ? ((IEqualityComparer<T>)MessagePackSecurity.SingleEqualityComparer.Instance) : ((typeof(T) == typeof(double)) ? ((IEqualityComparer<T>)MessagePackSecurity.DoubleEqualityComparer.Instance) : ((typeof(T) == typeof(string)) ? ((IEqualityComparer<T>)MessagePackSecurity.StringEqualityComparer.Instance) : ((typeof(T) == typeof(Guid)) ? ((IEqualityComparer<T>)MessagePackSecurity.GuidEqualityComparer.Instance) : ((typeof(T) == typeof(DateTime)) ? ((IEqualityComparer<T>)MessagePackSecurity.DateTimeEqualityComparer.Instance) : ((typeof(T) == typeof(DateTimeOffset)) ? ((IEqualityComparer<T>)MessagePackSecurity.DateTimeOffsetEqualityComparer.Instance) : ((typeof(T) == typeof(object)) ? ((IEqualityComparer<T>)this.objectFallbackEqualityComparer) : null)))))))));
											}
											else
											{
												IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
												equalityComparer2 = instance;
											}
										}
										else
										{
											IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
											equalityComparer2 = instance;
										}
									}
									else
									{
										IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
										equalityComparer2 = instance;
									}
								}
								else
								{
									IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
									equalityComparer2 = instance;
								}
							}
							else
							{
								IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
								equalityComparer2 = instance;
							}
						}
						else
						{
							IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
							equalityComparer2 = instance;
						}
					}
					else
					{
						IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
						equalityComparer2 = instance;
					}
				}
				else
				{
					IEqualityComparer<T> instance = MessagePackSecurity.CollisionResistantHasher<T>.Instance;
					equalityComparer2 = instance;
				}
				equalityComparer = equalityComparer2;
			}
			IEqualityComparer<T> equalityComparer3 = equalityComparer;
			if (equalityComparer3 == null)
			{
				throw new TypeAccessException(string.Format("No hash-resistant equality comparer available for type: {0}", typeof(T)));
			}
			return equalityComparer3;
		}

		/// <summary>
		/// Checks the depth of the deserializing graph and increments it by 1.
		/// </summary>
		/// <param name="reader">The reader that is involved in deserialization.</param>
		/// <remarks>
		/// Callers should decrement <see cref="P:MessagePack.MessagePackReader.Depth" /> after exiting that edge in the graph.
		/// </remarks>
		/// <exception cref="T:System.InsufficientExecutionStackException">Thrown if <see cref="P:MessagePack.MessagePackReader.Depth" /> is already at or exceeds <see cref="P:MessagePack.MessagePackSecurity.MaximumObjectGraphDepth" />.</exception>
		/// <remarks>
		/// Rather than wrap the body of every <see cref="M:MessagePack.Formatters.IMessagePackFormatter`1.Deserialize(MessagePack.MessagePackReader@,MessagePack.MessagePackSerializerOptions)" /> method,
		/// this should wrap *calls* to these methods. They need not appear in pure "thunk" methods that simply delegate the deserialization to another formatter.
		/// In this way, we can avoid repeatedly incrementing and decrementing the counter when deserializing each element of a collection.
		/// </remarks>
		// Token: 0x0600010F RID: 271 RVA: 0x00007AF8 File Offset: 0x00005CF8
		public void DepthStep(ref MessagePackReader reader)
		{
			if (reader.Depth >= this.MaximumObjectGraphDepth)
			{
				throw new InsufficientExecutionStackException(string.Format("This msgpack sequence has an object graph that exceeds the maximum depth allowed of {0}.", this.MaximumObjectGraphDepth));
			}
			int depth = reader.Depth;
			reader.Depth = checked(depth + 1);
		}

		/// <summary>
		/// Returns a hash collision resistant equality comparer.
		/// </summary>
		/// <returns>A hash collision resistant equality comparer.</returns>
		// Token: 0x06000110 RID: 272 RVA: 0x00007B3E File Offset: 0x00005D3E
		protected virtual IEqualityComparer GetHashCollisionResistantEqualityComparer()
		{
			return (IEqualityComparer)this.GetHashCollisionResistantEqualityComparer<object>();
		}

		/// <summary>
		/// Creates a new instance that is a copy of this one.
		/// </summary>
		/// <remarks>
		/// Derived types should override this method to instantiate their own derived type.
		/// </remarks>
		// Token: 0x06000111 RID: 273 RVA: 0x00007B4B File Offset: 0x00005D4B
		protected virtual MessagePackSecurity Clone()
		{
			return new MessagePackSecurity(this);
		}

		/// <summary>
		/// Gets an instance preconfigured with settings that omit all protections. Useful for deserializing fully-trusted and valid msgpack sequences.
		/// </summary>
		// Token: 0x040000A3 RID: 163
		public static readonly MessagePackSecurity TrustedData = new MessagePackSecurity();

		/// <summary>
		/// Gets an instance preconfigured with protections applied with reasonable settings for deserializing untrusted msgpack sequences.
		/// </summary>
		// Token: 0x040000A4 RID: 164
		public static readonly MessagePackSecurity UntrustedData = new MessagePackSecurity
		{
			HashCollisionResistant = true,
			MaximumObjectGraphDepth = 500
		};

		// Token: 0x040000A5 RID: 165
		private readonly MessagePackSecurity.ObjectFallbackEqualityComparer objectFallbackEqualityComparer;

		/// <summary>
		/// A hash collision resistant implementation of <see cref="T:System.Collections.Generic.IEqualityComparer`1" />.
		/// </summary>
		/// <typeparam name="T">The type of key that will be hashed.</typeparam>
		// Token: 0x02000135 RID: 309
		private class CollisionResistantHasher<T> : IEqualityComparer<T>, IEqualityComparer
		{
			// Token: 0x06000662 RID: 1634 RVA: 0x0001EF0E File Offset: 0x0001D10E
			public bool Equals(T x, T y)
			{
				return EqualityComparer<T>.Default.Equals(x, y);
			}

			// Token: 0x06000663 RID: 1635 RVA: 0x0001EF1C File Offset: 0x0001D11C
			bool IEqualityComparer.Equals(object x, object y)
			{
				return ((IEqualityComparer)EqualityComparer<T>.Default).Equals(x, y);
			}

			// Token: 0x06000664 RID: 1636 RVA: 0x0001EF2A File Offset: 0x0001D12A
			public int GetHashCode(object obj)
			{
				return this.GetHashCode((T)((object)obj));
			}

			// Token: 0x06000665 RID: 1637 RVA: 0x0001EF38 File Offset: 0x0001D138
			public virtual int GetHashCode(T value)
			{
				return HashCode.Combine<T>(value);
			}

			// Token: 0x04000266 RID: 614
			internal static readonly MessagePackSecurity.CollisionResistantHasher<T> Instance = new MessagePackSecurity.CollisionResistantHasher<T>();
		}

		/// <summary>
		/// A special hash-resistent equality comparer that defers picking the actual implementation
		/// till it can check the runtime type of each value to be hashed.
		/// </summary>
		// Token: 0x02000136 RID: 310
		private class ObjectFallbackEqualityComparer : IEqualityComparer<object>, IEqualityComparer
		{
			// Token: 0x06000668 RID: 1640 RVA: 0x0001EF54 File Offset: 0x0001D154
			internal ObjectFallbackEqualityComparer(MessagePackSecurity security)
			{
				if (security == null)
				{
					throw new ArgumentNullException("security");
				}
				this.security = security;
			}

			// Token: 0x06000669 RID: 1641 RVA: 0x0001EF83 File Offset: 0x0001D183
			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return EqualityComparer<object>.Default.Equals(x, y);
			}

			// Token: 0x0600066A RID: 1642 RVA: 0x0001EF91 File Offset: 0x0001D191
			bool IEqualityComparer.Equals(object x, object y)
			{
				return ((IEqualityComparer)EqualityComparer<object>.Default).Equals(x, y);
			}

			// Token: 0x0600066B RID: 1643 RVA: 0x0001EFA0 File Offset: 0x0001D1A0
			public int GetHashCode(object value)
			{
				if (value == null)
				{
					return 0;
				}
				Type type = value.GetType();
				if (type == typeof(object))
				{
					return value.GetHashCode();
				}
				IEqualityComparer equalityComparer;
				if (!this.equalityComparerCache.TryGetValue(type, out equalityComparer))
				{
					try
					{
						equalityComparer = (IEqualityComparer)MessagePackSecurity.ObjectFallbackEqualityComparer.GetHashCollisionResistantEqualityComparerOpenGenericMethod.Value.MakeGenericMethod(new Type[]
						{
							type
						}).Invoke(this.security, Array.Empty<object>());
					}
					catch (TargetInvocationException ex)
					{
						ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
					}
					this.equalityComparerCache.TryAdd(type, equalityComparer);
				}
				return equalityComparer.GetHashCode(value);
			}

			// Token: 0x04000267 RID: 615
			private static readonly Lazy<MethodInfo> GetHashCollisionResistantEqualityComparerOpenGenericMethod = new Lazy<MethodInfo>(() => typeof(MessagePackSecurity).GetTypeInfo().DeclaredMethods.Single((MethodInfo m) => m.Name == "GetHashCollisionResistantEqualityComparer" && m.IsGenericMethod));

			// Token: 0x04000268 RID: 616
			private readonly MessagePackSecurity security;

			// Token: 0x04000269 RID: 617
			private readonly ThreadsafeTypeKeyHashTable<IEqualityComparer> equalityComparerCache = new ThreadsafeTypeKeyHashTable<IEqualityComparer>(4, 0.75f);
		}

		// Token: 0x02000137 RID: 311
		private class UInt64EqualityComparer : MessagePackSecurity.CollisionResistantHasher<ulong>
		{
			// Token: 0x0600066D RID: 1645 RVA: 0x0001F068 File Offset: 0x0001D268
			public override int GetHashCode(ulong value)
			{
				return HashCode.Combine<uint, uint>(checked((uint)(value >> 32)), (uint)value);
			}

			// Token: 0x0400026A RID: 618
			internal new static readonly MessagePackSecurity.UInt64EqualityComparer Instance = new MessagePackSecurity.UInt64EqualityComparer();
		}

		// Token: 0x02000138 RID: 312
		private class Int64EqualityComparer : MessagePackSecurity.CollisionResistantHasher<long>
		{
			// Token: 0x06000670 RID: 1648 RVA: 0x0001F08A File Offset: 0x0001D28A
			public override int GetHashCode(long value)
			{
				return HashCode.Combine<int, int>(checked((int)(value >> 32)), (int)value);
			}

			// Token: 0x0400026B RID: 619
			internal new static readonly MessagePackSecurity.Int64EqualityComparer Instance = new MessagePackSecurity.Int64EqualityComparer();
		}

		// Token: 0x02000139 RID: 313
		private class SingleEqualityComparer : MessagePackSecurity.CollisionResistantHasher<float>
		{
			// Token: 0x06000673 RID: 1651 RVA: 0x0001F0AC File Offset: 0x0001D2AC
			public unsafe override int GetHashCode(float value)
			{
				if (value == 0f)
				{
					return HashCode.Combine<int>(0);
				}
				if (float.IsNaN(value))
				{
					value = float.NaN;
				}
				return *(int*)(&value);
			}

			// Token: 0x0400026C RID: 620
			internal new static readonly MessagePackSecurity.SingleEqualityComparer Instance = new MessagePackSecurity.SingleEqualityComparer();
		}

		// Token: 0x0200013A RID: 314
		private class DoubleEqualityComparer : MessagePackSecurity.CollisionResistantHasher<double>
		{
			// Token: 0x06000676 RID: 1654 RVA: 0x0001F0E4 File Offset: 0x0001D2E4
			public unsafe override int GetHashCode(double value)
			{
				if (value == 0.0)
				{
					return HashCode.Combine<int>(0);
				}
				if (double.IsNaN(value))
				{
					value = double.NaN;
				}
				long num = *(long*)(&value);
				return HashCode.Combine<int, int>(checked((int)(num >> 32)), (int)num);
			}

			// Token: 0x0400026D RID: 621
			internal new static readonly MessagePackSecurity.DoubleEqualityComparer Instance = new MessagePackSecurity.DoubleEqualityComparer();
		}

		// Token: 0x0200013B RID: 315
		private class GuidEqualityComparer : MessagePackSecurity.CollisionResistantHasher<Guid>
		{
			// Token: 0x06000679 RID: 1657 RVA: 0x0001F13C File Offset: 0x0001D33C
			public unsafe override int GetHashCode(Guid value)
			{
				HashCode hashCode = default(HashCode);
				int* ptr = (int*)(&value);
				checked
				{
					for (int i = 0; i < sizeof(Guid) / 4; i++)
					{
						hashCode.Add<int>(unchecked(ptr[i]));
					}
					return hashCode.ToHashCode();
				}
			}

			// Token: 0x0400026E RID: 622
			internal new static readonly MessagePackSecurity.GuidEqualityComparer Instance = new MessagePackSecurity.GuidEqualityComparer();
		}

		// Token: 0x0200013C RID: 316
		private class StringEqualityComparer : MessagePackSecurity.CollisionResistantHasher<string>
		{
			// Token: 0x0600067C RID: 1660 RVA: 0x0001F194 File Offset: 0x0001D394
			public override int GetHashCode(string value)
			{
				HashCode hashCode = default(HashCode);
				checked
				{
					for (int i = 0; i < value.Length; i++)
					{
						hashCode.Add<char>(value[i]);
					}
					return hashCode.ToHashCode();
				}
			}

			// Token: 0x0400026F RID: 623
			internal new static readonly MessagePackSecurity.StringEqualityComparer Instance = new MessagePackSecurity.StringEqualityComparer();
		}

		// Token: 0x0200013D RID: 317
		private class DateTimeEqualityComparer : MessagePackSecurity.CollisionResistantHasher<DateTime>
		{
			// Token: 0x0600067F RID: 1663 RVA: 0x0001F1E3 File Offset: 0x0001D3E3
			public override int GetHashCode(DateTime value)
			{
				return HashCode.Combine<int, int, DateTimeKind>(checked((int)(value.Ticks >> 32)), (int)value.Ticks, value.Kind);
			}

			// Token: 0x04000270 RID: 624
			internal new static readonly MessagePackSecurity.DateTimeEqualityComparer Instance = new MessagePackSecurity.DateTimeEqualityComparer();
		}

		// Token: 0x0200013E RID: 318
		private class DateTimeOffsetEqualityComparer : MessagePackSecurity.CollisionResistantHasher<DateTimeOffset>
		{
			// Token: 0x06000682 RID: 1666 RVA: 0x0001F218 File Offset: 0x0001D418
			public override int GetHashCode(DateTimeOffset value)
			{
				return HashCode.Combine<int, int>(checked((int)(value.UtcTicks >> 32)), (int)value.UtcTicks);
			}

			// Token: 0x04000271 RID: 625
			internal new static readonly MessagePackSecurity.DateTimeOffsetEqualityComparer Instance = new MessagePackSecurity.DateTimeOffsetEqualityComparer();
		}
	}
}
