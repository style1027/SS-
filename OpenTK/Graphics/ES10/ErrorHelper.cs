using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace OpenTK.Graphics.ES10
{
	// Token: 0x020004F9 RID: 1273
	internal struct ErrorHelper : IDisposable
	{
		// Token: 0x060031B3 RID: 12723 RVA: 0x00083F70 File Offset: 0x00082170
		public ErrorHelper(IGraphicsContext context)
		{
			if (context == null)
			{
				throw new GraphicsContextMissingException();
			}
			this.Context = (GraphicsContext)context;
			lock (ErrorHelper.SyncRoot)
			{
				if (!ErrorHelper.ContextErrors.ContainsKey(this.Context))
				{
					ErrorHelper.ContextErrors.Add(this.Context, new List<ErrorCode>());
				}
			}
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x00083FE0 File Offset: 0x000821E0
		[Conditional("DEBUG")]
		internal void ResetErrors()
		{
			if (this.Context.ErrorChecking)
			{
				while (GL.GetError() != All.False)
				{
				}
			}
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x00083FF8 File Offset: 0x000821F8
		[Conditional("DEBUG")]
		internal void CheckErrors()
		{
			if (this.Context.ErrorChecking)
			{
				List<ErrorCode> list = ErrorHelper.ContextErrors[this.Context];
				list.Clear();
				ErrorCode error;
				do
				{
					error = (ErrorCode)GL.GetError();
					list.Add(error);
				}
				while (error != ErrorCode.NoError);
				if (list.Count != 1)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (ErrorCode errorCode in list)
					{
						if (errorCode == ErrorCode.NoError)
						{
							break;
						}
						stringBuilder.Append(errorCode.ToString());
						stringBuilder.Append(", ");
					}
					stringBuilder.Remove(stringBuilder.Length - 2, 2);
					throw new GraphicsErrorException(stringBuilder.ToString());
				}
			}
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000840C4 File Offset: 0x000822C4
		public void Dispose()
		{
		}

		// Token: 0x04004CE1 RID: 19681
		private static readonly object SyncRoot = new object();

		// Token: 0x04004CE2 RID: 19682
		private static readonly Dictionary<GraphicsContext, List<ErrorCode>> ContextErrors = new Dictionary<GraphicsContext, List<ErrorCode>>();

		// Token: 0x04004CE3 RID: 19683
		private readonly GraphicsContext Context;
	}
}
