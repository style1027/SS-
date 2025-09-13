using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MessagePack.Formatters
{
	/// <summary>
	/// Provides general helpers for creating collections (including dictionaries).
	/// </summary>
	/// <typeparam name="TCollection">The concrete type of collection to create.</typeparam>
	/// <typeparam name="TEqualityComparer">The type of equality comparer that we would hope to pass into the collection's constructor.</typeparam>
	// Token: 0x020000F3 RID: 243
	internal static class CollectionHelpers<TCollection, TEqualityComparer> where TCollection : new()
	{
		/// <summary>
		/// Initializes static members of the <see cref="T:MessagePack.Formatters.CollectionHelpers`2" /> class.
		/// </summary>
		/// <remarks>
		/// Initializes a delegate that is optimized to create a collection of a given size and using the given equality comparer, if possible.
		/// </remarks>
		// Token: 0x0600055A RID: 1370 RVA: 0x0001A4F0 File Offset: 0x000186F0
		static CollectionHelpers()
		{
			ConstructorInfo constructor = typeof(TCollection).GetConstructor(new Type[]
			{
				typeof(int),
				typeof(TEqualityComparer)
			});
			if (constructor != null)
			{
				ParameterExpression parameterExpression;
				ParameterExpression parameterExpression2;
				CollectionHelpers<TCollection, TEqualityComparer>.collectionCreator = Expression.Lambda<Func<int, TEqualityComparer, TCollection>>(Expression.New(constructor, new Expression[]
				{
					parameterExpression,
					parameterExpression2
				}), new ParameterExpression[]
				{
					parameterExpression,
					parameterExpression2
				}).Compile();
			}
		}

		/// <summary>
		/// Initializes a new instance of the <typeparamref name="TCollection" /> collection.
		/// </summary>
		/// <param name="count">The number of elements the collection should be prepared to receive.</param>
		/// <param name="equalityComparer">The equality comparer to initialize the collection with.</param>
		/// <returns>The newly initialized collection.</returns>
		/// <remarks>
		/// Use of the <paramref name="count" /> and <paramref name="equalityComparer" /> are a best effort.
		/// If we can't find a constructor on the collection in the expected shape, we'll just instantiate the collection with its default constructor.
		/// </remarks>
		// Token: 0x0600055B RID: 1371 RVA: 0x0001A591 File Offset: 0x00018791
		internal static TCollection CreateHashCollection(int count, TEqualityComparer equalityComparer)
		{
			if (CollectionHelpers<TCollection, TEqualityComparer>.collectionCreator == null)
			{
				return Activator.CreateInstance<TCollection>();
			}
			return CollectionHelpers<TCollection, TEqualityComparer>.collectionCreator(count, equalityComparer);
		}

		/// <summary>
		/// The delegate that will create the collection, if the typical (int count, IEqualityComparer{T} equalityComparer) constructor was found.
		/// </summary>
		// Token: 0x040001E4 RID: 484
		private static Func<int, TEqualityComparer, TCollection> collectionCreator;
	}
}
