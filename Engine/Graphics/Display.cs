using System;
using System.Diagnostics;

namespace Engine.Graphics
{
	// Token: 0x02000120 RID: 288
	public static class Display
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00036260 File Offset: 0x00034460
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x00036278 File Offset: 0x00034478
		public static bool UseReducedZRange
		{
			get
			{
				return Display.m_useReducedZRange;
			}
			set
			{
				bool flag = value != Display.m_useReducedZRange;
				if (flag)
				{
					Display.m_useReducedZRange = value;
					foreach (GraphicsResource resource in GraphicsResource.m_resources)
					{
						Shader shader = resource as Shader;
						if (shader != null)
						{
							shader.CompileShaders();
						}
					}
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x000362F4 File Offset: 0x000344F4
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x000362FB File Offset: 0x000344FB
		public static Point2 BackbufferSize { get; private set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00036303 File Offset: 0x00034503
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0003630A File Offset: 0x0003450A
		public static Viewport Viewport { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00036312 File Offset: 0x00034512
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x00036319 File Offset: 0x00034519
		public static Rectangle ScissorRectangle { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00036324 File Offset: 0x00034524
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x0003633C File Offset: 0x0003453C
		public static RasterizerState RasterizerState
		{
			get
			{
				return Display.m_rasterizerState;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					throw new ArgumentNullException();
				}
				Display.m_rasterizerState = value;
				value.IsLocked = true;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x00036368 File Offset: 0x00034568
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x00036380 File Offset: 0x00034580
		public static DepthStencilState DepthStencilState
		{
			get
			{
				return Display.m_depthStencilState;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					throw new ArgumentNullException();
				}
				Display.m_depthStencilState = value;
				value.IsLocked = true;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x000363AC File Offset: 0x000345AC
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x000363C4 File Offset: 0x000345C4
		public static BlendState BlendState
		{
			get
			{
				return Display.m_blendState;
			}
			set
			{
				bool flag = value == null;
				if (flag)
				{
					throw new ArgumentNullException();
				}
				Display.m_blendState = value;
				value.IsLocked = true;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x000363F0 File Offset: 0x000345F0
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x00036408 File Offset: 0x00034608
		public static RenderTarget2D RenderTarget
		{
			get
			{
				return Display.m_renderTarget;
			}
			set
			{
				Display.m_renderTarget = value;
				bool flag = value != null;
				if (flag)
				{
					Display.Viewport = new Viewport(0, 0, value.Width, value.Height, 0f, 1f);
					Display.ScissorRectangle = new Rectangle(0, 0, value.Width, value.Height);
				}
				else
				{
					Display.Viewport = new Viewport(0, 0, Display.BackbufferSize.X, Display.BackbufferSize.Y, 0f, 1f);
					Display.ScissorRectangle = new Rectangle(0, 0, Display.BackbufferSize.X, Display.BackbufferSize.Y);
				}
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000AD4 RID: 2772 RVA: 0x000364B4 File Offset: 0x000346B4
		// (remove) Token: 0x06000AD5 RID: 2773 RVA: 0x000364E8 File Offset: 0x000346E8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action DeviceLost;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000AD6 RID: 2774 RVA: 0x0003651C File Offset: 0x0003471C
		// (remove) Token: 0x06000AD7 RID: 2775 RVA: 0x00036550 File Offset: 0x00034750
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action DeviceReset;

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00036583 File Offset: 0x00034783
		public static void DrawUser<T>(PrimitiveType primitiveType, Shader shader, VertexDeclaration vertexDeclaration, T[] vertexData, int startVertex, int verticesCount) where T : struct
		{
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00036586 File Offset: 0x00034786
		public static void DrawUserIndexed<T>(PrimitiveType primitiveType, Shader shader, VertexDeclaration vertexDeclaration, T[] vertexData, int startVertex, int verticesCount, int[] indexData, int startIndex, int indicesCount) where T : struct
		{
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00036589 File Offset: 0x00034789
		public static void Draw(PrimitiveType primitiveType, Shader shader, VertexBuffer vertexBuffer, int startVertex, int verticesCount)
		{
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0003658C File Offset: 0x0003478C
		public static void DrawIndexed(PrimitiveType primitiveType, Shader shader, VertexBuffer vertexBuffer, IndexBuffer indexBuffer, int startIndex, int indicesCount)
		{
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0003658F File Offset: 0x0003478F
		public static void Clear(Vector4? color, float? depth = null, int? stencil = null)
		{
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00036592 File Offset: 0x00034792
		public static void ResetGLStateCache()
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00036595 File Offset: 0x00034795
		internal static void Initialize()
		{
			Display.Resize();
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0003659E File Offset: 0x0003479E
		internal static void Dispose()
		{
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000365A1 File Offset: 0x000347A1
		internal static void BeforeFrame()
		{
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x000365A4 File Offset: 0x000347A4
		internal static void AfterFrame()
		{
			Display.LastDrawCallCount = Display.DrawCallCount;
			Display.DrawCallCount = 0;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x000365B8 File Offset: 0x000347B8
		internal static void Resize()
		{
			Display.BackbufferSize = new Point2(Window.Size.X, Window.Size.Y);
			Display.Viewport = new Viewport(0, 0, Window.Size.X, Window.Size.Y, 0f, 1f);
			Display.ScissorRectangle = new Rectangle(0, 0, Window.Size.X, Window.Size.Y);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00036634 File Offset: 0x00034834
		public static long GetGpuMemoryUsage()
		{
			long num = (long)(8 * Display.BackbufferSize.X * Display.BackbufferSize.Y);
			foreach (GraphicsResource resource in GraphicsResource.m_resources)
			{
				num += (long)resource.GetGpuMemoryUsage();
			}
			return num;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x000366AC File Offset: 0x000348AC
		public static void Clear(Color? color, float? depth = null, int? stencil = null)
		{
			Display.Clear((color != null) ? new Vector4?(new Vector4(color.Value)) : null, depth, stencil);
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000366E8 File Offset: 0x000348E8
		internal static void VerifyParametersDrawUser<T>(PrimitiveType primitiveType, Shader shader, VertexDeclaration vertexDeclaration, T[] vertexData, int startVertex, int verticesCount) where T : struct
		{
			shader.VerifyNotDisposed();
			int num = Utilities.SizeOf<T>();
			bool flag = shader == null;
			if (flag)
			{
				throw new ArgumentNullException("shader");
			}
			bool flag2 = vertexDeclaration == null;
			if (flag2)
			{
				throw new ArgumentNullException("vertexDeclaration");
			}
			bool flag3 = vertexData == null;
			if (flag3)
			{
				throw new ArgumentNullException("vertexData");
			}
			bool flag4 = vertexDeclaration.VertexStride / num * num != vertexDeclaration.VertexStride;
			if (flag4)
			{
				throw new InvalidOperationException(string.Format("Vertex is not an integer multiple of array element, vertex stride is {0}, array element is {1}.", vertexDeclaration.VertexStride, num));
			}
			bool flag5 = startVertex < 0 || verticesCount < 0 || startVertex + verticesCount > vertexData.Length;
			if (flag5)
			{
				throw new ArgumentException("Vertices range is out of bounds.");
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000367A8 File Offset: 0x000349A8
		internal static void VerifyParametersDrawUserIndexed<T>(PrimitiveType primitiveType, Shader shader, VertexDeclaration vertexDeclaration, T[] vertexData, int startVertex, int verticesCount, int[] indexData, int startIndex, int indicesCount) where T : struct
		{
			shader.VerifyNotDisposed();
			int num = Utilities.SizeOf<T>();
			bool flag = shader == null;
			if (flag)
			{
				throw new ArgumentNullException("shader");
			}
			bool flag2 = vertexDeclaration == null;
			if (flag2)
			{
				throw new ArgumentNullException("vertexDeclaration");
			}
			bool flag3 = vertexData == null;
			if (flag3)
			{
				throw new ArgumentNullException("vertexData");
			}
			bool flag4 = indexData == null;
			if (flag4)
			{
				throw new ArgumentNullException("indexData");
			}
			bool flag5 = vertexDeclaration.VertexStride / num * num != vertexDeclaration.VertexStride;
			if (flag5)
			{
				throw new InvalidOperationException(string.Format("Vertex is not an integer multiple of array element, vertex stride is {0}, array element is {1}.", vertexDeclaration.VertexStride, num));
			}
			bool flag6 = startVertex < 0 || verticesCount < 0 || startVertex + verticesCount > vertexData.Length;
			if (flag6)
			{
				throw new ArgumentException("Vertices range is out of bounds.");
			}
			bool flag7 = startIndex < 0 || indicesCount < 0 || startIndex + indicesCount > indexData.Length;
			if (flag7)
			{
				throw new ArgumentException("Indices range is out of bounds.");
			}
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x000368AC File Offset: 0x00034AAC
		internal static void VerifyParametersDraw(PrimitiveType primitiveType, Shader shader, VertexBuffer vertexBuffer, int startVertex, int verticesCount)
		{
			shader.VerifyNotDisposed();
			vertexBuffer.VerifyNotDisposed();
			bool flag = shader == null;
			if (flag)
			{
				throw new ArgumentNullException("shader");
			}
			bool flag2 = vertexBuffer == null;
			if (flag2)
			{
				throw new ArgumentNullException("vertexBuffer");
			}
			bool flag3 = startVertex < 0 || verticesCount < 0 || startVertex + verticesCount > vertexBuffer.VerticesCount;
			if (flag3)
			{
				throw new ArgumentException("Vertices range is out of bounds.");
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00036918 File Offset: 0x00034B18
		internal static void VerifyParametersDrawIndexed(PrimitiveType primitiveType, Shader shader, VertexBuffer vertexBuffer, IndexBuffer indexBuffer, int startIndex, int indicesCount)
		{
			shader.VerifyNotDisposed();
			vertexBuffer.VerifyNotDisposed();
			indexBuffer.VerifyNotDisposed();
			bool flag = shader == null;
			if (flag)
			{
				throw new ArgumentNullException("shader");
			}
			bool flag2 = vertexBuffer == null;
			if (flag2)
			{
				throw new ArgumentNullException("vertexBuffer");
			}
			bool flag3 = indexBuffer == null;
			if (flag3)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag4 = startIndex < 0 || indicesCount < 0 || startIndex + indicesCount > indexBuffer.IndicesCount;
			if (flag4)
			{
				throw new ArgumentException("Indices range is out of bounds.");
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x000369A4 File Offset: 0x00034BA4
		internal static void HandleDeviceLost()
		{
			foreach (GraphicsResource resource in GraphicsResource.m_resources)
			{
				resource.HandleDeviceLost();
			}
			Action deviceLost = Display.DeviceLost;
			if (deviceLost != null)
			{
				deviceLost();
			}
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00036A0C File Offset: 0x00034C0C
		internal static void HandleDeviceReset()
		{
			foreach (GraphicsResource resource in GraphicsResource.m_resources)
			{
				resource.HandleDeviceReset();
			}
			Action deviceReset = Display.DeviceReset;
			if (deviceReset != null)
			{
				deviceReset();
			}
		}

		// Token: 0x040004AD RID: 1197
		private static bool m_useReducedZRange = false;

		// Token: 0x040004AE RID: 1198
		private static RenderTarget2D m_renderTarget;

		// Token: 0x040004AF RID: 1199
		private static RasterizerState m_rasterizerState = RasterizerState.CullCounterClockwise;

		// Token: 0x040004B0 RID: 1200
		private static DepthStencilState m_depthStencilState = DepthStencilState.Default;

		// Token: 0x040004B1 RID: 1201
		private static BlendState m_blendState = BlendState.Opaque;

		// Token: 0x040004B7 RID: 1207
		public static int DrawCallCount;

		// Token: 0x040004B8 RID: 1208
		public static int LastDrawCallCount;
	}
}
