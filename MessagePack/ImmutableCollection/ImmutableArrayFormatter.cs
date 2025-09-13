using System;
using System.Collections.Immutable;
using MessagePack.Formatters;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200006A RID: 106
	public class ImmutableArrayFormatter<T> : IMessagePackFormatter<ImmutableArray<T>>, IMessagePackFormatter
	{
		// Token: 0x06000348 RID: 840 RVA: 0x00015FE0 File Offset: 0x000141E0
		public void Serialize(ref MessagePackWriter writer, ImmutableArray<T> value, MessagePackSerializerOptions options)
		{
			if (value.IsDefault)
			{
				writer.WriteNil();
				return;
			}
			if (value.IsEmpty)
			{
				writer.WriteArrayHeader(0);
				return;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			writer.WriteArrayHeader(value.Length);
			foreach (T value2 in value)
			{
				formatterWithVerify.Serialize(ref writer, value2, options);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001604C File Offset: 0x0001424C
		public ImmutableArray<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(ImmutableArray<T>);
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return ImmutableArray<T>.Empty;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			ImmutableArray<T>.Builder builder = ImmutableArray.CreateBuilder<T>(num);
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						builder.Add(formatterWithVerify.Deserialize(ref reader, options));
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return builder.MoveToImmutable();
			}
		}
	}
}
