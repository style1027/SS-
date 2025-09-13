using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace MessagePack.Internal
{
	/// <remarks>
	/// This code is used by dynamically generated code as well as AOT generated code,
	/// and thus must be public for the "C# generated and compiled into saved assembly" scenario.
	/// </remarks>
	// Token: 0x0200004F RID: 79
	public class AutomataDictionary : IEnumerable<KeyValuePair<string, int>>, IEnumerable
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000EF54 File Offset: 0x0000D154
		public AutomataDictionary()
		{
			this.root = new AutomataDictionary.AutomataNode(0UL);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000EF6C File Offset: 0x0000D16C
		public void Add(string str, int value)
		{
			ReadOnlySpan<byte> readOnlySpan = Encoding.UTF8.GetBytes(str);
			AutomataDictionary.AutomataNode automataNode = this.root;
			while (readOnlySpan.Length > 0)
			{
				ulong key = AutomataKeyGen.GetKey(ref readOnlySpan);
				if (readOnlySpan.Length == 0)
				{
					automataNode = automataNode.Add(key, value, str);
				}
				else
				{
					automataNode = automataNode.Add(key);
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000EFC2 File Offset: 0x0000D1C2
		public bool TryGetValue(in ReadOnlySequence<byte> bytes, out int value)
		{
			return this.TryGetValue(bytes.ToArray<byte>(), out value);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000EFD8 File Offset: 0x0000D1D8
		public bool TryGetValue(ReadOnlySpan<byte> bytes, out int value)
		{
			AutomataDictionary.AutomataNode automataNode = this.root;
			while (bytes.Length > 0 && automataNode != null)
			{
				automataNode = automataNode.SearchNext(ref bytes);
			}
			if (automataNode == null)
			{
				value = -1;
				return false;
			}
			value = automataNode.Value;
			return true;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000F018 File Offset: 0x0000D218
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			AutomataDictionary.ToStringCore(this.root.YieldChildren(), stringBuilder, 0);
			return stringBuilder.ToString();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000F044 File Offset: 0x0000D244
		private static void ToStringCore(IEnumerable<AutomataDictionary.AutomataNode> nexts, StringBuilder sb, int depth)
		{
			checked
			{
				foreach (AutomataDictionary.AutomataNode automataNode in nexts)
				{
					if (depth != 0)
					{
						sb.Append(' ', depth * 2);
					}
					sb.Append("[" + automataNode.Key.ToString() + "]");
					if (automataNode.Value != -1)
					{
						sb.Append("(" + automataNode.OriginalKey + ")");
						sb.Append(" = ");
						sb.Append(automataNode.Value);
					}
					sb.AppendLine();
					AutomataDictionary.ToStringCore(automataNode.YieldChildren(), sb, depth + 1);
				}
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000F110 File Offset: 0x0000D310
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000F118 File Offset: 0x0000D318
		public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
		{
			return AutomataDictionary.YieldCore(this.root.YieldChildren()).GetEnumerator();
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000F12F File Offset: 0x0000D32F
		private static IEnumerable<KeyValuePair<string, int>> YieldCore(IEnumerable<AutomataDictionary.AutomataNode> nexts)
		{
			foreach (AutomataDictionary.AutomataNode item in nexts)
			{
				if (item.Value != -1)
				{
					yield return new KeyValuePair<string, int>(item.OriginalKey, item.Value);
				}
				foreach (KeyValuePair<string, int> keyValuePair in AutomataDictionary.YieldCore(item.YieldChildren()))
				{
					yield return keyValuePair;
				}
				IEnumerator<KeyValuePair<string, int>> enumerator2 = null;
				item = null;
			}
			IEnumerator<AutomataDictionary.AutomataNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000F13F File Offset: 0x0000D33F
		public void EmitMatch(ILGenerator il, LocalBuilder bytesSpan, LocalBuilder key, Action<KeyValuePair<string, int>> onFound, Action onNotFound)
		{
			this.root.EmitSearchNext(il, bytesSpan, key, onFound, onNotFound);
		}

		// Token: 0x0400014E RID: 334
		private readonly AutomataDictionary.AutomataNode root;

		// Token: 0x02000168 RID: 360
		private class AutomataNode : IComparable<AutomataDictionary.AutomataNode>
		{
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0002079B File Offset: 0x0001E99B
			public bool HasChildren
			{
				get
				{
					return this.count != 0;
				}
			}

			// Token: 0x060006D4 RID: 1748 RVA: 0x000207A6 File Offset: 0x0001E9A6
			public AutomataNode(ulong key)
			{
				this.Key = key;
				this.Value = -1;
				this.nexts = Array.Empty<AutomataDictionary.AutomataNode>();
				this.nextKeys = Array.Empty<ulong>();
				this.count = 0;
				this.OriginalKey = null;
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x000207E0 File Offset: 0x0001E9E0
			public AutomataDictionary.AutomataNode Add(ulong key)
			{
				int num = Array.BinarySearch<ulong>(this.nextKeys, 0, this.count, key);
				checked
				{
					if (num < 0)
					{
						if (this.nexts.Length == this.count)
						{
							Array.Resize<AutomataDictionary.AutomataNode>(ref this.nexts, (this.count == 0) ? 4 : (this.count * 2));
							Array.Resize<ulong>(ref this.nextKeys, (this.count == 0) ? 4 : (this.count * 2));
						}
						this.count++;
						AutomataDictionary.AutomataNode automataNode = new AutomataDictionary.AutomataNode(key);
						this.nexts[this.count - 1] = automataNode;
						this.nextKeys[this.count - 1] = key;
						Array.Sort<AutomataDictionary.AutomataNode>(this.nexts, 0, this.count);
						Array.Sort<ulong>(this.nextKeys, 0, this.count);
						return automataNode;
					}
					return this.nexts[num];
				}
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x000208B7 File Offset: 0x0001EAB7
			public AutomataDictionary.AutomataNode Add(ulong key, int value, string originalKey)
			{
				AutomataDictionary.AutomataNode automataNode = this.Add(key);
				automataNode.Value = value;
				automataNode.OriginalKey = originalKey;
				return automataNode;
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x000208D0 File Offset: 0x0001EAD0
			public AutomataDictionary.AutomataNode SearchNext(ref ReadOnlySpan<byte> value)
			{
				ulong key = AutomataKeyGen.GetKey(ref value);
				checked
				{
					if (this.count < 4)
					{
						for (int i = 0; i < this.count; i++)
						{
							if (this.nextKeys[i] == key)
							{
								return this.nexts[i];
							}
						}
					}
					else
					{
						int num = AutomataDictionary.AutomataNode.BinarySearch(this.nextKeys, 0, this.count, key);
						if (num >= 0)
						{
							return this.nexts[num];
						}
					}
					return null;
				}
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x00020938 File Offset: 0x0001EB38
			internal static int BinarySearch(ulong[] array, int index, int length, ulong value)
			{
				int i = index;
				checked
				{
					int num = index + length - 1;
					while (i <= num)
					{
						int num2 = i + (num - i >> 1);
						ulong num3 = array[num2];
						int num4;
						if (num3 < value)
						{
							num4 = -1;
						}
						else if (num3 > value)
						{
							num4 = 1;
						}
						else
						{
							num4 = 0;
						}
						if (num4 == 0)
						{
							return num2;
						}
						if (num4 < 0)
						{
							i = num2 + 1;
						}
						else
						{
							num = num2 - 1;
						}
					}
					return ~i;
				}
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x0002098B File Offset: 0x0001EB8B
			public int CompareTo(AutomataDictionary.AutomataNode other)
			{
				return this.Key.CompareTo(other.Key);
			}

			// Token: 0x060006DA RID: 1754 RVA: 0x0002099E File Offset: 0x0001EB9E
			public IEnumerable<AutomataDictionary.AutomataNode> YieldChildren()
			{
				int num;
				for (int i = 0; i < this.count; i = checked(num + 1))
				{
					yield return this.nexts[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060006DB RID: 1755 RVA: 0x000209AE File Offset: 0x0001EBAE
			public void EmitSearchNext(ILGenerator il, LocalBuilder bytesSpan, LocalBuilder key, Action<KeyValuePair<string, int>> onFound, Action onNotFound)
			{
				il.EmitLdloca(bytesSpan);
				il.EmitCall(AutomataKeyGen.GetKeyMethod);
				il.EmitStloc(key);
				AutomataDictionary.AutomataNode.EmitSearchNextCore(il, bytesSpan, key, onFound, onNotFound, this.nexts, this.count);
			}

			// Token: 0x060006DC RID: 1756 RVA: 0x000209E4 File Offset: 0x0001EBE4
			private static void EmitSearchNextCore(ILGenerator il, LocalBuilder bytesSpan, LocalBuilder key, Action<KeyValuePair<string, int>> onFound, Action onNotFound, AutomataDictionary.AutomataNode[] nexts, int count)
			{
				checked
				{
					if (count < 4)
					{
						AutomataDictionary.AutomataNode[] array = (from x in nexts.Take(count)
						where x.Value != -1
						select x).ToArray<AutomataDictionary.AutomataNode>();
						AutomataDictionary.AutomataNode[] array2 = (from x in nexts.Take(count)
						where x.HasChildren
						select x).ToArray<AutomataDictionary.AutomataNode>();
						Label label = il.DefineLabel();
						Label label2 = il.DefineLabel();
						il.EmitLdloca(bytesSpan);
						il.EmitCall(typeof(ReadOnlySpan<byte>).GetRuntimeProperty("Length").GetMethod);
						if (array2.Length != 0 && array.Length == 0)
						{
							il.Emit(OpCodes.Brfalse, label2);
						}
						else
						{
							il.Emit(OpCodes.Brtrue, label);
						}
						Label[] array3 = (from _ in Enumerable.Range(0, Math.Max(array.Length - 1, 0))
						select il.DefineLabel()).ToArray<Label>();
						for (int i = 0; i < array.Length; i++)
						{
							Label label3 = il.DefineLabel();
							if (i != 0)
							{
								il.MarkLabel(array3[i - 1]);
							}
							il.EmitLdloc(key);
							il.EmitULong(array[i].Key);
							il.Emit(OpCodes.Bne_Un, label3);
							onFound(new KeyValuePair<string, int>(array[i].OriginalKey, array[i].Value));
							il.MarkLabel(label3);
							if (i != array.Length - 1)
							{
								il.Emit(OpCodes.Br, array3[i]);
							}
							else
							{
								onNotFound();
							}
						}
						il.MarkLabel(label);
						Label[] array4 = (from _ in Enumerable.Range(0, Math.Max(array2.Length - 1, 0))
						select il.DefineLabel()).ToArray<Label>();
						for (int j = 0; j < array2.Length; j++)
						{
							Label label4 = il.DefineLabel();
							if (j != 0)
							{
								il.MarkLabel(array4[j - 1]);
							}
							il.EmitLdloc(key);
							il.EmitULong(array2[j].Key);
							il.Emit(OpCodes.Bne_Un, label4);
							array2[j].EmitSearchNext(il, bytesSpan, key, onFound, onNotFound);
							il.MarkLabel(label4);
							if (j != array2.Length - 1)
							{
								il.Emit(OpCodes.Br, array4[j]);
							}
							else
							{
								onNotFound();
							}
						}
						il.MarkLabel(label2);
						onNotFound();
						return;
					}
					int num = count / 2;
					ulong key2 = nexts[num].Key;
					AutomataDictionary.AutomataNode[] array5 = nexts.Take(count).Take(num).ToArray<AutomataDictionary.AutomataNode>();
					AutomataDictionary.AutomataNode[] array6 = nexts.Take(count).Skip(num).ToArray<AutomataDictionary.AutomataNode>();
					Label label5 = il.DefineLabel();
					il.EmitLdloc(key);
					il.EmitULong(key2);
					il.Emit(OpCodes.Bge_Un, label5);
					AutomataDictionary.AutomataNode.EmitSearchNextCore(il, bytesSpan, key, onFound, onNotFound, array5, array5.Length);
					il.MarkLabel(label5);
					AutomataDictionary.AutomataNode.EmitSearchNextCore(il, bytesSpan, key, onFound, onNotFound, array6, array6.Length);
				}
			}

			// Token: 0x040002B9 RID: 697
			internal ulong Key;

			// Token: 0x040002BA RID: 698
			internal int Value;

			// Token: 0x040002BB RID: 699
			internal string OriginalKey;

			// Token: 0x040002BC RID: 700
			private AutomataDictionary.AutomataNode[] nexts;

			// Token: 0x040002BD RID: 701
			private ulong[] nextKeys;

			// Token: 0x040002BE RID: 702
			private int count;
		}
	}
}
