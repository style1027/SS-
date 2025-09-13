using System;

namespace OpenTK.Graphics
{
	// Token: 0x020001B8 RID: 440
	public class GraphicsMode : IEquatable<GraphicsMode>
	{
		// Token: 0x06000BE7 RID: 3047 RVA: 0x00027264 File Offset: 0x00025464
		internal GraphicsMode(GraphicsMode mode) : this(mode.ColorFormat, mode.Depth, mode.Stencil, mode.Samples, mode.AccumulatorFormat, mode.Buffers, mode.Stereo)
		{
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00027298 File Offset: 0x00025498
		internal GraphicsMode(IntPtr? index, ColorFormat color, int depth, int stencil, int samples, ColorFormat accum, int buffers, bool stereo)
		{
			if (depth < 0)
			{
				throw new ArgumentOutOfRangeException("depth", "Must be greater than, or equal to zero.");
			}
			if (stencil < 0)
			{
				throw new ArgumentOutOfRangeException("stencil", "Must be greater than, or equal to zero.");
			}
			if (buffers < 0)
			{
				throw new ArgumentOutOfRangeException("buffers", "Must be greater than, or equal to zero.");
			}
			if (samples < 0)
			{
				throw new ArgumentOutOfRangeException("samples", "Must be greater than, or equal to zero.");
			}
			this.Index = index;
			this.ColorFormat = color;
			this.Depth = depth;
			this.Stencil = stencil;
			this.Samples = samples;
			this.AccumulatorFormat = accum;
			this.Buffers = buffers;
			this.Stereo = stereo;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00027348 File Offset: 0x00025548
		public GraphicsMode() : this(GraphicsMode.Default)
		{
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00027358 File Offset: 0x00025558
		public GraphicsMode(ColorFormat color) : this(color, GraphicsMode.Default.Depth, GraphicsMode.Default.Stencil, GraphicsMode.Default.Samples, GraphicsMode.Default.AccumulatorFormat, GraphicsMode.Default.Buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x000273A8 File Offset: 0x000255A8
		public GraphicsMode(ColorFormat color, int depth) : this(color, depth, GraphicsMode.Default.Stencil, GraphicsMode.Default.Samples, GraphicsMode.Default.AccumulatorFormat, GraphicsMode.Default.Buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x000273E4 File Offset: 0x000255E4
		public GraphicsMode(ColorFormat color, int depth, int stencil) : this(color, depth, stencil, GraphicsMode.Default.Samples, GraphicsMode.Default.AccumulatorFormat, GraphicsMode.Default.Buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00027418 File Offset: 0x00025618
		public GraphicsMode(ColorFormat color, int depth, int stencil, int samples) : this(color, depth, stencil, samples, GraphicsMode.Default.AccumulatorFormat, GraphicsMode.Default.Buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00027444 File Offset: 0x00025644
		public GraphicsMode(ColorFormat color, int depth, int stencil, int samples, ColorFormat accum) : this(color, depth, stencil, samples, accum, GraphicsMode.Default.Buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00027468 File Offset: 0x00025668
		public GraphicsMode(ColorFormat color, int depth, int stencil, int samples, ColorFormat accum, int buffers) : this(color, depth, stencil, samples, accum, buffers, GraphicsMode.Default.Stereo)
		{
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00027484 File Offset: 0x00025684
		public GraphicsMode(ColorFormat color, int depth, int stencil, int samples, ColorFormat accum, int buffers, bool stereo) : this(null, color, depth, stencil, samples, accum, buffers, stereo)
		{
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x000274AC File Offset: 0x000256AC
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x000274B4 File Offset: 0x000256B4
		public IntPtr? Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x000274C0 File Offset: 0x000256C0
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x000274C8 File Offset: 0x000256C8
		public ColorFormat ColorFormat
		{
			get
			{
				return this.color_format;
			}
			private set
			{
				this.color_format = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000274D4 File Offset: 0x000256D4
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x000274DC File Offset: 0x000256DC
		public ColorFormat AccumulatorFormat
		{
			get
			{
				return this.accumulator_format;
			}
			private set
			{
				this.accumulator_format = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x000274E8 File Offset: 0x000256E8
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x000274F0 File Offset: 0x000256F0
		public int Depth
		{
			get
			{
				return this.depth;
			}
			private set
			{
				this.depth = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x000274FC File Offset: 0x000256FC
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00027504 File Offset: 0x00025704
		public int Stencil
		{
			get
			{
				return this.stencil;
			}
			private set
			{
				this.stencil = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00027510 File Offset: 0x00025710
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00027518 File Offset: 0x00025718
		public int Samples
		{
			get
			{
				return this.samples;
			}
			private set
			{
				this.samples = MathHelper.Clamp(value, 0, 64);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x0002752C File Offset: 0x0002572C
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x00027534 File Offset: 0x00025734
		public bool Stereo
		{
			get
			{
				return this.stereo;
			}
			private set
			{
				this.stereo = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00027540 File Offset: 0x00025740
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00027548 File Offset: 0x00025748
		public int Buffers
		{
			get
			{
				return this.buffers;
			}
			private set
			{
				this.buffers = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00027554 File Offset: 0x00025754
		public static GraphicsMode Default
		{
			get
			{
				GraphicsMode result;
				lock (GraphicsMode.SyncRoot)
				{
					if (GraphicsMode.defaultMode == null)
					{
						GraphicsMode.defaultMode = new GraphicsMode(null, 32, 16, 0, 0, 0, 2, false);
					}
					result = GraphicsMode.defaultMode;
				}
				return result;
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x000275BC File Offset: 0x000257BC
		public override string ToString()
		{
			return string.Format("Index: {0}, Color: {1}, Depth: {2}, Stencil: {3}, Samples: {4}, Accum: {5}, Buffers: {6}, Stereo: {7}", new object[]
			{
				this.Index,
				this.ColorFormat,
				this.Depth,
				this.Stencil,
				this.Samples,
				this.AccumulatorFormat,
				this.Buffers,
				this.Stereo
			});
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0002764C File Offset: 0x0002584C
		public override int GetHashCode()
		{
			return this.Index.GetHashCode();
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00027670 File Offset: 0x00025870
		public override bool Equals(object obj)
		{
			return obj is GraphicsMode && this.Equals((GraphicsMode)obj);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00027688 File Offset: 0x00025888
		public bool Equals(GraphicsMode other)
		{
			return this.Index != null && this.Index == other.Index;
		}

		// Token: 0x0400120F RID: 4623
		private ColorFormat color_format;

		// Token: 0x04001210 RID: 4624
		private ColorFormat accumulator_format;

		// Token: 0x04001211 RID: 4625
		private int depth;

		// Token: 0x04001212 RID: 4626
		private int stencil;

		// Token: 0x04001213 RID: 4627
		private int buffers;

		// Token: 0x04001214 RID: 4628
		private int samples;

		// Token: 0x04001215 RID: 4629
		private bool stereo;

		// Token: 0x04001216 RID: 4630
		private IntPtr? index = null;

		// Token: 0x04001217 RID: 4631
		private static GraphicsMode defaultMode;

		// Token: 0x04001218 RID: 4632
		private static readonly object SyncRoot = new object();
	}
}
