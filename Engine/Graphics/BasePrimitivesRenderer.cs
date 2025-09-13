using System;
using System.Collections.Generic;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x0200011E RID: 286
	public class BasePrimitivesRenderer<T1, T2, T3> where T1 : BaseFlatBatch, new() where T2 : BaseTexturedBatch, new() where T3 : BaseFontBatch, new()
	{
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00035806 File Offset: 0x00033A06
		public IEnumerable<T1> FlatBatches
		{
			get
			{
				return this.m_flatBatches;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0003580E File Offset: 0x00033A0E
		public IEnumerable<T2> TexturedBatches
		{
			get
			{
				return this.m_texturedBatches;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00035816 File Offset: 0x00033A16
		public IEnumerable<T3> FontBatches
		{
			get
			{
				return this.m_fontBatches;
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00035854 File Offset: 0x00033A54
		public T1 FindFlatBatch(int layer, DepthStencilState depthStencilState, RasterizerState rasterizerState, BlendState blendState)
		{
			for (LinkedListNode<T1> linkedListNode = this.m_flatBatches.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				T1 value = linkedListNode.Value;
				bool flag = layer == value.Layer && depthStencilState == value.DepthStencilState && rasterizerState == value.RasterizerState && blendState == value.BlendState;
				if (flag)
				{
					bool flag2 = linkedListNode.Previous != null;
					if (flag2)
					{
						this.m_flatBatches.Remove(linkedListNode);
						this.m_flatBatches.AddFirst(linkedListNode);
					}
					return value;
				}
			}
			this.m_sortNeeded |= (this.m_allBatches.Count > 0 && this.m_allBatches[this.m_allBatches.Count - 1].Layer > layer);
			T1 val = Activator.CreateInstance<T1>();
			val.Layer = layer;
			val.DepthStencilState = depthStencilState;
			val.RasterizerState = rasterizerState;
			val.BlendState = blendState;
			this.m_flatBatches.AddFirst(val);
			this.m_allBatches.Add(val);
			return val;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x000359A4 File Offset: 0x00033BA4
		public T2 FindTexturedBatch(Texture2D texture, bool useAlphaTest, int layer, DepthStencilState depthStencilState, RasterizerState rasterizerState, BlendState blendState, SamplerState samplerState)
		{
			bool flag = texture == null;
			if (flag)
			{
				throw new ArgumentNullException("texture");
			}
			for (LinkedListNode<T2> linkedListNode = this.m_texturedBatches.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				T2 value = linkedListNode.Value;
				bool flag2 = texture == value.Texture && useAlphaTest == value.UseAlphaTest && layer == value.Layer && depthStencilState == value.DepthStencilState && rasterizerState == value.RasterizerState && blendState == value.BlendState && samplerState == value.SamplerState;
				if (flag2)
				{
					bool flag3 = linkedListNode.Previous != null;
					if (flag3)
					{
						this.m_texturedBatches.Remove(linkedListNode);
						this.m_texturedBatches.AddFirst(linkedListNode);
					}
					return value;
				}
			}
			this.m_sortNeeded |= (this.m_allBatches.Count > 0 && this.m_allBatches[this.m_allBatches.Count - 1].Layer > layer);
			T2 val = Activator.CreateInstance<T2>();
			val.Layer = layer;
			val.UseAlphaTest = useAlphaTest;
			val.Texture = texture;
			val.SamplerState = samplerState;
			val.DepthStencilState = depthStencilState;
			val.RasterizerState = rasterizerState;
			val.BlendState = blendState;
			this.m_texturedBatches.AddFirst(val);
			this.m_allBatches.Add(val);
			return val;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00035B60 File Offset: 0x00033D60
		public T3 FindFontBatch(BitmapFont font, int layer, DepthStencilState depthStencilState, RasterizerState rasterizerState, BlendState blendState, SamplerState samplerState)
		{
			bool flag = font == null;
			if (flag)
			{
				throw new ArgumentNullException("font");
			}
			for (LinkedListNode<T3> linkedListNode = this.m_fontBatches.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				T3 value = linkedListNode.Value;
				bool flag2 = font == value.Font && layer == value.Layer && depthStencilState == value.DepthStencilState && rasterizerState == value.RasterizerState && blendState == value.BlendState && samplerState == value.SamplerState;
				if (flag2)
				{
					bool flag3 = linkedListNode.Previous != null;
					if (flag3)
					{
						this.m_fontBatches.Remove(linkedListNode);
						this.m_fontBatches.AddFirst(linkedListNode);
					}
					return value;
				}
			}
			this.m_sortNeeded |= (this.m_allBatches.Count > 0 && this.m_allBatches[this.m_allBatches.Count - 1].Layer > layer);
			T3 val = Activator.CreateInstance<T3>();
			val.Layer = layer;
			val.Font = font;
			val.SamplerState = samplerState;
			val.DepthStencilState = depthStencilState;
			val.RasterizerState = rasterizerState;
			val.BlendState = blendState;
			this.m_fontBatches.AddFirst(val);
			this.m_allBatches.Add(val);
			return val;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00035CFF File Offset: 0x00033EFF
		public void Flush(Matrix matrix, bool clearAfterFlush = true, int maxLayer = 2147483647)
		{
			this.Flush(matrix, Vector4.One, clearAfterFlush, maxLayer);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00035D14 File Offset: 0x00033F14
		public void Flush(Matrix matrix, Vector4 color, bool clearAfterFlush = true, int maxLayer = 2147483647)
		{
			bool sortNeeded = this.m_sortNeeded;
			if (sortNeeded)
			{
				this.m_sortNeeded = false;
				this.m_allBatches.Sort(delegate(BaseBatch b1, BaseBatch b2)
				{
					bool flag3 = b1.Layer < b2.Layer;
					int result;
					if (flag3)
					{
						result = -1;
					}
					else
					{
						result = ((b1.Layer > b2.Layer) ? 1 : 0);
					}
					return result;
				});
			}
			foreach (BaseBatch allBatch in this.m_allBatches)
			{
				bool flag = allBatch.Layer > maxLayer;
				if (flag)
				{
					break;
				}
				bool flag2 = !allBatch.IsEmpty();
				if (flag2)
				{
					allBatch.Flush(matrix, color, clearAfterFlush);
				}
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00035DD0 File Offset: 0x00033FD0
		public void Clear()
		{
			foreach (BaseBatch allBatch in this.m_allBatches)
			{
				allBatch.Clear();
			}
		}

		// Token: 0x040004A1 RID: 1185
		public bool m_sortNeeded;

		// Token: 0x040004A2 RID: 1186
		public List<BaseBatch> m_allBatches = new List<BaseBatch>();

		// Token: 0x040004A3 RID: 1187
		public LinkedList<T1> m_flatBatches = new LinkedList<T1>();

		// Token: 0x040004A4 RID: 1188
		public LinkedList<T2> m_texturedBatches = new LinkedList<T2>();

		// Token: 0x040004A5 RID: 1189
		public LinkedList<T3> m_fontBatches = new LinkedList<T3>();
	}
}
