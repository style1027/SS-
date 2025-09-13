using System;
using System.Buffers;
using System.Collections.Generic;
using Nerdbank.Streams;

namespace MessagePack.Formatters
{
	// Token: 0x020000D2 RID: 210
	public abstract class CollectionFormatterBase<TElement, TIntermediate, TEnumerator, TCollection> : IMessagePackFormatter<TCollection>, IMessagePackFormatter where TEnumerator : IEnumerator<TElement> where TCollection : IEnumerable<TElement>
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x00019558 File Offset: 0x00017758
		public void Serialize(ref MessagePackWriter writer, TCollection value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<TElement> formatterWithVerify = options.Resolver.GetFormatterWithVerify<TElement>();
			TElement[] array = value as TElement[];
			if (array != null)
			{
				writer.WriteArrayHeader(array.Length);
				foreach (TElement value2 in array)
				{
					writer.CancellationToken.ThrowIfCancellationRequested();
					formatterWithVerify.Serialize(ref writer, value2, options);
				}
				return;
			}
			int? count = this.GetCount(value);
			if (count != null)
			{
				writer.WriteArrayHeader(count.Value);
				using (TEnumerator sourceEnumerator = this.GetSourceEnumerator(value))
				{
					while (sourceEnumerator.MoveNext())
					{
						writer.CancellationToken.ThrowIfCancellationRequested();
						formatterWithVerify.Serialize(ref writer, sourceEnumerator.Current, options);
					}
					return;
				}
			}
			checked
			{
				using (SequencePool.Rental rental = options.SequencePool.Rent())
				{
					Sequence<byte> value3 = rental.Value;
					MessagePackWriter messagePackWriter = writer.Clone(value3);
					int num = 0;
					using (TEnumerator sourceEnumerator2 = this.GetSourceEnumerator(value))
					{
						while (sourceEnumerator2.MoveNext())
						{
							writer.CancellationToken.ThrowIfCancellationRequested();
							num++;
							formatterWithVerify.Serialize(ref messagePackWriter, sourceEnumerator2.Current, options);
						}
					}
					messagePackWriter.Flush();
					writer.WriteArrayHeader(num);
					ReadOnlySequence<byte> asReadOnlySequence = value3.AsReadOnlySequence;
					writer.WriteRaw(asReadOnlySequence);
				}
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00019720 File Offset: 0x00017920
		public TCollection Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(TCollection);
			}
			IMessagePackFormatter<TElement> formatterWithVerify = options.Resolver.GetFormatterWithVerify<TElement>();
			int num = reader.ReadArrayHeader();
			TIntermediate tintermediate = this.Create(num, options);
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						this.Add(tintermediate, i, formatterWithVerify.Deserialize(ref reader, options), options);
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return this.Complete(tintermediate);
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000197C4 File Offset: 0x000179C4
		protected virtual int? GetCount(TCollection sequence)
		{
			ICollection<TElement> collection = sequence as ICollection<TElement>;
			if (collection != null)
			{
				return new int?(collection.Count);
			}
			IReadOnlyCollection<TElement> readOnlyCollection = sequence as IReadOnlyCollection<TElement>;
			if (readOnlyCollection != null)
			{
				return new int?(readOnlyCollection.Count);
			}
			return null;
		}

		// Token: 0x060004D4 RID: 1236
		protected abstract TEnumerator GetSourceEnumerator(TCollection source);

		// Token: 0x060004D5 RID: 1237
		protected abstract TIntermediate Create(int count, MessagePackSerializerOptions options);

		// Token: 0x060004D6 RID: 1238
		protected abstract void Add(TIntermediate collection, int index, TElement value, MessagePackSerializerOptions options);

		// Token: 0x060004D7 RID: 1239
		protected abstract TCollection Complete(TIntermediate intermediateCollection);
	}
}
