using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace OpenTK.Graphics.ES20
{
	// Token: 0x02000503 RID: 1283
	public sealed class GL : GraphicsBindingsBase
	{
		// Token: 0x060035FB RID: 13819 RVA: 0x0008DA94 File Offset: 0x0008BC94
		public GL()
		{
			this._EntryPointsInstance = GL.EntryPoints;
			this._EntryPointNamesInstance = GL.EntryPointNames;
			this._EntryPointNameOffsetsInstance = GL.EntryPointNameOffsets;
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x0008DAC0 File Offset: 0x0008BCC0
		protected override object SyncRoot
		{
			get
			{
				return GL.sync_root;
			}
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x0008DAC8 File Offset: 0x0008BCC8
		public static void ClearColor(Color color)
		{
			GL.ClearColor((float)color.R / 255f, (float)color.G / 255f, (float)color.B / 255f, (float)color.A / 255f);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x0008DB08 File Offset: 0x0008BD08
		public static void ClearColor(Color4 color)
		{
			GL.ClearColor(color.R, color.G, color.B, color.A);
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x0008DB2C File Offset: 0x0008BD2C
		public static void BlendColor(Color color)
		{
			GL.BlendColor((float)color.R / 255f, (float)color.G / 255f, (float)color.B / 255f, (float)color.A / 255f);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x0008DB6C File Offset: 0x0008BD6C
		public static void BlendColor(Color4 color)
		{
			GL.BlendColor(color.R, color.G, color.B, color.A);
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x0008DB90 File Offset: 0x0008BD90
		[CLSCompliant(false)]
		public static void Uniform2(int location, ref Vector2 vector)
		{
			GL.Uniform2(location, vector.X, vector.Y);
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x0008DBA4 File Offset: 0x0008BDA4
		[CLSCompliant(false)]
		public static void Uniform3(int location, ref Vector3 vector)
		{
			GL.Uniform3(location, vector.X, vector.Y, vector.Z);
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x0008DBC0 File Offset: 0x0008BDC0
		[CLSCompliant(false)]
		public static void Uniform4(int location, ref Vector4 vector)
		{
			GL.Uniform4(location, vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x0008DBE0 File Offset: 0x0008BDE0
		public static void Uniform2(int location, Vector2 vector)
		{
			GL.Uniform2(location, vector.X, vector.Y);
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x0008DBF8 File Offset: 0x0008BDF8
		public static void Uniform3(int location, Vector3 vector)
		{
			GL.Uniform3(location, vector.X, vector.Y, vector.Z);
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x0008DC18 File Offset: 0x0008BE18
		public static void Uniform4(int location, Vector4 vector)
		{
			GL.Uniform4(location, vector.X, vector.Y, vector.Z, vector.W);
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x0008DC3C File Offset: 0x0008BE3C
		public static void Uniform4(int location, Color4 color)
		{
			GL.Uniform4(location, color.R, color.G, color.B, color.A);
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x0008DC60 File Offset: 0x0008BE60
		public static void Uniform4(int location, Quaternion quaternion)
		{
			GL.Uniform4(location, quaternion.X, quaternion.Y, quaternion.Z, quaternion.W);
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x0008DC84 File Offset: 0x0008BE84
		public unsafe static void UniformMatrix2(int location, bool transpose, ref Matrix2 matrix)
		{
			fixed (float* ptr = &matrix.Row0.X)
			{
				GL.UniformMatrix2(location, 1, transpose, ptr);
			}
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x0008DCAC File Offset: 0x0008BEAC
		public unsafe static void UniformMatrix3(int location, bool transpose, ref Matrix3 matrix)
		{
			fixed (float* ptr = &matrix.Row0.X)
			{
				GL.UniformMatrix3(location, 1, transpose, ptr);
			}
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x0008DCD4 File Offset: 0x0008BED4
		public unsafe static void UniformMatrix4(int location, bool transpose, ref Matrix4 matrix)
		{
			fixed (float* ptr = &matrix.Row0.X)
			{
				GL.UniformMatrix4(location, 1, transpose, ptr);
			}
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x0008DCFC File Offset: 0x0008BEFC
		public static string GetActiveAttrib(int program, int index, out int size, out ActiveAttribType type)
		{
			int num;
			GL.GetProgram(program, GetProgramParameterName.ActiveAttributeMaxLength, out num);
			StringBuilder stringBuilder = new StringBuilder((num == 0) ? 1 : (num * 2));
			GL.GetActiveAttrib(program, index, stringBuilder.Capacity, out num, out size, out type, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x0008DD40 File Offset: 0x0008BF40
		public static string GetActiveUniform(int program, int uniformIndex, out int size, out ActiveUniformType type)
		{
			int num;
			GL.GetProgram(program, GetProgramParameterName.ActiveUniformMaxLength, out num);
			StringBuilder stringBuilder = new StringBuilder((num == 0) ? 1 : num);
			GL.GetActiveUniform(program, uniformIndex, stringBuilder.Capacity, out num, out size, out type, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x0008DD80 File Offset: 0x0008BF80
		public unsafe static void ShaderSource(int shader, string @string)
		{
			int length = @string.Length;
			GL.ShaderSource((uint)shader, 1, new string[]
			{
				@string
			}, &length);
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x0008DDAC File Offset: 0x0008BFAC
		public static string GetShaderInfoLog(int shader)
		{
			string result;
			GL.GetShaderInfoLog(shader, out result);
			return result;
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x0008DDC4 File Offset: 0x0008BFC4
		public unsafe static void GetShaderInfoLog(int shader, out string info)
		{
			int num;
			GL.GetShader(shader, ShaderParameter.InfoLogLength, out num);
			if (num == 0)
			{
				info = string.Empty;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(num * 2);
			GL.GetShaderInfoLog((uint)shader, stringBuilder.Capacity, &num, stringBuilder);
			info = stringBuilder.ToString();
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x0008DE0C File Offset: 0x0008C00C
		public static string GetProgramInfoLog(int program)
		{
			string result;
			GL.GetProgramInfoLog(program, out result);
			return result;
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x0008DE24 File Offset: 0x0008C024
		public unsafe static void GetProgramInfoLog(int program, out string info)
		{
			int num;
			GL.GetProgram(program, GetProgramParameterName.InfoLogLength, out num);
			if (num == 0)
			{
				info = string.Empty;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(num * 2);
			GL.GetProgramInfoLog((uint)program, stringBuilder.Capacity, &num, stringBuilder);
			info = stringBuilder.ToString();
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x0008DE6C File Offset: 0x0008C06C
		[CLSCompliant(false)]
		public static void VertexAttrib2(int index, ref Vector2 v)
		{
			GL.VertexAttrib2(index, v.X, v.Y);
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x0008DE80 File Offset: 0x0008C080
		[CLSCompliant(false)]
		public static void VertexAttrib3(int index, ref Vector3 v)
		{
			GL.VertexAttrib3(index, v.X, v.Y, v.Z);
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x0008DE9C File Offset: 0x0008C09C
		[CLSCompliant(false)]
		public static void VertexAttrib4(int index, ref Vector4 v)
		{
			GL.VertexAttrib4(index, v.X, v.Y, v.Z, v.W);
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x0008DEBC File Offset: 0x0008C0BC
		public static void VertexAttrib2(int index, Vector2 v)
		{
			GL.VertexAttrib2(index, v.X, v.Y);
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x0008DED4 File Offset: 0x0008C0D4
		public static void VertexAttrib3(int index, Vector3 v)
		{
			GL.VertexAttrib3(index, v.X, v.Y, v.Z);
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x0008DEF4 File Offset: 0x0008C0F4
		public static void VertexAttrib4(int index, Vector4 v)
		{
			GL.VertexAttrib4(index, v.X, v.Y, v.Z, v.W);
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x0008DF18 File Offset: 0x0008C118
		public static void VertexAttribPointer(int index, int size, VertexAttribPointerType type, bool normalized, int stride, int offset)
		{
			GL.VertexAttribPointer(index, size, type, normalized, stride, (IntPtr)offset);
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x0008DF2C File Offset: 0x0008C12C
		[CLSCompliant(false)]
		public static void VertexAttribPointer(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, int offset)
		{
			GL.VertexAttribPointer(index, size, type, normalized, stride, (IntPtr)offset);
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x0008DF40 File Offset: 0x0008C140
		public static void DrawElements(BeginMode mode, int count, DrawElementsType type, int offset)
		{
			GL.DrawElements((PrimitiveType)mode, count, type, new IntPtr(offset));
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x0008DF50 File Offset: 0x0008C150
		public unsafe static void GetFloat(GetPName pname, out Vector2 vector)
		{
			fixed (Vector2* ptr = &vector)
			{
				GL.GetFloat(pname, (float*)ptr);
			}
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x0008DF6C File Offset: 0x0008C16C
		public unsafe static void GetFloat(GetPName pname, out Vector3 vector)
		{
			fixed (Vector3* ptr = &vector)
			{
				GL.GetFloat(pname, (float*)ptr);
			}
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x0008DF88 File Offset: 0x0008C188
		public unsafe static void GetFloat(GetPName pname, out Vector4 vector)
		{
			fixed (Vector4* ptr = &vector)
			{
				GL.GetFloat(pname, (float*)ptr);
			}
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x0008DFA4 File Offset: 0x0008C1A4
		public unsafe static void GetFloat(GetPName pname, out Matrix4 matrix)
		{
			fixed (Matrix4* ptr = &matrix)
			{
				GL.GetFloat(pname, (float*)ptr);
			}
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x0008DFC0 File Offset: 0x0008C1C0
		public static void Viewport(Size size)
		{
			GL.Viewport(0, 0, size.Width, size.Height);
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x0008DFD8 File Offset: 0x0008C1D8
		public static void Viewport(Point location, Size size)
		{
			GL.Viewport(location.X, location.Y, size.Width, size.Height);
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x0008DFFC File Offset: 0x0008C1FC
		public static void Viewport(Rectangle rectangle)
		{
			GL.Viewport(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x0008E020 File Offset: 0x0008C220
		static GL()
		{
			GL.EntryPoints = new IntPtr[GL.EntryPointNameOffsets.Length];
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x0008E07C File Offset: 0x0008C27C
		[Obsolete("Use strongly-typed overload instead")]
		public static void ActiveTexture(All texture)
		{
			calli(System.Void(System.Int32), texture, GL.EntryPoints[2]);
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x0008E08C File Offset: 0x0008C28C
		public static void ActiveTexture(TextureUnit texture)
		{
			calli(System.Void(System.Int32), texture, GL.EntryPoints[2]);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x0008E09C File Offset: 0x0008C29C
		[CLSCompliant(false)]
		public static void AttachShader(int program, int shader)
		{
			calli(System.Void(System.UInt32,System.UInt32), program, shader, GL.EntryPoints[4]);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x0008E0AC File Offset: 0x0008C2AC
		[CLSCompliant(false)]
		public static void AttachShader(uint program, uint shader)
		{
			calli(System.Void(System.UInt32,System.UInt32), program, shader, GL.EntryPoints[4]);
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x0008E0BC File Offset: 0x0008C2BC
		[CLSCompliant(false)]
		public static void BindAttribLocation(int program, int index, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			calli(System.Void(System.UInt32,System.UInt32,System.IntPtr), program, index, intPtr, GL.EntryPoints[8]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x0008E0E8 File Offset: 0x0008C2E8
		[CLSCompliant(false)]
		public static void BindAttribLocation(uint program, uint index, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			calli(System.Void(System.UInt32,System.UInt32,System.IntPtr), program, index, intPtr, GL.EntryPoints[8]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x0008E114 File Offset: 0x0008C314
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void BindBuffer(All target, int buffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, buffer, GL.EntryPoints[9]);
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x0008E128 File Offset: 0x0008C328
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindBuffer(All target, uint buffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, buffer, GL.EntryPoints[9]);
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x0008E13C File Offset: 0x0008C33C
		[CLSCompliant(false)]
		public static void BindBuffer(BufferTarget target, int buffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, buffer, GL.EntryPoints[9]);
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x0008E150 File Offset: 0x0008C350
		[CLSCompliant(false)]
		public static void BindBuffer(BufferTarget target, uint buffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, buffer, GL.EntryPoints[9]);
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x0008E164 File Offset: 0x0008C364
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindFramebuffer(All target, int framebuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, framebuffer, GL.EntryPoints[10]);
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x0008E178 File Offset: 0x0008C378
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindFramebuffer(All target, uint framebuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, framebuffer, GL.EntryPoints[10]);
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x0008E18C File Offset: 0x0008C38C
		[CLSCompliant(false)]
		public static void BindFramebuffer(FramebufferTarget target, int framebuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, framebuffer, GL.EntryPoints[10]);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x0008E1A0 File Offset: 0x0008C3A0
		[CLSCompliant(false)]
		public static void BindFramebuffer(FramebufferTarget target, uint framebuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, framebuffer, GL.EntryPoints[10]);
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x0008E1B4 File Offset: 0x0008C3B4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindRenderbuffer(All target, int renderbuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, renderbuffer, GL.EntryPoints[12]);
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x0008E1C8 File Offset: 0x0008C3C8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindRenderbuffer(All target, uint renderbuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, renderbuffer, GL.EntryPoints[12]);
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x0008E1DC File Offset: 0x0008C3DC
		[CLSCompliant(false)]
		public static void BindRenderbuffer(RenderbufferTarget target, int renderbuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, renderbuffer, GL.EntryPoints[12]);
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x0008E1F0 File Offset: 0x0008C3F0
		[CLSCompliant(false)]
		public static void BindRenderbuffer(RenderbufferTarget target, uint renderbuffer)
		{
			calli(System.Void(System.Int32,System.UInt32), target, renderbuffer, GL.EntryPoints[12]);
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x0008E204 File Offset: 0x0008C404
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void BindTexture(All target, int texture)
		{
			calli(System.Void(System.Int32,System.UInt32), target, texture, GL.EntryPoints[13]);
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x0008E218 File Offset: 0x0008C418
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void BindTexture(All target, uint texture)
		{
			calli(System.Void(System.Int32,System.UInt32), target, texture, GL.EntryPoints[13]);
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x0008E22C File Offset: 0x0008C42C
		[CLSCompliant(false)]
		public static void BindTexture(TextureTarget target, int texture)
		{
			calli(System.Void(System.Int32,System.UInt32), target, texture, GL.EntryPoints[13]);
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x0008E240 File Offset: 0x0008C440
		[CLSCompliant(false)]
		public static void BindTexture(TextureTarget target, uint texture)
		{
			calli(System.Void(System.Int32,System.UInt32), target, texture, GL.EntryPoints[13]);
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x0008E254 File Offset: 0x0008C454
		public static void BlendColor(float red, float green, float blue, float alpha)
		{
			calli(System.Void(System.Single,System.Single,System.Single,System.Single), red, green, blue, alpha, GL.EntryPoints[17]);
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x0008E268 File Offset: 0x0008C468
		[Obsolete("Use strongly-typed overload instead")]
		public static void BlendEquation(All mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[18]);
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x0008E278 File Offset: 0x0008C478
		public static void BlendEquation(BlendEquationMode mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[18]);
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x0008E288 File Offset: 0x0008C488
		[Obsolete("Use strongly-typed overload instead")]
		public static void BlendEquationSeparate(All modeRGB, All modeAlpha)
		{
			calli(System.Void(System.Int32,System.Int32), modeRGB, modeAlpha, GL.EntryPoints[21]);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x0008E29C File Offset: 0x0008C49C
		public static void BlendEquationSeparate(BlendEquationMode modeRGB, BlendEquationMode modeAlpha)
		{
			calli(System.Void(System.Int32,System.Int32), modeRGB, modeAlpha, GL.EntryPoints[21]);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x0008E2B0 File Offset: 0x0008C4B0
		[Obsolete("Use strongly-typed overload instead")]
		public static void BlendFunc(All sfactor, All dfactor)
		{
			calli(System.Void(System.Int32,System.Int32), sfactor, dfactor, GL.EntryPoints[23]);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x0008E2C4 File Offset: 0x0008C4C4
		public static void BlendFunc(BlendingFactorSrc sfactor, BlendingFactorDest dfactor)
		{
			calli(System.Void(System.Int32,System.Int32), sfactor, dfactor, GL.EntryPoints[23]);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x0008E2D8 File Offset: 0x0008C4D8
		[Obsolete("Use strongly-typed overload instead")]
		public static void BlendFuncSeparate(All sfactorRGB, All dfactorRGB, All sfactorAlpha, All dfactorAlpha)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), sfactorRGB, dfactorRGB, sfactorAlpha, dfactorAlpha, GL.EntryPoints[25]);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x0008E2EC File Offset: 0x0008C4EC
		public static void BlendFuncSeparate(BlendingFactorSrc sfactorRGB, BlendingFactorDest dfactorRGB, BlendingFactorSrc sfactorAlpha, BlendingFactorDest dfactorAlpha)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), sfactorRGB, dfactorRGB, sfactorAlpha, dfactorAlpha, GL.EntryPoints[25]);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x0008E300 File Offset: 0x0008C500
		[Obsolete("Use strongly-typed overload instead")]
		public static void BufferData(All target, IntPtr size, IntPtr data, All usage)
		{
			calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, data, usage, GL.EntryPoints[30]);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x0008E314 File Offset: 0x0008C514
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void BufferData<T2>(All target, IntPtr size, [In] [Out] T2[] data, All usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x0008E348 File Offset: 0x0008C548
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void BufferData<T2>(All target, IntPtr size, [In] [Out] T2[,] data, All usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x0008E380 File Offset: 0x0008C580
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void BufferData<T2>(All target, IntPtr size, [In] [Out] T2[,,] data, All usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x0008E3B8 File Offset: 0x0008C5B8
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void BufferData<T2>(All target, IntPtr size, [In] [Out] ref T2 data, All usage) where T2 : struct
		{
			fixed (T2* ptr = &data)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x0008E3DC File Offset: 0x0008C5DC
		[Obsolete("Use BufferUsageHint overload instead")]
		public static void BufferData(BufferTarget target, IntPtr size, IntPtr data, BufferUsage usage)
		{
			calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, data, usage, GL.EntryPoints[30]);
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x0008E3F0 File Offset: 0x0008C5F0
		public static void BufferData(BufferTarget target, IntPtr size, IntPtr data, BufferUsageHint usage)
		{
			calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, data, usage, GL.EntryPoints[30]);
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x0008E404 File Offset: 0x0008C604
		[CLSCompliant(false)]
		[Obsolete("Use BufferUsageHint overload instead")]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[] data, BufferUsage usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x0008E438 File Offset: 0x0008C638
		[CLSCompliant(false)]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[] data, BufferUsageHint usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x0008E46C File Offset: 0x0008C66C
		[CLSCompliant(false)]
		[Obsolete("Use BufferUsageHint overload instead")]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[,] data, BufferUsage usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x0008E4A4 File Offset: 0x0008C6A4
		[CLSCompliant(false)]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[,] data, BufferUsageHint usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x0008E4DC File Offset: 0x0008C6DC
		[CLSCompliant(false)]
		[Obsolete("Use BufferUsageHint overload instead")]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[,,] data, BufferUsage usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x0008E514 File Offset: 0x0008C714
		[CLSCompliant(false)]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] T2[,,] data, BufferUsageHint usage) where T2 : struct
		{
			fixed (T2* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x0008E54C File Offset: 0x0008C74C
		[Obsolete("Use BufferUsageHint overload instead")]
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] ref T2 data, BufferUsage usage) where T2 : struct
		{
			fixed (T2* ptr = &data)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x0008E570 File Offset: 0x0008C770
		public unsafe static void BufferData<T2>(BufferTarget target, IntPtr size, [In] [Out] ref T2 data, BufferUsageHint usage) where T2 : struct
		{
			fixed (T2* ptr = &data)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.Int32), target, size, ptr, usage, GL.EntryPoints[30]);
			}
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x0008E594 File Offset: 0x0008C794
		[Obsolete("Use strongly-typed overload instead")]
		public static void BufferSubData(All target, IntPtr offset, IntPtr size, IntPtr data)
		{
			calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, data, GL.EntryPoints[31]);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x0008E5A8 File Offset: 0x0008C7A8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void BufferSubData<T3>(All target, IntPtr offset, IntPtr size, [In] [Out] T3[] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x0008E5DC File Offset: 0x0008C7DC
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void BufferSubData<T3>(All target, IntPtr offset, IntPtr size, [In] [Out] T3[,] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x0008E614 File Offset: 0x0008C814
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void BufferSubData<T3>(All target, IntPtr offset, IntPtr size, [In] [Out] T3[,,] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x0008E64C File Offset: 0x0008C84C
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void BufferSubData<T3>(All target, IntPtr offset, IntPtr size, [In] [Out] ref T3 data) where T3 : struct
		{
			fixed (T3* ptr = &data)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x0008E670 File Offset: 0x0008C870
		public static void BufferSubData(BufferTarget target, IntPtr offset, IntPtr size, IntPtr data)
		{
			calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, data, GL.EntryPoints[31]);
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x0008E684 File Offset: 0x0008C884
		[CLSCompliant(false)]
		public unsafe static void BufferSubData<T3>(BufferTarget target, IntPtr offset, IntPtr size, [In] [Out] T3[] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x0008E6B8 File Offset: 0x0008C8B8
		[CLSCompliant(false)]
		public unsafe static void BufferSubData<T3>(BufferTarget target, IntPtr offset, IntPtr size, [In] [Out] T3[,] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x0008E6F0 File Offset: 0x0008C8F0
		[CLSCompliant(false)]
		public unsafe static void BufferSubData<T3>(BufferTarget target, IntPtr offset, IntPtr size, [In] [Out] T3[,,] data) where T3 : struct
		{
			fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x0008E728 File Offset: 0x0008C928
		public unsafe static void BufferSubData<T3>(BufferTarget target, IntPtr offset, IntPtr size, [In] [Out] ref T3 data) where T3 : struct
		{
			fixed (T3* ptr = &data)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), target, offset, size, ptr, GL.EntryPoints[31]);
			}
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x0008E74C File Offset: 0x0008C94C
		[Obsolete("Use strongly-typed overload instead")]
		public static FramebufferErrorCode CheckFramebufferStatus(All target)
		{
			return calli(System.Int32(System.Int32), target, GL.EntryPoints[32]);
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x0008E75C File Offset: 0x0008C95C
		public static FramebufferErrorCode CheckFramebufferStatus(FramebufferTarget target)
		{
			return calli(System.Int32(System.Int32), target, GL.EntryPoints[32]);
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x0008E76C File Offset: 0x0008C96C
		[Obsolete("Use strongly-typed overload instead")]
		public static void Clear(All mask)
		{
			calli(System.Void(System.Int32), mask, GL.EntryPoints[33]);
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x0008E77C File Offset: 0x0008C97C
		public static void Clear(ClearBufferMask mask)
		{
			calli(System.Void(System.Int32), mask, GL.EntryPoints[33]);
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x0008E78C File Offset: 0x0008C98C
		public static void ClearColor(float red, float green, float blue, float alpha)
		{
			calli(System.Void(System.Single,System.Single,System.Single,System.Single), red, green, blue, alpha, GL.EntryPoints[34]);
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x0008E7A0 File Offset: 0x0008C9A0
		public static void ClearDepth(float d)
		{
			calli(System.Void(System.Single), d, GL.EntryPoints[35]);
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x0008E7B0 File Offset: 0x0008C9B0
		public static void ClearStencil(int s)
		{
			calli(System.Void(System.Int32), s, GL.EntryPoints[36]);
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x0008E7C0 File Offset: 0x0008C9C0
		public static void ColorMask(bool red, bool green, bool blue, bool alpha)
		{
			calli(System.Void(System.Boolean,System.Boolean,System.Boolean,System.Boolean), red, green, blue, alpha, GL.EntryPoints[38]);
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x0008E7D4 File Offset: 0x0008C9D4
		[CLSCompliant(false)]
		public static void CompileShader(int shader)
		{
			calli(System.Void(System.UInt32), shader, GL.EntryPoints[40]);
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x0008E7E4 File Offset: 0x0008C9E4
		[CLSCompliant(false)]
		public static void CompileShader(uint shader)
		{
			calli(System.Void(System.UInt32), shader, GL.EntryPoints[40]);
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x0008E7F4 File Offset: 0x0008C9F4
		[Obsolete("Use strongly-typed overload instead")]
		public static void CompressedTexImage2D(All target, int level, All internalformat, int width, int height, int border, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, data, GL.EntryPoints[41]);
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x0008E81C File Offset: 0x0008CA1C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(All target, int level, All internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x0008E85C File Offset: 0x0008CA5C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(All target, int level, All internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x0008E8A0 File Offset: 0x0008CAA0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(All target, int level, All internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x0600366A RID: 13930 RVA: 0x0008E8E4 File Offset: 0x0008CAE4
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(All target, int level, All internalformat, int width, int height, int border, int imageSize, [In] [Out] ref T7 data) where T7 : struct
		{
			fixed (T7* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x0008E910 File Offset: 0x0008CB10
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void CompressedTexImage2D(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, data, GL.EntryPoints[41]);
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x0008E938 File Offset: 0x0008CB38
		[Obsolete("Use TextureTarget2d overload instead")]
		[CLSCompliant(false)]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x0008E978 File Offset: 0x0008CB78
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x0008E9BC File Offset: 0x0008CBBC
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x0008EA00 File Offset: 0x0008CC00
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] ref T7 data) where T7 : struct
		{
			fixed (T7* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x0008EA2C File Offset: 0x0008CC2C
		public static void CompressedTexImage2D(TextureTarget2d target, int level, CompressedInternalFormat internalformat, int width, int height, int border, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, data, GL.EntryPoints[41]);
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x0008EA54 File Offset: 0x0008CC54
		[CLSCompliant(false)]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget2d target, int level, CompressedInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x0008EA94 File Offset: 0x0008CC94
		[CLSCompliant(false)]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget2d target, int level, CompressedInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x0008EAD8 File Offset: 0x0008CCD8
		[CLSCompliant(false)]
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget2d target, int level, CompressedInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] T7[,,] data) where T7 : struct
		{
			fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x0008EB1C File Offset: 0x0008CD1C
		public unsafe static void CompressedTexImage2D<T7>(TextureTarget2d target, int level, CompressedInternalFormat internalformat, int width, int height, int border, int imageSize, [In] [Out] ref T7 data) where T7 : struct
		{
			fixed (T7* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, imageSize, ptr, GL.EntryPoints[41]);
			}
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x0008EB48 File Offset: 0x0008CD48
		[Obsolete("Use strongly-typed overload instead")]
		public static void CompressedTexSubImage2D(All target, int level, int xoffset, int yoffset, int width, int height, All format, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, data, GL.EntryPoints[43]);
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0008EB70 File Offset: 0x0008CD70
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void CompressedTexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, int imageSize, [In] [Out] T8[] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x0008EBB0 File Offset: 0x0008CDB0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, int imageSize, [In] [Out] T8[,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void CompressedTexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, int imageSize, [In] [Out] T8[,,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x0008EC38 File Offset: 0x0008CE38
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, int imageSize, [In] [Out] ref T8 data) where T8 : struct
		{
			fixed (T8* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x0600367A RID: 13946 RVA: 0x0008EC64 File Offset: 0x0008CE64
		[Obsolete("Use TextureTarget2d and CompressedInternalFormat overloads instead")]
		public static void CompressedTexSubImage2D(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, data, GL.EntryPoints[43]);
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x0008EC8C File Offset: 0x0008CE8C
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d and CompressedInternalFormat overloads instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x0008ECCC File Offset: 0x0008CECC
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d and CompressedInternalFormat overloads instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x0600367D RID: 13949 RVA: 0x0008ED10 File Offset: 0x0008CF10
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d and CompressedInternalFormat overloads instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[,,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x0008ED54 File Offset: 0x0008CF54
		[Obsolete("Use TextureTarget2d and CompressedInternalFormat overloads instead")]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] ref T8 data) where T8 : struct
		{
			fixed (T8* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x0008ED80 File Offset: 0x0008CF80
		public static void CompressedTexSubImage2D(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, IntPtr data)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, data, GL.EntryPoints[43]);
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x0008EDA8 File Offset: 0x0008CFA8
		[CLSCompliant(false)]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x0008EDE8 File Offset: 0x0008CFE8
		[CLSCompliant(false)]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x0008EE2C File Offset: 0x0008D02C
		[CLSCompliant(false)]
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] T8[,,] data) where T8 : struct
		{
			fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x0008EE70 File Offset: 0x0008D070
		public unsafe static void CompressedTexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, int imageSize, [In] [Out] ref T8 data) where T8 : struct
		{
			fixed (T8* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, imageSize, ptr, GL.EntryPoints[43]);
			}
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x0008EE9C File Offset: 0x0008D09C
		[Obsolete("Use strongly-typed overload instead")]
		public static void CopyTexImage2D(All target, int level, All internalformat, int x, int y, int width, int height, int border)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, internalformat, x, y, width, height, border, GL.EntryPoints[47]);
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x0008EEC4 File Offset: 0x0008D0C4
		[Obsolete("Use TextureTarget2d and TextureCopyComponentCount overloads instead")]
		public static void CopyTexImage2D(TextureTarget target, int level, PixelInternalFormat internalformat, int x, int y, int width, int height, int border)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, internalformat, x, y, width, height, border, GL.EntryPoints[47]);
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x0008EEEC File Offset: 0x0008D0EC
		public static void CopyTexImage2D(TextureTarget2d target, int level, TextureCopyComponentCount internalformat, int x, int y, int width, int height, int border)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, internalformat, x, y, width, height, border, GL.EntryPoints[47]);
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0008EF14 File Offset: 0x0008D114
		[Obsolete("Use strongly-typed overload instead")]
		public static void CopyTexSubImage2D(All target, int level, int xoffset, int yoffset, int x, int y, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, xoffset, yoffset, x, y, width, height, GL.EntryPoints[48]);
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x0008EF3C File Offset: 0x0008D13C
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void CopyTexSubImage2D(TextureTarget target, int level, int xoffset, int yoffset, int x, int y, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, xoffset, yoffset, x, y, width, height, GL.EntryPoints[48]);
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0008EF64 File Offset: 0x0008D164
		public static void CopyTexSubImage2D(TextureTarget2d target, int level, int xoffset, int yoffset, int x, int y, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, xoffset, yoffset, x, y, width, height, GL.EntryPoints[48]);
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0008EF8C File Offset: 0x0008D18C
		public static int CreateProgram()
		{
			return calli(System.Int32(), GL.EntryPoints[54]);
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x0008EF9C File Offset: 0x0008D19C
		[Obsolete("Use strongly-typed overload instead")]
		public static int CreateShader(All type)
		{
			return calli(System.Int32(System.Int32), type, GL.EntryPoints[55]);
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x0008EFAC File Offset: 0x0008D1AC
		public static int CreateShader(ShaderType type)
		{
			return calli(System.Int32(System.Int32), type, GL.EntryPoints[55]);
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x0008EFBC File Offset: 0x0008D1BC
		[Obsolete("Use strongly-typed overload instead")]
		public static void CullFace(All mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[58]);
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x0008EFCC File Offset: 0x0008D1CC
		public static void CullFace(CullFaceMode mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[58]);
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x0008EFDC File Offset: 0x0008D1DC
		public static void DebugMessageCallback(DebugProc callback, IntPtr userParam)
		{
			calli(System.Void(OpenTK.Graphics.ES20.DebugProc,System.IntPtr), callback, userParam, GL.EntryPoints[59]);
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x0008EFF0 File Offset: 0x0008D1F0
		[CLSCompliant(false)]
		public unsafe static void DebugMessageCallback<T1>(DebugProc callback, [In] [Out] T1[] userParam) where T1 : struct
		{
			fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0] : ref *null)
			{
				calli(System.Void(OpenTK.Graphics.ES20.DebugProc,System.IntPtr), callback, ptr, GL.EntryPoints[59]);
			}
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x0008F024 File Offset: 0x0008D224
		[CLSCompliant(false)]
		public unsafe static void DebugMessageCallback<T1>(DebugProc callback, [In] [Out] T1[,] userParam) where T1 : struct
		{
			fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0, 0] : ref *null)
			{
				calli(System.Void(OpenTK.Graphics.ES20.DebugProc,System.IntPtr), callback, ptr, GL.EntryPoints[59]);
			}
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x0008F05C File Offset: 0x0008D25C
		[CLSCompliant(false)]
		public unsafe static void DebugMessageCallback<T1>(DebugProc callback, [In] [Out] T1[,,] userParam) where T1 : struct
		{
			fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0, 0, 0] : ref *null)
			{
				calli(System.Void(OpenTK.Graphics.ES20.DebugProc,System.IntPtr), callback, ptr, GL.EntryPoints[59]);
			}
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x0008F094 File Offset: 0x0008D294
		public unsafe static void DebugMessageCallback<T1>(DebugProc callback, [In] [Out] ref T1 userParam) where T1 : struct
		{
			fixed (T1* ptr = &userParam)
			{
				calli(System.Void(OpenTK.Graphics.ES20.DebugProc,System.IntPtr), callback, ptr, GL.EntryPoints[59]);
			}
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0008F0B4 File Offset: 0x0008D2B4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, int[] ids, bool enabled)
		{
			fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x0008F0F0 File Offset: 0x0008D2F0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, ref int ids, bool enabled)
		{
			fixed (int* ptr = &ids)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x0008F118 File Offset: 0x0008D318
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, int* ids, bool enabled)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[61]);
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x0008F130 File Offset: 0x0008D330
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, uint[] ids, bool enabled)
		{
			fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x0008F16C File Offset: 0x0008D36C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, ref uint ids, bool enabled)
		{
			fixed (uint* ptr = &ids)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0008F194 File Offset: 0x0008D394
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DebugMessageControl(All source, All type, All severity, int count, uint* ids, bool enabled)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[61]);
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x0008F1AC File Offset: 0x0008D3AC
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, int[] ids, bool enabled)
		{
			fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x0008F1E8 File Offset: 0x0008D3E8
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, ref int ids, bool enabled)
		{
			fixed (int* ptr = &ids)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x0008F210 File Offset: 0x0008D410
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, int* ids, bool enabled)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[61]);
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x0008F228 File Offset: 0x0008D428
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, uint[] ids, bool enabled)
		{
			fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x0008F264 File Offset: 0x0008D464
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, ref uint ids, bool enabled)
		{
			fixed (uint* ptr = &ids)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[61]);
			}
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x0008F28C File Offset: 0x0008D48C
		[CLSCompliant(false)]
		public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, uint* ids, bool enabled)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[61]);
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x0008F2A4 File Offset: 0x0008D4A4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void DebugMessageInsert(All source, All type, int id, All severity, int length, string buf)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
			calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[63]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x0008F2D4 File Offset: 0x0008D4D4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void DebugMessageInsert(All source, All type, uint id, All severity, int length, string buf)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
			calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[63]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x0008F304 File Offset: 0x0008D504
		[CLSCompliant(false)]
		public static void DebugMessageInsert(DebugSourceExternal source, DebugType type, int id, DebugSeverity severity, int length, string buf)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
			calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[63]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x0008F334 File Offset: 0x0008D534
		[CLSCompliant(false)]
		public static void DebugMessageInsert(DebugSourceExternal source, DebugType type, uint id, DebugSeverity severity, int length, string buf)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
			calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[63]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x0008F364 File Offset: 0x0008D564
		[CLSCompliant(false)]
		public static void DeleteBuffer(int buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref buffers, GL.EntryPoints[65]);
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x0008F378 File Offset: 0x0008D578
		[CLSCompliant(false)]
		public static void DeleteBuffer(uint buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref buffers, GL.EntryPoints[65]);
		}

		// Token: 0x060036A6 RID: 13990 RVA: 0x0008F38C File Offset: 0x0008D58C
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, int[] buffers)
		{
			fixed (int* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[65]);
			}
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x0008F3C0 File Offset: 0x0008D5C0
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, ref int buffers)
		{
			fixed (int* ptr = &buffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[65]);
			}
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x0008F3E0 File Offset: 0x0008D5E0
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, int* buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, buffers, GL.EntryPoints[65]);
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x0008F3F4 File Offset: 0x0008D5F4
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, uint[] buffers)
		{
			fixed (uint* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[65]);
			}
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x0008F428 File Offset: 0x0008D628
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, ref uint buffers)
		{
			fixed (uint* ptr = &buffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[65]);
			}
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x0008F448 File Offset: 0x0008D648
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, uint* buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, buffers, GL.EntryPoints[65]);
		}

		// Token: 0x060036AC RID: 13996 RVA: 0x0008F45C File Offset: 0x0008D65C
		[CLSCompliant(false)]
		public static void DeleteFramebuffer(int framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref framebuffers, GL.EntryPoints[67]);
		}

		// Token: 0x060036AD RID: 13997 RVA: 0x0008F470 File Offset: 0x0008D670
		[CLSCompliant(false)]
		public static void DeleteFramebuffer(uint framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref framebuffers, GL.EntryPoints[67]);
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x0008F484 File Offset: 0x0008D684
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, int[] framebuffers)
		{
			fixed (int* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[67]);
			}
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x0008F4B8 File Offset: 0x0008D6B8
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, ref int framebuffers)
		{
			fixed (int* ptr = &framebuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[67]);
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x0008F4D8 File Offset: 0x0008D6D8
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, int* framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, framebuffers, GL.EntryPoints[67]);
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x0008F4EC File Offset: 0x0008D6EC
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, uint[] framebuffers)
		{
			fixed (uint* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[67]);
			}
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x0008F520 File Offset: 0x0008D720
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, ref uint framebuffers)
		{
			fixed (uint* ptr = &framebuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[67]);
			}
		}

		// Token: 0x060036B3 RID: 14003 RVA: 0x0008F540 File Offset: 0x0008D740
		[CLSCompliant(false)]
		public unsafe static void DeleteFramebuffers(int n, uint* framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, framebuffers, GL.EntryPoints[67]);
		}

		// Token: 0x060036B4 RID: 14004 RVA: 0x0008F554 File Offset: 0x0008D754
		[CLSCompliant(false)]
		public static void DeleteProgram(int program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[70]);
		}

		// Token: 0x060036B5 RID: 14005 RVA: 0x0008F564 File Offset: 0x0008D764
		[CLSCompliant(false)]
		public static void DeleteProgram(uint program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[70]);
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x0008F574 File Offset: 0x0008D774
		[CLSCompliant(false)]
		public static void DeleteRenderbuffer(int renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref renderbuffers, GL.EntryPoints[73]);
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x0008F588 File Offset: 0x0008D788
		[CLSCompliant(false)]
		public static void DeleteRenderbuffer(uint renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref renderbuffers, GL.EntryPoints[73]);
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x0008F59C File Offset: 0x0008D79C
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, int[] renderbuffers)
		{
			fixed (int* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[73]);
			}
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x0008F5D0 File Offset: 0x0008D7D0
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, ref int renderbuffers)
		{
			fixed (int* ptr = &renderbuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[73]);
			}
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x0008F5F0 File Offset: 0x0008D7F0
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, int* renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, renderbuffers, GL.EntryPoints[73]);
		}

		// Token: 0x060036BB RID: 14011 RVA: 0x0008F604 File Offset: 0x0008D804
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, uint[] renderbuffers)
		{
			fixed (uint* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[73]);
			}
		}

		// Token: 0x060036BC RID: 14012 RVA: 0x0008F638 File Offset: 0x0008D838
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, ref uint renderbuffers)
		{
			fixed (uint* ptr = &renderbuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[73]);
			}
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x0008F658 File Offset: 0x0008D858
		[CLSCompliant(false)]
		public unsafe static void DeleteRenderbuffers(int n, uint* renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, renderbuffers, GL.EntryPoints[73]);
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x0008F66C File Offset: 0x0008D86C
		[CLSCompliant(false)]
		public static void DeleteShader(int shader)
		{
			calli(System.Void(System.UInt32), shader, GL.EntryPoints[74]);
		}

		// Token: 0x060036BF RID: 14015 RVA: 0x0008F67C File Offset: 0x0008D87C
		[CLSCompliant(false)]
		public static void DeleteShader(uint shader)
		{
			calli(System.Void(System.UInt32), shader, GL.EntryPoints[74]);
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x0008F68C File Offset: 0x0008D88C
		[CLSCompliant(false)]
		public static void DeleteTexture(int textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref textures, GL.EntryPoints[76]);
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x0008F6A0 File Offset: 0x0008D8A0
		[CLSCompliant(false)]
		public static void DeleteTexture(uint textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), 1, ref textures, GL.EntryPoints[76]);
		}

		// Token: 0x060036C2 RID: 14018 RVA: 0x0008F6B4 File Offset: 0x0008D8B4
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, int[] textures)
		{
			fixed (int* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[76]);
			}
		}

		// Token: 0x060036C3 RID: 14019 RVA: 0x0008F6E8 File Offset: 0x0008D8E8
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, ref int textures)
		{
			fixed (int* ptr = &textures)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[76]);
			}
		}

		// Token: 0x060036C4 RID: 14020 RVA: 0x0008F708 File Offset: 0x0008D908
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, int* textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, textures, GL.EntryPoints[76]);
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x0008F71C File Offset: 0x0008D91C
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, uint[] textures)
		{
			fixed (uint* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[76]);
			}
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x0008F750 File Offset: 0x0008D950
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, ref uint textures)
		{
			fixed (uint* ptr = &textures)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[76]);
			}
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x0008F770 File Offset: 0x0008D970
		[CLSCompliant(false)]
		public unsafe static void DeleteTextures(int n, uint* textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, textures, GL.EntryPoints[76]);
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x0008F784 File Offset: 0x0008D984
		[Obsolete("Use strongly-typed overload instead")]
		public static void DepthFunc(All func)
		{
			calli(System.Void(System.Int32), func, GL.EntryPoints[78]);
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x0008F794 File Offset: 0x0008D994
		public static void DepthFunc(DepthFunction func)
		{
			calli(System.Void(System.Int32), func, GL.EntryPoints[78]);
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x0008F7A4 File Offset: 0x0008D9A4
		public static void DepthMask(bool flag)
		{
			calli(System.Void(System.Boolean), flag, GL.EntryPoints[79]);
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x0008F7B4 File Offset: 0x0008D9B4
		public static void DepthRange(float n, float f)
		{
			calli(System.Void(System.Single,System.Single), n, f, GL.EntryPoints[80]);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x0008F7C8 File Offset: 0x0008D9C8
		[CLSCompliant(false)]
		public static void DetachShader(int program, int shader)
		{
			calli(System.Void(System.UInt32,System.UInt32), program, shader, GL.EntryPoints[81]);
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x0008F7DC File Offset: 0x0008D9DC
		[CLSCompliant(false)]
		public static void DetachShader(uint program, uint shader)
		{
			calli(System.Void(System.UInt32,System.UInt32), program, shader, GL.EntryPoints[81]);
		}

		// Token: 0x060036CE RID: 14030 RVA: 0x0008F7F0 File Offset: 0x0008D9F0
		[Obsolete("Use strongly-typed overload instead")]
		public static void Disable(All cap)
		{
			calli(System.Void(System.Int32), cap, GL.EntryPoints[82]);
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x0008F800 File Offset: 0x0008DA00
		public static void Disable(EnableCap cap)
		{
			calli(System.Void(System.Int32), cap, GL.EntryPoints[82]);
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x0008F810 File Offset: 0x0008DA10
		[CLSCompliant(false)]
		public static void DisableVertexAttribArray(int index)
		{
			calli(System.Void(System.UInt32), index, GL.EntryPoints[85]);
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x0008F820 File Offset: 0x0008DA20
		[CLSCompliant(false)]
		public static void DisableVertexAttribArray(uint index)
		{
			calli(System.Void(System.UInt32), index, GL.EntryPoints[85]);
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x0008F830 File Offset: 0x0008DA30
		[Obsolete("Use strongly-typed overload instead")]
		public static void DrawArrays(All mode, int first, int count)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), mode, first, count, GL.EntryPoints[87]);
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x0008F844 File Offset: 0x0008DA44
		[Obsolete("Use PrimitiveType overload instead")]
		public static void DrawArrays(BeginMode mode, int first, int count)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), mode, first, count, GL.EntryPoints[87]);
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x0008F858 File Offset: 0x0008DA58
		public static void DrawArrays(PrimitiveType mode, int first, int count)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), mode, first, count, GL.EntryPoints[87]);
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x0008F86C File Offset: 0x0008DA6C
		[Obsolete("Use strongly-typed overload instead")]
		public static void DrawElements(All mode, int count, All type, IntPtr indices)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, indices, GL.EntryPoints[94]);
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x0008F880 File Offset: 0x0008DA80
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(All mode, int count, All type, [In] [Out] T3[] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036D7 RID: 14039 RVA: 0x0008F8B4 File Offset: 0x0008DAB4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(All mode, int count, All type, [In] [Out] T3[,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x0008F8EC File Offset: 0x0008DAEC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DrawElements<T3>(All mode, int count, All type, [In] [Out] T3[,,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x0008F924 File Offset: 0x0008DB24
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void DrawElements<T3>(All mode, int count, All type, [In] [Out] ref T3 indices) where T3 : struct
		{
			fixed (T3* ptr = &indices)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x0008F948 File Offset: 0x0008DB48
		[Obsolete("Use PrimitiveType overload instead")]
		public static void DrawElements(BeginMode mode, int count, DrawElementsType type, IntPtr indices)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, indices, GL.EntryPoints[94]);
		}

		// Token: 0x060036DB RID: 14043 RVA: 0x0008F95C File Offset: 0x0008DB5C
		[Obsolete("Use PrimitiveType overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(BeginMode mode, int count, DrawElementsType type, [In] [Out] T3[] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x0008F990 File Offset: 0x0008DB90
		[Obsolete("Use PrimitiveType overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(BeginMode mode, int count, DrawElementsType type, [In] [Out] T3[,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x0008F9C8 File Offset: 0x0008DBC8
		[Obsolete("Use PrimitiveType overload instead")]
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(BeginMode mode, int count, DrawElementsType type, [In] [Out] T3[,,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036DE RID: 14046 RVA: 0x0008FA00 File Offset: 0x0008DC00
		[Obsolete("Use PrimitiveType overload instead")]
		public unsafe static void DrawElements<T3>(BeginMode mode, int count, DrawElementsType type, [In] [Out] ref T3 indices) where T3 : struct
		{
			fixed (T3* ptr = &indices)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036DF RID: 14047 RVA: 0x0008FA24 File Offset: 0x0008DC24
		public static void DrawElements(PrimitiveType mode, int count, DrawElementsType type, IntPtr indices)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, indices, GL.EntryPoints[94]);
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x0008FA38 File Offset: 0x0008DC38
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x0008FA6C File Offset: 0x0008DC6C
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x0008FAA4 File Offset: 0x0008DCA4
		[CLSCompliant(false)]
		public unsafe static void DrawElements<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,,] indices) where T3 : struct
		{
			fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x0008FADC File Offset: 0x0008DCDC
		public unsafe static void DrawElements<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] ref T3 indices) where T3 : struct
		{
			fixed (T3* ptr = &indices)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr), mode, count, type, ptr, GL.EntryPoints[94]);
			}
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x0008FB00 File Offset: 0x0008DD00
		[Obsolete("Use strongly-typed overload instead")]
		public static void Enable(All cap)
		{
			calli(System.Void(System.Int32), cap, GL.EntryPoints[100]);
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x0008FB10 File Offset: 0x0008DD10
		public static void Enable(EnableCap cap)
		{
			calli(System.Void(System.Int32), cap, GL.EntryPoints[100]);
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x0008FB20 File Offset: 0x0008DD20
		[CLSCompliant(false)]
		public static void EnableVertexAttribArray(int index)
		{
			calli(System.Void(System.UInt32), index, GL.EntryPoints[103]);
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x0008FB30 File Offset: 0x0008DD30
		[CLSCompliant(false)]
		public static void EnableVertexAttribArray(uint index)
		{
			calli(System.Void(System.UInt32), index, GL.EntryPoints[103]);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x0008FB40 File Offset: 0x0008DD40
		public static void Finish()
		{
			calli(System.Void(), GL.EntryPoints[121]);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x0008FB50 File Offset: 0x0008DD50
		public static void Flush()
		{
			calli(System.Void(), GL.EntryPoints[123]);
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x0008FB60 File Offset: 0x0008DD60
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferRenderbuffer(All target, All attachment, All renderbuffertarget, int renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x0008FB74 File Offset: 0x0008DD74
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void FramebufferRenderbuffer(All target, All attachment, All renderbuffertarget, uint renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x0008FB88 File Offset: 0x0008DD88
		[CLSCompliant(false)]
		public static void FramebufferRenderbuffer(FramebufferTarget target, All attachment, RenderbufferTarget renderbuffertarget, int renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x0008FB9C File Offset: 0x0008DD9C
		[CLSCompliant(false)]
		public static void FramebufferRenderbuffer(FramebufferTarget target, All attachment, RenderbufferTarget renderbuffertarget, uint renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x0008FBB0 File Offset: 0x0008DDB0
		[CLSCompliant(false)]
		[Obsolete("Use FramebufferAttachment overload instead")]
		public static void FramebufferRenderbuffer(FramebufferTarget target, FramebufferSlot attachment, RenderbufferTarget renderbuffertarget, int renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x0008FBC4 File Offset: 0x0008DDC4
		[Obsolete("Use FramebufferAttachment overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferRenderbuffer(FramebufferTarget target, FramebufferSlot attachment, RenderbufferTarget renderbuffertarget, uint renderbuffer)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), target, attachment, renderbuffertarget, renderbuffer, GL.EntryPoints[125]);
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x0008FBD8 File Offset: 0x0008DDD8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(All target, All attachment, All textarget, int texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F1 RID: 14065 RVA: 0x0008FBF0 File Offset: 0x0008DDF0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(All target, All attachment, All textarget, uint texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x0008FC08 File Offset: 0x0008DE08
		[Obsolete("Use TextureTarget2d overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(FramebufferTarget target, All attachment, TextureTarget textarget, int texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x0008FC20 File Offset: 0x0008DE20
		[Obsolete("Use TextureTarget2d overload instead")]
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(FramebufferTarget target, All attachment, TextureTarget textarget, uint texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x0008FC38 File Offset: 0x0008DE38
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(FramebufferTarget target, All attachment, TextureTarget2d textarget, int texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F5 RID: 14069 RVA: 0x0008FC50 File Offset: 0x0008DE50
		[CLSCompliant(false)]
		public static void FramebufferTexture2D(FramebufferTarget target, All attachment, TextureTarget2d textarget, uint texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x0008FC68 File Offset: 0x0008DE68
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void FramebufferTexture2D(FramebufferTarget target, FramebufferSlot attachment, TextureTarget textarget, int texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F7 RID: 14071 RVA: 0x0008FC80 File Offset: 0x0008DE80
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void FramebufferTexture2D(FramebufferTarget target, FramebufferSlot attachment, TextureTarget textarget, uint texture, int level)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, textarget, texture, level, GL.EntryPoints[126]);
		}

		// Token: 0x060036F8 RID: 14072 RVA: 0x0008FC98 File Offset: 0x0008DE98
		[Obsolete("Use strongly-typed overload instead")]
		public static void FrontFace(All mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[131]);
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x0008FCAC File Offset: 0x0008DEAC
		public static void FrontFace(FrontFaceDirection mode)
		{
			calli(System.Void(System.Int32), mode, GL.EntryPoints[131]);
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x0008FCC0 File Offset: 0x0008DEC0
		[CLSCompliant(false)]
		public static int GenBuffer()
		{
			int result;
			calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[132]);
			return result;
		}

		// Token: 0x060036FB RID: 14075 RVA: 0x0008FCE4 File Offset: 0x0008DEE4
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, [Out] int[] buffers)
		{
			fixed (int* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[132]);
			}
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x0008FD18 File Offset: 0x0008DF18
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, out int buffers)
		{
			fixed (int* ptr = &buffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[132]);
			}
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x0008FD3C File Offset: 0x0008DF3C
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, [Out] int* buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, buffers, GL.EntryPoints[132]);
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x0008FD50 File Offset: 0x0008DF50
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, [Out] uint[] buffers)
		{
			fixed (uint* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[132]);
			}
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x0008FD84 File Offset: 0x0008DF84
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, out uint buffers)
		{
			fixed (uint* ptr = &buffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[132]);
			}
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x0008FDA8 File Offset: 0x0008DFA8
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, [Out] uint* buffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, buffers, GL.EntryPoints[132]);
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x0008FDBC File Offset: 0x0008DFBC
		[Obsolete("Use strongly-typed overload instead")]
		public static void GenerateMipmap(All target)
		{
			calli(System.Void(System.Int32), target, GL.EntryPoints[133]);
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x0008FDD0 File Offset: 0x0008DFD0
		public static void GenerateMipmap(TextureTarget target)
		{
			calli(System.Void(System.Int32), target, GL.EntryPoints[133]);
		}

		// Token: 0x06003703 RID: 14083 RVA: 0x0008FDE4 File Offset: 0x0008DFE4
		[CLSCompliant(false)]
		public static int GenFramebuffer()
		{
			int result;
			calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[135]);
			return result;
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x0008FE08 File Offset: 0x0008E008
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, [Out] int[] framebuffers)
		{
			fixed (int* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[135]);
			}
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x0008FE3C File Offset: 0x0008E03C
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, out int framebuffers)
		{
			fixed (int* ptr = &framebuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[135]);
			}
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x0008FE60 File Offset: 0x0008E060
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, [Out] int* framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, framebuffers, GL.EntryPoints[135]);
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x0008FE74 File Offset: 0x0008E074
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, [Out] uint[] framebuffers)
		{
			fixed (uint* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[135]);
			}
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x0008FEA8 File Offset: 0x0008E0A8
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, out uint framebuffers)
		{
			fixed (uint* ptr = &framebuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[135]);
			}
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x0008FECC File Offset: 0x0008E0CC
		[CLSCompliant(false)]
		public unsafe static void GenFramebuffers(int n, [Out] uint* framebuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, framebuffers, GL.EntryPoints[135]);
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x0008FEE0 File Offset: 0x0008E0E0
		[CLSCompliant(false)]
		public static int GenRenderbuffer()
		{
			int result;
			calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[139]);
			return result;
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x0008FF04 File Offset: 0x0008E104
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, [Out] int[] renderbuffers)
		{
			fixed (int* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[139]);
			}
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x0008FF38 File Offset: 0x0008E138
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, out int renderbuffers)
		{
			fixed (int* ptr = &renderbuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[139]);
			}
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x0008FF5C File Offset: 0x0008E15C
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, [Out] int* renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, renderbuffers, GL.EntryPoints[139]);
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x0008FF70 File Offset: 0x0008E170
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, [Out] uint[] renderbuffers)
		{
			fixed (uint* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[139]);
			}
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x0008FFA4 File Offset: 0x0008E1A4
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, out uint renderbuffers)
		{
			fixed (uint* ptr = &renderbuffers)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[139]);
			}
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x0008FFC8 File Offset: 0x0008E1C8
		[CLSCompliant(false)]
		public unsafe static void GenRenderbuffers(int n, [Out] uint* renderbuffers)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, renderbuffers, GL.EntryPoints[139]);
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x0008FFDC File Offset: 0x0008E1DC
		[CLSCompliant(false)]
		public static int GenTexture()
		{
			int result;
			calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[140]);
			return result;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x00090000 File Offset: 0x0008E200
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, [Out] int[] textures)
		{
			fixed (int* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[140]);
			}
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x00090034 File Offset: 0x0008E234
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, out int textures)
		{
			fixed (int* ptr = &textures)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[140]);
			}
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x00090058 File Offset: 0x0008E258
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, [Out] int* textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, textures, GL.EntryPoints[140]);
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x0009006C File Offset: 0x0008E26C
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, [Out] uint[] textures)
		{
			fixed (uint* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[140]);
			}
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x000900A0 File Offset: 0x0008E2A0
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, out uint textures)
		{
			fixed (uint* ptr = &textures)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[140]);
			}
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x000900C4 File Offset: 0x0008E2C4
		[CLSCompliant(false)]
		public unsafe static void GenTextures(int n, [Out] uint* textures)
		{
			calli(System.Void(System.Int32,System.UInt32*), n, textures, GL.EntryPoints[140]);
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x000900D8 File Offset: 0x0008E2D8
		[CLSCompliant(false)]
		public unsafe static void GetActiveAttrib(int program, int index, int bufSize, out int length, out int size, out ActiveAttribType type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (ActiveAttribType* ptr5 = &type)
					{
						ActiveAttribType* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[142]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x00090124 File Offset: 0x0008E324
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveAttrib(int program, int index, int bufSize, out int length, out int size, out All type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (All* ptr5 = &type)
					{
						All* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[142]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x00090170 File Offset: 0x0008E370
		[CLSCompliant(false)]
		public unsafe static void GetActiveAttrib(int program, int index, int bufSize, [Out] int* length, [Out] int* size, [Out] ActiveAttribType* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[142]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x000901B4 File Offset: 0x0008E3B4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveAttrib(int program, int index, int bufSize, [Out] int* length, [Out] int* size, [Out] All* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[142]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000901F8 File Offset: 0x0008E3F8
		[CLSCompliant(false)]
		public unsafe static void GetActiveAttrib(uint program, uint index, int bufSize, out int length, out int size, out ActiveAttribType type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (ActiveAttribType* ptr5 = &type)
					{
						ActiveAttribType* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[142]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x00090244 File Offset: 0x0008E444
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveAttrib(uint program, uint index, int bufSize, out int length, out int size, out All type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (All* ptr5 = &type)
					{
						All* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[142]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x00090290 File Offset: 0x0008E490
		[CLSCompliant(false)]
		public unsafe static void GetActiveAttrib(uint program, uint index, int bufSize, [Out] int* length, [Out] int* size, [Out] ActiveAttribType* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[142]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600371F RID: 14111 RVA: 0x000902D4 File Offset: 0x0008E4D4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveAttrib(uint program, uint index, int bufSize, [Out] int* length, [Out] int* size, [Out] All* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[142]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x00090318 File Offset: 0x0008E518
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(int program, int index, int bufSize, out int length, out int size, out ActiveUniformType type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (ActiveUniformType* ptr5 = &type)
					{
						ActiveUniformType* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[143]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x00090364 File Offset: 0x0008E564
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveUniform(int program, int index, int bufSize, out int length, out int size, out All type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (All* ptr5 = &type)
					{
						All* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[143]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000903B0 File Offset: 0x0008E5B0
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(int program, int index, int bufSize, [Out] int* length, [Out] int* size, [Out] ActiveUniformType* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[143]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000903F4 File Offset: 0x0008E5F4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetActiveUniform(int program, int index, int bufSize, [Out] int* length, [Out] int* size, [Out] All* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[143]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x00090438 File Offset: 0x0008E638
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(uint program, uint index, int bufSize, out int length, out int size, out ActiveUniformType type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (ActiveUniformType* ptr5 = &type)
					{
						ActiveUniformType* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[143]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x00090484 File Offset: 0x0008E684
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(uint program, uint index, int bufSize, out int length, out int size, out All type, [Out] StringBuilder name)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &size)
				{
					int* ptr4 = ptr3;
					fixed (All* ptr5 = &type)
					{
						All* ptr6 = ptr5;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, ptr2, ptr4, ptr6, intPtr, GL.EntryPoints[143]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000904D0 File Offset: 0x0008E6D0
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(uint program, uint index, int bufSize, [Out] int* length, [Out] int* size, [Out] ActiveUniformType* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[143]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x00090514 File Offset: 0x0008E714
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetActiveUniform(uint program, uint index, int bufSize, [Out] int* length, [Out] int* size, [Out] All* type, [Out] StringBuilder name)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)name.Capacity);
			calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.Int32*,System.Int32*,System.IntPtr), program, index, bufSize, length, size, type, intPtr, GL.EntryPoints[143]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, name);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x00090558 File Offset: 0x0008E758
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(int program, int maxCount, out int count, [Out] int[] shaders)
		{
			fixed (int* ptr = &count)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, ptr2, ptr3, GL.EntryPoints[144]);
				}
			}
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x00090594 File Offset: 0x0008E794
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(int program, int maxCount, out int count, out int shaders)
		{
			fixed (int* ptr = &count)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &shaders)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, ptr2, ptr3, GL.EntryPoints[144]);
				}
			}
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000905BC File Offset: 0x0008E7BC
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(int program, int maxCount, [Out] int* count, [Out] int* shaders)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, count, shaders, GL.EntryPoints[144]);
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000905D4 File Offset: 0x0008E7D4
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(uint program, int maxCount, out int count, [Out] uint[] shaders)
		{
			fixed (int* ptr = &count)
			{
				int* ptr2 = ptr;
				fixed (uint* ptr3 = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, ptr2, ptr3, GL.EntryPoints[144]);
				}
			}
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x00090610 File Offset: 0x0008E810
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(uint program, int maxCount, out int count, out uint shaders)
		{
			fixed (int* ptr = &count)
			{
				int* ptr2 = ptr;
				fixed (uint* ptr3 = &shaders)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, ptr2, ptr3, GL.EntryPoints[144]);
				}
			}
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x00090638 File Offset: 0x0008E838
		[CLSCompliant(false)]
		public unsafe static void GetAttachedShaders(uint program, int maxCount, [Out] int* count, [Out] uint* shaders)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.UInt32*), program, maxCount, count, shaders, GL.EntryPoints[144]);
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x00090650 File Offset: 0x0008E850
		[CLSCompliant(false)]
		public static int GetAttribLocation(int program, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			int result = calli(System.Int32(System.UInt32,System.IntPtr), program, intPtr, GL.EntryPoints[145]);
			BindingsBase.FreeStringPtr(intPtr);
			return result;
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x0009067C File Offset: 0x0008E87C
		[CLSCompliant(false)]
		public static int GetAttribLocation(uint program, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			int result = calli(System.Int32(System.UInt32,System.IntPtr), program, intPtr, GL.EntryPoints[145]);
			BindingsBase.FreeStringPtr(intPtr);
			return result;
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000906A8 File Offset: 0x0008E8A8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static bool GetBoolean(All pname)
		{
			bool result;
			calli(System.Void(System.Int32,System.Boolean*), pname, ref result, GL.EntryPoints[146]);
			return result;
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000906CC File Offset: 0x0008E8CC
		[CLSCompliant(false)]
		public static bool GetBoolean(GetPName pname)
		{
			bool result;
			calli(System.Void(System.Int32,System.Boolean*), pname, ref result, GL.EntryPoints[146]);
			return result;
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x000906F0 File Offset: 0x0008E8F0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetBoolean(All pname, [Out] bool[] data)
		{
			fixed (bool* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Boolean*), pname, ptr, GL.EntryPoints[146]);
			}
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x00090724 File Offset: 0x0008E924
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetBoolean(All pname, out bool data)
		{
			fixed (bool* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Boolean*), pname, ptr, GL.EntryPoints[146]);
			}
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x00090748 File Offset: 0x0008E948
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetBoolean(All pname, [Out] bool* data)
		{
			calli(System.Void(System.Int32,System.Boolean*), pname, data, GL.EntryPoints[146]);
		}

		// Token: 0x06003735 RID: 14133 RVA: 0x0009075C File Offset: 0x0008E95C
		[CLSCompliant(false)]
		public unsafe static void GetBoolean(GetPName pname, [Out] bool[] data)
		{
			fixed (bool* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Boolean*), pname, ptr, GL.EntryPoints[146]);
			}
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x00090790 File Offset: 0x0008E990
		[CLSCompliant(false)]
		public unsafe static void GetBoolean(GetPName pname, out bool data)
		{
			fixed (bool* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Boolean*), pname, ptr, GL.EntryPoints[146]);
			}
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x000907B4 File Offset: 0x0008E9B4
		[CLSCompliant(false)]
		public unsafe static void GetBoolean(GetPName pname, [Out] bool* data)
		{
			calli(System.Void(System.Int32,System.Boolean*), pname, data, GL.EntryPoints[146]);
		}

		// Token: 0x06003738 RID: 14136 RVA: 0x000907C8 File Offset: 0x0008E9C8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetBufferParameter(All target, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[147]);
			}
		}

		// Token: 0x06003739 RID: 14137 RVA: 0x00090800 File Offset: 0x0008EA00
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetBufferParameter(All target, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[147]);
			}
		}

		// Token: 0x0600373A RID: 14138 RVA: 0x00090824 File Offset: 0x0008EA24
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetBufferParameter(All target, All pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[147]);
		}

		// Token: 0x0600373B RID: 14139 RVA: 0x0009083C File Offset: 0x0008EA3C
		[CLSCompliant(false)]
		public unsafe static void GetBufferParameter(BufferTarget target, BufferParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[147]);
			}
		}

		// Token: 0x0600373C RID: 14140 RVA: 0x00090874 File Offset: 0x0008EA74
		[CLSCompliant(false)]
		public unsafe static void GetBufferParameter(BufferTarget target, BufferParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[147]);
			}
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x00090898 File Offset: 0x0008EA98
		[CLSCompliant(false)]
		public unsafe static void GetBufferParameter(BufferTarget target, BufferParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[147]);
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x000908B0 File Offset: 0x0008EAB0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] All[] sources, [Out] All[] types, [Out] int[] ids, [Out] All[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
		{
			fixed (All* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
			{
				All* ptr2 = ptr;
				fixed (All* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
				{
					All* ptr4 = ptr3;
					fixed (int* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
					{
						int* ptr6 = ptr5;
						fixed (All* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
						{
							All* ptr8 = ptr7;
							fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600373F RID: 14143 RVA: 0x00090968 File Offset: 0x0008EB68
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, out All sources, out All types, out int ids, out All severities, out int lengths, [Out] StringBuilder messageLog)
		{
			fixed (All* ptr = &sources)
			{
				All* ptr2 = ptr;
				fixed (All* ptr3 = &types)
				{
					All* ptr4 = ptr3;
					fixed (int* ptr5 = &ids)
					{
						int* ptr6 = ptr5;
						fixed (All* ptr7 = &severities)
						{
							All* ptr8 = ptr7;
							fixed (int* ptr9 = &lengths)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003740 RID: 14144 RVA: 0x000909C0 File Offset: 0x0008EBC0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] All* sources, [Out] All* types, [Out] int* ids, [Out] All* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
			int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[149]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x00090A04 File Offset: 0x0008EC04
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] DebugSourceExternal[] sources, [Out] DebugType[] types, [Out] int[] ids, [Out] DebugSeverity[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
		{
			fixed (DebugSourceExternal* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
			{
				DebugSourceExternal* ptr2 = ptr;
				fixed (DebugType* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
				{
					DebugType* ptr4 = ptr3;
					fixed (int* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
					{
						int* ptr6 = ptr5;
						fixed (DebugSeverity* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
						{
							DebugSeverity* ptr8 = ptr7;
							fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x00090ABC File Offset: 0x0008ECBC
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, out DebugSourceExternal sources, out DebugType types, out int ids, out DebugSeverity severities, out int lengths, [Out] StringBuilder messageLog)
		{
			fixed (DebugSourceExternal* ptr = &sources)
			{
				DebugSourceExternal* ptr2 = ptr;
				fixed (DebugType* ptr3 = &types)
				{
					DebugType* ptr4 = ptr3;
					fixed (int* ptr5 = &ids)
					{
						int* ptr6 = ptr5;
						fixed (DebugSeverity* ptr7 = &severities)
						{
							DebugSeverity* ptr8 = ptr7;
							fixed (int* ptr9 = &lengths)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x00090B14 File Offset: 0x0008ED14
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] DebugSourceExternal* sources, [Out] DebugType* types, [Out] int* ids, [Out] DebugSeverity* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
			int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[149]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}

		// Token: 0x06003744 RID: 14148 RVA: 0x00090B58 File Offset: 0x0008ED58
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] All[] sources, [Out] All[] types, [Out] uint[] ids, [Out] All[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
		{
			fixed (All* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
			{
				All* ptr2 = ptr;
				fixed (All* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
				{
					All* ptr4 = ptr3;
					fixed (uint* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
					{
						uint* ptr6 = ptr5;
						fixed (All* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
						{
							All* ptr8 = ptr7;
							fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x00090C10 File Offset: 0x0008EE10
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, out All sources, out All types, out uint ids, out All severities, out int lengths, [Out] StringBuilder messageLog)
		{
			fixed (All* ptr = &sources)
			{
				All* ptr2 = ptr;
				fixed (All* ptr3 = &types)
				{
					All* ptr4 = ptr3;
					fixed (uint* ptr5 = &ids)
					{
						uint* ptr6 = ptr5;
						fixed (All* ptr7 = &severities)
						{
							All* ptr8 = ptr7;
							fixed (int* ptr9 = &lengths)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x00090C68 File Offset: 0x0008EE68
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] All* sources, [Out] All* types, [Out] uint* ids, [Out] All* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
			int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[149]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x00090CAC File Offset: 0x0008EEAC
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] DebugSourceExternal[] sources, [Out] DebugType[] types, [Out] uint[] ids, [Out] DebugSeverity[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
		{
			fixed (DebugSourceExternal* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
			{
				DebugSourceExternal* ptr2 = ptr;
				fixed (DebugType* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
				{
					DebugType* ptr4 = ptr3;
					fixed (uint* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
					{
						uint* ptr6 = ptr5;
						fixed (DebugSeverity* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
						{
							DebugSeverity* ptr8 = ptr7;
							fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003748 RID: 14152 RVA: 0x00090D64 File Offset: 0x0008EF64
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, out DebugSourceExternal sources, out DebugType types, out uint ids, out DebugSeverity severities, out int lengths, [Out] StringBuilder messageLog)
		{
			fixed (DebugSourceExternal* ptr = &sources)
			{
				DebugSourceExternal* ptr2 = ptr;
				fixed (DebugType* ptr3 = &types)
				{
					DebugType* ptr4 = ptr3;
					fixed (uint* ptr5 = &ids)
					{
						uint* ptr6 = ptr5;
						fixed (DebugSeverity* ptr7 = &severities)
						{
							DebugSeverity* ptr8 = ptr7;
							fixed (int* ptr9 = &lengths)
							{
								int* ptr10 = ptr9;
								IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
								int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[149]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
								Marshal.FreeHGlobal(intPtr);
								return result;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003749 RID: 14153 RVA: 0x00090DBC File Offset: 0x0008EFBC
		[CLSCompliant(false)]
		public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] DebugSourceExternal* sources, [Out] DebugType* types, [Out] uint* ids, [Out] DebugSeverity* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
			int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[149]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
			Marshal.FreeHGlobal(intPtr);
			return result;
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x00090E00 File Offset: 0x0008F000
		public static ErrorCode GetError()
		{
			return calli(System.Int32(), GL.EntryPoints[153]);
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x00090E14 File Offset: 0x0008F014
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static float GetFloat(All pname)
		{
			float result;
			calli(System.Void(System.Int32,System.Single*), pname, ref result, GL.EntryPoints[156]);
			return result;
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x00090E38 File Offset: 0x0008F038
		[CLSCompliant(false)]
		public static float GetFloat(GetPName pname)
		{
			float result;
			calli(System.Void(System.Int32,System.Single*), pname, ref result, GL.EntryPoints[156]);
			return result;
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x00090E5C File Offset: 0x0008F05C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetFloat(All pname, [Out] float[] data)
		{
			fixed (float* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Single*), pname, ptr, GL.EntryPoints[156]);
			}
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x00090E90 File Offset: 0x0008F090
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetFloat(All pname, out float data)
		{
			fixed (float* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Single*), pname, ptr, GL.EntryPoints[156]);
			}
		}

		// Token: 0x0600374F RID: 14159 RVA: 0x00090EB4 File Offset: 0x0008F0B4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetFloat(All pname, [Out] float* data)
		{
			calli(System.Void(System.Int32,System.Single*), pname, data, GL.EntryPoints[156]);
		}

		// Token: 0x06003750 RID: 14160 RVA: 0x00090EC8 File Offset: 0x0008F0C8
		[CLSCompliant(false)]
		public unsafe static void GetFloat(GetPName pname, [Out] float[] data)
		{
			fixed (float* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Single*), pname, ptr, GL.EntryPoints[156]);
			}
		}

		// Token: 0x06003751 RID: 14161 RVA: 0x00090EFC File Offset: 0x0008F0FC
		[CLSCompliant(false)]
		public unsafe static void GetFloat(GetPName pname, out float data)
		{
			fixed (float* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Single*), pname, ptr, GL.EntryPoints[156]);
			}
		}

		// Token: 0x06003752 RID: 14162 RVA: 0x00090F20 File Offset: 0x0008F120
		[CLSCompliant(false)]
		public unsafe static void GetFloat(GetPName pname, [Out] float* data)
		{
			calli(System.Void(System.Int32,System.Single*), pname, data, GL.EntryPoints[156]);
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x00090F34 File Offset: 0x0008F134
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetFramebufferAttachmentParameter(All target, All attachment, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x06003754 RID: 14164 RVA: 0x00090F6C File Offset: 0x0008F16C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetFramebufferAttachmentParameter(All target, All attachment, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x00090F90 File Offset: 0x0008F190
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetFramebufferAttachmentParameter(All target, All attachment, All pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, @params, GL.EntryPoints[157]);
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x00090FA8 File Offset: 0x0008F1A8
		[CLSCompliant(false)]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, All attachment, FramebufferParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x00090FE0 File Offset: 0x0008F1E0
		[CLSCompliant(false)]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, All attachment, FramebufferParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x00091004 File Offset: 0x0008F204
		[CLSCompliant(false)]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, All attachment, FramebufferParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, @params, GL.EntryPoints[157]);
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x0009101C File Offset: 0x0008F21C
		[CLSCompliant(false)]
		[Obsolete("Use FramebufferAttachment overload instead")]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, FramebufferSlot attachment, FramebufferParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x00091054 File Offset: 0x0008F254
		[Obsolete("Use FramebufferAttachment overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, FramebufferSlot attachment, FramebufferParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, ptr, GL.EntryPoints[157]);
			}
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x00091078 File Offset: 0x0008F278
		[CLSCompliant(false)]
		[Obsolete("Use FramebufferAttachment overload instead")]
		public unsafe static void GetFramebufferAttachmentParameter(FramebufferTarget target, FramebufferSlot attachment, FramebufferParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32*), target, attachment, pname, @params, GL.EntryPoints[157]);
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x00091090 File Offset: 0x0008F290
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static int GetInteger(All pname)
		{
			int result;
			calli(System.Void(System.Int32,System.Int32*), pname, ref result, GL.EntryPoints[161]);
			return result;
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x000910B4 File Offset: 0x0008F2B4
		[CLSCompliant(false)]
		public static int GetInteger(GetPName pname)
		{
			int result;
			calli(System.Void(System.Int32,System.Int32*), pname, ref result, GL.EntryPoints[161]);
			return result;
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000910D8 File Offset: 0x0008F2D8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetInteger(All pname, [Out] int[] data)
		{
			fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32*), pname, ptr, GL.EntryPoints[161]);
			}
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x0009110C File Offset: 0x0008F30C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetInteger(All pname, out int data)
		{
			fixed (int* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32*), pname, ptr, GL.EntryPoints[161]);
			}
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x00091130 File Offset: 0x0008F330
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetInteger(All pname, [Out] int* data)
		{
			calli(System.Void(System.Int32,System.Int32*), pname, data, GL.EntryPoints[161]);
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x00091144 File Offset: 0x0008F344
		[CLSCompliant(false)]
		public unsafe static void GetInteger(GetPName pname, [Out] int[] data)
		{
			fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32*), pname, ptr, GL.EntryPoints[161]);
			}
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x00091178 File Offset: 0x0008F378
		[CLSCompliant(false)]
		public unsafe static void GetInteger(GetPName pname, out int data)
		{
			fixed (int* ptr = &data)
			{
				calli(System.Void(System.Int32,System.Int32*), pname, ptr, GL.EntryPoints[161]);
			}
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x0009119C File Offset: 0x0008F39C
		[CLSCompliant(false)]
		public unsafe static void GetInteger(GetPName pname, [Out] int* data)
		{
			calli(System.Void(System.Int32,System.Int32*), pname, data, GL.EntryPoints[161]);
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000911B0 File Offset: 0x0008F3B0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
		{
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x00091204 File Offset: 0x0008F404
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, out int length, [Out] StringBuilder label)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x00091244 File Offset: 0x0008F444
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, [Out] int* length, [Out] StringBuilder label)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[165]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x00091284 File Offset: 0x0008F484
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
		{
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x000912D8 File Offset: 0x0008F4D8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, out int length, [Out] StringBuilder label)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x00091318 File Offset: 0x0008F518
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, [Out] int* length, [Out] StringBuilder label)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[165]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x00091358 File Offset: 0x0008F558
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
		{
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x000913AC File Offset: 0x0008F5AC
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, out int length, [Out] StringBuilder label)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000913EC File Offset: 0x0008F5EC
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, [Out] int* length, [Out] StringBuilder label)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[165]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x0009142C File Offset: 0x0008F62C
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
		{
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x00091480 File Offset: 0x0008F680
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, out int length, [Out] StringBuilder label)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[165]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000914C0 File Offset: 0x0008F6C0
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, [Out] int* length, [Out] StringBuilder label)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[165]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x00091500 File Offset: 0x0008F700
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label)
		{
			fixed (int* ptr2 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				int* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, ptr3, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x00091550 File Offset: 0x0008F750
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, out int length, [Out] StringBuilder label)
		{
			fixed (int* ptr2 = &length)
			{
				int* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, ptr3, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x00091590 File Offset: 0x0008F790
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, [Out] int* length, [Out] StringBuilder label)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
			calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, length, intPtr, GL.EntryPoints[168]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x000915CC File Offset: 0x0008F7CC
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x00091630 File Offset: 0x0008F830
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = &length)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x00091684 File Offset: 0x0008F884
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000916D4 File Offset: 0x0008F8D4
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x0009173C File Offset: 0x0008F93C
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = &length)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x00091794 File Offset: 0x0008F994
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000917E8 File Offset: 0x0008F9E8
		[Obsolete("Use out overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x00091854 File Offset: 0x0008FA54
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = &length)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x000918AC File Offset: 0x0008FAAC
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x00091900 File Offset: 0x0008FB00
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = &ptr)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x00091954 File Offset: 0x0008FB54
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = &ptr)
			{
				T0* ptr3 = ptr2;
				fixed (int* ptr4 = &length)
				{
					int* ptr5 = ptr4;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[168]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x00091994 File Offset: 0x0008FB94
		[CLSCompliant(false)]
		[Obsolete("Use out overload instead")]
		public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
		{
			fixed (T0* ptr2 = &ptr)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[168]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x000919D4 File Offset: 0x0008FBD4
		[Obsolete("Use strongly-typed overload instead")]
		public static void GetPointer(All pname, [Out] IntPtr @params)
		{
			calli(System.Void(System.Int32,System.IntPtr), pname, @params, GL.EntryPoints[180]);
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x000919E8 File Offset: 0x0008FBE8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x00091A1C File Offset: 0x0008FC1C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[,] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x00091A54 File Offset: 0x0008FC54
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[,,] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x00091A90 File Offset: 0x0008FC90
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetPointer<T1>(All pname, [In] [Out] ref T1 @params) where T1 : struct
		{
			fixed (T1* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x00091AB4 File Offset: 0x0008FCB4
		public static void GetPointer(GetPointervPName pname, [Out] IntPtr @params)
		{
			calli(System.Void(System.Int32,System.IntPtr), pname, @params, GL.EntryPoints[180]);
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x00091AC8 File Offset: 0x0008FCC8
		[CLSCompliant(false)]
		public unsafe static void GetPointer<T1>(GetPointervPName pname, [In] [Out] T1[] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x00091AFC File Offset: 0x0008FCFC
		[CLSCompliant(false)]
		public unsafe static void GetPointer<T1>(GetPointervPName pname, [In] [Out] T1[,] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003787 RID: 14215 RVA: 0x00091B34 File Offset: 0x0008FD34
		[CLSCompliant(false)]
		public unsafe static void GetPointer<T1>(GetPointervPName pname, [In] [Out] T1[,,] @params) where T1 : struct
		{
			fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x00091B70 File Offset: 0x0008FD70
		public unsafe static void GetPointer<T1>(GetPointervPName pname, [In] [Out] ref T1 @params) where T1 : struct
		{
			fixed (T1* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[180]);
			}
		}

		// Token: 0x06003789 RID: 14217 RVA: 0x00091B94 File Offset: 0x0008FD94
		[CLSCompliant(false)]
		public unsafe static void GetProgramInfoLog(int program, int bufSize, out int length, [Out] StringBuilder infoLog)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), program, bufSize, ptr2, intPtr, GL.EntryPoints[183]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600378A RID: 14218 RVA: 0x00091BD4 File Offset: 0x0008FDD4
		[CLSCompliant(false)]
		public unsafe static void GetProgramInfoLog(int program, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), program, bufSize, length, intPtr, GL.EntryPoints[183]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600378B RID: 14219 RVA: 0x00091C10 File Offset: 0x0008FE10
		[CLSCompliant(false)]
		public unsafe static void GetProgramInfoLog(uint program, int bufSize, out int length, [Out] StringBuilder infoLog)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), program, bufSize, ptr2, intPtr, GL.EntryPoints[183]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x00091C50 File Offset: 0x0008FE50
		[CLSCompliant(false)]
		public unsafe static void GetProgramInfoLog(uint program, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), program, bufSize, length, intPtr, GL.EntryPoints[183]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x00091C8C File Offset: 0x0008FE8C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetProgram(int program, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x00091CC4 File Offset: 0x0008FEC4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x00091CE8 File Offset: 0x0008FEE8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x00091D00 File Offset: 0x0008FF00
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, GetProgramParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x00091D38 File Offset: 0x0008FF38
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, GetProgramParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x00091D5C File Offset: 0x0008FF5C
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, GetProgramParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x00091D74 File Offset: 0x0008FF74
		[CLSCompliant(false)]
		[Obsolete("Use GetProgramParameterName overload instead")]
		public unsafe static void GetProgram(int program, ProgramParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003794 RID: 14228 RVA: 0x00091DAC File Offset: 0x0008FFAC
		[Obsolete("Use GetProgramParameterName overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetProgram(int program, ProgramParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003795 RID: 14229 RVA: 0x00091DD0 File Offset: 0x0008FFD0
		[CLSCompliant(false)]
		[Obsolete("Use GetProgramParameterName overload instead")]
		public unsafe static void GetProgram(int program, ProgramParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x00091DE8 File Offset: 0x0008FFE8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetProgram(uint program, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x00091E20 File Offset: 0x00090020
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetProgram(uint program, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x00091E44 File Offset: 0x00090044
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetProgram(uint program, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x00091E5C File Offset: 0x0009005C
		[CLSCompliant(false)]
		public unsafe static void GetProgram(uint program, GetProgramParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x00091E94 File Offset: 0x00090094
		[CLSCompliant(false)]
		public unsafe static void GetProgram(uint program, GetProgramParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x00091EB8 File Offset: 0x000900B8
		[CLSCompliant(false)]
		public unsafe static void GetProgram(uint program, GetProgramParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x00091ED0 File Offset: 0x000900D0
		[CLSCompliant(false)]
		[Obsolete("Use GetProgramParameterName overload instead")]
		public unsafe static void GetProgram(uint program, ProgramParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x00091F08 File Offset: 0x00090108
		[Obsolete("Use GetProgramParameterName overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetProgram(uint program, ProgramParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, ptr, GL.EntryPoints[184]);
			}
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x00091F2C File Offset: 0x0009012C
		[CLSCompliant(false)]
		[Obsolete("Use GetProgramParameterName overload instead")]
		public unsafe static void GetProgram(uint program, ProgramParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, pname, @params, GL.EntryPoints[184]);
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x00091F44 File Offset: 0x00090144
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetRenderbufferParameter(All target, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[192]);
			}
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x00091F7C File Offset: 0x0009017C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetRenderbufferParameter(All target, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[192]);
			}
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x00091FA0 File Offset: 0x000901A0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetRenderbufferParameter(All target, All pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[192]);
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x00091FB8 File Offset: 0x000901B8
		[CLSCompliant(false)]
		public unsafe static void GetRenderbufferParameter(RenderbufferTarget target, RenderbufferParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[192]);
			}
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x00091FF0 File Offset: 0x000901F0
		[CLSCompliant(false)]
		public unsafe static void GetRenderbufferParameter(RenderbufferTarget target, RenderbufferParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[192]);
			}
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x00092014 File Offset: 0x00090214
		[CLSCompliant(false)]
		public unsafe static void GetRenderbufferParameter(RenderbufferTarget target, RenderbufferParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[192]);
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x0009202C File Offset: 0x0009022C
		[CLSCompliant(false)]
		public unsafe static void GetShaderInfoLog(int shader, int bufSize, out int length, [Out] StringBuilder infoLog)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, ptr2, intPtr, GL.EntryPoints[195]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x0009206C File Offset: 0x0009026C
		[CLSCompliant(false)]
		public unsafe static void GetShaderInfoLog(int shader, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, length, intPtr, GL.EntryPoints[195]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000920A8 File Offset: 0x000902A8
		[CLSCompliant(false)]
		public unsafe static void GetShaderInfoLog(uint shader, int bufSize, out int length, [Out] StringBuilder infoLog)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, ptr2, intPtr, GL.EntryPoints[195]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000920E8 File Offset: 0x000902E8
		[CLSCompliant(false)]
		public unsafe static void GetShaderInfoLog(uint shader, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, length, intPtr, GL.EntryPoints[195]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x00092124 File Offset: 0x00090324
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetShader(int shader, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x0009215C File Offset: 0x0009035C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetShader(int shader, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x00092180 File Offset: 0x00090380
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetShader(int shader, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, @params, GL.EntryPoints[196]);
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x00092198 File Offset: 0x00090398
		[CLSCompliant(false)]
		public unsafe static void GetShader(int shader, ShaderParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x000921D0 File Offset: 0x000903D0
		[CLSCompliant(false)]
		public unsafe static void GetShader(int shader, ShaderParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x000921F4 File Offset: 0x000903F4
		[CLSCompliant(false)]
		public unsafe static void GetShader(int shader, ShaderParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, @params, GL.EntryPoints[196]);
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x0009220C File Offset: 0x0009040C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetShader(uint shader, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x00092244 File Offset: 0x00090444
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetShader(uint shader, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x00092268 File Offset: 0x00090468
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetShader(uint shader, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, @params, GL.EntryPoints[196]);
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x00092280 File Offset: 0x00090480
		[CLSCompliant(false)]
		public unsafe static void GetShader(uint shader, ShaderParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x000922B8 File Offset: 0x000904B8
		[CLSCompliant(false)]
		public unsafe static void GetShader(uint shader, ShaderParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, ptr, GL.EntryPoints[196]);
			}
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x000922DC File Offset: 0x000904DC
		[CLSCompliant(false)]
		public unsafe static void GetShader(uint shader, ShaderParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), shader, pname, @params, GL.EntryPoints[196]);
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000922F4 File Offset: 0x000904F4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetShaderPrecisionFormat(All shadertype, All precisiontype, [Out] int[] range, [Out] int[] precision)
		{
			fixed (int* ptr = ref (range != null && range.Length != 0) ? ref range[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = ref (precision != null && precision.Length != 0) ? ref precision[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, ptr2, ptr3, GL.EntryPoints[197]);
				}
			}
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x00092340 File Offset: 0x00090540
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetShaderPrecisionFormat(All shadertype, All precisiontype, out int range, out int precision)
		{
			fixed (int* ptr = &range)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &precision)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, ptr2, ptr3, GL.EntryPoints[197]);
				}
			}
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x00092368 File Offset: 0x00090568
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetShaderPrecisionFormat(All shadertype, All precisiontype, [Out] int* range, [Out] int* precision)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, range, precision, GL.EntryPoints[197]);
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x00092380 File Offset: 0x00090580
		[CLSCompliant(false)]
		public unsafe static void GetShaderPrecisionFormat(ShaderType shadertype, ShaderPrecision precisiontype, [Out] int[] range, [Out] int[] precision)
		{
			fixed (int* ptr = ref (range != null && range.Length != 0) ? ref range[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = ref (precision != null && precision.Length != 0) ? ref precision[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, ptr2, ptr3, GL.EntryPoints[197]);
				}
			}
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x000923CC File Offset: 0x000905CC
		[CLSCompliant(false)]
		public unsafe static void GetShaderPrecisionFormat(ShaderType shadertype, ShaderPrecision precisiontype, out int range, out int precision)
		{
			fixed (int* ptr = &range)
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &precision)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, ptr2, ptr3, GL.EntryPoints[197]);
				}
			}
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x000923F4 File Offset: 0x000905F4
		[CLSCompliant(false)]
		public unsafe static void GetShaderPrecisionFormat(ShaderType shadertype, ShaderPrecision precisiontype, [Out] int* range, [Out] int* precision)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*,System.Int32*), shadertype, precisiontype, range, precision, GL.EntryPoints[197]);
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0009240C File Offset: 0x0009060C
		[CLSCompliant(false)]
		public unsafe static void GetShaderSource(int shader, int bufSize, out int length, [Out] StringBuilder source)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, ptr2, intPtr, GL.EntryPoints[198]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x0009244C File Offset: 0x0009064C
		[CLSCompliant(false)]
		public unsafe static void GetShaderSource(int shader, int bufSize, [Out] int* length, [Out] StringBuilder source)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, length, intPtr, GL.EntryPoints[198]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x00092488 File Offset: 0x00090688
		[CLSCompliant(false)]
		public unsafe static void GetShaderSource(uint shader, int bufSize, out int length, [Out] StringBuilder source)
		{
			fixed (int* ptr = &length)
			{
				int* ptr2 = ptr;
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, ptr2, intPtr, GL.EntryPoints[198]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x000924C8 File Offset: 0x000906C8
		[CLSCompliant(false)]
		public unsafe static void GetShaderSource(uint shader, int bufSize, [Out] int* length, [Out] StringBuilder source)
		{
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
			calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufSize, length, intPtr, GL.EntryPoints[198]);
			BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
			Marshal.FreeHGlobal(intPtr);
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x00092504 File Offset: 0x00090704
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static string GetString(All name)
		{
			return new string((sbyte*)((void*)calli(System.IntPtr(System.Int32), name, GL.EntryPoints[199])));
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x00092524 File Offset: 0x00090724
		public unsafe static string GetString(StringName name)
		{
			return new string((sbyte*)((void*)calli(System.IntPtr(System.Int32), name, GL.EntryPoints[199])));
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x00092544 File Offset: 0x00090744
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetTexParameter(All target, All pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x0009257C File Offset: 0x0009077C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetTexParameter(All target, All pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000925A0 File Offset: 0x000907A0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(All target, All pname, [Out] float* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, @params, GL.EntryPoints[201]);
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x000925B8 File Offset: 0x000907B8
		[Obsolete("Use GetTextureParameterName overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x000925F0 File Offset: 0x000907F0
		[CLSCompliant(false)]
		[Obsolete("Use GetTextureParameterName overload instead")]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x00092614 File Offset: 0x00090814
		[CLSCompliant(false)]
		[Obsolete("Use GetTextureParameterName overload instead")]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, [Out] float* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, @params, GL.EntryPoints[201]);
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x0009262C File Offset: 0x0009082C
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x00092664 File Offset: 0x00090864
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[201]);
			}
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x00092688 File Offset: 0x00090888
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, [Out] float* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, @params, GL.EntryPoints[201]);
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x000926A0 File Offset: 0x000908A0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(All target, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x000926D8 File Offset: 0x000908D8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(All target, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x000926FC File Offset: 0x000908FC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetTexParameter(All target, All pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[204]);
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x00092714 File Offset: 0x00090914
		[Obsolete("Use GetTextureParameterName overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x0009274C File Offset: 0x0009094C
		[Obsolete("Use GetTextureParameterName overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x00092770 File Offset: 0x00090970
		[CLSCompliant(false)]
		[Obsolete("Use GetTextureParameterName overload instead")]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[204]);
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x00092788 File Offset: 0x00090988
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x000927C0 File Offset: 0x000909C0
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[204]);
			}
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x000927E4 File Offset: 0x000909E4
		[CLSCompliant(false)]
		public unsafe static void GetTexParameter(TextureTarget target, GetTextureParameterName pname, [Out] int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[204]);
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x000927FC File Offset: 0x000909FC
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, ptr, GL.EntryPoints[206]);
			}
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x00092834 File Offset: 0x00090A34
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, ptr, GL.EntryPoints[206]);
			}
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x00092858 File Offset: 0x00090A58
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, @params, GL.EntryPoints[206]);
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x00092870 File Offset: 0x00090A70
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, ptr, GL.EntryPoints[206]);
			}
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000928A8 File Offset: 0x00090AA8
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, ptr, GL.EntryPoints[206]);
			}
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000928CC File Offset: 0x00090ACC
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), program, location, @params, GL.EntryPoints[206]);
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000928E4 File Offset: 0x00090AE4
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, ptr, GL.EntryPoints[207]);
			}
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x0009291C File Offset: 0x00090B1C
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, ptr, GL.EntryPoints[207]);
			}
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x00092940 File Offset: 0x00090B40
		[CLSCompliant(false)]
		public unsafe static void GetUniform(int program, int location, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, @params, GL.EntryPoints[207]);
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x00092958 File Offset: 0x00090B58
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, ptr, GL.EntryPoints[207]);
			}
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x00092990 File Offset: 0x00090B90
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, ptr, GL.EntryPoints[207]);
			}
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x000929B4 File Offset: 0x00090BB4
		[CLSCompliant(false)]
		public unsafe static void GetUniform(uint program, int location, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), program, location, @params, GL.EntryPoints[207]);
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x000929CC File Offset: 0x00090BCC
		[CLSCompliant(false)]
		public static int GetUniformLocation(int program, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			int result = calli(System.Int32(System.UInt32,System.IntPtr), program, intPtr, GL.EntryPoints[208]);
			BindingsBase.FreeStringPtr(intPtr);
			return result;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x000929F8 File Offset: 0x00090BF8
		[CLSCompliant(false)]
		public static int GetUniformLocation(uint program, string name)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(name);
			int result = calli(System.Int32(System.UInt32,System.IntPtr), program, intPtr, GL.EntryPoints[208]);
			BindingsBase.FreeStringPtr(intPtr);
			return result;
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x00092A24 File Offset: 0x00090C24
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, All pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x00092A5C File Offset: 0x00090C5C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(int index, All pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x00092A80 File Offset: 0x00090C80
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, All pname, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, @params, GL.EntryPoints[209]);
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x00092A98 File Offset: 0x00090C98
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x00092AD0 File Offset: 0x00090CD0
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x00092AF4 File Offset: 0x00090CF4
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, @params, GL.EntryPoints[209]);
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x00092B0C File Offset: 0x00090D0C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, All pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x00092B44 File Offset: 0x00090D44
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(uint index, All pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x00092B68 File Offset: 0x00090D68
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, All pname, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, @params, GL.EntryPoints[209]);
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x00092B80 File Offset: 0x00090D80
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, [Out] float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x00092BB8 File Offset: 0x00090DB8
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, out float @params)
		{
			fixed (float* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, ptr, GL.EntryPoints[209]);
			}
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x00092BDC File Offset: 0x00090DDC
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, [Out] float* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Single*), index, pname, @params, GL.EntryPoints[209]);
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x00092BF4 File Offset: 0x00090DF4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x00092C2C File Offset: 0x00090E2C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(int index, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x00092C50 File Offset: 0x00090E50
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(int index, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, @params, GL.EntryPoints[210]);
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x00092C68 File Offset: 0x00090E68
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x00092CA0 File Offset: 0x00090EA0
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x00092CC4 File Offset: 0x00090EC4
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(int index, VertexAttribParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, @params, GL.EntryPoints[210]);
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x00092CDC File Offset: 0x00090EDC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(uint index, All pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x00092D14 File Offset: 0x00090F14
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(uint index, All pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F5 RID: 14325 RVA: 0x00092D38 File Offset: 0x00090F38
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttrib(uint index, All pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, @params, GL.EntryPoints[210]);
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x00092D50 File Offset: 0x00090F50
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, [Out] int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x00092D88 File Offset: 0x00090F88
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, out int @params)
		{
			fixed (int* ptr = &@params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, ptr, GL.EntryPoints[210]);
			}
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x00092DAC File Offset: 0x00090FAC
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttrib(uint index, VertexAttribParameter pname, [Out] int* @params)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32*), index, pname, @params, GL.EntryPoints[210]);
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x00092DC4 File Offset: 0x00090FC4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void GetVertexAttribPointer(int index, All pname, [Out] IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, pointer, GL.EntryPoints[211]);
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x00092DDC File Offset: 0x00090FDC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(int index, All pname, [In] [Out] T2[] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x00092E14 File Offset: 0x00091014
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(int index, All pname, [In] [Out] T2[,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x00092E50 File Offset: 0x00091050
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(int index, All pname, [In] [Out] T2[,,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x060037FD RID: 14333 RVA: 0x00092E8C File Offset: 0x0009108C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(int index, All pname, [In] [Out] ref T2 pointer) where T2 : struct
		{
			fixed (T2* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x00092EB0 File Offset: 0x000910B0
		[CLSCompliant(false)]
		public static void GetVertexAttribPointer(int index, VertexAttribPointerParameter pname, [Out] IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, pointer, GL.EntryPoints[211]);
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x00092EC8 File Offset: 0x000910C8
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(int index, VertexAttribPointerParameter pname, [In] [Out] T2[] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x00092F00 File Offset: 0x00091100
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(int index, VertexAttribPointerParameter pname, [In] [Out] T2[,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x00092F3C File Offset: 0x0009113C
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(int index, VertexAttribPointerParameter pname, [In] [Out] T2[,,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x00092F78 File Offset: 0x00091178
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(int index, VertexAttribPointerParameter pname, [In] [Out] ref T2 pointer) where T2 : struct
		{
			fixed (T2* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x00092F9C File Offset: 0x0009119C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void GetVertexAttribPointer(uint index, All pname, [Out] IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, pointer, GL.EntryPoints[211]);
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x00092FB4 File Offset: 0x000911B4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, All pname, [In] [Out] T2[] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x00092FEC File Offset: 0x000911EC
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, All pname, [In] [Out] T2[,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x00093028 File Offset: 0x00091228
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, All pname, [In] [Out] T2[,,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x00093064 File Offset: 0x00091264
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, All pname, [In] [Out] ref T2 pointer) where T2 : struct
		{
			fixed (T2* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x00093088 File Offset: 0x00091288
		[CLSCompliant(false)]
		public static void GetVertexAttribPointer(uint index, VertexAttribPointerParameter pname, [Out] IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, pointer, GL.EntryPoints[211]);
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000930A0 File Offset: 0x000912A0
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, VertexAttribPointerParameter pname, [In] [Out] T2[] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000930D8 File Offset: 0x000912D8
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, VertexAttribPointerParameter pname, [In] [Out] T2[,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x00093114 File Offset: 0x00091314
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, VertexAttribPointerParameter pname, [In] [Out] T2[,,] pointer) where T2 : struct
		{
			fixed (T2* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x00093150 File Offset: 0x00091350
		[CLSCompliant(false)]
		public unsafe static void GetVertexAttribPointer<T2>(uint index, VertexAttribPointerParameter pname, [In] [Out] ref T2 pointer) where T2 : struct
		{
			fixed (T2* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr), index, pname, ptr, GL.EntryPoints[211]);
			}
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x00093174 File Offset: 0x00091374
		[Obsolete("Use strongly-typed overload instead")]
		public static void Hint(All target, All mode)
		{
			calli(System.Void(System.Int32,System.Int32), target, mode, GL.EntryPoints[212]);
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x00093188 File Offset: 0x00091388
		public static void Hint(HintTarget target, HintMode mode)
		{
			calli(System.Void(System.Int32,System.Int32), target, mode, GL.EntryPoints[212]);
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x0009319C File Offset: 0x0009139C
		[CLSCompliant(false)]
		public static bool IsBuffer(int buffer)
		{
			return calli(System.Byte(System.UInt32), buffer, GL.EntryPoints[214]);
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000931B0 File Offset: 0x000913B0
		[CLSCompliant(false)]
		public static bool IsBuffer(uint buffer)
		{
			return calli(System.Byte(System.UInt32), buffer, GL.EntryPoints[214]);
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x000931C4 File Offset: 0x000913C4
		[Obsolete("Use strongly-typed overload instead")]
		public static bool IsEnabled(All cap)
		{
			return calli(System.Byte(System.Int32), cap, GL.EntryPoints[215]);
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000931D8 File Offset: 0x000913D8
		public static bool IsEnabled(EnableCap cap)
		{
			return calli(System.Byte(System.Int32), cap, GL.EntryPoints[215]);
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000931EC File Offset: 0x000913EC
		[CLSCompliant(false)]
		public static bool IsFramebuffer(int framebuffer)
		{
			return calli(System.Byte(System.UInt32), framebuffer, GL.EntryPoints[218]);
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x00093200 File Offset: 0x00091400
		[CLSCompliant(false)]
		public static bool IsFramebuffer(uint framebuffer)
		{
			return calli(System.Byte(System.UInt32), framebuffer, GL.EntryPoints[218]);
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x00093214 File Offset: 0x00091414
		[CLSCompliant(false)]
		public static bool IsProgram(int program)
		{
			return calli(System.Byte(System.UInt32), program, GL.EntryPoints[219]);
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x00093228 File Offset: 0x00091428
		[CLSCompliant(false)]
		public static bool IsProgram(uint program)
		{
			return calli(System.Byte(System.UInt32), program, GL.EntryPoints[219]);
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x0009323C File Offset: 0x0009143C
		[CLSCompliant(false)]
		public static bool IsRenderbuffer(int renderbuffer)
		{
			return calli(System.Byte(System.UInt32), renderbuffer, GL.EntryPoints[222]);
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x00093250 File Offset: 0x00091450
		[CLSCompliant(false)]
		public static bool IsRenderbuffer(uint renderbuffer)
		{
			return calli(System.Byte(System.UInt32), renderbuffer, GL.EntryPoints[222]);
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x00093264 File Offset: 0x00091464
		[CLSCompliant(false)]
		public static bool IsShader(int shader)
		{
			return calli(System.Byte(System.UInt32), shader, GL.EntryPoints[223]);
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x00093278 File Offset: 0x00091478
		[CLSCompliant(false)]
		public static bool IsShader(uint shader)
		{
			return calli(System.Byte(System.UInt32), shader, GL.EntryPoints[223]);
		}

		// Token: 0x0600381B RID: 14363 RVA: 0x0009328C File Offset: 0x0009148C
		[CLSCompliant(false)]
		public static bool IsTexture(int texture)
		{
			return calli(System.Byte(System.UInt32), texture, GL.EntryPoints[225]);
		}

		// Token: 0x0600381C RID: 14364 RVA: 0x000932A0 File Offset: 0x000914A0
		[CLSCompliant(false)]
		public static bool IsTexture(uint texture)
		{
			return calli(System.Byte(System.UInt32), texture, GL.EntryPoints[225]);
		}

		// Token: 0x0600381D RID: 14365 RVA: 0x000932B4 File Offset: 0x000914B4
		public static void LineWidth(float width)
		{
			calli(System.Void(System.Single), width, GL.EntryPoints[228]);
		}

		// Token: 0x0600381E RID: 14366 RVA: 0x000932C8 File Offset: 0x000914C8
		[CLSCompliant(false)]
		public static void LinkProgram(int program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[229]);
		}

		// Token: 0x0600381F RID: 14367 RVA: 0x000932DC File Offset: 0x000914DC
		[CLSCompliant(false)]
		public static void LinkProgram(uint program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[229]);
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x000932F0 File Offset: 0x000914F0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void ObjectLabel(All identifier, int name, int length, string label)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[235]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x00093320 File Offset: 0x00091520
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void ObjectLabel(All identifier, uint name, int length, string label)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[235]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x00093350 File Offset: 0x00091550
		[CLSCompliant(false)]
		public static void ObjectLabel(ObjectLabelIdentifier identifier, int name, int length, string label)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[235]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x00093380 File Offset: 0x00091580
		[CLSCompliant(false)]
		public static void ObjectLabel(ObjectLabelIdentifier identifier, uint name, int length, string label)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[235]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003824 RID: 14372 RVA: 0x000933B0 File Offset: 0x000915B0
		public static void ObjectPtrLabel(IntPtr ptr, int length, string label)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
			calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr, length, intPtr, GL.EntryPoints[237]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x06003825 RID: 14373 RVA: 0x000933E0 File Offset: 0x000915E0
		[CLSCompliant(false)]
		public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[] ptr, int length, string label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[237]);
				BindingsBase.FreeStringPtr(intPtr);
			}
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x00093424 File Offset: 0x00091624
		[CLSCompliant(false)]
		public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int length, string label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[237]);
				BindingsBase.FreeStringPtr(intPtr);
			}
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x0009346C File Offset: 0x0009166C
		[CLSCompliant(false)]
		public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int length, string label) where T0 : struct
		{
			fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[237]);
				BindingsBase.FreeStringPtr(intPtr);
			}
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000934B4 File Offset: 0x000916B4
		public unsafe static void ObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int length, string label) where T0 : struct
		{
			fixed (T0* ptr2 = &ptr)
			{
				T0* ptr3 = ptr2;
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[237]);
				BindingsBase.FreeStringPtr(intPtr);
			}
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000934E4 File Offset: 0x000916E4
		[Obsolete("Use strongly-typed overload instead")]
		public static void PixelStore(All pname, int param)
		{
			calli(System.Void(System.Int32,System.Int32), pname, param, GL.EntryPoints[240]);
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000934F8 File Offset: 0x000916F8
		public static void PixelStore(PixelStoreParameter pname, int param)
		{
			calli(System.Void(System.Int32,System.Int32), pname, param, GL.EntryPoints[240]);
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x0009350C File Offset: 0x0009170C
		public static void PolygonOffset(float factor, float units)
		{
			calli(System.Void(System.Single,System.Single), factor, units, GL.EntryPoints[241]);
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x00093520 File Offset: 0x00091720
		public static void PopDebugGroup()
		{
			calli(System.Void(), GL.EntryPoints[242]);
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x00093534 File Offset: 0x00091734
		[CLSCompliant(false)]
		public static void PushDebugGroup(All source, int id, int length, string message)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(message);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), source, id, length, intPtr, GL.EntryPoints[281]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x00093564 File Offset: 0x00091764
		[CLSCompliant(false)]
		public static void PushDebugGroup(All source, uint id, int length, string message)
		{
			IntPtr intPtr = BindingsBase.MarshalStringToPtr(message);
			calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), source, id, length, intPtr, GL.EntryPoints[281]);
			BindingsBase.FreeStringPtr(intPtr);
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x00093594 File Offset: 0x00091794
		[Obsolete("Use strongly-typed overload instead")]
		public static void ReadPixels(int x, int y, int width, int height, All format, All type, [Out] IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, pixels, GL.EntryPoints[288]);
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000935BC File Offset: 0x000917BC
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, All format, All type, [In] [Out] T6[] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000935FC File Offset: 0x000917FC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, All format, All type, [In] [Out] T6[,] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x00093640 File Offset: 0x00091840
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, All format, All type, [In] [Out] T6[,,] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x00093684 File Offset: 0x00091884
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, All format, All type, [In] [Out] ref T6 pixels) where T6 : struct
		{
			fixed (T6* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000936B0 File Offset: 0x000918B0
		public static void ReadPixels(int x, int y, int width, int height, PixelFormat format, PixelType type, [Out] IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, pixels, GL.EntryPoints[288]);
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000936D8 File Offset: 0x000918D8
		[CLSCompliant(false)]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, PixelFormat format, PixelType type, [In] [Out] T6[] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x00093718 File Offset: 0x00091918
		[CLSCompliant(false)]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, PixelFormat format, PixelType type, [In] [Out] T6[,] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x0009375C File Offset: 0x0009195C
		[CLSCompliant(false)]
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, PixelFormat format, PixelType type, [In] [Out] T6[,,] pixels) where T6 : struct
		{
			fixed (T6* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000937A0 File Offset: 0x000919A0
		public unsafe static void ReadPixels<T6>(int x, int y, int width, int height, PixelFormat format, PixelType type, [In] [Out] ref T6 pixels) where T6 : struct
		{
			fixed (T6* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, ptr, GL.EntryPoints[288]);
			}
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000937CC File Offset: 0x000919CC
		public static void ReleaseShaderCompiler()
		{
			calli(System.Void(), GL.EntryPoints[289]);
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000937E0 File Offset: 0x000919E0
		[Obsolete("Use strongly-typed overload instead")]
		public static void RenderbufferStorage(All target, All internalformat, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), target, internalformat, width, height, GL.EntryPoints[290]);
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000937F8 File Offset: 0x000919F8
		public static void RenderbufferStorage(RenderbufferTarget target, RenderbufferInternalFormat internalformat, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), target, internalformat, width, height, GL.EntryPoints[290]);
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x00093810 File Offset: 0x00091A10
		public static void SampleCoverage(float value, bool invert)
		{
			calli(System.Void(System.Single,System.Boolean), value, invert, GL.EntryPoints[297]);
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x00093824 File Offset: 0x00091A24
		public static void Scissor(int x, int y, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), x, y, width, height, GL.EntryPoints[300]);
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x0009383C File Offset: 0x00091A3C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary(int count, int[] shaders, All binaryformat, IntPtr binary, int length)
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x00093874 File Offset: 0x00091A74
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000938C4 File Offset: 0x00091AC4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00093918 File Offset: 0x00091B18
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x0009396C File Offset: 0x00091B6C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x000939A8 File Offset: 0x00091BA8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, int[] shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x000939E0 File Offset: 0x00091BE0
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x00093A30 File Offset: 0x00091C30
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x00093A84 File Offset: 0x00091C84
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x00093AD8 File Offset: 0x00091CD8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x00093B14 File Offset: 0x00091D14
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, ref int shaders, All binaryformat, IntPtr binary, int length)
		{
			fixed (int* ptr = &shaders)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x00093B3C File Offset: 0x00091D3C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x00093B78 File Offset: 0x00091D78
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x00093BB8 File Offset: 0x00091DB8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x00093BF8 File Offset: 0x00091DF8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x00093C24 File Offset: 0x00091E24
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, ref int shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			fixed (int* ptr = &shaders)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x00093C4C File Offset: 0x00091E4C
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x00093C88 File Offset: 0x00091E88
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x00093CC8 File Offset: 0x00091EC8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x00093D08 File Offset: 0x00091F08
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref int shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (int* ptr = &shaders)
			{
				int* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x00093D34 File Offset: 0x00091F34
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, int* shaders, All binaryformat, IntPtr binary, int length)
		{
			calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, binary, length, GL.EntryPoints[303]);
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x00093D4C File Offset: 0x00091F4C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00093D84 File Offset: 0x00091F84
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003855 RID: 14421 RVA: 0x00093DC0 File Offset: 0x00091FC0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003856 RID: 14422 RVA: 0x00093E00 File Offset: 0x00092000
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (T3* ptr = &binary)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003857 RID: 14423 RVA: 0x00093E28 File Offset: 0x00092028
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, int* shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, binary, length, GL.EntryPoints[303]);
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x00093E40 File Offset: 0x00092040
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x00093E78 File Offset: 0x00092078
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x00093EB4 File Offset: 0x000920B4
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x00093EF4 File Offset: 0x000920F4
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, int* shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (T3* ptr = &binary)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x00093F1C File Offset: 0x0009211C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, uint[] shaders, All binaryformat, IntPtr binary, int length)
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600385D RID: 14429 RVA: 0x00093F54 File Offset: 0x00092154
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600385E RID: 14430 RVA: 0x00093FA4 File Offset: 0x000921A4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x00093FF8 File Offset: 0x000921F8
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x0009404C File Offset: 0x0009224C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x00094088 File Offset: 0x00092288
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, uint[] shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000940C0 File Offset: 0x000922C0
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x00094110 File Offset: 0x00092310
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x00094164 File Offset: 0x00092364
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000941B8 File Offset: 0x000923B8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint[] shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000941F4 File Offset: 0x000923F4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary(int count, ref uint shaders, All binaryformat, IntPtr binary, int length)
		{
			fixed (uint* ptr = &shaders)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x0009421C File Offset: 0x0009241C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x00094258 File Offset: 0x00092458
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x00094298 File Offset: 0x00092498
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000942D8 File Offset: 0x000924D8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x00094304 File Offset: 0x00092504
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, ref uint shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			fixed (uint* ptr = &shaders)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr, binaryformat, binary, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x0009432C File Offset: 0x0009252C
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x00094368 File Offset: 0x00092568
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x000943A8 File Offset: 0x000925A8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x0600386F RID: 14447 RVA: 0x000943E8 File Offset: 0x000925E8
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, ref uint shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (uint* ptr = &shaders)
			{
				uint* ptr2 = ptr;
				fixed (T3* ptr3 = &binary)
				{
					calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, ptr2, binaryformat, ptr3, length, GL.EntryPoints[303]);
				}
			}
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x00094414 File Offset: 0x00092614
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary(int count, uint* shaders, All binaryformat, IntPtr binary, int length)
		{
			calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, binary, length, GL.EntryPoints[303]);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x0009442C File Offset: 0x0009262C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, All binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x00094464 File Offset: 0x00092664
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, All binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000944A0 File Offset: 0x000926A0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, All binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000944E0 File Offset: 0x000926E0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, All binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (T3* ptr = &binary)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x00094508 File Offset: 0x00092708
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary(int count, uint* shaders, ShaderBinaryFormat binaryformat, IntPtr binary, int length)
		{
			calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, binary, length, GL.EntryPoints[303]);
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x00094520 File Offset: 0x00092720
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x00094558 File Offset: 0x00092758
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x00094594 File Offset: 0x00092794
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, ShaderBinaryFormat binaryformat, [In] [Out] T3[,,] binary, int length) where T3 : struct
		{
			fixed (T3* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x000945D4 File Offset: 0x000927D4
		[CLSCompliant(false)]
		public unsafe static void ShaderBinary<T3>(int count, uint* shaders, ShaderBinaryFormat binaryformat, [In] [Out] ref T3 binary, int length) where T3 : struct
		{
			fixed (T3* ptr = &binary)
			{
				calli(System.Void(System.Int32,System.UInt32*,System.Int32,System.IntPtr,System.Int32), count, shaders, binaryformat, ptr, length, GL.EntryPoints[303]);
			}
		}

		// Token: 0x0600387A RID: 14458 RVA: 0x000945FC File Offset: 0x000927FC
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(int shader, int count, string[] @string, int[] length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			IntPtr intPtr2 = intPtr;
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr2, ptr, GL.EntryPoints[304]);
				BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
			}
		}

		// Token: 0x0600387B RID: 14459 RVA: 0x00094644 File Offset: 0x00092844
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(int shader, int count, string[] @string, ref int length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			IntPtr intPtr2 = intPtr;
			fixed (int* ptr = &length)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr2, ptr, GL.EntryPoints[304]);
				BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
			}
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x00094678 File Offset: 0x00092878
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(int shader, int count, string[] @string, int* length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr, length, GL.EntryPoints[304]);
			BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000946AC File Offset: 0x000928AC
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(uint shader, int count, string[] @string, int[] length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			IntPtr intPtr2 = intPtr;
			fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr2, ptr, GL.EntryPoints[304]);
				BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
			}
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000946F4 File Offset: 0x000928F4
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(uint shader, int count, string[] @string, ref int length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			IntPtr intPtr2 = intPtr;
			fixed (int* ptr = &length)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr2, ptr, GL.EntryPoints[304]);
				BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
			}
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x00094728 File Offset: 0x00092928
		[CLSCompliant(false)]
		public unsafe static void ShaderSource(uint shader, int count, string[] @string, int* length)
		{
			IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(@string);
			calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), shader, count, intPtr, length, GL.EntryPoints[304]);
			BindingsBase.FreeStringArrayPtr(intPtr, @string.Length);
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x0009475C File Offset: 0x0009295C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void StencilFunc(All func, int @ref, int mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.UInt32), func, @ref, mask, GL.EntryPoints[306]);
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x00094774 File Offset: 0x00092974
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void StencilFunc(All func, int @ref, uint mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.UInt32), func, @ref, mask, GL.EntryPoints[306]);
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x0009478C File Offset: 0x0009298C
		[CLSCompliant(false)]
		public static void StencilFunc(StencilFunction func, int @ref, int mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.UInt32), func, @ref, mask, GL.EntryPoints[306]);
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x000947A4 File Offset: 0x000929A4
		[CLSCompliant(false)]
		public static void StencilFunc(StencilFunction func, int @ref, uint mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.UInt32), func, @ref, mask, GL.EntryPoints[306]);
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x000947BC File Offset: 0x000929BC
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void StencilFuncSeparate(All face, All func, int @ref, int mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x000947D4 File Offset: 0x000929D4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void StencilFuncSeparate(All face, All func, int @ref, uint mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000947EC File Offset: 0x000929EC
		[CLSCompliant(false)]
		[Obsolete("Use StencilFace overload instead")]
		public static void StencilFuncSeparate(CullFaceMode face, StencilFunction func, int @ref, int mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x00094804 File Offset: 0x00092A04
		[Obsolete("Use StencilFace overload instead")]
		[CLSCompliant(false)]
		public static void StencilFuncSeparate(CullFaceMode face, StencilFunction func, int @ref, uint mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x0009481C File Offset: 0x00092A1C
		[CLSCompliant(false)]
		public static void StencilFuncSeparate(StencilFace face, StencilFunction func, int @ref, int mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x00094834 File Offset: 0x00092A34
		[CLSCompliant(false)]
		public static void StencilFuncSeparate(StencilFace face, StencilFunction func, int @ref, uint mask)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32), face, func, @ref, mask, GL.EntryPoints[307]);
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x0009484C File Offset: 0x00092A4C
		[CLSCompliant(false)]
		public static void StencilMask(int mask)
		{
			calli(System.Void(System.UInt32), mask, GL.EntryPoints[308]);
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x00094860 File Offset: 0x00092A60
		[CLSCompliant(false)]
		public static void StencilMask(uint mask)
		{
			calli(System.Void(System.UInt32), mask, GL.EntryPoints[308]);
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x00094874 File Offset: 0x00092A74
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(All face, int mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x00094888 File Offset: 0x00092A88
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(All face, uint mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x0600388E RID: 14478 RVA: 0x0009489C File Offset: 0x00092A9C
		[Obsolete("Use StencilFace overload instead")]
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(CullFaceMode face, int mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x0600388F RID: 14479 RVA: 0x000948B0 File Offset: 0x00092AB0
		[Obsolete("Use StencilFace overload instead")]
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(CullFaceMode face, uint mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x000948C4 File Offset: 0x00092AC4
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(StencilFace face, int mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x000948D8 File Offset: 0x00092AD8
		[CLSCompliant(false)]
		public static void StencilMaskSeparate(StencilFace face, uint mask)
		{
			calli(System.Void(System.Int32,System.UInt32), face, mask, GL.EntryPoints[309]);
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000948EC File Offset: 0x00092AEC
		[Obsolete("Use strongly-typed overload instead")]
		public static void StencilOp(All fail, All zfail, All zpass)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), fail, zfail, zpass, GL.EntryPoints[310]);
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x00094904 File Offset: 0x00092B04
		public static void StencilOp(StencilOp fail, StencilOp zfail, StencilOp zpass)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), fail, zfail, zpass, GL.EntryPoints[310]);
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x0009491C File Offset: 0x00092B1C
		[Obsolete("Use strongly-typed overload instead")]
		public static void StencilOpSeparate(All face, All sfail, All dpfail, All dppass)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), face, sfail, dpfail, dppass, GL.EntryPoints[311]);
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x00094934 File Offset: 0x00092B34
		[Obsolete("Use StencilFace overload instead")]
		public static void StencilOpSeparate(CullFaceMode face, StencilOp sfail, StencilOp dpfail, StencilOp dppass)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), face, sfail, dpfail, dppass, GL.EntryPoints[311]);
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x0009494C File Offset: 0x00092B4C
		public static void StencilOpSeparate(StencilFace face, StencilOp sfail, StencilOp dpfail, StencilOp dppass)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), face, sfail, dpfail, dppass, GL.EntryPoints[311]);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00094964 File Offset: 0x00092B64
		[Obsolete("Use strongly-typed overload instead")]
		public static void TexImage2D(All target, int level, All internalformat, int width, int height, int border, All format, All type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, pixels, GL.EntryPoints[315]);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00094990 File Offset: 0x00092B90
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexImage2D<T8>(All target, int level, All internalformat, int width, int height, int border, All format, All type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x06003899 RID: 14489 RVA: 0x000949D4 File Offset: 0x00092BD4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexImage2D<T8>(All target, int level, All internalformat, int width, int height, int border, All format, All type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x00094A1C File Offset: 0x00092C1C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexImage2D<T8>(All target, int level, All internalformat, int width, int height, int border, All format, All type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x00094A64 File Offset: 0x00092C64
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexImage2D<T8>(All target, int level, All internalformat, int width, int height, int border, All format, All type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00094A94 File Offset: 0x00092C94
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void TexImage2D(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, PixelFormat format, PixelType type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, pixels, GL.EntryPoints[315]);
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00094AC0 File Offset: 0x00092CC0
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexImage2D<T8>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x00094B04 File Offset: 0x00092D04
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexImage2D<T8>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00094B4C File Offset: 0x00092D4C
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexImage2D<T8>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x00094B94 File Offset: 0x00092D94
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexImage2D<T8>(TextureTarget target, int level, PixelInternalFormat internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x00094BC4 File Offset: 0x00092DC4
		public static void TexImage2D(TextureTarget2d target, int level, TextureComponentCount internalformat, int width, int height, int border, PixelFormat format, PixelType type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, pixels, GL.EntryPoints[315]);
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x00094BF0 File Offset: 0x00092DF0
		[CLSCompliant(false)]
		public unsafe static void TexImage2D<T8>(TextureTarget2d target, int level, TextureComponentCount internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00094C34 File Offset: 0x00092E34
		[CLSCompliant(false)]
		public unsafe static void TexImage2D<T8>(TextureTarget2d target, int level, TextureComponentCount internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00094C7C File Offset: 0x00092E7C
		[CLSCompliant(false)]
		public unsafe static void TexImage2D<T8>(TextureTarget2d target, int level, TextureComponentCount internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00094CC4 File Offset: 0x00092EC4
		public unsafe static void TexImage2D<T8>(TextureTarget2d target, int level, TextureComponentCount internalformat, int width, int height, int border, PixelFormat format, PixelType type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, border, format, type, ptr, GL.EntryPoints[315]);
			}
		}

		// Token: 0x060038A6 RID: 14502 RVA: 0x00094CF4 File Offset: 0x00092EF4
		[Obsolete("Use strongly-typed overload instead")]
		public static void TexParameter(All target, All pname, float param)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single), target, pname, param, GL.EntryPoints[317]);
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00094D0C File Offset: 0x00092F0C
		public static void TexParameter(TextureTarget target, TextureParameterName pname, float param)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single), target, pname, param, GL.EntryPoints[317]);
		}

		// Token: 0x060038A8 RID: 14504 RVA: 0x00094D24 File Offset: 0x00092F24
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexParameter(All target, All pname, float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[318]);
			}
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00094D5C File Offset: 0x00092F5C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexParameter(All target, All pname, float* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, @params, GL.EntryPoints[318]);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00094D74 File Offset: 0x00092F74
		[CLSCompliant(false)]
		public unsafe static void TexParameter(TextureTarget target, TextureParameterName pname, float[] @params)
		{
			fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, ptr, GL.EntryPoints[318]);
			}
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00094DAC File Offset: 0x00092FAC
		[CLSCompliant(false)]
		public unsafe static void TexParameter(TextureTarget target, TextureParameterName pname, float* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), target, pname, @params, GL.EntryPoints[318]);
		}

		// Token: 0x060038AC RID: 14508 RVA: 0x00094DC4 File Offset: 0x00092FC4
		[Obsolete("Use strongly-typed overload instead")]
		public static void TexParameter(All target, All pname, int param)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), target, pname, param, GL.EntryPoints[319]);
		}

		// Token: 0x060038AD RID: 14509 RVA: 0x00094DDC File Offset: 0x00092FDC
		public static void TexParameter(TextureTarget target, TextureParameterName pname, int param)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), target, pname, param, GL.EntryPoints[319]);
		}

		// Token: 0x060038AE RID: 14510 RVA: 0x00094DF4 File Offset: 0x00092FF4
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexParameter(All target, All pname, int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[322]);
			}
		}

		// Token: 0x060038AF RID: 14511 RVA: 0x00094E2C File Offset: 0x0009302C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexParameter(All target, All pname, int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[322]);
		}

		// Token: 0x060038B0 RID: 14512 RVA: 0x00094E44 File Offset: 0x00093044
		[CLSCompliant(false)]
		public unsafe static void TexParameter(TextureTarget target, TextureParameterName pname, int[] @params)
		{
			fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[322]);
			}
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00094E7C File Offset: 0x0009307C
		[CLSCompliant(false)]
		public unsafe static void TexParameter(TextureTarget target, TextureParameterName pname, int* @params)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[322]);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x00094E94 File Offset: 0x00093094
		[Obsolete("Use strongly-typed overload instead")]
		public static void TexSubImage2D(All target, int level, int xoffset, int yoffset, int width, int height, All format, All type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, pixels, GL.EntryPoints[327]);
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x00094EC0 File Offset: 0x000930C0
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, All type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x00094F04 File Offset: 0x00093104
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, All type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x00094F4C File Offset: 0x0009314C
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, All type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x00094F94 File Offset: 0x00093194
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void TexSubImage2D<T8>(All target, int level, int xoffset, int yoffset, int width, int height, All format, All type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x00094FC4 File Offset: 0x000931C4
		[Obsolete("Use TextureTarget2d overload instead")]
		public static void TexSubImage2D(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, pixels, GL.EntryPoints[327]);
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x00094FF0 File Offset: 0x000931F0
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x00095034 File Offset: 0x00093234
		[CLSCompliant(false)]
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x0009507C File Offset: 0x0009327C
		[Obsolete("Use TextureTarget2d overload instead")]
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x000950C4 File Offset: 0x000932C4
		[Obsolete("Use TextureTarget2d overload instead")]
		public unsafe static void TexSubImage2D<T8>(TextureTarget target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x000950F4 File Offset: 0x000932F4
		public static void TexSubImage2D(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, IntPtr pixels)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, pixels, GL.EntryPoints[327]);
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x00095120 File Offset: 0x00093320
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x00095164 File Offset: 0x00093364
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000951AC File Offset: 0x000933AC
		[CLSCompliant(false)]
		public unsafe static void TexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] T8[,,] pixels) where T8 : struct
		{
			fixed (T8* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000951F4 File Offset: 0x000933F4
		public unsafe static void TexSubImage2D<T8>(TextureTarget2d target, int level, int xoffset, int yoffset, int width, int height, PixelFormat format, PixelType type, [In] [Out] ref T8 pixels) where T8 : struct
		{
			fixed (T8* ptr = &pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, width, height, format, type, ptr, GL.EntryPoints[327]);
			}
		}

		// Token: 0x060038C1 RID: 14529 RVA: 0x00095224 File Offset: 0x00093424
		public static void Uniform1(int location, float v0)
		{
			calli(System.Void(System.Int32,System.Single), location, v0, GL.EntryPoints[333]);
		}

		// Token: 0x060038C2 RID: 14530 RVA: 0x00095238 File Offset: 0x00093438
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[334]);
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x00095270 File Offset: 0x00093470
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[334]);
			}
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x00095294 File Offset: 0x00093494
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, value, GL.EntryPoints[334]);
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000952AC File Offset: 0x000934AC
		public static void Uniform1(int location, int v0)
		{
			calli(System.Void(System.Int32,System.Int32), location, v0, GL.EntryPoints[335]);
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000952C0 File Offset: 0x000934C0
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, int[] value)
		{
			fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[336]);
			}
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000952F8 File Offset: 0x000934F8
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, ref int value)
		{
			fixed (int* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[336]);
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x0009531C File Offset: 0x0009351C
		[CLSCompliant(false)]
		public unsafe static void Uniform1(int location, int count, int* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, value, GL.EntryPoints[336]);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x00095334 File Offset: 0x00093534
		public static void Uniform2(int location, float v0, float v1)
		{
			calli(System.Void(System.Int32,System.Single,System.Single), location, v0, v1, GL.EntryPoints[337]);
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x0009534C File Offset: 0x0009354C
		[CLSCompliant(false)]
		public unsafe static void Uniform2(int location, int count, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[338]);
			}
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00095384 File Offset: 0x00093584
		[CLSCompliant(false)]
		public unsafe static void Uniform2(int location, int count, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[338]);
			}
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000953A8 File Offset: 0x000935A8
		[CLSCompliant(false)]
		public unsafe static void Uniform2(int location, int count, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, value, GL.EntryPoints[338]);
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x000953C0 File Offset: 0x000935C0
		public static void Uniform2(int location, int v0, int v1)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32), location, v0, v1, GL.EntryPoints[339]);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x000953D8 File Offset: 0x000935D8
		[CLSCompliant(false)]
		public unsafe static void Uniform2(int location, int count, int[] value)
		{
			fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[340]);
			}
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x00095410 File Offset: 0x00093610
		[CLSCompliant(false)]
		public unsafe static void Uniform2(int location, int count, int* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, value, GL.EntryPoints[340]);
		}

		// Token: 0x060038D0 RID: 14544 RVA: 0x00095428 File Offset: 0x00093628
		public static void Uniform3(int location, float v0, float v1, float v2)
		{
			calli(System.Void(System.Int32,System.Single,System.Single,System.Single), location, v0, v1, v2, GL.EntryPoints[341]);
		}

		// Token: 0x060038D1 RID: 14545 RVA: 0x00095440 File Offset: 0x00093640
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[342]);
			}
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x00095478 File Offset: 0x00093678
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[342]);
			}
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x0009549C File Offset: 0x0009369C
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, value, GL.EntryPoints[342]);
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000954B4 File Offset: 0x000936B4
		public static void Uniform3(int location, int v0, int v1, int v2)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), location, v0, v1, v2, GL.EntryPoints[343]);
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000954CC File Offset: 0x000936CC
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, int[] value)
		{
			fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[344]);
			}
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00095504 File Offset: 0x00093704
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, ref int value)
		{
			fixed (int* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[344]);
			}
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00095528 File Offset: 0x00093728
		[CLSCompliant(false)]
		public unsafe static void Uniform3(int location, int count, int* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, value, GL.EntryPoints[344]);
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x00095540 File Offset: 0x00093740
		public static void Uniform4(int location, float v0, float v1, float v2, float v3)
		{
			calli(System.Void(System.Int32,System.Single,System.Single,System.Single,System.Single), location, v0, v1, v2, v3, GL.EntryPoints[345]);
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00095558 File Offset: 0x00093758
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[346]);
			}
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x00095590 File Offset: 0x00093790
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, ptr, GL.EntryPoints[346]);
			}
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x000955B4 File Offset: 0x000937B4
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Single*), location, count, value, GL.EntryPoints[346]);
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x000955CC File Offset: 0x000937CC
		public static void Uniform4(int location, int v0, int v1, int v2, int v3)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), location, v0, v1, v2, v3, GL.EntryPoints[347]);
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000955E4 File Offset: 0x000937E4
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, int[] value)
		{
			fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[348]);
			}
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x0009561C File Offset: 0x0009381C
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, ref int value)
		{
			fixed (int* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, ptr, GL.EntryPoints[348]);
			}
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x00095640 File Offset: 0x00093840
		[CLSCompliant(false)]
		public unsafe static void Uniform4(int location, int count, int* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32*), location, count, value, GL.EntryPoints[348]);
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00095658 File Offset: 0x00093858
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix2(int location, int count, bool transpose, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[349]);
			}
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x00095690 File Offset: 0x00093890
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix2(int location, int count, bool transpose, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[349]);
			}
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x000956B4 File Offset: 0x000938B4
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix2(int location, int count, bool transpose, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[349]);
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x000956CC File Offset: 0x000938CC
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix3(int location, int count, bool transpose, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[352]);
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x00095704 File Offset: 0x00093904
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix3(int location, int count, bool transpose, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[352]);
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x00095728 File Offset: 0x00093928
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix3(int location, int count, bool transpose, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[352]);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x00095740 File Offset: 0x00093940
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix4(int location, int count, bool transpose, float[] value)
		{
			fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[355]);
			}
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x00095778 File Offset: 0x00093978
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix4(int location, int count, bool transpose, ref float value)
		{
			fixed (float* ptr = &value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[355]);
			}
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x0009579C File Offset: 0x0009399C
		[CLSCompliant(false)]
		public unsafe static void UniformMatrix4(int location, int count, bool transpose, float* value)
		{
			calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[355]);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x000957B4 File Offset: 0x000939B4
		[CLSCompliant(false)]
		public static void UseProgram(int program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[359]);
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000957C8 File Offset: 0x000939C8
		[CLSCompliant(false)]
		public static void UseProgram(uint program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[359]);
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000957DC File Offset: 0x000939DC
		[CLSCompliant(false)]
		public static void ValidateProgram(int program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[362]);
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000957F0 File Offset: 0x000939F0
		[CLSCompliant(false)]
		public static void ValidateProgram(uint program)
		{
			calli(System.Void(System.UInt32), program, GL.EntryPoints[362]);
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x00095804 File Offset: 0x00093A04
		[CLSCompliant(false)]
		public static void VertexAttrib1(int index, float x)
		{
			calli(System.Void(System.UInt32,System.Single), index, x, GL.EntryPoints[364]);
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x00095818 File Offset: 0x00093A18
		[CLSCompliant(false)]
		public static void VertexAttrib1(uint index, float x)
		{
			calli(System.Void(System.UInt32,System.Single), index, x, GL.EntryPoints[364]);
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x0009582C File Offset: 0x00093A2C
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib1(int index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[365]);
			}
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x00095860 File Offset: 0x00093A60
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib1(int index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[365]);
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x00095874 File Offset: 0x00093A74
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib1(uint index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[365]);
			}
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000958A8 File Offset: 0x00093AA8
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib1(uint index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[365]);
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000958BC File Offset: 0x00093ABC
		[CLSCompliant(false)]
		public static void VertexAttrib2(int index, float x, float y)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single), index, x, y, GL.EntryPoints[366]);
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000958D4 File Offset: 0x00093AD4
		[CLSCompliant(false)]
		public static void VertexAttrib2(uint index, float x, float y)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single), index, x, y, GL.EntryPoints[366]);
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000958EC File Offset: 0x00093AEC
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(int index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[367]);
			}
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x00095920 File Offset: 0x00093B20
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(int index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[367]);
			}
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x00095944 File Offset: 0x00093B44
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(int index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[367]);
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x00095958 File Offset: 0x00093B58
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(uint index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[367]);
			}
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x0009598C File Offset: 0x00093B8C
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(uint index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[367]);
			}
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x000959B0 File Offset: 0x00093BB0
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib2(uint index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[367]);
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x000959C4 File Offset: 0x00093BC4
		[CLSCompliant(false)]
		public static void VertexAttrib3(int index, float x, float y, float z)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single,System.Single), index, x, y, z, GL.EntryPoints[368]);
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x000959DC File Offset: 0x00093BDC
		[CLSCompliant(false)]
		public static void VertexAttrib3(uint index, float x, float y, float z)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single,System.Single), index, x, y, z, GL.EntryPoints[368]);
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x000959F4 File Offset: 0x00093BF4
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(int index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[369]);
			}
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00095A28 File Offset: 0x00093C28
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(int index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[369]);
			}
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x00095A4C File Offset: 0x00093C4C
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(int index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[369]);
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x00095A60 File Offset: 0x00093C60
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(uint index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[369]);
			}
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x00095A94 File Offset: 0x00093C94
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(uint index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[369]);
			}
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x00095AB8 File Offset: 0x00093CB8
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib3(uint index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[369]);
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x00095ACC File Offset: 0x00093CCC
		[CLSCompliant(false)]
		public static void VertexAttrib4(int index, float x, float y, float z, float w)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single,System.Single,System.Single), index, x, y, z, w, GL.EntryPoints[370]);
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x00095AE4 File Offset: 0x00093CE4
		[CLSCompliant(false)]
		public static void VertexAttrib4(uint index, float x, float y, float z, float w)
		{
			calli(System.Void(System.UInt32,System.Single,System.Single,System.Single,System.Single), index, x, y, z, w, GL.EntryPoints[370]);
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x00095AFC File Offset: 0x00093CFC
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(int index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[371]);
			}
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x00095B30 File Offset: 0x00093D30
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(int index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[371]);
			}
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x00095B54 File Offset: 0x00093D54
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(int index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[371]);
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x00095B68 File Offset: 0x00093D68
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(uint index, float[] v)
		{
			fixed (float* ptr = ref (v != null && v.Length != 0) ? ref v[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[371]);
			}
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x00095B9C File Offset: 0x00093D9C
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(uint index, ref float v)
		{
			fixed (float* ptr = &v)
			{
				calli(System.Void(System.UInt32,System.Single*), index, ptr, GL.EntryPoints[371]);
			}
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x00095BC0 File Offset: 0x00093DC0
		[CLSCompliant(false)]
		public unsafe static void VertexAttrib4(uint index, float* v)
		{
			calli(System.Void(System.UInt32,System.Single*), index, v, GL.EntryPoints[371]);
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x00095BD4 File Offset: 0x00093DD4
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public static void VertexAttribPointer(int index, int size, All type, bool normalized, int stride, IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, pointer, GL.EntryPoints[375]);
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x00095BF0 File Offset: 0x00093DF0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, All type, bool normalized, int stride, [In] [Out] T5[] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x00095C2C File Offset: 0x00093E2C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, All type, bool normalized, int stride, [In] [Out] T5[,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x00095C6C File Offset: 0x00093E6C
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, All type, bool normalized, int stride, [In] [Out] T5[,,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x00095CB0 File Offset: 0x00093EB0
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, All type, bool normalized, int stride, [In] [Out] ref T5 pointer) where T5 : struct
		{
			fixed (T5* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x00095CD8 File Offset: 0x00093ED8
		[CLSCompliant(false)]
		public static void VertexAttribPointer(int index, int size, VertexAttribPointerType type, bool normalized, int stride, IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, pointer, GL.EntryPoints[375]);
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x00095CF4 File Offset: 0x00093EF4
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x00095D30 File Offset: 0x00093F30
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x00095D70 File Offset: 0x00093F70
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[,,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x00095DB4 File Offset: 0x00093FB4
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(int index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] ref T5 pointer) where T5 : struct
		{
			fixed (T5* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x00095DDC File Offset: 0x00093FDC
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public static void VertexAttribPointer(uint index, int size, All type, bool normalized, int stride, IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, pointer, GL.EntryPoints[375]);
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x00095DF8 File Offset: 0x00093FF8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, All type, bool normalized, int stride, [In] [Out] T5[] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x00095E34 File Offset: 0x00094034
		[Obsolete("Use strongly-typed overload instead")]
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, All type, bool normalized, int stride, [In] [Out] T5[,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x00095E74 File Offset: 0x00094074
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, All type, bool normalized, int stride, [In] [Out] T5[,,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x00095EB8 File Offset: 0x000940B8
		[CLSCompliant(false)]
		[Obsolete("Use strongly-typed overload instead")]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, All type, bool normalized, int stride, [In] [Out] ref T5 pointer) where T5 : struct
		{
			fixed (T5* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x00095EE0 File Offset: 0x000940E0
		[CLSCompliant(false)]
		public static void VertexAttribPointer(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, IntPtr pointer)
		{
			calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, pointer, GL.EntryPoints[375]);
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x00095EFC File Offset: 0x000940FC
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x00095F38 File Offset: 0x00094138
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x00095F78 File Offset: 0x00094178
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] T5[,,] pointer) where T5 : struct
		{
			fixed (T5* ptr = ref (pointer != null && pointer.Length != 0) ? ref pointer[0, 0, 0] : ref *null)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x00095FBC File Offset: 0x000941BC
		[CLSCompliant(false)]
		public unsafe static void VertexAttribPointer<T5>(uint index, int size, VertexAttribPointerType type, bool normalized, int stride, [In] [Out] ref T5 pointer) where T5 : struct
		{
			fixed (T5* ptr = &pointer)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Int32,System.IntPtr), index, size, type, normalized, stride, ptr, GL.EntryPoints[375]);
			}
		}

		// Token: 0x0600391F RID: 14623 RVA: 0x00095FE4 File Offset: 0x000941E4
		public static void Viewport(int x, int y, int width, int height)
		{
			calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), x, y, width, height, GL.EntryPoints[376]);
		}

		// Token: 0x04004CEF RID: 19695
		private const string Library = "libGLESv2.dll";

		// Token: 0x04004CF0 RID: 19696
		private static readonly object sync_root = new object();

		// Token: 0x04004CF1 RID: 19697
		private static IntPtr[] EntryPoints;

		// Token: 0x04004CF2 RID: 19698
		private static byte[] EntryPointNames = new byte[]
		{
			103,
			108,
			65,
			99,
			116,
			105,
			118,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			69,
			88,
			84,
			0,
			103,
			108,
			65,
			99,
			116,
			105,
			118,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			69,
			88,
			84,
			0,
			103,
			108,
			65,
			99,
			116,
			105,
			118,
			101,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			0,
			103,
			108,
			65,
			108,
			112,
			104,
			97,
			70,
			117,
			110,
			99,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			65,
			116,
			116,
			97,
			99,
			104,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			66,
			101,
			103,
			105,
			110,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			65,
			77,
			68,
			0,
			103,
			108,
			66,
			101,
			103,
			105,
			110,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			66,
			101,
			103,
			105,
			110,
			81,
			117,
			101,
			114,
			121,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			65,
			116,
			116,
			114,
			105,
			98,
			76,
			111,
			99,
			97,
			116,
			105,
			111,
			110,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			66,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			0,
			103,
			108,
			66,
			105,
			110,
			100,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			114,
			114,
			97,
			121,
			79,
			69,
			83,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			66,
			97,
			114,
			114,
			105,
			101,
			114,
			75,
			72,
			82,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			66,
			97,
			114,
			114,
			105,
			101,
			114,
			78,
			86,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			67,
			111,
			108,
			111,
			114,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			69,
			113,
			117,
			97,
			116,
			105,
			111,
			110,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			69,
			113,
			117,
			97,
			116,
			105,
			111,
			110,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			69,
			113,
			117,
			97,
			116,
			105,
			111,
			110,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			69,
			113,
			117,
			97,
			116,
			105,
			111,
			110,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			69,
			113,
			117,
			97,
			116,
			105,
			111,
			110,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			70,
			117,
			110,
			99,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			70,
			117,
			110,
			99,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			70,
			117,
			110,
			99,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			70,
			117,
			110,
			99,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			66,
			108,
			101,
			110,
			100,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			78,
			86,
			0,
			103,
			108,
			66,
			108,
			105,
			116,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			66,
			108,
			105,
			116,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			78,
			86,
			0,
			103,
			108,
			66,
			117,
			102,
			102,
			101,
			114,
			68,
			97,
			116,
			97,
			0,
			103,
			108,
			66,
			117,
			102,
			102,
			101,
			114,
			83,
			117,
			98,
			68,
			97,
			116,
			97,
			0,
			103,
			108,
			67,
			104,
			101,
			99,
			107,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			97,
			116,
			117,
			115,
			0,
			103,
			108,
			67,
			108,
			101,
			97,
			114,
			0,
			103,
			108,
			67,
			108,
			101,
			97,
			114,
			67,
			111,
			108,
			111,
			114,
			0,
			103,
			108,
			67,
			108,
			101,
			97,
			114,
			68,
			101,
			112,
			116,
			104,
			102,
			0,
			103,
			108,
			67,
			108,
			101,
			97,
			114,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			0,
			103,
			108,
			67,
			108,
			105,
			101,
			110,
			116,
			87,
			97,
			105,
			116,
			83,
			121,
			110,
			99,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			67,
			111,
			108,
			111,
			114,
			77,
			97,
			115,
			107,
			0,
			103,
			108,
			67,
			111,
			108,
			111,
			114,
			77,
			97,
			115,
			107,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			67,
			111,
			109,
			112,
			105,
			108,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			67,
			111,
			109,
			112,
			114,
			101,
			115,
			115,
			101,
			100,
			84,
			101,
			120,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			67,
			111,
			109,
			112,
			114,
			101,
			115,
			115,
			101,
			100,
			84,
			101,
			120,
			73,
			109,
			97,
			103,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			67,
			111,
			109,
			112,
			114,
			101,
			115,
			115,
			101,
			100,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			67,
			111,
			109,
			112,
			114,
			101,
			115,
			115,
			101,
			100,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			66,
			117,
			102,
			102,
			101,
			114,
			83,
			117,
			98,
			68,
			97,
			116,
			97,
			78,
			86,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			73,
			109,
			97,
			103,
			101,
			83,
			117,
			98,
			68,
			97,
			116,
			97,
			69,
			88,
			84,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			84,
			101,
			120,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			67,
			111,
			112,
			121,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			76,
			101,
			118,
			101,
			108,
			115,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			67,
			111,
			118,
			101,
			114,
			97,
			103,
			101,
			77,
			97,
			115,
			107,
			78,
			86,
			0,
			103,
			108,
			67,
			111,
			118,
			101,
			114,
			97,
			103,
			101,
			79,
			112,
			101,
			114,
			97,
			116,
			105,
			111,
			110,
			78,
			86,
			0,
			103,
			108,
			67,
			114,
			101,
			97,
			116,
			101,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			67,
			114,
			101,
			97,
			116,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			67,
			114,
			101,
			97,
			116,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			67,
			114,
			101,
			97,
			116,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			69,
			88,
			84,
			0,
			103,
			108,
			67,
			114,
			101,
			97,
			116,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			67,
			117,
			108,
			108,
			70,
			97,
			99,
			101,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			67,
			97,
			108,
			108,
			98,
			97,
			99,
			107,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			67,
			97,
			108,
			108,
			98,
			97,
			99,
			107,
			75,
			72,
			82,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			75,
			72,
			82,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			73,
			110,
			115,
			101,
			114,
			116,
			0,
			103,
			108,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			73,
			110,
			115,
			101,
			114,
			116,
			75,
			72,
			82,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			70,
			101,
			110,
			99,
			101,
			115,
			78,
			86,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			115,
			65,
			77,
			68,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			81,
			117,
			101,
			114,
			105,
			101,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			83,
			121,
			110,
			99,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			115,
			0,
			103,
			108,
			68,
			101,
			108,
			101,
			116,
			101,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			114,
			114,
			97,
			121,
			115,
			79,
			69,
			83,
			0,
			103,
			108,
			68,
			101,
			112,
			116,
			104,
			70,
			117,
			110,
			99,
			0,
			103,
			108,
			68,
			101,
			112,
			116,
			104,
			77,
			97,
			115,
			107,
			0,
			103,
			108,
			68,
			101,
			112,
			116,
			104,
			82,
			97,
			110,
			103,
			101,
			102,
			0,
			103,
			108,
			68,
			101,
			116,
			97,
			99,
			104,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			68,
			105,
			115,
			97,
			98,
			108,
			101,
			0,
			103,
			108,
			68,
			105,
			115,
			97,
			98,
			108,
			101,
			68,
			114,
			105,
			118,
			101,
			114,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			68,
			105,
			115,
			97,
			98,
			108,
			101,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			105,
			115,
			97,
			98,
			108,
			101,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			65,
			114,
			114,
			97,
			121,
			0,
			103,
			108,
			68,
			105,
			115,
			99,
			97,
			114,
			100,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			65,
			114,
			114,
			97,
			121,
			115,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			65,
			114,
			114,
			97,
			121,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			65,
			114,
			114,
			97,
			121,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			65,
			114,
			114,
			97,
			121,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			78,
			86,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			73,
			110,
			100,
			101,
			120,
			101,
			100,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			78,
			86,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			69,
			108,
			101,
			109,
			101,
			110,
			116,
			115,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			69,
			108,
			101,
			109,
			101,
			110,
			116,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			69,
			108,
			101,
			109,
			101,
			110,
			116,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			69,
			88,
			84,
			0,
			103,
			108,
			68,
			114,
			97,
			119,
			69,
			108,
			101,
			109,
			101,
			110,
			116,
			115,
			73,
			110,
			115,
			116,
			97,
			110,
			99,
			101,
			100,
			78,
			86,
			0,
			103,
			108,
			69,
			71,
			76,
			73,
			109,
			97,
			103,
			101,
			84,
			97,
			114,
			103,
			101,
			116,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			79,
			69,
			83,
			0,
			103,
			108,
			69,
			71,
			76,
			73,
			109,
			97,
			103,
			101,
			84,
			97,
			114,
			103,
			101,
			116,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			50,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			69,
			110,
			97,
			98,
			108,
			101,
			0,
			103,
			108,
			69,
			110,
			97,
			98,
			108,
			101,
			68,
			114,
			105,
			118,
			101,
			114,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			110,
			97,
			98,
			108,
			101,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			69,
			110,
			97,
			98,
			108,
			101,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			65,
			114,
			114,
			97,
			121,
			0,
			103,
			108,
			69,
			110,
			100,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			65,
			77,
			68,
			0,
			103,
			108,
			69,
			110,
			100,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			69,
			110,
			100,
			81,
			117,
			101,
			114,
			121,
			69,
			88,
			84,
			0,
			103,
			108,
			69,
			110,
			100,
			84,
			105,
			108,
			105,
			110,
			103,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			66,
			117,
			102,
			102,
			101,
			114,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			118,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			66,
			105,
			110,
			97,
			114,
			121,
			83,
			111,
			117,
			114,
			99,
			101,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			83,
			104,
			97,
			100,
			101,
			114,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			84,
			101,
			120,
			76,
			101,
			118,
			101,
			108,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			71,
			101,
			116,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			73,
			115,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			66,
			105,
			110,
			97,
			114,
			121,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			69,
			120,
			116,
			84,
			101,
			120,
			79,
			98,
			106,
			101,
			99,
			116,
			83,
			116,
			97,
			116,
			101,
			79,
			118,
			101,
			114,
			114,
			105,
			100,
			101,
			105,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			70,
			101,
			110,
			99,
			101,
			83,
			121,
			110,
			99,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			70,
			105,
			110,
			105,
			115,
			104,
			0,
			103,
			108,
			70,
			105,
			110,
			105,
			115,
			104,
			70,
			101,
			110,
			99,
			101,
			78,
			86,
			0,
			103,
			108,
			70,
			108,
			117,
			115,
			104,
			0,
			103,
			108,
			70,
			108,
			117,
			115,
			104,
			77,
			97,
			112,
			112,
			101,
			100,
			66,
			117,
			102,
			102,
			101,
			114,
			82,
			97,
			110,
			103,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			50,
			68,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			50,
			68,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			50,
			68,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			73,
			77,
			71,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			70,
			114,
			111,
			110,
			116,
			70,
			97,
			99,
			101,
			0,
			103,
			108,
			71,
			101,
			110,
			66,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			71,
			101,
			110,
			101,
			114,
			97,
			116,
			101,
			77,
			105,
			112,
			109,
			97,
			112,
			0,
			103,
			108,
			71,
			101,
			110,
			70,
			101,
			110,
			99,
			101,
			115,
			78,
			86,
			0,
			103,
			108,
			71,
			101,
			110,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			71,
			101,
			110,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			115,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			110,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			110,
			81,
			117,
			101,
			114,
			105,
			101,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			110,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			115,
			0,
			103,
			108,
			71,
			101,
			110,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			115,
			0,
			103,
			108,
			71,
			101,
			110,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			114,
			114,
			97,
			121,
			115,
			79,
			69,
			83,
			0,
			103,
			108,
			71,
			101,
			116,
			65,
			99,
			116,
			105,
			118,
			101,
			65,
			116,
			116,
			114,
			105,
			98,
			0,
			103,
			108,
			71,
			101,
			116,
			65,
			99,
			116,
			105,
			118,
			101,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			0,
			103,
			108,
			71,
			101,
			116,
			65,
			116,
			116,
			97,
			99,
			104,
			101,
			100,
			83,
			104,
			97,
			100,
			101,
			114,
			115,
			0,
			103,
			108,
			71,
			101,
			116,
			65,
			116,
			116,
			114,
			105,
			98,
			76,
			111,
			99,
			97,
			116,
			105,
			111,
			110,
			0,
			103,
			108,
			71,
			101,
			116,
			66,
			111,
			111,
			108,
			101,
			97,
			110,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			66,
			117,
			102,
			102,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			66,
			117,
			102,
			102,
			101,
			114,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			118,
			79,
			69,
			83,
			0,
			103,
			108,
			71,
			101,
			116,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			76,
			111,
			103,
			0,
			103,
			108,
			71,
			101,
			116,
			68,
			101,
			98,
			117,
			103,
			77,
			101,
			115,
			115,
			97,
			103,
			101,
			76,
			111,
			103,
			75,
			72,
			82,
			0,
			103,
			108,
			71,
			101,
			116,
			68,
			114,
			105,
			118,
			101,
			114,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			115,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			71,
			101,
			116,
			68,
			114,
			105,
			118,
			101,
			114,
			67,
			111,
			110,
			116,
			114,
			111,
			108,
			83,
			116,
			114,
			105,
			110,
			103,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			71,
			101,
			116,
			69,
			114,
			114,
			111,
			114,
			0,
			103,
			108,
			71,
			101,
			116,
			70,
			101,
			110,
			99,
			101,
			105,
			118,
			78,
			86,
			0,
			103,
			108,
			71,
			101,
			116,
			70,
			105,
			114,
			115,
			116,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			100,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			70,
			108,
			111,
			97,
			116,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			65,
			116,
			116,
			97,
			99,
			104,
			109,
			101,
			110,
			116,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			71,
			114,
			97,
			112,
			104,
			105,
			99,
			115,
			82,
			101,
			115,
			101,
			116,
			83,
			116,
			97,
			116,
			117,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			73,
			110,
			116,
			101,
			103,
			101,
			114,
			54,
			52,
			118,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			71,
			101,
			116,
			73,
			110,
			116,
			101,
			103,
			101,
			114,
			105,
			95,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			73,
			110,
			116,
			101,
			103,
			101,
			114,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			78,
			101,
			120,
			116,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			100,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			110,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			110,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			79,
			98,
			106,
			101,
			99,
			116,
			76,
			97,
			98,
			101,
			108,
			0,
			103,
			108,
			71,
			101,
			116,
			79,
			98,
			106,
			101,
			99,
			116,
			76,
			97,
			98,
			101,
			108,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			79,
			98,
			106,
			101,
			99,
			116,
			76,
			97,
			98,
			101,
			108,
			75,
			72,
			82,
			0,
			103,
			108,
			71,
			101,
			116,
			79,
			98,
			106,
			101,
			99,
			116,
			80,
			116,
			114,
			76,
			97,
			98,
			101,
			108,
			0,
			103,
			108,
			71,
			101,
			116,
			79,
			98,
			106,
			101,
			99,
			116,
			80,
			116,
			114,
			76,
			97,
			98,
			101,
			108,
			75,
			72,
			82,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			73,
			110,
			102,
			111,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			68,
			97,
			116,
			97,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			73,
			110,
			102,
			111,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			115,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			83,
			116,
			114,
			105,
			110,
			103,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			71,
			114,
			111,
			117,
			112,
			115,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			71,
			114,
			111,
			117,
			112,
			83,
			116,
			114,
			105,
			110,
			103,
			65,
			77,
			68,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			68,
			97,
			116,
			97,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			100,
			66,
			121,
			78,
			97,
			109,
			101,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			101,
			114,
			102,
			81,
			117,
			101,
			114,
			121,
			73,
			110,
			102,
			111,
			73,
			78,
			84,
			69,
			76,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			118,
			75,
			72,
			82,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			66,
			105,
			110,
			97,
			114,
			121,
			79,
			69,
			83,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			73,
			110,
			102,
			111,
			76,
			111,
			103,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			73,
			110,
			102,
			111,
			76,
			111,
			103,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			81,
			117,
			101,
			114,
			121,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			81,
			117,
			101,
			114,
			121,
			79,
			98,
			106,
			101,
			99,
			116,
			105,
			54,
			52,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			81,
			117,
			101,
			114,
			121,
			79,
			98,
			106,
			101,
			99,
			116,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			81,
			117,
			101,
			114,
			121,
			79,
			98,
			106,
			101,
			99,
			116,
			117,
			105,
			54,
			52,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			81,
			117,
			101,
			114,
			121,
			79,
			98,
			106,
			101,
			99,
			116,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			97,
			109,
			112,
			108,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			97,
			109,
			112,
			108,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			104,
			97,
			100,
			101,
			114,
			73,
			110,
			102,
			111,
			76,
			111,
			103,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			104,
			97,
			100,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			104,
			97,
			100,
			101,
			114,
			80,
			114,
			101,
			99,
			105,
			115,
			105,
			111,
			110,
			70,
			111,
			114,
			109,
			97,
			116,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			104,
			97,
			100,
			101,
			114,
			83,
			111,
			117,
			114,
			99,
			101,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			116,
			114,
			105,
			110,
			103,
			0,
			103,
			108,
			71,
			101,
			116,
			83,
			121,
			110,
			99,
			105,
			118,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			71,
			101,
			116,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			102,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			71,
			101,
			116,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			84,
			114,
			97,
			110,
			115,
			108,
			97,
			116,
			101,
			100,
			83,
			104,
			97,
			100,
			101,
			114,
			83,
			111,
			117,
			114,
			99,
			101,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			71,
			101,
			116,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			102,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			76,
			111,
			99,
			97,
			116,
			105,
			111,
			110,
			0,
			103,
			108,
			71,
			101,
			116,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			102,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			105,
			118,
			0,
			103,
			108,
			71,
			101,
			116,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			118,
			0,
			103,
			108,
			72,
			105,
			110,
			116,
			0,
			103,
			108,
			73,
			110,
			115,
			101,
			114,
			116,
			69,
			118,
			101,
			110,
			116,
			77,
			97,
			114,
			107,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			73,
			115,
			66,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			73,
			115,
			69,
			110,
			97,
			98,
			108,
			101,
			100,
			0,
			103,
			108,
			73,
			115,
			69,
			110,
			97,
			98,
			108,
			101,
			100,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			73,
			115,
			70,
			101,
			110,
			99,
			101,
			78,
			86,
			0,
			103,
			108,
			73,
			115,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			73,
			115,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			73,
			115,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			73,
			115,
			81,
			117,
			101,
			114,
			121,
			69,
			88,
			84,
			0,
			103,
			108,
			73,
			115,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			0,
			103,
			108,
			73,
			115,
			83,
			104,
			97,
			100,
			101,
			114,
			0,
			103,
			108,
			73,
			115,
			83,
			121,
			110,
			99,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			73,
			115,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			0,
			103,
			108,
			73,
			115,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			114,
			114,
			97,
			121,
			79,
			69,
			83,
			0,
			103,
			108,
			76,
			97,
			98,
			101,
			108,
			79,
			98,
			106,
			101,
			99,
			116,
			69,
			88,
			84,
			0,
			103,
			108,
			76,
			105,
			110,
			101,
			87,
			105,
			100,
			116,
			104,
			0,
			103,
			108,
			76,
			105,
			110,
			107,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			77,
			97,
			112,
			66,
			117,
			102,
			102,
			101,
			114,
			79,
			69,
			83,
			0,
			103,
			108,
			77,
			97,
			112,
			66,
			117,
			102,
			102,
			101,
			114,
			82,
			97,
			110,
			103,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			77,
			105,
			110,
			83,
			97,
			109,
			112,
			108,
			101,
			83,
			104,
			97,
			100,
			105,
			110,
			103,
			79,
			69,
			83,
			0,
			103,
			108,
			77,
			117,
			108,
			116,
			105,
			68,
			114,
			97,
			119,
			65,
			114,
			114,
			97,
			121,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			77,
			117,
			108,
			116,
			105,
			68,
			114,
			97,
			119,
			69,
			108,
			101,
			109,
			101,
			110,
			116,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			79,
			98,
			106,
			101,
			99,
			116,
			76,
			97,
			98,
			101,
			108,
			0,
			103,
			108,
			79,
			98,
			106,
			101,
			99,
			116,
			76,
			97,
			98,
			101,
			108,
			75,
			72,
			82,
			0,
			103,
			108,
			79,
			98,
			106,
			101,
			99,
			116,
			80,
			116,
			114,
			76,
			97,
			98,
			101,
			108,
			0,
			103,
			108,
			79,
			98,
			106,
			101,
			99,
			116,
			80,
			116,
			114,
			76,
			97,
			98,
			101,
			108,
			75,
			72,
			82,
			0,
			103,
			108,
			80,
			97,
			116,
			99,
			104,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			105,
			120,
			101,
			108,
			83,
			116,
			111,
			114,
			101,
			105,
			0,
			103,
			108,
			80,
			111,
			108,
			121,
			103,
			111,
			110,
			79,
			102,
			102,
			115,
			101,
			116,
			0,
			103,
			108,
			80,
			111,
			112,
			68,
			101,
			98,
			117,
			103,
			71,
			114,
			111,
			117,
			112,
			0,
			103,
			108,
			80,
			111,
			112,
			68,
			101,
			98,
			117,
			103,
			71,
			114,
			111,
			117,
			112,
			75,
			72,
			82,
			0,
			103,
			108,
			80,
			111,
			112,
			71,
			114,
			111,
			117,
			112,
			77,
			97,
			114,
			107,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			105,
			109,
			105,
			116,
			105,
			118,
			101,
			66,
			111,
			117,
			110,
			100,
			105,
			110,
			103,
			66,
			111,
			120,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			66,
			105,
			110,
			97,
			114,
			121,
			79,
			69,
			83,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			102,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			117,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			102,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			117,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			102,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			117,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			102,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			117,
			105,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			120,
			51,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			120,
			52,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			120,
			50,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			120,
			52,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			120,
			50,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			120,
			51,
			102,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			80,
			117,
			115,
			104,
			68,
			101,
			98,
			117,
			103,
			71,
			114,
			111,
			117,
			112,
			0,
			103,
			108,
			80,
			117,
			115,
			104,
			68,
			101,
			98,
			117,
			103,
			71,
			114,
			111,
			117,
			112,
			75,
			72,
			82,
			0,
			103,
			108,
			80,
			117,
			115,
			104,
			71,
			114,
			111,
			117,
			112,
			77,
			97,
			114,
			107,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			81,
			117,
			101,
			114,
			121,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			82,
			101,
			97,
			100,
			66,
			117,
			102,
			102,
			101,
			114,
			73,
			110,
			100,
			101,
			120,
			101,
			100,
			69,
			88,
			84,
			0,
			103,
			108,
			82,
			101,
			97,
			100,
			66,
			117,
			102,
			102,
			101,
			114,
			78,
			86,
			0,
			103,
			108,
			82,
			101,
			97,
			100,
			110,
			80,
			105,
			120,
			101,
			108,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			82,
			101,
			97,
			100,
			80,
			105,
			120,
			101,
			108,
			115,
			0,
			103,
			108,
			82,
			101,
			108,
			101,
			97,
			115,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			67,
			111,
			109,
			112,
			105,
			108,
			101,
			114,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			73,
			77,
			71,
			0,
			103,
			108,
			82,
			101,
			110,
			100,
			101,
			114,
			98,
			117,
			102,
			102,
			101,
			114,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			78,
			86,
			0,
			103,
			108,
			82,
			101,
			115,
			111,
			108,
			118,
			101,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			70,
			114,
			97,
			109,
			101,
			98,
			117,
			102,
			102,
			101,
			114,
			65,
			80,
			80,
			76,
			69,
			0,
			103,
			108,
			83,
			97,
			109,
			112,
			108,
			101,
			67,
			111,
			118,
			101,
			114,
			97,
			103,
			101,
			0,
			103,
			108,
			83,
			97,
			109,
			112,
			108,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			83,
			97,
			109,
			112,
			108,
			101,
			114,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			83,
			99,
			105,
			115,
			115,
			111,
			114,
			0,
			103,
			108,
			83,
			101,
			108,
			101,
			99,
			116,
			80,
			101,
			114,
			102,
			77,
			111,
			110,
			105,
			116,
			111,
			114,
			67,
			111,
			117,
			110,
			116,
			101,
			114,
			115,
			65,
			77,
			68,
			0,
			103,
			108,
			83,
			101,
			116,
			70,
			101,
			110,
			99,
			101,
			78,
			86,
			0,
			103,
			108,
			83,
			104,
			97,
			100,
			101,
			114,
			66,
			105,
			110,
			97,
			114,
			121,
			0,
			103,
			108,
			83,
			104,
			97,
			100,
			101,
			114,
			83,
			111,
			117,
			114,
			99,
			101,
			0,
			103,
			108,
			83,
			116,
			97,
			114,
			116,
			84,
			105,
			108,
			105,
			110,
			103,
			81,
			67,
			79,
			77,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			70,
			117,
			110,
			99,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			70,
			117,
			110,
			99,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			77,
			97,
			115,
			107,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			77,
			97,
			115,
			107,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			79,
			112,
			0,
			103,
			108,
			83,
			116,
			101,
			110,
			99,
			105,
			108,
			79,
			112,
			83,
			101,
			112,
			97,
			114,
			97,
			116,
			101,
			0,
			103,
			108,
			84,
			101,
			115,
			116,
			70,
			101,
			110,
			99,
			101,
			78,
			86,
			0,
			103,
			108,
			84,
			101,
			120,
			66,
			117,
			102,
			102,
			101,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			66,
			117,
			102,
			102,
			101,
			114,
			82,
			97,
			110,
			103,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			84,
			101,
			120,
			73,
			109,
			97,
			103,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			102,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			102,
			118,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			73,
			117,
			105,
			118,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			80,
			97,
			114,
			97,
			109,
			101,
			116,
			101,
			114,
			105,
			118,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			49,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			50,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			51,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			51,
			68,
			77,
			117,
			108,
			116,
			105,
			115,
			97,
			109,
			112,
			108,
			101,
			79,
			69,
			83,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			50,
			68,
			0,
			103,
			108,
			84,
			101,
			120,
			83,
			117,
			98,
			73,
			109,
			97,
			103,
			101,
			51,
			68,
			79,
			69,
			83,
			0,
			103,
			108,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			49,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			50,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			83,
			116,
			111,
			114,
			97,
			103,
			101,
			51,
			68,
			69,
			88,
			84,
			0,
			103,
			108,
			84,
			101,
			120,
			116,
			117,
			114,
			101,
			86,
			105,
			101,
			119,
			69,
			88,
			84,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			102,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			105,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			49,
			105,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			102,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			105,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			50,
			105,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			102,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			105,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			51,
			105,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			102,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			105,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			52,
			105,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			120,
			51,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			50,
			120,
			52,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			120,
			50,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			51,
			120,
			52,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			102,
			118,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			120,
			50,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			105,
			102,
			111,
			114,
			109,
			77,
			97,
			116,
			114,
			105,
			120,
			52,
			120,
			51,
			102,
			118,
			78,
			86,
			0,
			103,
			108,
			85,
			110,
			109,
			97,
			112,
			66,
			117,
			102,
			102,
			101,
			114,
			79,
			69,
			83,
			0,
			103,
			108,
			85,
			115,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			85,
			115,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			83,
			116,
			97,
			103,
			101,
			115,
			69,
			88,
			84,
			0,
			103,
			108,
			85,
			115,
			101,
			83,
			104,
			97,
			100,
			101,
			114,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			69,
			88,
			84,
			0,
			103,
			108,
			86,
			97,
			108,
			105,
			100,
			97,
			116,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			0,
			103,
			108,
			86,
			97,
			108,
			105,
			100,
			97,
			116,
			101,
			80,
			114,
			111,
			103,
			114,
			97,
			109,
			80,
			105,
			112,
			101,
			108,
			105,
			110,
			101,
			69,
			88,
			84,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			49,
			102,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			49,
			102,
			118,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			50,
			102,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			50,
			102,
			118,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			51,
			102,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			51,
			102,
			118,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			52,
			102,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			52,
			102,
			118,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			68,
			105,
			118,
			105,
			115,
			111,
			114,
			65,
			78,
			71,
			76,
			69,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			68,
			105,
			118,
			105,
			115,
			111,
			114,
			69,
			88,
			84,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			68,
			105,
			118,
			105,
			115,
			111,
			114,
			78,
			86,
			0,
			103,
			108,
			86,
			101,
			114,
			116,
			101,
			120,
			65,
			116,
			116,
			114,
			105,
			98,
			80,
			111,
			105,
			110,
			116,
			101,
			114,
			0,
			103,
			108,
			86,
			105,
			101,
			119,
			112,
			111,
			114,
			116,
			0,
			103,
			108,
			87,
			97,
			105,
			116,
			83,
			121,
			110,
			99,
			65,
			80,
			80,
			76,
			69,
			0
		};

		// Token: 0x04004CF3 RID: 19699
		private static int[] EntryPointNameOffsets = new int[]
		{
			0,
			19,
			44,
			60,
			76,
			91,
			113,
			135,
			151,
			172,
			185,
			203,
			228,
			247,
			261,
			282,
			300,
			317,
			330,
			346,
			365,
			385,
			409,
			437,
			449,
			465,
			485,
			509,
			529,
			552,
			572,
			585,
			601,
			626,
			634,
			647,
			661,
			676,
			698,
			710,
			726,
			742,
			765,
			791,
			817,
			846,
			868,
			890,
			907,
			927,
			950,
			975,
			992,
			1014,
			1037,
			1053,
			1068,
			1093,
			1119,
			1130,
			1153,
			1179,
			1201,
			1226,
			1247,
			1271,
			1287,
			1304,
			1325,
			1349,
			1372,
			1388,
			1416,
			1435,
			1457,
			1472,
			1490,
			1507,
			1531,
			1543,
			1555,
			1569,
			1584,
			1594,
			1621,
			1635,
			1662,
			1686,
			1699,
			1726,
			1751,
			1775,
			1792,
			1816,
			1832,
			1847,
			1876,
			1903,
			1929,
			1968,
			1997,
			2006,
			2032,
			2045,
			2071,
			2091,
			2111,
			2125,
			2141,
			2168,
			2188,
			2213,
			2245,
			2266,
			2292,
			2312,
			2344,
			2368,
			2389,
			2414,
			2447,
			2464,
			2473,
			2489,
			2497,
			2525,
			2551,
			2574,
			2611,
			2648,
			2674,
			2698,
			2710,
			2723,
			2740,
			2754,
			2772,
			2793,
			2818,
			2834,
			2853,
			2867,
			2888,
			2906,
			2925,
			2946,
			2966,
			2980,
			3003,
			3026,
			3047,
			3071,
			3095,
			3124,
			3135,
			3150,
			3177,
			3189,
			3227,
			3255,
			3276,
			3295,
			3309,
			3335,
			3354,
			3373,
			3390,
			3410,
			3430,
			3450,
			3473,
			3499,
			3530,
			3561,
			3589,
			3622,
			3648,
			3679,
			3703,
			3731,
			3755,
			3769,
			3786,
			3808,
			3828,
			3843,
			3874,
			3900,
			3916,
			3940,
			3962,
			3987,
			4010,
			4039,
			4067,
			4096,
			4115,
			4129,
			4156,
			4174,
			4186,
			4203,
			4223,
			4247,
			4272,
			4292,
			4325,
			4340,
			4355,
			4376,
			4396,
			4416,
			4442,
			4449,
			4472,
			4483,
			4495,
			4511,
			4523,
			4539,
			4551,
			4574,
			4587,
			4604,
			4615,
			4629,
			4641,
			4660,
			4677,
			4689,
			4703,
			4718,
			4738,
			4760,
			4781,
			4804,
			4818,
			4835,
			4852,
			4872,
			4893,
			4907,
			4923,
			4939,
			4958,
			4978,
			5004,
			5023,
			5046,
			5068,
			5091,
			5113,
			5136,
			5159,
			5183,
			5205,
			5228,
			5250,
			5273,
			5296,
			5320,
			5342,
			5365,
			5387,
			5410,
			5433,
			5457,
			5479,
			5502,
			5524,
			5547,
			5570,
			5594,
			5623,
			5654,
			5685,
			5714,
			5745,
			5776,
			5805,
			5836,
			5867,
			5884,
			5904,
			5925,
			5943,
			5966,
			5981,
			5998,
			6011,
			6035,
			6057,
			6095,
			6133,
			6169,
			6205,
			6240,
			6277,
			6294,
			6319,
			6345,
			6355,
			6386,
			6399,
			6414,
			6429,
			6447,
			6461,
			6483,
			6497,
			6519,
			6531,
			6551,
			6565,
			6580,
			6600,
			6613,
			6629,
			6645,
			6662,
			6678,
			6699,
			6721,
			6738,
			6756,
			6774,
			6792,
			6821,
			6837,
			6856,
			6878,
			6900,
			6922,
			6939,
			6951,
			6964,
			6976,
			6989,
			7001,
			7014,
			7026,
			7039,
			7051,
			7064,
			7076,
			7089,
			7101,
			7114,
			7126,
			7139,
			7158,
			7181,
			7204,
			7223,
			7246,
			7269,
			7288,
			7311,
			7334,
			7351,
			7364,
			7386,
			7408,
			7426,
			7455,
			7472,
			7490,
			7507,
			7525,
			7542,
			7560,
			7577,
			7595,
			7622,
			7647,
			7671,
			7693,
			7704
		};

		// Token: 0x02000504 RID: 1284
		public static class Amd
		{
			// Token: 0x06003920 RID: 14624 RVA: 0x00095FFC File Offset: 0x000941FC
			[CLSCompliant(false)]
			public static void BeginPerfMonitor(int monitor)
			{
				calli(System.Void(System.UInt32), monitor, GL.EntryPoints[5]);
			}

			// Token: 0x06003921 RID: 14625 RVA: 0x0009600C File Offset: 0x0009420C
			[CLSCompliant(false)]
			public static void BeginPerfMonitor(uint monitor)
			{
				calli(System.Void(System.UInt32), monitor, GL.EntryPoints[5]);
			}

			// Token: 0x06003922 RID: 14626 RVA: 0x0009601C File Offset: 0x0009421C
			[CLSCompliant(false)]
			public static void DeletePerfMonitor(int monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref monitors, GL.EntryPoints[68]);
			}

			// Token: 0x06003923 RID: 14627 RVA: 0x00096030 File Offset: 0x00094230
			[CLSCompliant(false)]
			public static void DeletePerfMonitor(uint monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref monitors, GL.EntryPoints[68]);
			}

			// Token: 0x06003924 RID: 14628 RVA: 0x00096044 File Offset: 0x00094244
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, int[] monitors)
			{
				fixed (int* ptr = ref (monitors != null && monitors.Length != 0) ? ref monitors[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[68]);
				}
			}

			// Token: 0x06003925 RID: 14629 RVA: 0x00096078 File Offset: 0x00094278
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, ref int monitors)
			{
				fixed (int* ptr = &monitors)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[68]);
				}
			}

			// Token: 0x06003926 RID: 14630 RVA: 0x00096098 File Offset: 0x00094298
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, int* monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, monitors, GL.EntryPoints[68]);
			}

			// Token: 0x06003927 RID: 14631 RVA: 0x000960AC File Offset: 0x000942AC
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, uint[] monitors)
			{
				fixed (uint* ptr = ref (monitors != null && monitors.Length != 0) ? ref monitors[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[68]);
				}
			}

			// Token: 0x06003928 RID: 14632 RVA: 0x000960E0 File Offset: 0x000942E0
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, ref uint monitors)
			{
				fixed (uint* ptr = &monitors)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[68]);
				}
			}

			// Token: 0x06003929 RID: 14633 RVA: 0x00096100 File Offset: 0x00094300
			[CLSCompliant(false)]
			public unsafe static void DeletePerfMonitors(int n, uint* monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, monitors, GL.EntryPoints[68]);
			}

			// Token: 0x0600392A RID: 14634 RVA: 0x00096114 File Offset: 0x00094314
			[CLSCompliant(false)]
			public static void EndPerfMonitor(int monitor)
			{
				calli(System.Void(System.UInt32), monitor, GL.EntryPoints[104]);
			}

			// Token: 0x0600392B RID: 14635 RVA: 0x00096124 File Offset: 0x00094324
			[CLSCompliant(false)]
			public static void EndPerfMonitor(uint monitor)
			{
				calli(System.Void(System.UInt32), monitor, GL.EntryPoints[104]);
			}

			// Token: 0x0600392C RID: 14636 RVA: 0x00096134 File Offset: 0x00094334
			[CLSCompliant(false)]
			public static int GenPerfMonitor()
			{
				int result;
				calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[136]);
				return result;
			}

			// Token: 0x0600392D RID: 14637 RVA: 0x00096158 File Offset: 0x00094358
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, [Out] int[] monitors)
			{
				fixed (int* ptr = ref (monitors != null && monitors.Length != 0) ? ref monitors[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[136]);
				}
			}

			// Token: 0x0600392E RID: 14638 RVA: 0x0009618C File Offset: 0x0009438C
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, out int monitors)
			{
				fixed (int* ptr = &monitors)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[136]);
				}
			}

			// Token: 0x0600392F RID: 14639 RVA: 0x000961B0 File Offset: 0x000943B0
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, [Out] int* monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, monitors, GL.EntryPoints[136]);
			}

			// Token: 0x06003930 RID: 14640 RVA: 0x000961C4 File Offset: 0x000943C4
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, [Out] uint[] monitors)
			{
				fixed (uint* ptr = ref (monitors != null && monitors.Length != 0) ? ref monitors[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[136]);
				}
			}

			// Token: 0x06003931 RID: 14641 RVA: 0x000961F8 File Offset: 0x000943F8
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, out uint monitors)
			{
				fixed (uint* ptr = &monitors)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[136]);
				}
			}

			// Token: 0x06003932 RID: 14642 RVA: 0x0009621C File Offset: 0x0009441C
			[CLSCompliant(false)]
			public unsafe static void GenPerfMonitors(int n, [Out] uint* monitors)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, monitors, GL.EntryPoints[136]);
			}

			// Token: 0x06003933 RID: 14643 RVA: 0x00096230 File Offset: 0x00094430
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(int monitor, All pname, int dataSize, [Out] int[] data, out int bytesWritten)
			{
				fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, ptr2, ptr3, GL.EntryPoints[171]);
					}
				}
			}

			// Token: 0x06003934 RID: 14644 RVA: 0x0009626C File Offset: 0x0009446C
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(int monitor, All pname, int dataSize, out int data, out int bytesWritten)
			{
				fixed (int* ptr = &data)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, ptr2, ptr3, GL.EntryPoints[171]);
					}
				}
			}

			// Token: 0x06003935 RID: 14645 RVA: 0x00096298 File Offset: 0x00094498
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(int monitor, All pname, int dataSize, [Out] int* data, [Out] int* bytesWritten)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, data, bytesWritten, GL.EntryPoints[171]);
			}

			// Token: 0x06003936 RID: 14646 RVA: 0x000962B0 File Offset: 0x000944B0
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(uint monitor, All pname, int dataSize, [Out] uint[] data, out int bytesWritten)
			{
				fixed (uint* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, ptr2, ptr3, GL.EntryPoints[171]);
					}
				}
			}

			// Token: 0x06003937 RID: 14647 RVA: 0x000962EC File Offset: 0x000944EC
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(uint monitor, All pname, int dataSize, out uint data, out int bytesWritten)
			{
				fixed (uint* ptr = &data)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, ptr2, ptr3, GL.EntryPoints[171]);
					}
				}
			}

			// Token: 0x06003938 RID: 14648 RVA: 0x00096318 File Offset: 0x00094518
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterData(uint monitor, All pname, int dataSize, [Out] uint* data, [Out] int* bytesWritten)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*,System.Int32*), monitor, pname, dataSize, data, bytesWritten, GL.EntryPoints[171]);
			}

			// Token: 0x06003939 RID: 14649 RVA: 0x00096330 File Offset: 0x00094530
			[CLSCompliant(false)]
			public static void GetPerfMonitorCounterInfo(int group, int counter, All pname, [Out] IntPtr data)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, data, GL.EntryPoints[172]);
			}

			// Token: 0x0600393A RID: 14650 RVA: 0x00096348 File Offset: 0x00094548
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(int group, int counter, All pname, [In] [Out] T3[] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x0600393B RID: 14651 RVA: 0x00096380 File Offset: 0x00094580
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(int group, int counter, All pname, [In] [Out] T3[,] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x0600393C RID: 14652 RVA: 0x000963BC File Offset: 0x000945BC
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(int group, int counter, All pname, [In] [Out] T3[,,] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x0600393D RID: 14653 RVA: 0x000963F8 File Offset: 0x000945F8
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(int group, int counter, All pname, [In] [Out] ref T3 data) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x0600393E RID: 14654 RVA: 0x0009641C File Offset: 0x0009461C
			[CLSCompliant(false)]
			public static void GetPerfMonitorCounterInfo(uint group, uint counter, All pname, [Out] IntPtr data)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, data, GL.EntryPoints[172]);
			}

			// Token: 0x0600393F RID: 14655 RVA: 0x00096434 File Offset: 0x00094634
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(uint group, uint counter, All pname, [In] [Out] T3[] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x06003940 RID: 14656 RVA: 0x0009646C File Offset: 0x0009466C
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(uint group, uint counter, All pname, [In] [Out] T3[,] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x06003941 RID: 14657 RVA: 0x000964A8 File Offset: 0x000946A8
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(uint group, uint counter, All pname, [In] [Out] T3[,,] data) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x06003942 RID: 14658 RVA: 0x000964E4 File Offset: 0x000946E4
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterInfo<T3>(uint group, uint counter, All pname, [In] [Out] ref T3 data) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr), group, counter, pname, ptr, GL.EntryPoints[172]);
				}
			}

			// Token: 0x06003943 RID: 14659 RVA: 0x00096508 File Offset: 0x00094708
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(int group, out int numCounters, out int maxActiveCounters, int counterSize, [Out] int[] counters)
			{
				fixed (int* ptr = &numCounters)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &maxActiveCounters)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = ref (counters != null && counters.Length != 0) ? ref counters[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, ptr2, ptr4, counterSize, ptr5, GL.EntryPoints[173]);
						}
					}
				}
			}

			// Token: 0x06003944 RID: 14660 RVA: 0x00096548 File Offset: 0x00094748
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(int group, out int numCounters, out int maxActiveCounters, int counterSize, out int counters)
			{
				fixed (int* ptr = &numCounters)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &maxActiveCounters)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = &counters)
						{
							calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, ptr2, ptr4, counterSize, ptr5, GL.EntryPoints[173]);
						}
					}
				}
			}

			// Token: 0x06003945 RID: 14661 RVA: 0x00096574 File Offset: 0x00094774
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(int group, [Out] int* numCounters, [Out] int* maxActiveCounters, int counterSize, [Out] int* counters)
			{
				calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, numCounters, maxActiveCounters, counterSize, counters, GL.EntryPoints[173]);
			}

			// Token: 0x06003946 RID: 14662 RVA: 0x0009658C File Offset: 0x0009478C
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(uint group, out int numCounters, out int maxActiveCounters, int counterSize, [Out] uint[] counters)
			{
				fixed (int* ptr = &numCounters)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &maxActiveCounters)
					{
						int* ptr4 = ptr3;
						fixed (uint* ptr5 = ref (counters != null && counters.Length != 0) ? ref counters[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, ptr2, ptr4, counterSize, ptr5, GL.EntryPoints[173]);
						}
					}
				}
			}

			// Token: 0x06003947 RID: 14663 RVA: 0x000965CC File Offset: 0x000947CC
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(uint group, out int numCounters, out int maxActiveCounters, int counterSize, out uint counters)
			{
				fixed (int* ptr = &numCounters)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &maxActiveCounters)
					{
						int* ptr4 = ptr3;
						fixed (uint* ptr5 = &counters)
						{
							calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, ptr2, ptr4, counterSize, ptr5, GL.EntryPoints[173]);
						}
					}
				}
			}

			// Token: 0x06003948 RID: 14664 RVA: 0x000965F8 File Offset: 0x000947F8
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounters(uint group, [Out] int* numCounters, [Out] int* maxActiveCounters, int counterSize, [Out] uint* counters)
			{
				calli(System.Void(System.UInt32,System.Int32*,System.Int32*,System.Int32,System.UInt32*), group, numCounters, maxActiveCounters, counterSize, counters, GL.EntryPoints[173]);
			}

			// Token: 0x06003949 RID: 14665 RVA: 0x00096610 File Offset: 0x00094810
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterString(int group, int counter, int bufSize, out int length, [Out] StringBuilder counterString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterString.Capacity);
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, counter, bufSize, ptr2, intPtr, GL.EntryPoints[174]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, counterString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x0600394A RID: 14666 RVA: 0x00096650 File Offset: 0x00094850
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterString(int group, int counter, int bufSize, [Out] int* length, [Out] StringBuilder counterString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterString.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, counter, bufSize, length, intPtr, GL.EntryPoints[174]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, counterString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x0600394B RID: 14667 RVA: 0x00096690 File Offset: 0x00094890
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterString(uint group, uint counter, int bufSize, out int length, [Out] StringBuilder counterString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterString.Capacity);
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, counter, bufSize, ptr2, intPtr, GL.EntryPoints[174]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, counterString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x0600394C RID: 14668 RVA: 0x000966D0 File Offset: 0x000948D0
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorCounterString(uint group, uint counter, int bufSize, [Out] int* length, [Out] StringBuilder counterString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterString.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, counter, bufSize, length, intPtr, GL.EntryPoints[174]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, counterString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x0600394D RID: 14669 RVA: 0x00096710 File Offset: 0x00094910
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups(out int numGroups, int groupsSize, [Out] int[] groups)
			{
				fixed (int* ptr = &numGroups)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (groups != null && groups.Length != 0) ? ref groups[0] : ref *null)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, groupsSize, ptr3, GL.EntryPoints[175]);
					}
				}
			}

			// Token: 0x0600394E RID: 14670 RVA: 0x00096748 File Offset: 0x00094948
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups(out int numGroups, int groupsSize, out int groups)
			{
				fixed (int* ptr = &numGroups)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &groups)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, groupsSize, ptr3, GL.EntryPoints[175]);
					}
				}
			}

			// Token: 0x0600394F RID: 14671 RVA: 0x00096770 File Offset: 0x00094970
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups(out int numGroups, int groupsSize, [Out] uint[] groups)
			{
				fixed (int* ptr = &numGroups)
				{
					int* ptr2 = ptr;
					fixed (uint* ptr3 = ref (groups != null && groups.Length != 0) ? ref groups[0] : ref *null)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, groupsSize, ptr3, GL.EntryPoints[175]);
					}
				}
			}

			// Token: 0x06003950 RID: 14672 RVA: 0x000967A8 File Offset: 0x000949A8
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups(out int numGroups, int groupsSize, out uint groups)
			{
				fixed (int* ptr = &numGroups)
				{
					int* ptr2 = ptr;
					fixed (uint* ptr3 = &groups)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, groupsSize, ptr3, GL.EntryPoints[175]);
					}
				}
			}

			// Token: 0x06003951 RID: 14673 RVA: 0x000967D0 File Offset: 0x000949D0
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups([Out] int* numGroups, int groupsSize, [Out] int* groups)
			{
				calli(System.Void(System.Int32*,System.Int32,System.UInt32*), numGroups, groupsSize, groups, GL.EntryPoints[175]);
			}

			// Token: 0x06003952 RID: 14674 RVA: 0x000967E8 File Offset: 0x000949E8
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroups([Out] int* numGroups, int groupsSize, [Out] uint* groups)
			{
				calli(System.Void(System.Int32*,System.Int32,System.UInt32*), numGroups, groupsSize, groups, GL.EntryPoints[175]);
			}

			// Token: 0x06003953 RID: 14675 RVA: 0x00096800 File Offset: 0x00094A00
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroupString(int group, int bufSize, out int length, [Out] StringBuilder groupString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)groupString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, bufSize, ptr2, intPtr, GL.EntryPoints[176]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, groupString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003954 RID: 14676 RVA: 0x00096840 File Offset: 0x00094A40
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroupString(int group, int bufSize, [Out] int* length, [Out] StringBuilder groupString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)groupString.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, bufSize, length, intPtr, GL.EntryPoints[176]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, groupString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003955 RID: 14677 RVA: 0x0009687C File Offset: 0x00094A7C
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroupString(uint group, int bufSize, out int length, [Out] StringBuilder groupString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)groupString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, bufSize, ptr2, intPtr, GL.EntryPoints[176]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, groupString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003956 RID: 14678 RVA: 0x000968BC File Offset: 0x00094ABC
			[CLSCompliant(false)]
			public unsafe static void GetPerfMonitorGroupString(uint group, int bufSize, [Out] int* length, [Out] StringBuilder groupString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)groupString.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), group, bufSize, length, intPtr, GL.EntryPoints[176]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, groupString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003957 RID: 14679 RVA: 0x000968F8 File Offset: 0x00094AF8
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(int monitor, bool enable, int group, int numCounters, [Out] int[] counterList)
			{
				fixed (int* ptr = ref (counterList != null && counterList.Length != 0) ? ref counterList[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, ptr, GL.EntryPoints[301]);
				}
			}

			// Token: 0x06003958 RID: 14680 RVA: 0x00096934 File Offset: 0x00094B34
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(int monitor, bool enable, int group, int numCounters, out int counterList)
			{
				fixed (int* ptr = &counterList)
				{
					calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, ptr, GL.EntryPoints[301]);
				}
			}

			// Token: 0x06003959 RID: 14681 RVA: 0x0009695C File Offset: 0x00094B5C
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(int monitor, bool enable, int group, int numCounters, [Out] int* counterList)
			{
				calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, counterList, GL.EntryPoints[301]);
			}

			// Token: 0x0600395A RID: 14682 RVA: 0x00096974 File Offset: 0x00094B74
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(uint monitor, bool enable, uint group, int numCounters, [Out] uint[] counterList)
			{
				fixed (uint* ptr = ref (counterList != null && counterList.Length != 0) ? ref counterList[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, ptr, GL.EntryPoints[301]);
				}
			}

			// Token: 0x0600395B RID: 14683 RVA: 0x000969B0 File Offset: 0x00094BB0
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(uint monitor, bool enable, uint group, int numCounters, out uint counterList)
			{
				fixed (uint* ptr = &counterList)
				{
					calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, ptr, GL.EntryPoints[301]);
				}
			}

			// Token: 0x0600395C RID: 14684 RVA: 0x000969D8 File Offset: 0x00094BD8
			[CLSCompliant(false)]
			public unsafe static void SelectPerfMonitorCounters(uint monitor, bool enable, uint group, int numCounters, [Out] uint* counterList)
			{
				calli(System.Void(System.UInt32,System.Boolean,System.UInt32,System.Int32,System.UInt32*), monitor, enable, group, numCounters, counterList, GL.EntryPoints[301]);
			}
		}

		// Token: 0x02000505 RID: 1285
		public static class Angle
		{
			// Token: 0x0600395D RID: 14685 RVA: 0x000969F0 File Offset: 0x00094BF0
			[Obsolete("Use strongly-typed overload instead")]
			public static void BlitFramebuffer(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, All mask, All filter)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter, GL.EntryPoints[28]);
			}

			// Token: 0x0600395E RID: 14686 RVA: 0x00096A1C File Offset: 0x00094C1C
			public static void BlitFramebuffer(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, ClearBufferMask mask, BlitFramebufferFilter filter)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter, GL.EntryPoints[28]);
			}

			// Token: 0x0600395F RID: 14687 RVA: 0x00096A48 File Offset: 0x00094C48
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawArraysInstanced(All mode, int first, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, first, count, primcount, GL.EntryPoints[88]);
			}

			// Token: 0x06003960 RID: 14688 RVA: 0x00096A5C File Offset: 0x00094C5C
			public static void DrawArraysInstanced(PrimitiveType mode, int first, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, first, count, primcount, GL.EntryPoints[88]);
			}

			// Token: 0x06003961 RID: 14689 RVA: 0x00096A70 File Offset: 0x00094C70
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawElementsInstanced(All mode, int count, All type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[95]);
			}

			// Token: 0x06003962 RID: 14690 RVA: 0x00096A88 File Offset: 0x00094C88
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003963 RID: 14691 RVA: 0x00096AC0 File Offset: 0x00094CC0
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003964 RID: 14692 RVA: 0x00096AFC File Offset: 0x00094CFC
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003965 RID: 14693 RVA: 0x00096B38 File Offset: 0x00094D38
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003966 RID: 14694 RVA: 0x00096B5C File Offset: 0x00094D5C
			public static void DrawElementsInstanced(PrimitiveType mode, int count, DrawElementsType type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[95]);
			}

			// Token: 0x06003967 RID: 14695 RVA: 0x00096B74 File Offset: 0x00094D74
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003968 RID: 14696 RVA: 0x00096BAC File Offset: 0x00094DAC
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x06003969 RID: 14697 RVA: 0x00096BE8 File Offset: 0x00094DE8
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x0600396A RID: 14698 RVA: 0x00096C24 File Offset: 0x00094E24
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[95]);
				}
			}

			// Token: 0x0600396B RID: 14699 RVA: 0x00096C48 File Offset: 0x00094E48
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetTranslatedShaderSource(int shader, int bufsize, [Out] int[] length, [Out] StringBuilder source)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, ptr2, intPtr, GL.EntryPoints[205]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x0600396C RID: 14700 RVA: 0x00096C98 File Offset: 0x00094E98
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetTranslatedShaderSource(int shader, int bufsize, out int length, [Out] StringBuilder source)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, ptr2, intPtr, GL.EntryPoints[205]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x0600396D RID: 14701 RVA: 0x00096CD8 File Offset: 0x00094ED8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetTranslatedShaderSource(int shader, int bufsize, [Out] int* length, [Out] StringBuilder source)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, length, intPtr, GL.EntryPoints[205]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x0600396E RID: 14702 RVA: 0x00096D14 File Offset: 0x00094F14
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetTranslatedShaderSource(uint shader, int bufsize, [Out] int[] length, [Out] StringBuilder source)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, ptr2, intPtr, GL.EntryPoints[205]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x0600396F RID: 14703 RVA: 0x00096D64 File Offset: 0x00094F64
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetTranslatedShaderSource(uint shader, int bufsize, out int length, [Out] StringBuilder source)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, ptr2, intPtr, GL.EntryPoints[205]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003970 RID: 14704 RVA: 0x00096DA4 File Offset: 0x00094FA4
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetTranslatedShaderSource(uint shader, int bufsize, [Out] int* length, [Out] StringBuilder source)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), shader, bufsize, length, intPtr, GL.EntryPoints[205]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003971 RID: 14705 RVA: 0x00096DE0 File Offset: 0x00094FE0
			[Obsolete("Use strongly-typed overload instead")]
			public static void RenderbufferStorageMultisample(All target, int samples, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[291]);
			}

			// Token: 0x06003972 RID: 14706 RVA: 0x00096DF8 File Offset: 0x00094FF8
			public static void RenderbufferStorageMultisample(RenderbufferTarget target, int samples, RenderbufferInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[291]);
			}

			// Token: 0x06003973 RID: 14707 RVA: 0x00096E10 File Offset: 0x00095010
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(int index, int divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[372]);
			}

			// Token: 0x06003974 RID: 14708 RVA: 0x00096E24 File Offset: 0x00095024
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(uint index, uint divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[372]);
			}
		}

		// Token: 0x02000506 RID: 1286
		public static class Apple
		{
			// Token: 0x06003975 RID: 14709 RVA: 0x00096E38 File Offset: 0x00095038
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static WaitSyncStatus ClientWaitSync(IntPtr sync, All flags, long timeout)
			{
				return calli(System.Int32(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[37]);
			}

			// Token: 0x06003976 RID: 14710 RVA: 0x00096E4C File Offset: 0x0009504C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static WaitSyncStatus ClientWaitSync(IntPtr sync, All flags, ulong timeout)
			{
				return calli(System.Int32(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[37]);
			}

			// Token: 0x06003977 RID: 14711 RVA: 0x00096E60 File Offset: 0x00095060
			[CLSCompliant(false)]
			public static WaitSyncStatus ClientWaitSync(IntPtr sync, ClientWaitSyncFlags flags, long timeout)
			{
				return calli(System.Int32(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[37]);
			}

			// Token: 0x06003978 RID: 14712 RVA: 0x00096E74 File Offset: 0x00095074
			[CLSCompliant(false)]
			public static WaitSyncStatus ClientWaitSync(IntPtr sync, ClientWaitSyncFlags flags, ulong timeout)
			{
				return calli(System.Int32(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[37]);
			}

			// Token: 0x06003979 RID: 14713 RVA: 0x00096E88 File Offset: 0x00095088
			[CLSCompliant(false)]
			public static void CopyTextureLevel(int destinationTexture, int sourceTexture, int sourceBaseLevel, int sourceLevelCount)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32), destinationTexture, sourceTexture, sourceBaseLevel, sourceLevelCount, GL.EntryPoints[50]);
			}

			// Token: 0x0600397A RID: 14714 RVA: 0x00096E9C File Offset: 0x0009509C
			[CLSCompliant(false)]
			public static void CopyTextureLevel(uint destinationTexture, uint sourceTexture, int sourceBaseLevel, int sourceLevelCount)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.Int32), destinationTexture, sourceTexture, sourceBaseLevel, sourceLevelCount, GL.EntryPoints[50]);
			}

			// Token: 0x0600397B RID: 14715 RVA: 0x00096EB0 File Offset: 0x000950B0
			public static void DeleteSync(IntPtr sync)
			{
				calli(System.Void(System.IntPtr), sync, GL.EntryPoints[75]);
			}

			// Token: 0x0600397C RID: 14716 RVA: 0x00096EC0 File Offset: 0x000950C0
			[Obsolete("Use strongly-typed overload instead")]
			public static IntPtr FenceSync(All condition, All flags)
			{
				return calli(System.IntPtr(System.Int32,System.Int32), condition, flags, GL.EntryPoints[120]);
			}

			// Token: 0x0600397D RID: 14717 RVA: 0x00096ED4 File Offset: 0x000950D4
			public static IntPtr FenceSync(SyncCondition condition, WaitSyncFlags flags)
			{
				return calli(System.IntPtr(System.Int32,System.Int32), condition, flags, GL.EntryPoints[120]);
			}

			// Token: 0x0600397E RID: 14718 RVA: 0x00096EE8 File Offset: 0x000950E8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static long GetInteger64(All pname)
			{
				long result;
				calli(System.Void(System.Int32,System.Int64*), pname, ref result, GL.EntryPoints[159]);
				return result;
			}

			// Token: 0x0600397F RID: 14719 RVA: 0x00096F0C File Offset: 0x0009510C
			[CLSCompliant(false)]
			public static long GetInteger64(GetPName pname)
			{
				long result;
				calli(System.Void(System.Int32,System.Int64*), pname, ref result, GL.EntryPoints[159]);
				return result;
			}

			// Token: 0x06003980 RID: 14720 RVA: 0x00096F30 File Offset: 0x00095130
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetInteger64(All pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int64*), pname, ptr, GL.EntryPoints[159]);
				}
			}

			// Token: 0x06003981 RID: 14721 RVA: 0x00096F64 File Offset: 0x00095164
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetInteger64(All pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int64*), pname, ptr, GL.EntryPoints[159]);
				}
			}

			// Token: 0x06003982 RID: 14722 RVA: 0x00096F88 File Offset: 0x00095188
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetInteger64(All pname, [Out] long* @params)
			{
				calli(System.Void(System.Int32,System.Int64*), pname, @params, GL.EntryPoints[159]);
			}

			// Token: 0x06003983 RID: 14723 RVA: 0x00096F9C File Offset: 0x0009519C
			[CLSCompliant(false)]
			public unsafe static void GetInteger64(GetPName pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int64*), pname, ptr, GL.EntryPoints[159]);
				}
			}

			// Token: 0x06003984 RID: 14724 RVA: 0x00096FD0 File Offset: 0x000951D0
			[CLSCompliant(false)]
			public unsafe static void GetInteger64(GetPName pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int64*), pname, ptr, GL.EntryPoints[159]);
				}
			}

			// Token: 0x06003985 RID: 14725 RVA: 0x00096FF4 File Offset: 0x000951F4
			[CLSCompliant(false)]
			public unsafe static void GetInteger64(GetPName pname, [Out] long* @params)
			{
				calli(System.Void(System.Int32,System.Int64*), pname, @params, GL.EntryPoints[159]);
			}

			// Token: 0x06003986 RID: 14726 RVA: 0x00097008 File Offset: 0x00095208
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetSync(IntPtr sync, All pname, int bufSize, [Out] int[] length, [Out] int[] values)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (values != null && values.Length != 0) ? ref values[0] : ref *null)
					{
						calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, ptr2, ptr3, GL.EntryPoints[200]);
					}
				}
			}

			// Token: 0x06003987 RID: 14727 RVA: 0x00097058 File Offset: 0x00095258
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetSync(IntPtr sync, All pname, int bufSize, out int length, out int values)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &values)
					{
						calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, ptr2, ptr3, GL.EntryPoints[200]);
					}
				}
			}

			// Token: 0x06003988 RID: 14728 RVA: 0x00097084 File Offset: 0x00095284
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetSync(IntPtr sync, All pname, int bufSize, [Out] int* length, [Out] int* values)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, length, values, GL.EntryPoints[200]);
			}

			// Token: 0x06003989 RID: 14729 RVA: 0x0009709C File Offset: 0x0009529C
			[CLSCompliant(false)]
			public unsafe static void GetSync(IntPtr sync, SyncParameterName pname, int bufSize, [Out] int[] length, [Out] int[] values)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (values != null && values.Length != 0) ? ref values[0] : ref *null)
					{
						calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, ptr2, ptr3, GL.EntryPoints[200]);
					}
				}
			}

			// Token: 0x0600398A RID: 14730 RVA: 0x000970EC File Offset: 0x000952EC
			[CLSCompliant(false)]
			public unsafe static void GetSync(IntPtr sync, SyncParameterName pname, int bufSize, out int length, out int values)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &values)
					{
						calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, ptr2, ptr3, GL.EntryPoints[200]);
					}
				}
			}

			// Token: 0x0600398B RID: 14731 RVA: 0x00097118 File Offset: 0x00095318
			[CLSCompliant(false)]
			public unsafe static void GetSync(IntPtr sync, SyncParameterName pname, int bufSize, [Out] int* length, [Out] int* values)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.Int32,System.Int32*,System.Int32*), sync, pname, bufSize, length, values, GL.EntryPoints[200]);
			}

			// Token: 0x0600398C RID: 14732 RVA: 0x00097130 File Offset: 0x00095330
			public static bool IsSync(IntPtr sync)
			{
				return calli(System.Byte(System.IntPtr), sync, GL.EntryPoints[224]);
			}

			// Token: 0x0600398D RID: 14733 RVA: 0x00097144 File Offset: 0x00095344
			[Obsolete("Use strongly-typed overload instead")]
			public static void RenderbufferStorageMultisample(All target, int samples, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[292]);
			}

			// Token: 0x0600398E RID: 14734 RVA: 0x0009715C File Offset: 0x0009535C
			public static void RenderbufferStorageMultisample(RenderbufferTarget target, int samples, RenderbufferInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[292]);
			}

			// Token: 0x0600398F RID: 14735 RVA: 0x00097174 File Offset: 0x00095374
			public static void ResolveMultisampleFramebuffer()
			{
				calli(System.Void(), GL.EntryPoints[296]);
			}

			// Token: 0x06003990 RID: 14736 RVA: 0x00097188 File Offset: 0x00095388
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void WaitSync(IntPtr sync, All flags, long timeout)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[377]);
			}

			// Token: 0x06003991 RID: 14737 RVA: 0x000971A0 File Offset: 0x000953A0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void WaitSync(IntPtr sync, All flags, ulong timeout)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[377]);
			}

			// Token: 0x06003992 RID: 14738 RVA: 0x000971B8 File Offset: 0x000953B8
			[CLSCompliant(false)]
			public static void WaitSync(IntPtr sync, WaitSyncFlags flags, long timeout)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[377]);
			}

			// Token: 0x06003993 RID: 14739 RVA: 0x000971D0 File Offset: 0x000953D0
			[CLSCompliant(false)]
			public static void WaitSync(IntPtr sync, WaitSyncFlags flags, ulong timeout)
			{
				calli(System.Void(System.IntPtr,System.Int32,System.UInt64), sync, flags, timeout, GL.EntryPoints[377]);
			}
		}

		// Token: 0x02000507 RID: 1287
		public static class Ext
		{
			// Token: 0x06003994 RID: 14740 RVA: 0x000971E8 File Offset: 0x000953E8
			[CLSCompliant(false)]
			public static void ActiveProgram(int program)
			{
				calli(System.Void(System.UInt32), program, GL.EntryPoints[0]);
			}

			// Token: 0x06003995 RID: 14741 RVA: 0x000971F8 File Offset: 0x000953F8
			[CLSCompliant(false)]
			public static void ActiveProgram(uint program)
			{
				calli(System.Void(System.UInt32), program, GL.EntryPoints[0]);
			}

			// Token: 0x06003996 RID: 14742 RVA: 0x00097208 File Offset: 0x00095408
			[CLSCompliant(false)]
			public static void ActiveShaderProgram(int pipeline, int program)
			{
				calli(System.Void(System.UInt32,System.UInt32), pipeline, program, GL.EntryPoints[1]);
			}

			// Token: 0x06003997 RID: 14743 RVA: 0x00097218 File Offset: 0x00095418
			[CLSCompliant(false)]
			public static void ActiveShaderProgram(uint pipeline, uint program)
			{
				calli(System.Void(System.UInt32,System.UInt32), pipeline, program, GL.EntryPoints[1]);
			}

			// Token: 0x06003998 RID: 14744 RVA: 0x00097228 File Offset: 0x00095428
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void BeginQuery(All target, int id)
			{
				calli(System.Void(System.Int32,System.UInt32), target, id, GL.EntryPoints[7]);
			}

			// Token: 0x06003999 RID: 14745 RVA: 0x00097238 File Offset: 0x00095438
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void BeginQuery(All target, uint id)
			{
				calli(System.Void(System.Int32,System.UInt32), target, id, GL.EntryPoints[7]);
			}

			// Token: 0x0600399A RID: 14746 RVA: 0x00097248 File Offset: 0x00095448
			[CLSCompliant(false)]
			public static void BeginQuery(QueryTarget target, int id)
			{
				calli(System.Void(System.Int32,System.UInt32), target, id, GL.EntryPoints[7]);
			}

			// Token: 0x0600399B RID: 14747 RVA: 0x00097258 File Offset: 0x00095458
			[CLSCompliant(false)]
			public static void BeginQuery(QueryTarget target, uint id)
			{
				calli(System.Void(System.Int32,System.UInt32), target, id, GL.EntryPoints[7]);
			}

			// Token: 0x0600399C RID: 14748 RVA: 0x00097268 File Offset: 0x00095468
			[CLSCompliant(false)]
			public static void BindProgramPipeline(int pipeline)
			{
				calli(System.Void(System.UInt32), pipeline, GL.EntryPoints[11]);
			}

			// Token: 0x0600399D RID: 14749 RVA: 0x00097278 File Offset: 0x00095478
			[CLSCompliant(false)]
			public static void BindProgramPipeline(uint pipeline)
			{
				calli(System.Void(System.UInt32), pipeline, GL.EntryPoints[11]);
			}

			// Token: 0x0600399E RID: 14750 RVA: 0x00097288 File Offset: 0x00095488
			[Obsolete("Use strongly-typed overload instead")]
			public static void BlendEquation(All mode)
			{
				calli(System.Void(System.Int32), mode, GL.EntryPoints[19]);
			}

			// Token: 0x0600399F RID: 14751 RVA: 0x00097298 File Offset: 0x00095498
			public static void BlendEquation(BlendEquationMode mode)
			{
				calli(System.Void(System.Int32), mode, GL.EntryPoints[19]);
			}

			// Token: 0x060039A0 RID: 14752 RVA: 0x000972A8 File Offset: 0x000954A8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void BlendEquation(int buf, All mode)
			{
				calli(System.Void(System.UInt32,System.Int32), buf, mode, GL.EntryPoints[20]);
			}

			// Token: 0x060039A1 RID: 14753 RVA: 0x000972BC File Offset: 0x000954BC
			[CLSCompliant(false)]
			public static void BlendEquation(int buf, BlendEquationMode mode)
			{
				calli(System.Void(System.UInt32,System.Int32), buf, mode, GL.EntryPoints[20]);
			}

			// Token: 0x060039A2 RID: 14754 RVA: 0x000972D0 File Offset: 0x000954D0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void BlendEquation(uint buf, All mode)
			{
				calli(System.Void(System.UInt32,System.Int32), buf, mode, GL.EntryPoints[20]);
			}

			// Token: 0x060039A3 RID: 14755 RVA: 0x000972E4 File Offset: 0x000954E4
			[CLSCompliant(false)]
			public static void BlendEquation(uint buf, BlendEquationMode mode)
			{
				calli(System.Void(System.UInt32,System.Int32), buf, mode, GL.EntryPoints[20]);
			}

			// Token: 0x060039A4 RID: 14756 RVA: 0x000972F8 File Offset: 0x000954F8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void BlendEquationSeparate(int buf, All modeRGB, All modeAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, modeRGB, modeAlpha, GL.EntryPoints[22]);
			}

			// Token: 0x060039A5 RID: 14757 RVA: 0x0009730C File Offset: 0x0009550C
			[CLSCompliant(false)]
			public static void BlendEquationSeparate(int buf, BlendEquationMode modeRGB, BlendEquationMode modeAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, modeRGB, modeAlpha, GL.EntryPoints[22]);
			}

			// Token: 0x060039A6 RID: 14758 RVA: 0x00097320 File Offset: 0x00095520
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static void BlendEquationSeparate(uint buf, All modeRGB, All modeAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, modeRGB, modeAlpha, GL.EntryPoints[22]);
			}

			// Token: 0x060039A7 RID: 14759 RVA: 0x00097334 File Offset: 0x00095534
			[CLSCompliant(false)]
			public static void BlendEquationSeparate(uint buf, BlendEquationMode modeRGB, BlendEquationMode modeAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, modeRGB, modeAlpha, GL.EntryPoints[22]);
			}

			// Token: 0x060039A8 RID: 14760 RVA: 0x00097348 File Offset: 0x00095548
			[CLSCompliant(false)]
			public static void BlendFunc(int buf, All src, All dst)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, src, dst, GL.EntryPoints[24]);
			}

			// Token: 0x060039A9 RID: 14761 RVA: 0x0009735C File Offset: 0x0009555C
			[CLSCompliant(false)]
			public static void BlendFunc(uint buf, All src, All dst)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), buf, src, dst, GL.EntryPoints[24]);
			}

			// Token: 0x060039AA RID: 14762 RVA: 0x00097370 File Offset: 0x00095570
			[CLSCompliant(false)]
			public static void BlendFuncSeparate(int buf, All srcRGB, All dstRGB, All srcAlpha, All dstAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), buf, srcRGB, dstRGB, srcAlpha, dstAlpha, GL.EntryPoints[26]);
			}

			// Token: 0x060039AB RID: 14763 RVA: 0x00097388 File Offset: 0x00095588
			[CLSCompliant(false)]
			public static void BlendFuncSeparate(uint buf, All srcRGB, All dstRGB, All srcAlpha, All dstAlpha)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), buf, srcRGB, dstRGB, srcAlpha, dstAlpha, GL.EntryPoints[26]);
			}

			// Token: 0x060039AC RID: 14764 RVA: 0x000973A0 File Offset: 0x000955A0
			[CLSCompliant(false)]
			public static void ColorMask(int index, bool r, bool g, bool b, bool a)
			{
				calli(System.Void(System.UInt32,System.Boolean,System.Boolean,System.Boolean,System.Boolean), index, r, g, b, a, GL.EntryPoints[39]);
			}

			// Token: 0x060039AD RID: 14765 RVA: 0x000973B8 File Offset: 0x000955B8
			[CLSCompliant(false)]
			public static void ColorMask(uint index, bool r, bool g, bool b, bool a)
			{
				calli(System.Void(System.UInt32,System.Boolean,System.Boolean,System.Boolean,System.Boolean), index, r, g, b, a, GL.EntryPoints[39]);
			}

			// Token: 0x060039AE RID: 14766 RVA: 0x000973D0 File Offset: 0x000955D0
			[CLSCompliant(false)]
			public static void CopyImageSubData(int srcName, All srcTarget, int srcLevel, int srcX, int srcY, int srcZ, int dstName, All dstTarget, int dstLevel, int dstX, int dstY, int dstZ, int srcWidth, int srcHeight, int srcDepth)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcName, srcTarget, srcLevel, srcX, srcY, srcZ, dstName, dstTarget, dstLevel, dstX, dstY, dstZ, srcWidth, srcHeight, srcDepth, GL.EntryPoints[46]);
			}

			// Token: 0x060039AF RID: 14767 RVA: 0x00097404 File Offset: 0x00095604
			[CLSCompliant(false)]
			public static void CopyImageSubData(uint srcName, All srcTarget, int srcLevel, int srcX, int srcY, int srcZ, uint dstName, All dstTarget, int dstLevel, int dstX, int dstY, int dstZ, int srcWidth, int srcHeight, int srcDepth)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcName, srcTarget, srcLevel, srcX, srcY, srcZ, dstName, dstTarget, dstLevel, dstX, dstY, dstZ, srcWidth, srcHeight, srcDepth, GL.EntryPoints[46]);
			}

			// Token: 0x060039B0 RID: 14768 RVA: 0x00097438 File Offset: 0x00095638
			public static int CreateShaderProgram(All type, string @string)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(@string);
				int result = calli(System.Int32(System.Int32,System.IntPtr), type, intPtr, GL.EntryPoints[56]);
				BindingsBase.FreeStringPtr(intPtr);
				return result;
			}

			// Token: 0x060039B1 RID: 14769 RVA: 0x00097464 File Offset: 0x00095664
			public static int CreateShaderProgram(All type, int count, string[] strings)
			{
				IntPtr intPtr = BindingsBase.MarshalStringArrayToPtr(strings);
				int result = calli(System.Int32(System.Int32,System.Int32,System.IntPtr), type, count, intPtr, GL.EntryPoints[57]);
				BindingsBase.FreeStringArrayPtr(intPtr, strings.Length);
				return result;
			}

			// Token: 0x060039B2 RID: 14770 RVA: 0x00097494 File Offset: 0x00095694
			[CLSCompliant(false)]
			public static void DeleteProgramPipeline(int pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref pipelines, GL.EntryPoints[71]);
			}

			// Token: 0x060039B3 RID: 14771 RVA: 0x000974A8 File Offset: 0x000956A8
			[CLSCompliant(false)]
			public static void DeleteProgramPipeline(uint pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref pipelines, GL.EntryPoints[71]);
			}

			// Token: 0x060039B4 RID: 14772 RVA: 0x000974BC File Offset: 0x000956BC
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, int[] pipelines)
			{
				fixed (int* ptr = ref (pipelines != null && pipelines.Length != 0) ? ref pipelines[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[71]);
				}
			}

			// Token: 0x060039B5 RID: 14773 RVA: 0x000974F0 File Offset: 0x000956F0
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, ref int pipelines)
			{
				fixed (int* ptr = &pipelines)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[71]);
				}
			}

			// Token: 0x060039B6 RID: 14774 RVA: 0x00097510 File Offset: 0x00095710
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, int* pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, pipelines, GL.EntryPoints[71]);
			}

			// Token: 0x060039B7 RID: 14775 RVA: 0x00097524 File Offset: 0x00095724
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, uint[] pipelines)
			{
				fixed (uint* ptr = ref (pipelines != null && pipelines.Length != 0) ? ref pipelines[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[71]);
				}
			}

			// Token: 0x060039B8 RID: 14776 RVA: 0x00097558 File Offset: 0x00095758
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, ref uint pipelines)
			{
				fixed (uint* ptr = &pipelines)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[71]);
				}
			}

			// Token: 0x060039B9 RID: 14777 RVA: 0x00097578 File Offset: 0x00095778
			[CLSCompliant(false)]
			public unsafe static void DeleteProgramPipelines(int n, uint* pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, pipelines, GL.EntryPoints[71]);
			}

			// Token: 0x060039BA RID: 14778 RVA: 0x0009758C File Offset: 0x0009578C
			[CLSCompliant(false)]
			public static void DeleteQuery(int ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref ids, GL.EntryPoints[72]);
			}

			// Token: 0x060039BB RID: 14779 RVA: 0x000975A0 File Offset: 0x000957A0
			[CLSCompliant(false)]
			public static void DeleteQuery(uint ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref ids, GL.EntryPoints[72]);
			}

			// Token: 0x060039BC RID: 14780 RVA: 0x000975B4 File Offset: 0x000957B4
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, int[] ids)
			{
				fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[72]);
				}
			}

			// Token: 0x060039BD RID: 14781 RVA: 0x000975E8 File Offset: 0x000957E8
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, ref int ids)
			{
				fixed (int* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[72]);
				}
			}

			// Token: 0x060039BE RID: 14782 RVA: 0x00097608 File Offset: 0x00095808
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, int* ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ids, GL.EntryPoints[72]);
			}

			// Token: 0x060039BF RID: 14783 RVA: 0x0009761C File Offset: 0x0009581C
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, uint[] ids)
			{
				fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[72]);
				}
			}

			// Token: 0x060039C0 RID: 14784 RVA: 0x00097650 File Offset: 0x00095850
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, ref uint ids)
			{
				fixed (uint* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[72]);
				}
			}

			// Token: 0x060039C1 RID: 14785 RVA: 0x00097670 File Offset: 0x00095870
			[CLSCompliant(false)]
			public unsafe static void DeleteQueries(int n, uint* ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ids, GL.EntryPoints[72]);
			}

			// Token: 0x060039C2 RID: 14786 RVA: 0x00097684 File Offset: 0x00095884
			[CLSCompliant(false)]
			public static void Disable(All target, int index)
			{
				calli(System.Void(System.Int32,System.UInt32), target, index, GL.EntryPoints[84]);
			}

			// Token: 0x060039C3 RID: 14787 RVA: 0x00097698 File Offset: 0x00095898
			[CLSCompliant(false)]
			public static void Disable(All target, uint index)
			{
				calli(System.Void(System.Int32,System.UInt32), target, index, GL.EntryPoints[84]);
			}

			// Token: 0x060039C4 RID: 14788 RVA: 0x000976AC File Offset: 0x000958AC
			[CLSCompliant(false)]
			public unsafe static void DiscardFramebuffer(All target, int numAttachments, All[] attachments)
			{
				fixed (All* ptr = ref (attachments != null && attachments.Length != 0) ? ref attachments[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, numAttachments, ptr, GL.EntryPoints[86]);
				}
			}

			// Token: 0x060039C5 RID: 14789 RVA: 0x000976E0 File Offset: 0x000958E0
			[CLSCompliant(false)]
			public unsafe static void DiscardFramebuffer(All target, int numAttachments, ref All attachments)
			{
				fixed (All* ptr = &attachments)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, numAttachments, ptr, GL.EntryPoints[86]);
				}
			}

			// Token: 0x060039C6 RID: 14790 RVA: 0x00097700 File Offset: 0x00095900
			[CLSCompliant(false)]
			public unsafe static void DiscardFramebuffer(All target, int numAttachments, All* attachments)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, numAttachments, attachments, GL.EntryPoints[86]);
			}

			// Token: 0x060039C7 RID: 14791 RVA: 0x00097714 File Offset: 0x00095914
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawArraysInstanced(All mode, int start, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, start, count, primcount, GL.EntryPoints[89]);
			}

			// Token: 0x060039C8 RID: 14792 RVA: 0x00097728 File Offset: 0x00095928
			public static void DrawArraysInstanced(PrimitiveType mode, int start, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, start, count, primcount, GL.EntryPoints[89]);
			}

			// Token: 0x060039C9 RID: 14793 RVA: 0x0009773C File Offset: 0x0009593C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawBuffers(int n, All[] bufs)
			{
				fixed (All* ptr = ref (bufs != null && bufs.Length != 0) ? ref bufs[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[91]);
				}
			}

			// Token: 0x060039CA RID: 14794 RVA: 0x00097770 File Offset: 0x00095970
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, ref All bufs)
			{
				fixed (All* ptr = &bufs)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[91]);
				}
			}

			// Token: 0x060039CB RID: 14795 RVA: 0x00097790 File Offset: 0x00095990
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawBuffers(int n, All* bufs)
			{
				calli(System.Void(System.Int32,System.Int32*), n, bufs, GL.EntryPoints[91]);
			}

			// Token: 0x060039CC RID: 14796 RVA: 0x000977A4 File Offset: 0x000959A4
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, DrawBufferMode[] bufs)
			{
				fixed (DrawBufferMode* ptr = ref (bufs != null && bufs.Length != 0) ? ref bufs[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[91]);
				}
			}

			// Token: 0x060039CD RID: 14797 RVA: 0x000977D8 File Offset: 0x000959D8
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, ref DrawBufferMode bufs)
			{
				fixed (DrawBufferMode* ptr = &bufs)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[91]);
				}
			}

			// Token: 0x060039CE RID: 14798 RVA: 0x000977F8 File Offset: 0x000959F8
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, DrawBufferMode* bufs)
			{
				calli(System.Void(System.Int32,System.Int32*), n, bufs, GL.EntryPoints[91]);
			}

			// Token: 0x060039CF RID: 14799 RVA: 0x0009780C File Offset: 0x00095A0C
			[CLSCompliant(false)]
			public unsafe static void DrawBuffersIndexed(int n, All[] location, int[] indices)
			{
				fixed (All* ptr = ref (location != null && location.Length != 0) ? ref location[0] : ref *null)
				{
					All* ptr2 = ptr;
					fixed (int* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*), n, ptr2, ptr3, GL.EntryPoints[92]);
					}
				}
			}

			// Token: 0x060039D0 RID: 14800 RVA: 0x00097854 File Offset: 0x00095A54
			[CLSCompliant(false)]
			public unsafe static void DrawBuffersIndexed(int n, ref All location, ref int indices)
			{
				fixed (All* ptr = &location)
				{
					All* ptr2 = ptr;
					fixed (int* ptr3 = &indices)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*), n, ptr2, ptr3, GL.EntryPoints[92]);
					}
				}
			}

			// Token: 0x060039D1 RID: 14801 RVA: 0x00097878 File Offset: 0x00095A78
			[CLSCompliant(false)]
			public unsafe static void DrawBuffersIndexed(int n, All* location, int* indices)
			{
				calli(System.Void(System.Int32,System.Int32*,System.Int32*), n, location, indices, GL.EntryPoints[92]);
			}

			// Token: 0x060039D2 RID: 14802 RVA: 0x0009788C File Offset: 0x00095A8C
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawElementsInstanced(All mode, int count, All type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[96]);
			}

			// Token: 0x060039D3 RID: 14803 RVA: 0x000978A4 File Offset: 0x00095AA4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039D4 RID: 14804 RVA: 0x000978DC File Offset: 0x00095ADC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039D5 RID: 14805 RVA: 0x00097918 File Offset: 0x00095B18
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039D6 RID: 14806 RVA: 0x00097954 File Offset: 0x00095B54
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039D7 RID: 14807 RVA: 0x00097978 File Offset: 0x00095B78
			public static void DrawElementsInstanced(PrimitiveType mode, int count, DrawElementsType type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[96]);
			}

			// Token: 0x060039D8 RID: 14808 RVA: 0x00097990 File Offset: 0x00095B90
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039D9 RID: 14809 RVA: 0x000979C8 File Offset: 0x00095BC8
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039DA RID: 14810 RVA: 0x00097A04 File Offset: 0x00095C04
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039DB RID: 14811 RVA: 0x00097A40 File Offset: 0x00095C40
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[96]);
				}
			}

			// Token: 0x060039DC RID: 14812 RVA: 0x00097A64 File Offset: 0x00095C64
			[CLSCompliant(false)]
			public static void Enable(All target, int index)
			{
				calli(System.Void(System.Int32,System.UInt32), target, index, GL.EntryPoints[102]);
			}

			// Token: 0x060039DD RID: 14813 RVA: 0x00097A78 File Offset: 0x00095C78
			[CLSCompliant(false)]
			public static void Enable(All target, uint index)
			{
				calli(System.Void(System.Int32,System.UInt32), target, index, GL.EntryPoints[102]);
			}

			// Token: 0x060039DE RID: 14814 RVA: 0x00097A8C File Offset: 0x00095C8C
			[Obsolete("Use strongly-typed overload instead")]
			public static void EndQuery(All target)
			{
				calli(System.Void(System.Int32), target, GL.EntryPoints[106]);
			}

			// Token: 0x060039DF RID: 14815 RVA: 0x00097A9C File Offset: 0x00095C9C
			public static void EndQuery(QueryTarget target)
			{
				calli(System.Void(System.Int32), target, GL.EntryPoints[106]);
			}

			// Token: 0x060039E0 RID: 14816 RVA: 0x00097AAC File Offset: 0x00095CAC
			[Obsolete("Use strongly-typed overload instead")]
			public static void FlushMappedBufferRange(All target, IntPtr offset, IntPtr length)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr), target, offset, length, GL.EntryPoints[124]);
			}

			// Token: 0x060039E1 RID: 14817 RVA: 0x00097AC0 File Offset: 0x00095CC0
			public static void FlushMappedBufferRange(BufferTarget target, IntPtr offset, IntPtr length)
			{
				calli(System.Void(System.Int32,System.IntPtr,System.IntPtr), target, offset, length, GL.EntryPoints[124]);
			}

			// Token: 0x060039E2 RID: 14818 RVA: 0x00097AD4 File Offset: 0x00095CD4
			[CLSCompliant(false)]
			public static void FramebufferTexture2DMultisample(All target, All attachment, All textarget, int texture, int level, int samples)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, samples, GL.EntryPoints[127]);
			}

			// Token: 0x060039E3 RID: 14819 RVA: 0x00097AEC File Offset: 0x00095CEC
			[CLSCompliant(false)]
			public static void FramebufferTexture2DMultisample(All target, All attachment, All textarget, uint texture, int level, int samples)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, samples, GL.EntryPoints[127]);
			}

			// Token: 0x060039E4 RID: 14820 RVA: 0x00097B04 File Offset: 0x00095D04
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static void FramebufferTexture(All target, All attachment, int texture, int level)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, texture, level, GL.EntryPoints[130]);
			}

			// Token: 0x060039E5 RID: 14821 RVA: 0x00097B1C File Offset: 0x00095D1C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static void FramebufferTexture(All target, All attachment, uint texture, int level)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, texture, level, GL.EntryPoints[130]);
			}

			// Token: 0x060039E6 RID: 14822 RVA: 0x00097B34 File Offset: 0x00095D34
			[CLSCompliant(false)]
			public static void FramebufferTexture(FramebufferTarget target, All attachment, int texture, int level)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, texture, level, GL.EntryPoints[130]);
			}

			// Token: 0x060039E7 RID: 14823 RVA: 0x00097B4C File Offset: 0x00095D4C
			[CLSCompliant(false)]
			public static void FramebufferTexture(FramebufferTarget target, All attachment, uint texture, int level)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32), target, attachment, texture, level, GL.EntryPoints[130]);
			}

			// Token: 0x060039E8 RID: 14824 RVA: 0x00097B64 File Offset: 0x00095D64
			[CLSCompliant(false)]
			public static int GenProgramPipeline()
			{
				int result;
				calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[137]);
				return result;
			}

			// Token: 0x060039E9 RID: 14825 RVA: 0x00097B88 File Offset: 0x00095D88
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, [Out] int[] pipelines)
			{
				fixed (int* ptr = ref (pipelines != null && pipelines.Length != 0) ? ref pipelines[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[137]);
				}
			}

			// Token: 0x060039EA RID: 14826 RVA: 0x00097BBC File Offset: 0x00095DBC
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, out int pipelines)
			{
				fixed (int* ptr = &pipelines)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[137]);
				}
			}

			// Token: 0x060039EB RID: 14827 RVA: 0x00097BE0 File Offset: 0x00095DE0
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, [Out] int* pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, pipelines, GL.EntryPoints[137]);
			}

			// Token: 0x060039EC RID: 14828 RVA: 0x00097BF4 File Offset: 0x00095DF4
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, [Out] uint[] pipelines)
			{
				fixed (uint* ptr = ref (pipelines != null && pipelines.Length != 0) ? ref pipelines[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[137]);
				}
			}

			// Token: 0x060039ED RID: 14829 RVA: 0x00097C28 File Offset: 0x00095E28
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, out uint pipelines)
			{
				fixed (uint* ptr = &pipelines)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[137]);
				}
			}

			// Token: 0x060039EE RID: 14830 RVA: 0x00097C4C File Offset: 0x00095E4C
			[CLSCompliant(false)]
			public unsafe static void GenProgramPipelines(int n, [Out] uint* pipelines)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, pipelines, GL.EntryPoints[137]);
			}

			// Token: 0x060039EF RID: 14831 RVA: 0x00097C60 File Offset: 0x00095E60
			[CLSCompliant(false)]
			public static int GenQuery()
			{
				int result;
				calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[138]);
				return result;
			}

			// Token: 0x060039F0 RID: 14832 RVA: 0x00097C84 File Offset: 0x00095E84
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, [Out] int[] ids)
			{
				fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[138]);
				}
			}

			// Token: 0x060039F1 RID: 14833 RVA: 0x00097CB8 File Offset: 0x00095EB8
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, out int ids)
			{
				fixed (int* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[138]);
				}
			}

			// Token: 0x060039F2 RID: 14834 RVA: 0x00097CDC File Offset: 0x00095EDC
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, [Out] int* ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ids, GL.EntryPoints[138]);
			}

			// Token: 0x060039F3 RID: 14835 RVA: 0x00097CF0 File Offset: 0x00095EF0
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, [Out] uint[] ids)
			{
				fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[138]);
				}
			}

			// Token: 0x060039F4 RID: 14836 RVA: 0x00097D24 File Offset: 0x00095F24
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, out uint ids)
			{
				fixed (uint* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[138]);
				}
			}

			// Token: 0x060039F5 RID: 14837 RVA: 0x00097D48 File Offset: 0x00095F48
			[CLSCompliant(false)]
			public unsafe static void GenQueries(int n, [Out] uint* ids)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, ids, GL.EntryPoints[138]);
			}

			// Token: 0x060039F6 RID: 14838 RVA: 0x00097D5C File Offset: 0x00095F5C
			public static All GetGraphicsResetStatus()
			{
				return calli(System.Int32(), GL.EntryPoints[158]);
			}

			// Token: 0x060039F7 RID: 14839 RVA: 0x00097D70 File Offset: 0x00095F70
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetInteger(All target, int index, [Out] int[] data)
			{
				fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039F8 RID: 14840 RVA: 0x00097DA8 File Offset: 0x00095FA8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetInteger(All target, int index, out int data)
			{
				fixed (int* ptr = &data)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039F9 RID: 14841 RVA: 0x00097DCC File Offset: 0x00095FCC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetInteger(All target, int index, [Out] int* data)
			{
				calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, data, GL.EntryPoints[160]);
			}

			// Token: 0x060039FA RID: 14842 RVA: 0x00097DE4 File Offset: 0x00095FE4
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetInteger(All target, uint index, [Out] int[] data)
			{
				fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039FB RID: 14843 RVA: 0x00097E1C File Offset: 0x0009601C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetInteger(All target, uint index, out int data)
			{
				fixed (int* ptr = &data)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039FC RID: 14844 RVA: 0x00097E40 File Offset: 0x00096040
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetInteger(All target, uint index, [Out] int* data)
			{
				calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, data, GL.EntryPoints[160]);
			}

			// Token: 0x060039FD RID: 14845 RVA: 0x00097E58 File Offset: 0x00096058
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, int index, [Out] int[] data)
			{
				fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039FE RID: 14846 RVA: 0x00097E90 File Offset: 0x00096090
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, int index, out int data)
			{
				fixed (int* ptr = &data)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x060039FF RID: 14847 RVA: 0x00097EB4 File Offset: 0x000960B4
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, int index, [Out] int* data)
			{
				calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, data, GL.EntryPoints[160]);
			}

			// Token: 0x06003A00 RID: 14848 RVA: 0x00097ECC File Offset: 0x000960CC
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, uint index, [Out] int[] data)
			{
				fixed (int* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x06003A01 RID: 14849 RVA: 0x00097F04 File Offset: 0x00096104
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, uint index, out int data)
			{
				fixed (int* ptr = &data)
				{
					calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, ptr, GL.EntryPoints[160]);
				}
			}

			// Token: 0x06003A02 RID: 14850 RVA: 0x00097F28 File Offset: 0x00096128
			[CLSCompliant(false)]
			public unsafe static void GetInteger(GetIndexedPName target, uint index, [Out] int* data)
			{
				calli(System.Void(System.Int32,System.UInt32,System.Int32*), target, index, data, GL.EntryPoints[160]);
			}

			// Token: 0x06003A03 RID: 14851 RVA: 0x00097F40 File Offset: 0x00096140
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, [Out] float[] @params)
			{
				fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, ptr, GL.EntryPoints[163]);
				}
			}

			// Token: 0x06003A04 RID: 14852 RVA: 0x00097F78 File Offset: 0x00096178
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, out float @params)
			{
				fixed (float* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, ptr, GL.EntryPoints[163]);
				}
			}

			// Token: 0x06003A05 RID: 14853 RVA: 0x00097F9C File Offset: 0x0009619C
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, [Out] float* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, @params, GL.EntryPoints[163]);
			}

			// Token: 0x06003A06 RID: 14854 RVA: 0x00097FB4 File Offset: 0x000961B4
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, [Out] float[] @params)
			{
				fixed (float* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, ptr, GL.EntryPoints[163]);
				}
			}

			// Token: 0x06003A07 RID: 14855 RVA: 0x00097FEC File Offset: 0x000961EC
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, out float @params)
			{
				fixed (float* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, ptr, GL.EntryPoints[163]);
				}
			}

			// Token: 0x06003A08 RID: 14856 RVA: 0x00098010 File Offset: 0x00096210
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, [Out] float* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, bufSize, @params, GL.EntryPoints[163]);
			}

			// Token: 0x06003A09 RID: 14857 RVA: 0x00098028 File Offset: 0x00096228
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, ptr, GL.EntryPoints[164]);
				}
			}

			// Token: 0x06003A0A RID: 14858 RVA: 0x00098060 File Offset: 0x00096260
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, ptr, GL.EntryPoints[164]);
				}
			}

			// Token: 0x06003A0B RID: 14859 RVA: 0x00098084 File Offset: 0x00096284
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(int program, int location, int bufSize, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, @params, GL.EntryPoints[164]);
			}

			// Token: 0x06003A0C RID: 14860 RVA: 0x0009809C File Offset: 0x0009629C
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, ptr, GL.EntryPoints[164]);
				}
			}

			// Token: 0x06003A0D RID: 14861 RVA: 0x000980D4 File Offset: 0x000962D4
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, ptr, GL.EntryPoints[164]);
				}
			}

			// Token: 0x06003A0E RID: 14862 RVA: 0x000980F8 File Offset: 0x000962F8
			[CLSCompliant(false)]
			public unsafe static void GetnUniform(uint program, int location, int bufSize, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, bufSize, @params, GL.EntryPoints[164]);
			}

			// Token: 0x06003A0F RID: 14863 RVA: 0x00098110 File Offset: 0x00096310
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All type, int @object, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, ptr2, intPtr, GL.EntryPoints[166]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A10 RID: 14864 RVA: 0x00098164 File Offset: 0x00096364
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All type, int @object, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, ptr2, intPtr, GL.EntryPoints[166]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A11 RID: 14865 RVA: 0x000981A4 File Offset: 0x000963A4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All type, int @object, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, length, intPtr, GL.EntryPoints[166]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003A12 RID: 14866 RVA: 0x000981E4 File Offset: 0x000963E4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All type, uint @object, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, ptr2, intPtr, GL.EntryPoints[166]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A13 RID: 14867 RVA: 0x00098238 File Offset: 0x00096438
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All type, uint @object, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, ptr2, intPtr, GL.EntryPoints[166]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A14 RID: 14868 RVA: 0x00098278 File Offset: 0x00096478
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectLabel(All type, uint @object, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), type, @object, bufSize, length, intPtr, GL.EntryPoints[166]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003A15 RID: 14869 RVA: 0x000982B8 File Offset: 0x000964B8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipelineInfoLog(int pipeline, int bufSize, [Out] int[] length, [Out] StringBuilder infoLog)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, ptr2, intPtr, GL.EntryPoints[185]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A16 RID: 14870 RVA: 0x00098308 File Offset: 0x00096508
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipelineInfoLog(int pipeline, int bufSize, out int length, [Out] StringBuilder infoLog)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, ptr2, intPtr, GL.EntryPoints[185]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A17 RID: 14871 RVA: 0x00098348 File Offset: 0x00096548
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipelineInfoLog(int pipeline, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, length, intPtr, GL.EntryPoints[185]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003A18 RID: 14872 RVA: 0x00098384 File Offset: 0x00096584
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramPipelineInfoLog(uint pipeline, int bufSize, [Out] int[] length, [Out] StringBuilder infoLog)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, ptr2, intPtr, GL.EntryPoints[185]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A19 RID: 14873 RVA: 0x000983D4 File Offset: 0x000965D4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipelineInfoLog(uint pipeline, int bufSize, out int length, [Out] StringBuilder infoLog)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, ptr2, intPtr, GL.EntryPoints[185]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003A1A RID: 14874 RVA: 0x00098414 File Offset: 0x00096614
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramPipelineInfoLog(uint pipeline, int bufSize, [Out] int* length, [Out] StringBuilder infoLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)infoLog.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), pipeline, bufSize, length, intPtr, GL.EntryPoints[185]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, infoLog);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003A1B RID: 14875 RVA: 0x00098450 File Offset: 0x00096650
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(int pipeline, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, ptr, GL.EntryPoints[186]);
				}
			}

			// Token: 0x06003A1C RID: 14876 RVA: 0x00098488 File Offset: 0x00096688
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(int pipeline, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, ptr, GL.EntryPoints[186]);
				}
			}

			// Token: 0x06003A1D RID: 14877 RVA: 0x000984AC File Offset: 0x000966AC
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(int pipeline, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, @params, GL.EntryPoints[186]);
			}

			// Token: 0x06003A1E RID: 14878 RVA: 0x000984C4 File Offset: 0x000966C4
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(uint pipeline, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, ptr, GL.EntryPoints[186]);
				}
			}

			// Token: 0x06003A1F RID: 14879 RVA: 0x000984FC File Offset: 0x000966FC
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(uint pipeline, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, ptr, GL.EntryPoints[186]);
				}
			}

			// Token: 0x06003A20 RID: 14880 RVA: 0x00098520 File Offset: 0x00096720
			[CLSCompliant(false)]
			public unsafe static void GetProgramPipeline(uint pipeline, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), pipeline, pname, @params, GL.EntryPoints[186]);
			}

			// Token: 0x06003A21 RID: 14881 RVA: 0x00098538 File Offset: 0x00096738
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQuery(All target, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[187]);
				}
			}

			// Token: 0x06003A22 RID: 14882 RVA: 0x00098570 File Offset: 0x00096770
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQuery(All target, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[187]);
				}
			}

			// Token: 0x06003A23 RID: 14883 RVA: 0x00098594 File Offset: 0x00096794
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQuery(All target, All pname, [Out] int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[187]);
			}

			// Token: 0x06003A24 RID: 14884 RVA: 0x000985AC File Offset: 0x000967AC
			[CLSCompliant(false)]
			public unsafe static void GetQuery(QueryTarget target, GetQueryParam pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[187]);
				}
			}

			// Token: 0x06003A25 RID: 14885 RVA: 0x000985E4 File Offset: 0x000967E4
			[CLSCompliant(false)]
			public unsafe static void GetQuery(QueryTarget target, GetQueryParam pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[187]);
				}
			}

			// Token: 0x06003A26 RID: 14886 RVA: 0x00098608 File Offset: 0x00096808
			[CLSCompliant(false)]
			public unsafe static void GetQuery(QueryTarget target, GetQueryParam pname, [Out] int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[187]);
			}

			// Token: 0x06003A27 RID: 14887 RVA: 0x00098620 File Offset: 0x00096820
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, All pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A28 RID: 14888 RVA: 0x00098658 File Offset: 0x00096858
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(int id, All pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A29 RID: 14889 RVA: 0x0009867C File Offset: 0x0009687C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, All pname, [Out] long* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, @params, GL.EntryPoints[188]);
			}

			// Token: 0x06003A2A RID: 14890 RVA: 0x00098694 File Offset: 0x00096894
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A2B RID: 14891 RVA: 0x000986CC File Offset: 0x000968CC
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A2C RID: 14892 RVA: 0x000986F0 File Offset: 0x000968F0
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, [Out] long* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, @params, GL.EntryPoints[188]);
			}

			// Token: 0x06003A2D RID: 14893 RVA: 0x00098708 File Offset: 0x00096908
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A2E RID: 14894 RVA: 0x00098740 File Offset: 0x00096940
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A2F RID: 14895 RVA: 0x00098764 File Offset: 0x00096964
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] long* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, @params, GL.EntryPoints[188]);
			}

			// Token: 0x06003A30 RID: 14896 RVA: 0x0009877C File Offset: 0x0009697C
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] long[] @params)
			{
				fixed (long* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A31 RID: 14897 RVA: 0x000987B4 File Offset: 0x000969B4
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, out long @params)
			{
				fixed (long* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, ptr, GL.EntryPoints[188]);
				}
			}

			// Token: 0x06003A32 RID: 14898 RVA: 0x000987D8 File Offset: 0x000969D8
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] long* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int64*), id, pname, @params, GL.EntryPoints[188]);
			}

			// Token: 0x06003A33 RID: 14899 RVA: 0x000987F0 File Offset: 0x000969F0
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(int id, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A34 RID: 14900 RVA: 0x00098828 File Offset: 0x00096A28
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A35 RID: 14901 RVA: 0x0009884C File Offset: 0x00096A4C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(int id, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, @params, GL.EntryPoints[189]);
			}

			// Token: 0x06003A36 RID: 14902 RVA: 0x00098864 File Offset: 0x00096A64
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A37 RID: 14903 RVA: 0x0009889C File Offset: 0x00096A9C
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A38 RID: 14904 RVA: 0x000988C0 File Offset: 0x00096AC0
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(int id, GetQueryObjectParam pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, @params, GL.EntryPoints[189]);
			}

			// Token: 0x06003A39 RID: 14905 RVA: 0x000988D8 File Offset: 0x00096AD8
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A3A RID: 14906 RVA: 0x00098910 File Offset: 0x00096B10
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A3B RID: 14907 RVA: 0x00098934 File Offset: 0x00096B34
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, @params, GL.EntryPoints[189]);
			}

			// Token: 0x06003A3C RID: 14908 RVA: 0x0009894C File Offset: 0x00096B4C
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A3D RID: 14909 RVA: 0x00098984 File Offset: 0x00096B84
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, ptr, GL.EntryPoints[189]);
				}
			}

			// Token: 0x06003A3E RID: 14910 RVA: 0x000989A8 File Offset: 0x00096BA8
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), id, pname, @params, GL.EntryPoints[189]);
			}

			// Token: 0x06003A3F RID: 14911 RVA: 0x000989C0 File Offset: 0x00096BC0
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] ulong[] @params)
			{
				fixed (ulong* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, ptr, GL.EntryPoints[190]);
				}
			}

			// Token: 0x06003A40 RID: 14912 RVA: 0x000989F8 File Offset: 0x00096BF8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, out ulong @params)
			{
				fixed (ulong* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, ptr, GL.EntryPoints[190]);
				}
			}

			// Token: 0x06003A41 RID: 14913 RVA: 0x00098A1C File Offset: 0x00096C1C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] ulong* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, @params, GL.EntryPoints[190]);
			}

			// Token: 0x06003A42 RID: 14914 RVA: 0x00098A34 File Offset: 0x00096C34
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] ulong[] @params)
			{
				fixed (ulong* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, ptr, GL.EntryPoints[190]);
				}
			}

			// Token: 0x06003A43 RID: 14915 RVA: 0x00098A6C File Offset: 0x00096C6C
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, out ulong @params)
			{
				fixed (ulong* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, ptr, GL.EntryPoints[190]);
				}
			}

			// Token: 0x06003A44 RID: 14916 RVA: 0x00098A90 File Offset: 0x00096C90
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] ulong* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt64*), id, pname, @params, GL.EntryPoints[190]);
			}

			// Token: 0x06003A45 RID: 14917 RVA: 0x00098AA8 File Offset: 0x00096CA8
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, ptr, GL.EntryPoints[191]);
				}
			}

			// Token: 0x06003A46 RID: 14918 RVA: 0x00098AE0 File Offset: 0x00096CE0
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, out uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, ptr, GL.EntryPoints[191]);
				}
			}

			// Token: 0x06003A47 RID: 14919 RVA: 0x00098B04 File Offset: 0x00096D04
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetQueryObject(uint id, All pname, [Out] uint* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, @params, GL.EntryPoints[191]);
			}

			// Token: 0x06003A48 RID: 14920 RVA: 0x00098B1C File Offset: 0x00096D1C
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, ptr, GL.EntryPoints[191]);
				}
			}

			// Token: 0x06003A49 RID: 14921 RVA: 0x00098B54 File Offset: 0x00096D54
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, out uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, ptr, GL.EntryPoints[191]);
				}
			}

			// Token: 0x06003A4A RID: 14922 RVA: 0x00098B78 File Offset: 0x00096D78
			[CLSCompliant(false)]
			public unsafe static void GetQueryObject(uint id, GetQueryObjectParam pname, [Out] uint* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32*), id, pname, @params, GL.EntryPoints[191]);
			}

			// Token: 0x06003A4B RID: 14923 RVA: 0x00098B90 File Offset: 0x00096D90
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(int sampler, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[193]);
				}
			}

			// Token: 0x06003A4C RID: 14924 RVA: 0x00098BC8 File Offset: 0x00096DC8
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(int sampler, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[193]);
				}
			}

			// Token: 0x06003A4D RID: 14925 RVA: 0x00098BEC File Offset: 0x00096DEC
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(int sampler, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, @params, GL.EntryPoints[193]);
			}

			// Token: 0x06003A4E RID: 14926 RVA: 0x00098C04 File Offset: 0x00096E04
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[193]);
				}
			}

			// Token: 0x06003A4F RID: 14927 RVA: 0x00098C3C File Offset: 0x00096E3C
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[193]);
				}
			}

			// Token: 0x06003A50 RID: 14928 RVA: 0x00098C60 File Offset: 0x00096E60
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, @params, GL.EntryPoints[193]);
			}

			// Token: 0x06003A51 RID: 14929 RVA: 0x00098C78 File Offset: 0x00096E78
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, [Out] uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, ptr, GL.EntryPoints[194]);
				}
			}

			// Token: 0x06003A52 RID: 14930 RVA: 0x00098CB0 File Offset: 0x00096EB0
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, out uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, ptr, GL.EntryPoints[194]);
				}
			}

			// Token: 0x06003A53 RID: 14931 RVA: 0x00098CD4 File Offset: 0x00096ED4
			[CLSCompliant(false)]
			public unsafe static void GetSamplerParameterI(uint sampler, All pname, [Out] uint* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, @params, GL.EntryPoints[194]);
			}

			// Token: 0x06003A54 RID: 14932 RVA: 0x00098CEC File Offset: 0x00096EEC
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetTexParameterI(All target, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[202]);
				}
			}

			// Token: 0x06003A55 RID: 14933 RVA: 0x00098D24 File Offset: 0x00096F24
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetTexParameterI(All target, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[202]);
				}
			}

			// Token: 0x06003A56 RID: 14934 RVA: 0x00098D48 File Offset: 0x00096F48
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetTexParameterI(All target, All pname, [Out] int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[202]);
			}

			// Token: 0x06003A57 RID: 14935 RVA: 0x00098D60 File Offset: 0x00096F60
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[202]);
				}
			}

			// Token: 0x06003A58 RID: 14936 RVA: 0x00098D98 File Offset: 0x00096F98
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[202]);
				}
			}

			// Token: 0x06003A59 RID: 14937 RVA: 0x00098DBC File Offset: 0x00096FBC
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, [Out] int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[202]);
			}

			// Token: 0x06003A5A RID: 14938 RVA: 0x00098DD4 File Offset: 0x00096FD4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetTexParameterI(All target, All pname, [Out] uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[203]);
				}
			}

			// Token: 0x06003A5B RID: 14939 RVA: 0x00098E0C File Offset: 0x0009700C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(All target, All pname, out uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[203]);
				}
			}

			// Token: 0x06003A5C RID: 14940 RVA: 0x00098E30 File Offset: 0x00097030
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(All target, All pname, [Out] uint* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, @params, GL.EntryPoints[203]);
			}

			// Token: 0x06003A5D RID: 14941 RVA: 0x00098E48 File Offset: 0x00097048
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, [Out] uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[203]);
				}
			}

			// Token: 0x06003A5E RID: 14942 RVA: 0x00098E80 File Offset: 0x00097080
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, out uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[203]);
				}
			}

			// Token: 0x06003A5F RID: 14943 RVA: 0x00098EA4 File Offset: 0x000970A4
			[CLSCompliant(false)]
			public unsafe static void GetTexParameterI(TextureTarget target, GetTextureParameter pname, [Out] uint* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, @params, GL.EntryPoints[203]);
			}

			// Token: 0x06003A60 RID: 14944 RVA: 0x00098EBC File Offset: 0x000970BC
			public static void InsertEventMarker(int length, string marker)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(marker);
				calli(System.Void(System.Int32,System.IntPtr), length, intPtr, GL.EntryPoints[213]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003A61 RID: 14945 RVA: 0x00098EE8 File Offset: 0x000970E8
			[CLSCompliant(false)]
			public static bool IsEnabled(All target, int index)
			{
				return calli(System.Byte(System.Int32,System.UInt32), target, index, GL.EntryPoints[216]);
			}

			// Token: 0x06003A62 RID: 14946 RVA: 0x00098EFC File Offset: 0x000970FC
			[CLSCompliant(false)]
			public static bool IsEnabled(All target, uint index)
			{
				return calli(System.Byte(System.Int32,System.UInt32), target, index, GL.EntryPoints[216]);
			}

			// Token: 0x06003A63 RID: 14947 RVA: 0x00098F10 File Offset: 0x00097110
			[CLSCompliant(false)]
			public static bool IsProgramPipeline(int pipeline)
			{
				return calli(System.Byte(System.UInt32), pipeline, GL.EntryPoints[220]);
			}

			// Token: 0x06003A64 RID: 14948 RVA: 0x00098F24 File Offset: 0x00097124
			[CLSCompliant(false)]
			public static bool IsProgramPipeline(uint pipeline)
			{
				return calli(System.Byte(System.UInt32), pipeline, GL.EntryPoints[220]);
			}

			// Token: 0x06003A65 RID: 14949 RVA: 0x00098F38 File Offset: 0x00097138
			[CLSCompliant(false)]
			public static bool IsQuery(int id)
			{
				return calli(System.Byte(System.UInt32), id, GL.EntryPoints[221]);
			}

			// Token: 0x06003A66 RID: 14950 RVA: 0x00098F4C File Offset: 0x0009714C
			[CLSCompliant(false)]
			public static bool IsQuery(uint id)
			{
				return calli(System.Byte(System.UInt32), id, GL.EntryPoints[221]);
			}

			// Token: 0x06003A67 RID: 14951 RVA: 0x00098F60 File Offset: 0x00097160
			[CLSCompliant(false)]
			public static void LabelObject(All type, int @object, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), type, @object, length, intPtr, GL.EntryPoints[227]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003A68 RID: 14952 RVA: 0x00098F90 File Offset: 0x00097190
			[CLSCompliant(false)]
			public static void LabelObject(All type, uint @object, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), type, @object, length, intPtr, GL.EntryPoints[227]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003A69 RID: 14953 RVA: 0x00098FC0 File Offset: 0x000971C0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static IntPtr MapBufferRange(All target, IntPtr offset, IntPtr length, int access)
			{
				return calli(System.IntPtr(System.Int32,System.IntPtr,System.IntPtr,System.UInt32), target, offset, length, access, GL.EntryPoints[231]);
			}

			// Token: 0x06003A6A RID: 14954 RVA: 0x00098FD8 File Offset: 0x000971D8
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static IntPtr MapBufferRange(All target, IntPtr offset, IntPtr length, uint access)
			{
				return calli(System.IntPtr(System.Int32,System.IntPtr,System.IntPtr,System.UInt32), target, offset, length, access, GL.EntryPoints[231]);
			}

			// Token: 0x06003A6B RID: 14955 RVA: 0x00098FF0 File Offset: 0x000971F0
			[CLSCompliant(false)]
			public static IntPtr MapBufferRange(BufferTarget target, IntPtr offset, IntPtr length, int access)
			{
				return calli(System.IntPtr(System.Int32,System.IntPtr,System.IntPtr,System.UInt32), target, offset, length, access, GL.EntryPoints[231]);
			}

			// Token: 0x06003A6C RID: 14956 RVA: 0x00099008 File Offset: 0x00097208
			[CLSCompliant(false)]
			public static IntPtr MapBufferRange(BufferTarget target, IntPtr offset, IntPtr length, uint access)
			{
				return calli(System.IntPtr(System.Int32,System.IntPtr,System.IntPtr,System.UInt32), target, offset, length, access, GL.EntryPoints[231]);
			}

			// Token: 0x06003A6D RID: 14957 RVA: 0x00099020 File Offset: 0x00097220
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawArrays(All mode, int[] first, int[] count, int primcount)
			{
				fixed (int* ptr = ref (first != null && first.Length != 0) ? ref first[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, ptr2, ptr3, primcount, GL.EntryPoints[233]);
					}
				}
			}

			// Token: 0x06003A6E RID: 14958 RVA: 0x0009906C File Offset: 0x0009726C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawArrays(All mode, ref int first, ref int count, int primcount)
			{
				fixed (int* ptr = &first)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &count)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, ptr2, ptr3, primcount, GL.EntryPoints[233]);
					}
				}
			}

			// Token: 0x06003A6F RID: 14959 RVA: 0x00099094 File Offset: 0x00097294
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawArrays(All mode, int* first, int* count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, first, count, primcount, GL.EntryPoints[233]);
			}

			// Token: 0x06003A70 RID: 14960 RVA: 0x000990AC File Offset: 0x000972AC
			[CLSCompliant(false)]
			public unsafe static void MultiDrawArrays(PrimitiveType mode, int[] first, int[] count, int primcount)
			{
				fixed (int* ptr = ref (first != null && first.Length != 0) ? ref first[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, ptr2, ptr3, primcount, GL.EntryPoints[233]);
					}
				}
			}

			// Token: 0x06003A71 RID: 14961 RVA: 0x000990F8 File Offset: 0x000972F8
			[CLSCompliant(false)]
			public unsafe static void MultiDrawArrays(PrimitiveType mode, ref int first, ref int count, int primcount)
			{
				fixed (int* ptr = &first)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &count)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, ptr2, ptr3, primcount, GL.EntryPoints[233]);
					}
				}
			}

			// Token: 0x06003A72 RID: 14962 RVA: 0x00099120 File Offset: 0x00097320
			[CLSCompliant(false)]
			public unsafe static void MultiDrawArrays(PrimitiveType mode, int* first, int* count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32*,System.Int32*,System.Int32), mode, first, count, primcount, GL.EntryPoints[233]);
			}

			// Token: 0x06003A73 RID: 14963 RVA: 0x00099138 File Offset: 0x00097338
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements(All mode, int[] count, All type, IntPtr indices, int primcount)
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr, type, indices, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A74 RID: 14964 RVA: 0x00099170 File Offset: 0x00097370
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawElements<T3>(All mode, int[] count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A75 RID: 14965 RVA: 0x000991C0 File Offset: 0x000973C0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, int[] count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A76 RID: 14966 RVA: 0x00099214 File Offset: 0x00097414
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, int[] count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A77 RID: 14967 RVA: 0x00099268 File Offset: 0x00097468
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, int[] count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = &indices)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A78 RID: 14968 RVA: 0x000992A4 File Offset: 0x000974A4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawElements(All mode, ref int count, All type, IntPtr indices, int primcount)
			{
				fixed (int* ptr = &count)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr, type, indices, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A79 RID: 14969 RVA: 0x000992CC File Offset: 0x000974CC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, ref int count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A7A RID: 14970 RVA: 0x00099308 File Offset: 0x00097508
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawElements<T3>(All mode, ref int count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A7B RID: 14971 RVA: 0x00099348 File Offset: 0x00097548
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, ref int count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A7C RID: 14972 RVA: 0x00099388 File Offset: 0x00097588
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, ref int count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = &indices)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A7D RID: 14973 RVA: 0x000993B4 File Offset: 0x000975B4
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements(All mode, int* count, All type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[234]);
			}

			// Token: 0x06003A7E RID: 14974 RVA: 0x000993CC File Offset: 0x000975CC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, int* count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A7F RID: 14975 RVA: 0x00099404 File Offset: 0x00097604
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawElements<T3>(All mode, int* count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A80 RID: 14976 RVA: 0x00099440 File Offset: 0x00097640
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(All mode, int* count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A81 RID: 14977 RVA: 0x00099480 File Offset: 0x00097680
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void MultiDrawElements<T3>(All mode, int* count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A82 RID: 14978 RVA: 0x000994A8 File Offset: 0x000976A8
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements(PrimitiveType mode, int[] count, DrawElementsType type, IntPtr indices, int primcount)
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr, type, indices, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A83 RID: 14979 RVA: 0x000994E0 File Offset: 0x000976E0
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int[] count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A84 RID: 14980 RVA: 0x00099530 File Offset: 0x00097730
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int[] count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A85 RID: 14981 RVA: 0x00099584 File Offset: 0x00097784
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int[] count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A86 RID: 14982 RVA: 0x000995D8 File Offset: 0x000977D8
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int[] count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = ref (count != null && count.Length != 0) ? ref count[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = &indices)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A87 RID: 14983 RVA: 0x00099614 File Offset: 0x00097814
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements(PrimitiveType mode, ref int count, DrawElementsType type, IntPtr indices, int primcount)
			{
				fixed (int* ptr = &count)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr, type, indices, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A88 RID: 14984 RVA: 0x0009963C File Offset: 0x0009783C
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, ref int count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A89 RID: 14985 RVA: 0x00099678 File Offset: 0x00097878
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, ref int count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A8A RID: 14986 RVA: 0x000996B8 File Offset: 0x000978B8
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, ref int count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A8B RID: 14987 RVA: 0x000996F8 File Offset: 0x000978F8
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, ref int count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (int* ptr = &count)
				{
					int* ptr2 = ptr;
					fixed (T3* ptr3 = &indices)
					{
						calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, ptr2, type, ptr3, primcount, GL.EntryPoints[234]);
					}
				}
			}

			// Token: 0x06003A8C RID: 14988 RVA: 0x00099724 File Offset: 0x00097924
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements(PrimitiveType mode, int* count, DrawElementsType type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[234]);
			}

			// Token: 0x06003A8D RID: 14989 RVA: 0x0009973C File Offset: 0x0009793C
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int* count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A8E RID: 14990 RVA: 0x00099774 File Offset: 0x00097974
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int* count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A8F RID: 14991 RVA: 0x000997B0 File Offset: 0x000979B0
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int* count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A90 RID: 14992 RVA: 0x000997F0 File Offset: 0x000979F0
			[CLSCompliant(false)]
			public unsafe static void MultiDrawElements<T3>(PrimitiveType mode, int* count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32*,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[234]);
				}
			}

			// Token: 0x06003A91 RID: 14993 RVA: 0x00099818 File Offset: 0x00097A18
			public static void PatchParameter(All pname, int value)
			{
				calli(System.Void(System.Int32,System.Int32), pname, value, GL.EntryPoints[239]);
			}

			// Token: 0x06003A92 RID: 14994 RVA: 0x0009982C File Offset: 0x00097A2C
			public static void PopGroupMarker()
			{
				calli(System.Void(), GL.EntryPoints[244]);
			}

			// Token: 0x06003A93 RID: 14995 RVA: 0x00099840 File Offset: 0x00097A40
			public static void PrimitiveBoundingBox(float minX, float minY, float minZ, float minW, float maxX, float maxY, float maxZ, float maxW)
			{
				calli(System.Void(System.Single,System.Single,System.Single,System.Single,System.Single,System.Single,System.Single,System.Single), minX, minY, minZ, minW, maxX, maxY, maxZ, maxW, GL.EntryPoints[245]);
			}

			// Token: 0x06003A94 RID: 14996 RVA: 0x0009986C File Offset: 0x00097A6C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void ProgramParameter(int program, All pname, int value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, pname, value, GL.EntryPoints[247]);
			}

			// Token: 0x06003A95 RID: 14997 RVA: 0x00099884 File Offset: 0x00097A84
			[CLSCompliant(false)]
			public static void ProgramParameter(int program, ProgramParameterName pname, int value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, pname, value, GL.EntryPoints[247]);
			}

			// Token: 0x06003A96 RID: 14998 RVA: 0x0009989C File Offset: 0x00097A9C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static void ProgramParameter(uint program, All pname, int value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, pname, value, GL.EntryPoints[247]);
			}

			// Token: 0x06003A97 RID: 14999 RVA: 0x000998B4 File Offset: 0x00097AB4
			[CLSCompliant(false)]
			public static void ProgramParameter(uint program, ProgramParameterName pname, int value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, pname, value, GL.EntryPoints[247]);
			}

			// Token: 0x06003A98 RID: 15000 RVA: 0x000998CC File Offset: 0x00097ACC
			[CLSCompliant(false)]
			public static void ProgramUniform1(int program, int location, float v0)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single), program, location, v0, GL.EntryPoints[248]);
			}

			// Token: 0x06003A99 RID: 15001 RVA: 0x000998E4 File Offset: 0x00097AE4
			[CLSCompliant(false)]
			public static void ProgramUniform1(uint program, int location, float v0)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single), program, location, v0, GL.EntryPoints[248]);
			}

			// Token: 0x06003A9A RID: 15002 RVA: 0x000998FC File Offset: 0x00097AFC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[249]);
				}
			}

			// Token: 0x06003A9B RID: 15003 RVA: 0x00099934 File Offset: 0x00097B34
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[249]);
				}
			}

			// Token: 0x06003A9C RID: 15004 RVA: 0x00099958 File Offset: 0x00097B58
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[249]);
			}

			// Token: 0x06003A9D RID: 15005 RVA: 0x00099970 File Offset: 0x00097B70
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[249]);
				}
			}

			// Token: 0x06003A9E RID: 15006 RVA: 0x000999A8 File Offset: 0x00097BA8
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[249]);
				}
			}

			// Token: 0x06003A9F RID: 15007 RVA: 0x000999CC File Offset: 0x00097BCC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[249]);
			}

			// Token: 0x06003AA0 RID: 15008 RVA: 0x000999E4 File Offset: 0x00097BE4
			[CLSCompliant(false)]
			public static void ProgramUniform1(int program, int location, int v0)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, location, v0, GL.EntryPoints[250]);
			}

			// Token: 0x06003AA1 RID: 15009 RVA: 0x000999FC File Offset: 0x00097BFC
			[CLSCompliant(false)]
			public static void ProgramUniform1(uint program, int location, int v0)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32), program, location, v0, GL.EntryPoints[250]);
			}

			// Token: 0x06003AA2 RID: 15010 RVA: 0x00099A14 File Offset: 0x00097C14
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[251]);
				}
			}

			// Token: 0x06003AA3 RID: 15011 RVA: 0x00099A4C File Offset: 0x00097C4C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[251]);
				}
			}

			// Token: 0x06003AA4 RID: 15012 RVA: 0x00099A70 File Offset: 0x00097C70
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(int program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[251]);
			}

			// Token: 0x06003AA5 RID: 15013 RVA: 0x00099A88 File Offset: 0x00097C88
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[251]);
				}
			}

			// Token: 0x06003AA6 RID: 15014 RVA: 0x00099AC0 File Offset: 0x00097CC0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[251]);
				}
			}

			// Token: 0x06003AA7 RID: 15015 RVA: 0x00099AE4 File Offset: 0x00097CE4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[251]);
			}

			// Token: 0x06003AA8 RID: 15016 RVA: 0x00099AFC File Offset: 0x00097CFC
			[CLSCompliant(false)]
			public static void ProgramUniform1(uint program, int location, uint v0)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32), program, location, v0, GL.EntryPoints[252]);
			}

			// Token: 0x06003AA9 RID: 15017 RVA: 0x00099B14 File Offset: 0x00097D14
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, uint[] value)
			{
				fixed (uint* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[253]);
				}
			}

			// Token: 0x06003AAA RID: 15018 RVA: 0x00099B4C File Offset: 0x00097D4C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, ref uint value)
			{
				fixed (uint* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[253]);
				}
			}

			// Token: 0x06003AAB RID: 15019 RVA: 0x00099B70 File Offset: 0x00097D70
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform1(uint program, int location, int count, uint* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, value, GL.EntryPoints[253]);
			}

			// Token: 0x06003AAC RID: 15020 RVA: 0x00099B88 File Offset: 0x00097D88
			[CLSCompliant(false)]
			public static void ProgramUniform2(int program, int location, float v0, float v1)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single), program, location, v0, v1, GL.EntryPoints[254]);
			}

			// Token: 0x06003AAD RID: 15021 RVA: 0x00099BA0 File Offset: 0x00097DA0
			[CLSCompliant(false)]
			public static void ProgramUniform2(uint program, int location, float v0, float v1)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single), program, location, v0, v1, GL.EntryPoints[254]);
			}

			// Token: 0x06003AAE RID: 15022 RVA: 0x00099BB8 File Offset: 0x00097DB8
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(int program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[255]);
				}
			}

			// Token: 0x06003AAF RID: 15023 RVA: 0x00099BF0 File Offset: 0x00097DF0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(int program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[255]);
				}
			}

			// Token: 0x06003AB0 RID: 15024 RVA: 0x00099C14 File Offset: 0x00097E14
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(int program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[255]);
			}

			// Token: 0x06003AB1 RID: 15025 RVA: 0x00099C2C File Offset: 0x00097E2C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[255]);
				}
			}

			// Token: 0x06003AB2 RID: 15026 RVA: 0x00099C64 File Offset: 0x00097E64
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[255]);
				}
			}

			// Token: 0x06003AB3 RID: 15027 RVA: 0x00099C88 File Offset: 0x00097E88
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[255]);
			}

			// Token: 0x06003AB4 RID: 15028 RVA: 0x00099CA0 File Offset: 0x00097EA0
			[CLSCompliant(false)]
			public static void ProgramUniform2(int program, int location, int v0, int v1)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, GL.EntryPoints[256]);
			}

			// Token: 0x06003AB5 RID: 15029 RVA: 0x00099CB8 File Offset: 0x00097EB8
			[CLSCompliant(false)]
			public static void ProgramUniform2(uint program, int location, int v0, int v1)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, GL.EntryPoints[256]);
			}

			// Token: 0x06003AB6 RID: 15030 RVA: 0x00099CD0 File Offset: 0x00097ED0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(int program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[257]);
				}
			}

			// Token: 0x06003AB7 RID: 15031 RVA: 0x00099D08 File Offset: 0x00097F08
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(int program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[257]);
			}

			// Token: 0x06003AB8 RID: 15032 RVA: 0x00099D20 File Offset: 0x00097F20
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[257]);
				}
			}

			// Token: 0x06003AB9 RID: 15033 RVA: 0x00099D58 File Offset: 0x00097F58
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[257]);
			}

			// Token: 0x06003ABA RID: 15034 RVA: 0x00099D70 File Offset: 0x00097F70
			[CLSCompliant(false)]
			public static void ProgramUniform2(uint program, int location, uint v0, uint v1)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32,System.UInt32), program, location, v0, v1, GL.EntryPoints[258]);
			}

			// Token: 0x06003ABB RID: 15035 RVA: 0x00099D88 File Offset: 0x00097F88
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, uint[] value)
			{
				fixed (uint* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[259]);
				}
			}

			// Token: 0x06003ABC RID: 15036 RVA: 0x00099DC0 File Offset: 0x00097FC0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, ref uint value)
			{
				fixed (uint* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[259]);
				}
			}

			// Token: 0x06003ABD RID: 15037 RVA: 0x00099DE4 File Offset: 0x00097FE4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform2(uint program, int location, int count, uint* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, value, GL.EntryPoints[259]);
			}

			// Token: 0x06003ABE RID: 15038 RVA: 0x00099DFC File Offset: 0x00097FFC
			[CLSCompliant(false)]
			public static void ProgramUniform3(int program, int location, float v0, float v1, float v2)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single,System.Single), program, location, v0, v1, v2, GL.EntryPoints[260]);
			}

			// Token: 0x06003ABF RID: 15039 RVA: 0x00099E14 File Offset: 0x00098014
			[CLSCompliant(false)]
			public static void ProgramUniform3(uint program, int location, float v0, float v1, float v2)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single,System.Single), program, location, v0, v1, v2, GL.EntryPoints[260]);
			}

			// Token: 0x06003AC0 RID: 15040 RVA: 0x00099E2C File Offset: 0x0009802C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[261]);
				}
			}

			// Token: 0x06003AC1 RID: 15041 RVA: 0x00099E64 File Offset: 0x00098064
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[261]);
				}
			}

			// Token: 0x06003AC2 RID: 15042 RVA: 0x00099E88 File Offset: 0x00098088
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[261]);
			}

			// Token: 0x06003AC3 RID: 15043 RVA: 0x00099EA0 File Offset: 0x000980A0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[261]);
				}
			}

			// Token: 0x06003AC4 RID: 15044 RVA: 0x00099ED8 File Offset: 0x000980D8
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[261]);
				}
			}

			// Token: 0x06003AC5 RID: 15045 RVA: 0x00099EFC File Offset: 0x000980FC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[261]);
			}

			// Token: 0x06003AC6 RID: 15046 RVA: 0x00099F14 File Offset: 0x00098114
			[CLSCompliant(false)]
			public static void ProgramUniform3(int program, int location, int v0, int v1, int v2)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, v2, GL.EntryPoints[262]);
			}

			// Token: 0x06003AC7 RID: 15047 RVA: 0x00099F2C File Offset: 0x0009812C
			[CLSCompliant(false)]
			public static void ProgramUniform3(uint program, int location, int v0, int v1, int v2)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, v2, GL.EntryPoints[262]);
			}

			// Token: 0x06003AC8 RID: 15048 RVA: 0x00099F44 File Offset: 0x00098144
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[263]);
				}
			}

			// Token: 0x06003AC9 RID: 15049 RVA: 0x00099F7C File Offset: 0x0009817C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[263]);
				}
			}

			// Token: 0x06003ACA RID: 15050 RVA: 0x00099FA0 File Offset: 0x000981A0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(int program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[263]);
			}

			// Token: 0x06003ACB RID: 15051 RVA: 0x00099FB8 File Offset: 0x000981B8
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[263]);
				}
			}

			// Token: 0x06003ACC RID: 15052 RVA: 0x00099FF0 File Offset: 0x000981F0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[263]);
				}
			}

			// Token: 0x06003ACD RID: 15053 RVA: 0x0009A014 File Offset: 0x00098214
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[263]);
			}

			// Token: 0x06003ACE RID: 15054 RVA: 0x0009A02C File Offset: 0x0009822C
			[CLSCompliant(false)]
			public static void ProgramUniform3(uint program, int location, uint v0, uint v1, uint v2)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32,System.UInt32,System.UInt32), program, location, v0, v1, v2, GL.EntryPoints[264]);
			}

			// Token: 0x06003ACF RID: 15055 RVA: 0x0009A044 File Offset: 0x00098244
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, uint[] value)
			{
				fixed (uint* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[265]);
				}
			}

			// Token: 0x06003AD0 RID: 15056 RVA: 0x0009A07C File Offset: 0x0009827C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, ref uint value)
			{
				fixed (uint* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[265]);
				}
			}

			// Token: 0x06003AD1 RID: 15057 RVA: 0x0009A0A0 File Offset: 0x000982A0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform3(uint program, int location, int count, uint* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, value, GL.EntryPoints[265]);
			}

			// Token: 0x06003AD2 RID: 15058 RVA: 0x0009A0B8 File Offset: 0x000982B8
			[CLSCompliant(false)]
			public static void ProgramUniform4(int program, int location, float v0, float v1, float v2, float v3)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single,System.Single,System.Single), program, location, v0, v1, v2, v3, GL.EntryPoints[266]);
			}

			// Token: 0x06003AD3 RID: 15059 RVA: 0x0009A0D4 File Offset: 0x000982D4
			[CLSCompliant(false)]
			public static void ProgramUniform4(uint program, int location, float v0, float v1, float v2, float v3)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Single,System.Single,System.Single,System.Single), program, location, v0, v1, v2, v3, GL.EntryPoints[266]);
			}

			// Token: 0x06003AD4 RID: 15060 RVA: 0x0009A0F0 File Offset: 0x000982F0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[267]);
				}
			}

			// Token: 0x06003AD5 RID: 15061 RVA: 0x0009A128 File Offset: 0x00098328
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[267]);
				}
			}

			// Token: 0x06003AD6 RID: 15062 RVA: 0x0009A14C File Offset: 0x0009834C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[267]);
			}

			// Token: 0x06003AD7 RID: 15063 RVA: 0x0009A164 File Offset: 0x00098364
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[267]);
				}
			}

			// Token: 0x06003AD8 RID: 15064 RVA: 0x0009A19C File Offset: 0x0009839C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, ptr, GL.EntryPoints[267]);
				}
			}

			// Token: 0x06003AD9 RID: 15065 RVA: 0x0009A1C0 File Offset: 0x000983C0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Single*), program, location, count, value, GL.EntryPoints[267]);
			}

			// Token: 0x06003ADA RID: 15066 RVA: 0x0009A1D8 File Offset: 0x000983D8
			[CLSCompliant(false)]
			public static void ProgramUniform4(int program, int location, int v0, int v1, int v2, int v3)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, v2, v3, GL.EntryPoints[268]);
			}

			// Token: 0x06003ADB RID: 15067 RVA: 0x0009A1F4 File Offset: 0x000983F4
			[CLSCompliant(false)]
			public static void ProgramUniform4(uint program, int location, int v0, int v1, int v2, int v3)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), program, location, v0, v1, v2, v3, GL.EntryPoints[268]);
			}

			// Token: 0x06003ADC RID: 15068 RVA: 0x0009A210 File Offset: 0x00098410
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[269]);
				}
			}

			// Token: 0x06003ADD RID: 15069 RVA: 0x0009A248 File Offset: 0x00098448
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[269]);
				}
			}

			// Token: 0x06003ADE RID: 15070 RVA: 0x0009A26C File Offset: 0x0009846C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(int program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[269]);
			}

			// Token: 0x06003ADF RID: 15071 RVA: 0x0009A284 File Offset: 0x00098484
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, int[] value)
			{
				fixed (int* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[269]);
				}
			}

			// Token: 0x06003AE0 RID: 15072 RVA: 0x0009A2BC File Offset: 0x000984BC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, ref int value)
			{
				fixed (int* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, ptr, GL.EntryPoints[269]);
				}
			}

			// Token: 0x06003AE1 RID: 15073 RVA: 0x0009A2E0 File Offset: 0x000984E0
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, int* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32*), program, location, count, value, GL.EntryPoints[269]);
			}

			// Token: 0x06003AE2 RID: 15074 RVA: 0x0009A2F8 File Offset: 0x000984F8
			[CLSCompliant(false)]
			public static void ProgramUniform4(uint program, int location, uint v0, uint v1, uint v2, uint v3)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32,System.UInt32,System.UInt32,System.UInt32), program, location, v0, v1, v2, v3, GL.EntryPoints[270]);
			}

			// Token: 0x06003AE3 RID: 15075 RVA: 0x0009A314 File Offset: 0x00098514
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, uint[] value)
			{
				fixed (uint* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[271]);
				}
			}

			// Token: 0x06003AE4 RID: 15076 RVA: 0x0009A34C File Offset: 0x0009854C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, ref uint value)
			{
				fixed (uint* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, ptr, GL.EntryPoints[271]);
				}
			}

			// Token: 0x06003AE5 RID: 15077 RVA: 0x0009A370 File Offset: 0x00098570
			[CLSCompliant(false)]
			public unsafe static void ProgramUniform4(uint program, int location, int count, uint* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.UInt32*), program, location, count, value, GL.EntryPoints[271]);
			}

			// Token: 0x06003AE6 RID: 15078 RVA: 0x0009A388 File Offset: 0x00098588
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[272]);
				}
			}

			// Token: 0x06003AE7 RID: 15079 RVA: 0x0009A3C4 File Offset: 0x000985C4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[272]);
				}
			}

			// Token: 0x06003AE8 RID: 15080 RVA: 0x0009A3EC File Offset: 0x000985EC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[272]);
			}

			// Token: 0x06003AE9 RID: 15081 RVA: 0x0009A404 File Offset: 0x00098604
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[272]);
				}
			}

			// Token: 0x06003AEA RID: 15082 RVA: 0x0009A440 File Offset: 0x00098640
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[272]);
				}
			}

			// Token: 0x06003AEB RID: 15083 RVA: 0x0009A468 File Offset: 0x00098668
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[272]);
			}

			// Token: 0x06003AEC RID: 15084 RVA: 0x0009A480 File Offset: 0x00098680
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[273]);
				}
			}

			// Token: 0x06003AED RID: 15085 RVA: 0x0009A4BC File Offset: 0x000986BC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[273]);
				}
			}

			// Token: 0x06003AEE RID: 15086 RVA: 0x0009A4E4 File Offset: 0x000986E4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[273]);
			}

			// Token: 0x06003AEF RID: 15087 RVA: 0x0009A4FC File Offset: 0x000986FC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[273]);
				}
			}

			// Token: 0x06003AF0 RID: 15088 RVA: 0x0009A538 File Offset: 0x00098738
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[273]);
				}
			}

			// Token: 0x06003AF1 RID: 15089 RVA: 0x0009A560 File Offset: 0x00098760
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x3(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[273]);
			}

			// Token: 0x06003AF2 RID: 15090 RVA: 0x0009A578 File Offset: 0x00098778
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[274]);
				}
			}

			// Token: 0x06003AF3 RID: 15091 RVA: 0x0009A5B4 File Offset: 0x000987B4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[274]);
				}
			}

			// Token: 0x06003AF4 RID: 15092 RVA: 0x0009A5DC File Offset: 0x000987DC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[274]);
			}

			// Token: 0x06003AF5 RID: 15093 RVA: 0x0009A5F4 File Offset: 0x000987F4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[274]);
				}
			}

			// Token: 0x06003AF6 RID: 15094 RVA: 0x0009A630 File Offset: 0x00098830
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[274]);
				}
			}

			// Token: 0x06003AF7 RID: 15095 RVA: 0x0009A658 File Offset: 0x00098858
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix2x4(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[274]);
			}

			// Token: 0x06003AF8 RID: 15096 RVA: 0x0009A670 File Offset: 0x00098870
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[275]);
				}
			}

			// Token: 0x06003AF9 RID: 15097 RVA: 0x0009A6AC File Offset: 0x000988AC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[275]);
				}
			}

			// Token: 0x06003AFA RID: 15098 RVA: 0x0009A6D4 File Offset: 0x000988D4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[275]);
			}

			// Token: 0x06003AFB RID: 15099 RVA: 0x0009A6EC File Offset: 0x000988EC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[275]);
				}
			}

			// Token: 0x06003AFC RID: 15100 RVA: 0x0009A728 File Offset: 0x00098928
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[275]);
				}
			}

			// Token: 0x06003AFD RID: 15101 RVA: 0x0009A750 File Offset: 0x00098950
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[275]);
			}

			// Token: 0x06003AFE RID: 15102 RVA: 0x0009A768 File Offset: 0x00098968
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[276]);
				}
			}

			// Token: 0x06003AFF RID: 15103 RVA: 0x0009A7A4 File Offset: 0x000989A4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[276]);
				}
			}

			// Token: 0x06003B00 RID: 15104 RVA: 0x0009A7CC File Offset: 0x000989CC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[276]);
			}

			// Token: 0x06003B01 RID: 15105 RVA: 0x0009A7E4 File Offset: 0x000989E4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[276]);
				}
			}

			// Token: 0x06003B02 RID: 15106 RVA: 0x0009A820 File Offset: 0x00098A20
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[276]);
				}
			}

			// Token: 0x06003B03 RID: 15107 RVA: 0x0009A848 File Offset: 0x00098A48
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x2(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[276]);
			}

			// Token: 0x06003B04 RID: 15108 RVA: 0x0009A860 File Offset: 0x00098A60
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[277]);
				}
			}

			// Token: 0x06003B05 RID: 15109 RVA: 0x0009A89C File Offset: 0x00098A9C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[277]);
				}
			}

			// Token: 0x06003B06 RID: 15110 RVA: 0x0009A8C4 File Offset: 0x00098AC4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[277]);
			}

			// Token: 0x06003B07 RID: 15111 RVA: 0x0009A8DC File Offset: 0x00098ADC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[277]);
				}
			}

			// Token: 0x06003B08 RID: 15112 RVA: 0x0009A918 File Offset: 0x00098B18
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[277]);
				}
			}

			// Token: 0x06003B09 RID: 15113 RVA: 0x0009A940 File Offset: 0x00098B40
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix3x4(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[277]);
			}

			// Token: 0x06003B0A RID: 15114 RVA: 0x0009A958 File Offset: 0x00098B58
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[278]);
				}
			}

			// Token: 0x06003B0B RID: 15115 RVA: 0x0009A994 File Offset: 0x00098B94
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[278]);
				}
			}

			// Token: 0x06003B0C RID: 15116 RVA: 0x0009A9BC File Offset: 0x00098BBC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[278]);
			}

			// Token: 0x06003B0D RID: 15117 RVA: 0x0009A9D4 File Offset: 0x00098BD4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[278]);
				}
			}

			// Token: 0x06003B0E RID: 15118 RVA: 0x0009AA10 File Offset: 0x00098C10
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[278]);
				}
			}

			// Token: 0x06003B0F RID: 15119 RVA: 0x0009AA38 File Offset: 0x00098C38
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[278]);
			}

			// Token: 0x06003B10 RID: 15120 RVA: 0x0009AA50 File Offset: 0x00098C50
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[279]);
				}
			}

			// Token: 0x06003B11 RID: 15121 RVA: 0x0009AA8C File Offset: 0x00098C8C
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[279]);
				}
			}

			// Token: 0x06003B12 RID: 15122 RVA: 0x0009AAB4 File Offset: 0x00098CB4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[279]);
			}

			// Token: 0x06003B13 RID: 15123 RVA: 0x0009AACC File Offset: 0x00098CCC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[279]);
				}
			}

			// Token: 0x06003B14 RID: 15124 RVA: 0x0009AB08 File Offset: 0x00098D08
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[279]);
				}
			}

			// Token: 0x06003B15 RID: 15125 RVA: 0x0009AB30 File Offset: 0x00098D30
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x2(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[279]);
			}

			// Token: 0x06003B16 RID: 15126 RVA: 0x0009AB48 File Offset: 0x00098D48
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(int program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[280]);
				}
			}

			// Token: 0x06003B17 RID: 15127 RVA: 0x0009AB84 File Offset: 0x00098D84
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(int program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[280]);
				}
			}

			// Token: 0x06003B18 RID: 15128 RVA: 0x0009ABAC File Offset: 0x00098DAC
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(int program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[280]);
			}

			// Token: 0x06003B19 RID: 15129 RVA: 0x0009ABC4 File Offset: 0x00098DC4
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(uint program, int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[280]);
				}
			}

			// Token: 0x06003B1A RID: 15130 RVA: 0x0009AC00 File Offset: 0x00098E00
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(uint program, int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, ptr, GL.EntryPoints[280]);
				}
			}

			// Token: 0x06003B1B RID: 15131 RVA: 0x0009AC28 File Offset: 0x00098E28
			[CLSCompliant(false)]
			public unsafe static void ProgramUniformMatrix4x3(uint program, int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Boolean,System.Single*), program, location, count, transpose, value, GL.EntryPoints[280]);
			}

			// Token: 0x06003B1C RID: 15132 RVA: 0x0009AC40 File Offset: 0x00098E40
			public static void PushGroupMarker(int length, string marker)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(marker);
				calli(System.Void(System.Int32,System.IntPtr), length, intPtr, GL.EntryPoints[283]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003B1D RID: 15133 RVA: 0x0009AC6C File Offset: 0x00098E6C
			[CLSCompliant(false)]
			public static void QueryCounter(int id, All target)
			{
				calli(System.Void(System.UInt32,System.Int32), id, target, GL.EntryPoints[284]);
			}

			// Token: 0x06003B1E RID: 15134 RVA: 0x0009AC80 File Offset: 0x00098E80
			[CLSCompliant(false)]
			public static void QueryCounter(uint id, All target)
			{
				calli(System.Void(System.UInt32,System.Int32), id, target, GL.EntryPoints[284]);
			}

			// Token: 0x06003B1F RID: 15135 RVA: 0x0009AC94 File Offset: 0x00098E94
			public static void ReadBufferIndexed(All src, int index)
			{
				calli(System.Void(System.Int32,System.Int32), src, index, GL.EntryPoints[285]);
			}

			// Token: 0x06003B20 RID: 15136 RVA: 0x0009ACA8 File Offset: 0x00098EA8
			public static void ReadnPixels(int x, int y, int width, int height, All format, All type, int bufSize, [Out] IntPtr data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, bufSize, data, GL.EntryPoints[287]);
			}

			// Token: 0x06003B21 RID: 15137 RVA: 0x0009ACD4 File Offset: 0x00098ED4
			[CLSCompliant(false)]
			public unsafe static void ReadnPixels<T7>(int x, int y, int width, int height, All format, All type, int bufSize, [In] [Out] T7[] data) where T7 : struct
			{
				fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, bufSize, ptr, GL.EntryPoints[287]);
				}
			}

			// Token: 0x06003B22 RID: 15138 RVA: 0x0009AD14 File Offset: 0x00098F14
			[CLSCompliant(false)]
			public unsafe static void ReadnPixels<T7>(int x, int y, int width, int height, All format, All type, int bufSize, [In] [Out] T7[,] data) where T7 : struct
			{
				fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, bufSize, ptr, GL.EntryPoints[287]);
				}
			}

			// Token: 0x06003B23 RID: 15139 RVA: 0x0009AD58 File Offset: 0x00098F58
			[CLSCompliant(false)]
			public unsafe static void ReadnPixels<T7>(int x, int y, int width, int height, All format, All type, int bufSize, [In] [Out] T7[,,] data) where T7 : struct
			{
				fixed (T7* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, bufSize, ptr, GL.EntryPoints[287]);
				}
			}

			// Token: 0x06003B24 RID: 15140 RVA: 0x0009ADA0 File Offset: 0x00098FA0
			public unsafe static void ReadnPixels<T7>(int x, int y, int width, int height, All format, All type, int bufSize, [In] [Out] ref T7 data) where T7 : struct
			{
				fixed (T7* ptr = &data)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), x, y, width, height, format, type, bufSize, ptr, GL.EntryPoints[287]);
				}
			}

			// Token: 0x06003B25 RID: 15141 RVA: 0x0009ADCC File Offset: 0x00098FCC
			[Obsolete("Use strongly-typed overload instead")]
			public static void RenderbufferStorageMultisample(All target, int samples, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[293]);
			}

			// Token: 0x06003B26 RID: 15142 RVA: 0x0009ADE4 File Offset: 0x00098FE4
			public static void RenderbufferStorageMultisample(RenderbufferTarget target, int samples, RenderbufferInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[293]);
			}

			// Token: 0x06003B27 RID: 15143 RVA: 0x0009ADFC File Offset: 0x00098FFC
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(int sampler, All pname, int[] param)
			{
				fixed (int* ptr = ref (param != null && param.Length != 0) ? ref param[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[298]);
				}
			}

			// Token: 0x06003B28 RID: 15144 RVA: 0x0009AE34 File Offset: 0x00099034
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(int sampler, All pname, ref int param)
			{
				fixed (int* ptr = &param)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[298]);
				}
			}

			// Token: 0x06003B29 RID: 15145 RVA: 0x0009AE58 File Offset: 0x00099058
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(int sampler, All pname, int* param)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, param, GL.EntryPoints[298]);
			}

			// Token: 0x06003B2A RID: 15146 RVA: 0x0009AE70 File Offset: 0x00099070
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, int[] param)
			{
				fixed (int* ptr = ref (param != null && param.Length != 0) ? ref param[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[298]);
				}
			}

			// Token: 0x06003B2B RID: 15147 RVA: 0x0009AEA8 File Offset: 0x000990A8
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, ref int param)
			{
				fixed (int* ptr = &param)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, ptr, GL.EntryPoints[298]);
				}
			}

			// Token: 0x06003B2C RID: 15148 RVA: 0x0009AECC File Offset: 0x000990CC
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, int* param)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), sampler, pname, param, GL.EntryPoints[298]);
			}

			// Token: 0x06003B2D RID: 15149 RVA: 0x0009AEE4 File Offset: 0x000990E4
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, uint[] param)
			{
				fixed (uint* ptr = ref (param != null && param.Length != 0) ? ref param[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, ptr, GL.EntryPoints[299]);
				}
			}

			// Token: 0x06003B2E RID: 15150 RVA: 0x0009AF1C File Offset: 0x0009911C
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, ref uint param)
			{
				fixed (uint* ptr = &param)
				{
					calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, ptr, GL.EntryPoints[299]);
				}
			}

			// Token: 0x06003B2F RID: 15151 RVA: 0x0009AF40 File Offset: 0x00099140
			[CLSCompliant(false)]
			public unsafe static void SamplerParameterI(uint sampler, All pname, uint* param)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32*), sampler, pname, param, GL.EntryPoints[299]);
			}

			// Token: 0x06003B30 RID: 15152 RVA: 0x0009AF58 File Offset: 0x00099158
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexBuffer(All target, All internalformat, int buffer)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32), target, internalformat, buffer, GL.EntryPoints[313]);
			}

			// Token: 0x06003B31 RID: 15153 RVA: 0x0009AF70 File Offset: 0x00099170
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void TexBuffer(All target, All internalformat, uint buffer)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32), target, internalformat, buffer, GL.EntryPoints[313]);
			}

			// Token: 0x06003B32 RID: 15154 RVA: 0x0009AF88 File Offset: 0x00099188
			[CLSCompliant(false)]
			public static void TexBuffer(TextureTarget target, All internalformat, int buffer)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32), target, internalformat, buffer, GL.EntryPoints[313]);
			}

			// Token: 0x06003B33 RID: 15155 RVA: 0x0009AFA0 File Offset: 0x000991A0
			[CLSCompliant(false)]
			public static void TexBuffer(TextureTarget target, All internalformat, uint buffer)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32), target, internalformat, buffer, GL.EntryPoints[313]);
			}

			// Token: 0x06003B34 RID: 15156 RVA: 0x0009AFB8 File Offset: 0x000991B8
			[CLSCompliant(false)]
			public static void TexBufferRange(All target, All internalformat, int buffer, IntPtr offset, IntPtr size)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.IntPtr,System.IntPtr), target, internalformat, buffer, offset, size, GL.EntryPoints[314]);
			}

			// Token: 0x06003B35 RID: 15157 RVA: 0x0009AFD0 File Offset: 0x000991D0
			[CLSCompliant(false)]
			public static void TexBufferRange(All target, All internalformat, uint buffer, IntPtr offset, IntPtr size)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.IntPtr,System.IntPtr), target, internalformat, buffer, offset, size, GL.EntryPoints[314]);
			}

			// Token: 0x06003B36 RID: 15158 RVA: 0x0009AFE8 File Offset: 0x000991E8
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(All target, All pname, int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[320]);
				}
			}

			// Token: 0x06003B37 RID: 15159 RVA: 0x0009B020 File Offset: 0x00099220
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(All target, All pname, ref int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[320]);
				}
			}

			// Token: 0x06003B38 RID: 15160 RVA: 0x0009B044 File Offset: 0x00099244
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexParameterI(All target, All pname, int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[320]);
			}

			// Token: 0x06003B39 RID: 15161 RVA: 0x0009B05C File Offset: 0x0009925C
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[320]);
				}
			}

			// Token: 0x06003B3A RID: 15162 RVA: 0x0009B094 File Offset: 0x00099294
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, ref int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, ptr, GL.EntryPoints[320]);
				}
			}

			// Token: 0x06003B3B RID: 15163 RVA: 0x0009B0B8 File Offset: 0x000992B8
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, int* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32*), target, pname, @params, GL.EntryPoints[320]);
			}

			// Token: 0x06003B3C RID: 15164 RVA: 0x0009B0D0 File Offset: 0x000992D0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(All target, All pname, uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[321]);
				}
			}

			// Token: 0x06003B3D RID: 15165 RVA: 0x0009B108 File Offset: 0x00099308
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(All target, All pname, ref uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[321]);
				}
			}

			// Token: 0x06003B3E RID: 15166 RVA: 0x0009B12C File Offset: 0x0009932C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexParameterI(All target, All pname, uint* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, @params, GL.EntryPoints[321]);
			}

			// Token: 0x06003B3F RID: 15167 RVA: 0x0009B144 File Offset: 0x00099344
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, uint[] @params)
			{
				fixed (uint* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[321]);
				}
			}

			// Token: 0x06003B40 RID: 15168 RVA: 0x0009B17C File Offset: 0x0009937C
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, ref uint @params)
			{
				fixed (uint* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, ptr, GL.EntryPoints[321]);
				}
			}

			// Token: 0x06003B41 RID: 15169 RVA: 0x0009B1A0 File Offset: 0x000993A0
			[CLSCompliant(false)]
			public unsafe static void TexParameterI(TextureTarget target, TextureParameterName pname, uint* @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.UInt32*), target, pname, @params, GL.EntryPoints[321]);
			}

			// Token: 0x06003B42 RID: 15170 RVA: 0x0009B1B8 File Offset: 0x000993B8
			public static void TexStorage1D(All target, int levels, All internalformat, int width)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), target, levels, internalformat, width, GL.EntryPoints[323]);
			}

			// Token: 0x06003B43 RID: 15171 RVA: 0x0009B1D0 File Offset: 0x000993D0
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexStorage2D(All target, int levels, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, levels, internalformat, width, height, GL.EntryPoints[324]);
			}

			// Token: 0x06003B44 RID: 15172 RVA: 0x0009B1E8 File Offset: 0x000993E8
			public static void TexStorage2D(TextureTarget2d target, int levels, SizedInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, levels, internalformat, width, height, GL.EntryPoints[324]);
			}

			// Token: 0x06003B45 RID: 15173 RVA: 0x0009B200 File Offset: 0x00099400
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexStorage3D(All target, int levels, All internalformat, int width, int height, int depth)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, levels, internalformat, width, height, depth, GL.EntryPoints[325]);
			}

			// Token: 0x06003B46 RID: 15174 RVA: 0x0009B21C File Offset: 0x0009941C
			public static void TexStorage3D(TextureTarget3d target, int levels, SizedInternalFormat internalformat, int width, int height, int depth)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, levels, internalformat, width, height, depth, GL.EntryPoints[325]);
			}

			// Token: 0x06003B47 RID: 15175 RVA: 0x0009B238 File Offset: 0x00099438
			[CLSCompliant(false)]
			public static void TextureStorage1D(int texture, All target, int levels, All internalformat, int width)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, GL.EntryPoints[329]);
			}

			// Token: 0x06003B48 RID: 15176 RVA: 0x0009B250 File Offset: 0x00099450
			[CLSCompliant(false)]
			public static void TextureStorage1D(uint texture, All target, int levels, All internalformat, int width)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, GL.EntryPoints[329]);
			}

			// Token: 0x06003B49 RID: 15177 RVA: 0x0009B268 File Offset: 0x00099468
			[CLSCompliant(false)]
			public static void TextureStorage2D(int texture, All target, int levels, All internalformat, int width, int height)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, height, GL.EntryPoints[330]);
			}

			// Token: 0x06003B4A RID: 15178 RVA: 0x0009B284 File Offset: 0x00099484
			[CLSCompliant(false)]
			public static void TextureStorage2D(uint texture, All target, int levels, All internalformat, int width, int height)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, height, GL.EntryPoints[330]);
			}

			// Token: 0x06003B4B RID: 15179 RVA: 0x0009B2A0 File Offset: 0x000994A0
			[CLSCompliant(false)]
			public static void TextureStorage3D(int texture, All target, int levels, All internalformat, int width, int height, int depth)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, height, depth, GL.EntryPoints[331]);
			}

			// Token: 0x06003B4C RID: 15180 RVA: 0x0009B2C8 File Offset: 0x000994C8
			[CLSCompliant(false)]
			public static void TextureStorage3D(uint texture, All target, int levels, All internalformat, int width, int height, int depth)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), texture, target, levels, internalformat, width, height, depth, GL.EntryPoints[331]);
			}

			// Token: 0x06003B4D RID: 15181 RVA: 0x0009B2F0 File Offset: 0x000994F0
			[CLSCompliant(false)]
			public static void TextureView(int texture, All target, int origtexture, All internalformat, int minlevel, int numlevels, int minlayer, int numlayers)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32,System.Int32,System.UInt32,System.UInt32,System.UInt32,System.UInt32), texture, target, origtexture, internalformat, minlevel, numlevels, minlayer, numlayers, GL.EntryPoints[332]);
			}

			// Token: 0x06003B4E RID: 15182 RVA: 0x0009B31C File Offset: 0x0009951C
			[CLSCompliant(false)]
			public static void TextureView(uint texture, All target, uint origtexture, All internalformat, uint minlevel, uint numlevels, uint minlayer, uint numlayers)
			{
				calli(System.Void(System.UInt32,System.Int32,System.UInt32,System.Int32,System.UInt32,System.UInt32,System.UInt32,System.UInt32), texture, target, origtexture, internalformat, minlevel, numlevels, minlayer, numlayers, GL.EntryPoints[332]);
			}

			// Token: 0x06003B4F RID: 15183 RVA: 0x0009B348 File Offset: 0x00099548
			[CLSCompliant(false)]
			public static void UseProgramStages(int pipeline, int stages, int program)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32), pipeline, stages, program, GL.EntryPoints[360]);
			}

			// Token: 0x06003B50 RID: 15184 RVA: 0x0009B360 File Offset: 0x00099560
			[CLSCompliant(false)]
			public static void UseProgramStages(uint pipeline, uint stages, uint program)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32), pipeline, stages, program, GL.EntryPoints[360]);
			}

			// Token: 0x06003B51 RID: 15185 RVA: 0x0009B378 File Offset: 0x00099578
			[CLSCompliant(false)]
			public static void UseShaderProgram(All type, int program)
			{
				calli(System.Void(System.Int32,System.UInt32), type, program, GL.EntryPoints[361]);
			}

			// Token: 0x06003B52 RID: 15186 RVA: 0x0009B38C File Offset: 0x0009958C
			[CLSCompliant(false)]
			public static void UseShaderProgram(All type, uint program)
			{
				calli(System.Void(System.Int32,System.UInt32), type, program, GL.EntryPoints[361]);
			}

			// Token: 0x06003B53 RID: 15187 RVA: 0x0009B3A0 File Offset: 0x000995A0
			[CLSCompliant(false)]
			public static void ValidateProgramPipeline(int pipeline)
			{
				calli(System.Void(System.UInt32), pipeline, GL.EntryPoints[363]);
			}

			// Token: 0x06003B54 RID: 15188 RVA: 0x0009B3B4 File Offset: 0x000995B4
			[CLSCompliant(false)]
			public static void ValidateProgramPipeline(uint pipeline)
			{
				calli(System.Void(System.UInt32), pipeline, GL.EntryPoints[363]);
			}

			// Token: 0x06003B55 RID: 15189 RVA: 0x0009B3C8 File Offset: 0x000995C8
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(int index, int divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[373]);
			}

			// Token: 0x06003B56 RID: 15190 RVA: 0x0009B3DC File Offset: 0x000995DC
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(uint index, uint divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[373]);
			}
		}

		// Token: 0x02000508 RID: 1288
		public static class Img
		{
			// Token: 0x06003B57 RID: 15191 RVA: 0x0009B3F0 File Offset: 0x000995F0
			[CLSCompliant(false)]
			public static void FramebufferTexture2DMultisample(All target, All attachment, All textarget, int texture, int level, int samples)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, samples, GL.EntryPoints[128]);
			}

			// Token: 0x06003B58 RID: 15192 RVA: 0x0009B40C File Offset: 0x0009960C
			[CLSCompliant(false)]
			public static void FramebufferTexture2DMultisample(All target, All attachment, All textarget, uint texture, int level, int samples)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, samples, GL.EntryPoints[128]);
			}

			// Token: 0x06003B59 RID: 15193 RVA: 0x0009B428 File Offset: 0x00099628
			[Obsolete("Use strongly-typed overload instead")]
			public static void RenderbufferStorageMultisample(All target, int samples, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[294]);
			}

			// Token: 0x06003B5A RID: 15194 RVA: 0x0009B440 File Offset: 0x00099640
			public static void RenderbufferStorageMultisample(RenderbufferTarget target, int samples, RenderbufferInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[294]);
			}
		}

		// Token: 0x02000509 RID: 1289
		public static class Intel
		{
			// Token: 0x06003B5B RID: 15195 RVA: 0x0009B458 File Offset: 0x00099658
			[CLSCompliant(false)]
			public static void BeginPerfQuery(int queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[6]);
			}

			// Token: 0x06003B5C RID: 15196 RVA: 0x0009B468 File Offset: 0x00099668
			[CLSCompliant(false)]
			public static void BeginPerfQuery(uint queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[6]);
			}

			// Token: 0x06003B5D RID: 15197 RVA: 0x0009B478 File Offset: 0x00099678
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(int queryId, [Out] int[] queryHandle)
			{
				fixed (int* ptr = ref (queryHandle != null && queryHandle.Length != 0) ? ref queryHandle[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[53]);
				}
			}

			// Token: 0x06003B5E RID: 15198 RVA: 0x0009B4AC File Offset: 0x000996AC
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(int queryId, out int queryHandle)
			{
				fixed (int* ptr = &queryHandle)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[53]);
				}
			}

			// Token: 0x06003B5F RID: 15199 RVA: 0x0009B4CC File Offset: 0x000996CC
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(int queryId, [Out] int* queryHandle)
			{
				calli(System.Void(System.UInt32,System.UInt32*), queryId, queryHandle, GL.EntryPoints[53]);
			}

			// Token: 0x06003B60 RID: 15200 RVA: 0x0009B4E0 File Offset: 0x000996E0
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(uint queryId, [Out] uint[] queryHandle)
			{
				fixed (uint* ptr = ref (queryHandle != null && queryHandle.Length != 0) ? ref queryHandle[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[53]);
				}
			}

			// Token: 0x06003B61 RID: 15201 RVA: 0x0009B514 File Offset: 0x00099714
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(uint queryId, out uint queryHandle)
			{
				fixed (uint* ptr = &queryHandle)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[53]);
				}
			}

			// Token: 0x06003B62 RID: 15202 RVA: 0x0009B534 File Offset: 0x00099734
			[CLSCompliant(false)]
			public unsafe static void CreatePerfQuery(uint queryId, [Out] uint* queryHandle)
			{
				calli(System.Void(System.UInt32,System.UInt32*), queryId, queryHandle, GL.EntryPoints[53]);
			}

			// Token: 0x06003B63 RID: 15203 RVA: 0x0009B548 File Offset: 0x00099748
			[CLSCompliant(false)]
			public static void DeletePerfQuery(int queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[69]);
			}

			// Token: 0x06003B64 RID: 15204 RVA: 0x0009B558 File Offset: 0x00099758
			[CLSCompliant(false)]
			public static void DeletePerfQuery(uint queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[69]);
			}

			// Token: 0x06003B65 RID: 15205 RVA: 0x0009B568 File Offset: 0x00099768
			[CLSCompliant(false)]
			public static void EndPerfQuery(int queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[105]);
			}

			// Token: 0x06003B66 RID: 15206 RVA: 0x0009B578 File Offset: 0x00099778
			[CLSCompliant(false)]
			public static void EndPerfQuery(uint queryHandle)
			{
				calli(System.Void(System.UInt32), queryHandle, GL.EntryPoints[105]);
			}

			// Token: 0x06003B67 RID: 15207 RVA: 0x0009B588 File Offset: 0x00099788
			[CLSCompliant(false)]
			public static int GetFirstPerfQueryI()
			{
				int result;
				calli(System.Void(System.UInt32*), ref result, GL.EntryPoints[155]);
				return result;
			}

			// Token: 0x06003B68 RID: 15208 RVA: 0x0009B5A8 File Offset: 0x000997A8
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI([Out] int[] queryId)
			{
				fixed (int* ptr = ref (queryId != null && queryId.Length != 0) ? ref queryId[0] : ref *null)
				{
					calli(System.Void(System.UInt32*), ptr, GL.EntryPoints[155]);
				}
			}

			// Token: 0x06003B69 RID: 15209 RVA: 0x0009B5DC File Offset: 0x000997DC
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI(out int queryId)
			{
				fixed (int* ptr = &queryId)
				{
					calli(System.Void(System.UInt32*), ptr, GL.EntryPoints[155]);
				}
			}

			// Token: 0x06003B6A RID: 15210 RVA: 0x0009B600 File Offset: 0x00099800
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI([Out] int* queryId)
			{
				calli(System.Void(System.UInt32*), queryId, GL.EntryPoints[155]);
			}

			// Token: 0x06003B6B RID: 15211 RVA: 0x0009B614 File Offset: 0x00099814
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI([Out] uint[] queryId)
			{
				fixed (uint* ptr = ref (queryId != null && queryId.Length != 0) ? ref queryId[0] : ref *null)
				{
					calli(System.Void(System.UInt32*), ptr, GL.EntryPoints[155]);
				}
			}

			// Token: 0x06003B6C RID: 15212 RVA: 0x0009B648 File Offset: 0x00099848
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI(out uint queryId)
			{
				fixed (uint* ptr = &queryId)
				{
					calli(System.Void(System.UInt32*), ptr, GL.EntryPoints[155]);
				}
			}

			// Token: 0x06003B6D RID: 15213 RVA: 0x0009B66C File Offset: 0x0009986C
			[CLSCompliant(false)]
			public unsafe static void GetFirstPerfQueryI([Out] uint* queryId)
			{
				calli(System.Void(System.UInt32*), queryId, GL.EntryPoints[155]);
			}

			// Token: 0x06003B6E RID: 15214 RVA: 0x0009B680 File Offset: 0x00099880
			[CLSCompliant(false)]
			public static int GetNextPerfQueryI(int queryId)
			{
				int result;
				calli(System.Void(System.UInt32,System.UInt32*), queryId, ref result, GL.EntryPoints[162]);
				return result;
			}

			// Token: 0x06003B6F RID: 15215 RVA: 0x0009B6A4 File Offset: 0x000998A4
			[CLSCompliant(false)]
			public static int GetNextPerfQueryI(uint queryId)
			{
				int result;
				calli(System.Void(System.UInt32,System.UInt32*), queryId, ref result, GL.EntryPoints[162]);
				return result;
			}

			// Token: 0x06003B70 RID: 15216 RVA: 0x0009B6C8 File Offset: 0x000998C8
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(int queryId, [Out] int[] nextQueryId)
			{
				fixed (int* ptr = ref (nextQueryId != null && nextQueryId.Length != 0) ? ref nextQueryId[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[162]);
				}
			}

			// Token: 0x06003B71 RID: 15217 RVA: 0x0009B6FC File Offset: 0x000998FC
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(int queryId, out int nextQueryId)
			{
				fixed (int* ptr = &nextQueryId)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[162]);
				}
			}

			// Token: 0x06003B72 RID: 15218 RVA: 0x0009B720 File Offset: 0x00099920
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(int queryId, [Out] int* nextQueryId)
			{
				calli(System.Void(System.UInt32,System.UInt32*), queryId, nextQueryId, GL.EntryPoints[162]);
			}

			// Token: 0x06003B73 RID: 15219 RVA: 0x0009B734 File Offset: 0x00099934
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(uint queryId, [Out] uint[] nextQueryId)
			{
				fixed (uint* ptr = ref (nextQueryId != null && nextQueryId.Length != 0) ? ref nextQueryId[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[162]);
				}
			}

			// Token: 0x06003B74 RID: 15220 RVA: 0x0009B768 File Offset: 0x00099968
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(uint queryId, out uint nextQueryId)
			{
				fixed (uint* ptr = &nextQueryId)
				{
					calli(System.Void(System.UInt32,System.UInt32*), queryId, ptr, GL.EntryPoints[162]);
				}
			}

			// Token: 0x06003B75 RID: 15221 RVA: 0x0009B78C File Offset: 0x0009998C
			[CLSCompliant(false)]
			public unsafe static void GetNextPerfQueryI(uint queryId, [Out] uint* nextQueryId)
			{
				calli(System.Void(System.UInt32,System.UInt32*), queryId, nextQueryId, GL.EntryPoints[162]);
			}

			// Token: 0x06003B76 RID: 15222 RVA: 0x0009B7A0 File Offset: 0x000999A0
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(int queryId, int counterId, int counterNameLength, [Out] StringBuilder counterName, int counterDescLength, [Out] StringBuilder counterDesc, [Out] int[] counterOffset, [Out] int[] counterDataSize, [Out] int[] counterTypeEnum, [Out] int[] counterDataTypeEnum, [Out] long[] rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				IntPtr intPtr4 = intPtr3;
				fixed (int* ptr = ref (counterOffset != null && counterOffset.Length != 0) ? ref counterOffset[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (counterDataSize != null && counterDataSize.Length != 0) ? ref counterDataSize[0] : ref *null)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = ref (counterTypeEnum != null && counterTypeEnum.Length != 0) ? ref counterTypeEnum[0] : ref *null)
						{
							int* ptr6 = ptr5;
							fixed (int* ptr7 = ref (counterDataTypeEnum != null && counterDataTypeEnum.Length != 0) ? ref counterDataTypeEnum[0] : ref *null)
							{
								int* ptr8 = ptr7;
								fixed (long* ptr9 = ref (rawCounterMaxValue != null && rawCounterMaxValue.Length != 0) ? ref rawCounterMaxValue[0] : ref *null)
								{
									calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr4, ptr2, ptr4, ptr6, ptr8, ptr9, GL.EntryPoints[170]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
									Marshal.FreeHGlobal(intPtr);
									BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
									Marshal.FreeHGlobal(intPtr3);
								}
							}
						}
					}
				}
			}

			// Token: 0x06003B77 RID: 15223 RVA: 0x0009B87C File Offset: 0x00099A7C
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(int queryId, int counterId, int counterNameLength, [Out] StringBuilder counterName, int counterDescLength, [Out] StringBuilder counterDesc, out int counterOffset, out int counterDataSize, out int counterTypeEnum, out int counterDataTypeEnum, out long rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				IntPtr intPtr4 = intPtr3;
				fixed (int* ptr = &counterOffset)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &counterDataSize)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = &counterTypeEnum)
						{
							int* ptr6 = ptr5;
							fixed (int* ptr7 = &counterDataTypeEnum)
							{
								int* ptr8 = ptr7;
								fixed (long* ptr9 = &rawCounterMaxValue)
								{
									calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr4, ptr2, ptr4, ptr6, ptr8, ptr9, GL.EntryPoints[170]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
									Marshal.FreeHGlobal(intPtr);
									BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
									Marshal.FreeHGlobal(intPtr3);
								}
							}
						}
					}
				}
			}

			// Token: 0x06003B78 RID: 15224 RVA: 0x0009B8F4 File Offset: 0x00099AF4
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(int queryId, int counterId, int counterNameLength, [Out] StringBuilder counterName, int counterDescLength, [Out] StringBuilder counterDesc, [Out] int* counterOffset, [Out] int* counterDataSize, [Out] int* counterTypeEnum, [Out] int* counterDataTypeEnum, [Out] long* rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr3, counterOffset, counterDataSize, counterTypeEnum, counterDataTypeEnum, rawCounterMaxValue, GL.EntryPoints[170]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
				Marshal.FreeHGlobal(intPtr);
				BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
				Marshal.FreeHGlobal(intPtr3);
			}

			// Token: 0x06003B79 RID: 15225 RVA: 0x0009B958 File Offset: 0x00099B58
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(uint queryId, uint counterId, uint counterNameLength, [Out] StringBuilder counterName, uint counterDescLength, [Out] StringBuilder counterDesc, [Out] uint[] counterOffset, [Out] uint[] counterDataSize, [Out] uint[] counterTypeEnum, [Out] uint[] counterDataTypeEnum, [Out] ulong[] rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				IntPtr intPtr4 = intPtr3;
				fixed (uint* ptr = ref (counterOffset != null && counterOffset.Length != 0) ? ref counterOffset[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (uint* ptr3 = ref (counterDataSize != null && counterDataSize.Length != 0) ? ref counterDataSize[0] : ref *null)
					{
						uint* ptr4 = ptr3;
						fixed (uint* ptr5 = ref (counterTypeEnum != null && counterTypeEnum.Length != 0) ? ref counterTypeEnum[0] : ref *null)
						{
							uint* ptr6 = ptr5;
							fixed (uint* ptr7 = ref (counterDataTypeEnum != null && counterDataTypeEnum.Length != 0) ? ref counterDataTypeEnum[0] : ref *null)
							{
								uint* ptr8 = ptr7;
								fixed (ulong* ptr9 = ref (rawCounterMaxValue != null && rawCounterMaxValue.Length != 0) ? ref rawCounterMaxValue[0] : ref *null)
								{
									calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr4, ptr2, ptr4, ptr6, ptr8, ptr9, GL.EntryPoints[170]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
									Marshal.FreeHGlobal(intPtr);
									BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
									Marshal.FreeHGlobal(intPtr3);
								}
							}
						}
					}
				}
			}

			// Token: 0x06003B7A RID: 15226 RVA: 0x0009BA34 File Offset: 0x00099C34
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(uint queryId, uint counterId, uint counterNameLength, [Out] StringBuilder counterName, uint counterDescLength, [Out] StringBuilder counterDesc, out uint counterOffset, out uint counterDataSize, out uint counterTypeEnum, out uint counterDataTypeEnum, out ulong rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				IntPtr intPtr4 = intPtr3;
				fixed (uint* ptr = &counterOffset)
				{
					uint* ptr2 = ptr;
					fixed (uint* ptr3 = &counterDataSize)
					{
						uint* ptr4 = ptr3;
						fixed (uint* ptr5 = &counterTypeEnum)
						{
							uint* ptr6 = ptr5;
							fixed (uint* ptr7 = &counterDataTypeEnum)
							{
								uint* ptr8 = ptr7;
								fixed (ulong* ptr9 = &rawCounterMaxValue)
								{
									calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr4, ptr2, ptr4, ptr6, ptr8, ptr9, GL.EntryPoints[170]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
									Marshal.FreeHGlobal(intPtr);
									BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
									Marshal.FreeHGlobal(intPtr3);
								}
							}
						}
					}
				}
			}

			// Token: 0x06003B7B RID: 15227 RVA: 0x0009BAAC File Offset: 0x00099CAC
			[CLSCompliant(false)]
			public unsafe static void GetPerfCounterInfo(uint queryId, uint counterId, uint counterNameLength, [Out] StringBuilder counterName, uint counterDescLength, [Out] StringBuilder counterDesc, [Out] uint* counterOffset, [Out] uint* counterDataSize, [Out] uint* counterTypeEnum, [Out] uint* counterDataTypeEnum, [Out] ulong* rawCounterMaxValue)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)counterName.Capacity);
				IntPtr intPtr2 = intPtr;
				IntPtr intPtr3 = Marshal.AllocHGlobal((IntPtr)counterDesc.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.IntPtr,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt64*), queryId, counterId, counterNameLength, intPtr2, counterDescLength, intPtr3, counterOffset, counterDataSize, counterTypeEnum, counterDataTypeEnum, rawCounterMaxValue, GL.EntryPoints[170]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, counterName);
				Marshal.FreeHGlobal(intPtr);
				BindingsBase.MarshalPtrToStringBuilder(intPtr3, counterDesc);
				Marshal.FreeHGlobal(intPtr3);
			}

			// Token: 0x06003B7C RID: 15228 RVA: 0x0009BB10 File Offset: 0x00099D10
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(int queryHandle, int flags, int dataSize, [Out] IntPtr data, [Out] int[] bytesWritten)
			{
				fixed (int* ptr = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, ptr, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B7D RID: 15229 RVA: 0x0009BB4C File Offset: 0x00099D4C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(int queryHandle, int flags, int dataSize, [Out] IntPtr data, out int bytesWritten)
			{
				fixed (int* ptr = &bytesWritten)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, ptr, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B7E RID: 15230 RVA: 0x0009BB74 File Offset: 0x00099D74
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(int queryHandle, int flags, int dataSize, [Out] IntPtr data, [Out] int* bytesWritten)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, bytesWritten, GL.EntryPoints[177]);
			}

			// Token: 0x06003B7F RID: 15231 RVA: 0x0009BB8C File Offset: 0x00099D8C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[] data, [Out] int[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B80 RID: 15232 RVA: 0x0009BBDC File Offset: 0x00099DDC
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[] data, out int bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B81 RID: 15233 RVA: 0x0009BC18 File Offset: 0x00099E18
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[] data, [Out] int* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B82 RID: 15234 RVA: 0x0009BC50 File Offset: 0x00099E50
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,] data, [Out] int[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B83 RID: 15235 RVA: 0x0009BCA4 File Offset: 0x00099EA4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,] data, out int bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B84 RID: 15236 RVA: 0x0009BCE4 File Offset: 0x00099EE4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,] data, [Out] int* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B85 RID: 15237 RVA: 0x0009BD20 File Offset: 0x00099F20
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,,] data, [Out] int[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B86 RID: 15238 RVA: 0x0009BD74 File Offset: 0x00099F74
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,,] data, out int bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B87 RID: 15239 RVA: 0x0009BDB4 File Offset: 0x00099FB4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] T3[,,] data, [Out] int* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B88 RID: 15240 RVA: 0x0009BDF4 File Offset: 0x00099FF4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] ref T3 data, [Out] int[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B89 RID: 15241 RVA: 0x0009BE34 File Offset: 0x0009A034
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] ref T3 data, out int bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					T3* ptr2 = ptr;
					fixed (int* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B8A RID: 15242 RVA: 0x0009BE60 File Offset: 0x0009A060
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(int queryHandle, int flags, int dataSize, [In] [Out] ref T3 data, [Out] int* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B8B RID: 15243 RVA: 0x0009BE88 File Offset: 0x0009A088
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(uint queryHandle, uint flags, int dataSize, [Out] IntPtr data, [Out] uint[] bytesWritten)
			{
				fixed (uint* ptr = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, ptr, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B8C RID: 15244 RVA: 0x0009BEC4 File Offset: 0x0009A0C4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(uint queryHandle, uint flags, int dataSize, [Out] IntPtr data, out uint bytesWritten)
			{
				fixed (uint* ptr = &bytesWritten)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, ptr, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B8D RID: 15245 RVA: 0x0009BEEC File Offset: 0x0009A0EC
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData(uint queryHandle, uint flags, int dataSize, [Out] IntPtr data, [Out] uint* bytesWritten)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, data, bytesWritten, GL.EntryPoints[177]);
			}

			// Token: 0x06003B8E RID: 15246 RVA: 0x0009BF04 File Offset: 0x0009A104
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[] data, [Out] uint[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B8F RID: 15247 RVA: 0x0009BF54 File Offset: 0x0009A154
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[] data, out uint bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B90 RID: 15248 RVA: 0x0009BF90 File Offset: 0x0009A190
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[] data, [Out] uint* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B91 RID: 15249 RVA: 0x0009BFC8 File Offset: 0x0009A1C8
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,] data, [Out] uint[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B92 RID: 15250 RVA: 0x0009C01C File Offset: 0x0009A21C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,] data, out uint bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B93 RID: 15251 RVA: 0x0009C05C File Offset: 0x0009A25C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,] data, [Out] uint* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B94 RID: 15252 RVA: 0x0009C098 File Offset: 0x0009A298
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,,] data, [Out] uint[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B95 RID: 15253 RVA: 0x0009C0EC File Offset: 0x0009A2EC
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,,] data, out uint bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B96 RID: 15254 RVA: 0x0009C12C File Offset: 0x0009A32C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] T3[,,] data, [Out] uint* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B97 RID: 15255 RVA: 0x0009C16C File Offset: 0x0009A36C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] ref T3 data, [Out] uint[] bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = ref (bytesWritten != null && bytesWritten.Length != 0) ? ref bytesWritten[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B98 RID: 15256 RVA: 0x0009C1AC File Offset: 0x0009A3AC
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] ref T3 data, out uint bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					T3* ptr2 = ptr;
					fixed (uint* ptr3 = &bytesWritten)
					{
						calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr2, ptr3, GL.EntryPoints[177]);
					}
				}
			}

			// Token: 0x06003B99 RID: 15257 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryData<T3>(uint queryHandle, uint flags, int dataSize, [In] [Out] ref T3 data, [Out] uint* bytesWritten) where T3 : struct
			{
				fixed (T3* ptr = &data)
				{
					calli(System.Void(System.UInt32,System.UInt32,System.Int32,System.IntPtr,System.UInt32*), queryHandle, flags, dataSize, ptr, bytesWritten, GL.EntryPoints[177]);
				}
			}

			// Token: 0x06003B9A RID: 15258 RVA: 0x0009C200 File Offset: 0x0009A400
			[CLSCompliant(false)]
			public static int GetPerfQueryIdByName([Out] StringBuilder queryName)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				calli(System.Void(System.IntPtr,System.UInt32*), intPtr, ref intPtr, GL.EntryPoints[178]);
				int result = (int)intPtr;
				BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			// Token: 0x06003B9B RID: 15259 RVA: 0x0009C23C File Offset: 0x0009A43C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, [Out] int[] queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = ref (queryId != null && queryId.Length != 0) ? ref queryId[0] : ref *null)
				{
					calli(System.Void(System.IntPtr,System.UInt32*), intPtr2, ptr, GL.EntryPoints[178]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003B9C RID: 15260 RVA: 0x0009C28C File Offset: 0x0009A48C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, out int queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = &queryId)
				{
					calli(System.Void(System.IntPtr,System.UInt32*), intPtr2, ptr, GL.EntryPoints[178]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003B9D RID: 15261 RVA: 0x0009C2C8 File Offset: 0x0009A4C8
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, [Out] int* queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				calli(System.Void(System.IntPtr,System.UInt32*), intPtr, queryId, GL.EntryPoints[178]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003B9E RID: 15262 RVA: 0x0009C300 File Offset: 0x0009A500
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, [Out] uint[] queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (uint* ptr = ref (queryId != null && queryId.Length != 0) ? ref queryId[0] : ref *null)
				{
					calli(System.Void(System.IntPtr,System.UInt32*), intPtr2, ptr, GL.EntryPoints[178]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003B9F RID: 15263 RVA: 0x0009C350 File Offset: 0x0009A550
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, out uint queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (uint* ptr = &queryId)
				{
					calli(System.Void(System.IntPtr,System.UInt32*), intPtr2, ptr, GL.EntryPoints[178]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BA0 RID: 15264 RVA: 0x0009C38C File Offset: 0x0009A58C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryIdByName([Out] StringBuilder queryName, [Out] uint* queryId)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				calli(System.Void(System.IntPtr,System.UInt32*), intPtr, queryId, GL.EntryPoints[178]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BA1 RID: 15265 RVA: 0x0009C3C4 File Offset: 0x0009A5C4
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(int queryId, int queryNameLength, [Out] StringBuilder queryName, [Out] int[] dataSize, [Out] int[] noCounters, [Out] int[] noInstances, [Out] int[] capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = ref (dataSize != null && dataSize.Length != 0) ? ref dataSize[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (noCounters != null && noCounters.Length != 0) ? ref noCounters[0] : ref *null)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = ref (noInstances != null && noInstances.Length != 0) ? ref noInstances[0] : ref *null)
						{
							int* ptr6 = ptr5;
							fixed (int* ptr7 = ref (capsMask != null && capsMask.Length != 0) ? ref capsMask[0] : ref *null)
							{
								calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr2, ptr2, ptr4, ptr6, ptr7, GL.EntryPoints[179]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
								Marshal.FreeHGlobal(intPtr);
							}
						}
					}
				}
			}

			// Token: 0x06003BA2 RID: 15266 RVA: 0x0009C460 File Offset: 0x0009A660
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(int queryId, int queryNameLength, [Out] StringBuilder queryName, out int dataSize, out int noCounters, out int noInstances, out int capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = &dataSize)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &noCounters)
					{
						int* ptr4 = ptr3;
						fixed (int* ptr5 = &noInstances)
						{
							int* ptr6 = ptr5;
							fixed (int* ptr7 = &capsMask)
							{
								calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr2, ptr2, ptr4, ptr6, ptr7, GL.EntryPoints[179]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
								Marshal.FreeHGlobal(intPtr);
							}
						}
					}
				}
			}

			// Token: 0x06003BA3 RID: 15267 RVA: 0x0009C4B0 File Offset: 0x0009A6B0
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(int queryId, int queryNameLength, [Out] StringBuilder queryName, [Out] int* dataSize, [Out] int* noCounters, [Out] int* noInstances, [Out] int* capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr, dataSize, noCounters, noInstances, capsMask, GL.EntryPoints[179]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BA4 RID: 15268 RVA: 0x0009C4F0 File Offset: 0x0009A6F0
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(uint queryId, uint queryNameLength, [Out] StringBuilder queryName, [Out] uint[] dataSize, [Out] uint[] noCounters, [Out] uint[] noInstances, [Out] uint[] capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (uint* ptr = ref (dataSize != null && dataSize.Length != 0) ? ref dataSize[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (uint* ptr3 = ref (noCounters != null && noCounters.Length != 0) ? ref noCounters[0] : ref *null)
					{
						uint* ptr4 = ptr3;
						fixed (uint* ptr5 = ref (noInstances != null && noInstances.Length != 0) ? ref noInstances[0] : ref *null)
						{
							uint* ptr6 = ptr5;
							fixed (uint* ptr7 = ref (capsMask != null && capsMask.Length != 0) ? ref capsMask[0] : ref *null)
							{
								calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr2, ptr2, ptr4, ptr6, ptr7, GL.EntryPoints[179]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
								Marshal.FreeHGlobal(intPtr);
							}
						}
					}
				}
			}

			// Token: 0x06003BA5 RID: 15269 RVA: 0x0009C58C File Offset: 0x0009A78C
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(uint queryId, uint queryNameLength, [Out] StringBuilder queryName, out uint dataSize, out uint noCounters, out uint noInstances, out uint capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (uint* ptr = &dataSize)
				{
					uint* ptr2 = ptr;
					fixed (uint* ptr3 = &noCounters)
					{
						uint* ptr4 = ptr3;
						fixed (uint* ptr5 = &noInstances)
						{
							uint* ptr6 = ptr5;
							fixed (uint* ptr7 = &capsMask)
							{
								calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr2, ptr2, ptr4, ptr6, ptr7, GL.EntryPoints[179]);
								BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
								Marshal.FreeHGlobal(intPtr);
							}
						}
					}
				}
			}

			// Token: 0x06003BA6 RID: 15270 RVA: 0x0009C5DC File Offset: 0x0009A7DC
			[CLSCompliant(false)]
			public unsafe static void GetPerfQueryInfo(uint queryId, uint queryNameLength, [Out] StringBuilder queryName, [Out] uint* dataSize, [Out] uint* noCounters, [Out] uint* noInstances, [Out] uint* capsMask)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)queryName.Capacity);
				calli(System.Void(System.UInt32,System.UInt32,System.IntPtr,System.UInt32*,System.UInt32*,System.UInt32*,System.UInt32*), queryId, queryNameLength, intPtr, dataSize, noCounters, noInstances, capsMask, GL.EntryPoints[179]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, queryName);
				Marshal.FreeHGlobal(intPtr);
			}
		}

		// Token: 0x0200050A RID: 1290
		public static class Khr
		{
			// Token: 0x06003BA7 RID: 15271 RVA: 0x0009C61C File Offset: 0x0009A81C
			public static void BlendBarrier()
			{
				calli(System.Void(), GL.EntryPoints[15]);
			}

			// Token: 0x06003BA8 RID: 15272 RVA: 0x0009C62C File Offset: 0x0009A82C
			public static void DebugMessageCallback(DebugProcKhr callback, IntPtr userParam)
			{
				calli(System.Void(OpenTK.Graphics.ES20.DebugProcKhr,System.IntPtr), callback, userParam, GL.EntryPoints[60]);
			}

			// Token: 0x06003BA9 RID: 15273 RVA: 0x0009C640 File Offset: 0x0009A840
			[CLSCompliant(false)]
			public unsafe static void DebugMessageCallback<T1>(DebugProcKhr callback, [In] [Out] T1[] userParam) where T1 : struct
			{
				fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0] : ref *null)
				{
					calli(System.Void(OpenTK.Graphics.ES20.DebugProcKhr,System.IntPtr), callback, ptr, GL.EntryPoints[60]);
				}
			}

			// Token: 0x06003BAA RID: 15274 RVA: 0x0009C674 File Offset: 0x0009A874
			[CLSCompliant(false)]
			public unsafe static void DebugMessageCallback<T1>(DebugProcKhr callback, [In] [Out] T1[,] userParam) where T1 : struct
			{
				fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0, 0] : ref *null)
				{
					calli(System.Void(OpenTK.Graphics.ES20.DebugProcKhr,System.IntPtr), callback, ptr, GL.EntryPoints[60]);
				}
			}

			// Token: 0x06003BAB RID: 15275 RVA: 0x0009C6AC File Offset: 0x0009A8AC
			[CLSCompliant(false)]
			public unsafe static void DebugMessageCallback<T1>(DebugProcKhr callback, [In] [Out] T1[,,] userParam) where T1 : struct
			{
				fixed (T1* ptr = ref (userParam != null && userParam.Length != 0) ? ref userParam[0, 0, 0] : ref *null)
				{
					calli(System.Void(OpenTK.Graphics.ES20.DebugProcKhr,System.IntPtr), callback, ptr, GL.EntryPoints[60]);
				}
			}

			// Token: 0x06003BAC RID: 15276 RVA: 0x0009C6E4 File Offset: 0x0009A8E4
			public unsafe static void DebugMessageCallback<T1>(DebugProcKhr callback, [In] [Out] ref T1 userParam) where T1 : struct
			{
				fixed (T1* ptr = &userParam)
				{
					calli(System.Void(OpenTK.Graphics.ES20.DebugProcKhr,System.IntPtr), callback, ptr, GL.EntryPoints[60]);
				}
			}

			// Token: 0x06003BAD RID: 15277 RVA: 0x0009C704 File Offset: 0x0009A904
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, int[] ids, bool enabled)
			{
				fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BAE RID: 15278 RVA: 0x0009C740 File Offset: 0x0009A940
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, ref int ids, bool enabled)
			{
				fixed (int* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BAF RID: 15279 RVA: 0x0009C768 File Offset: 0x0009A968
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, int* ids, bool enabled)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[62]);
			}

			// Token: 0x06003BB0 RID: 15280 RVA: 0x0009C780 File Offset: 0x0009A980
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, uint[] ids, bool enabled)
			{
				fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB1 RID: 15281 RVA: 0x0009C7BC File Offset: 0x0009A9BC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, ref uint ids, bool enabled)
			{
				fixed (uint* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB2 RID: 15282 RVA: 0x0009C7E4 File Offset: 0x0009A9E4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DebugMessageControl(All source, All type, All severity, int count, uint* ids, bool enabled)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[62]);
			}

			// Token: 0x06003BB3 RID: 15283 RVA: 0x0009C7FC File Offset: 0x0009A9FC
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, int[] ids, bool enabled)
			{
				fixed (int* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB4 RID: 15284 RVA: 0x0009C838 File Offset: 0x0009AA38
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, ref int ids, bool enabled)
			{
				fixed (int* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB5 RID: 15285 RVA: 0x0009C860 File Offset: 0x0009AA60
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, int* ids, bool enabled)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[62]);
			}

			// Token: 0x06003BB6 RID: 15286 RVA: 0x0009C878 File Offset: 0x0009AA78
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, uint[] ids, bool enabled)
			{
				fixed (uint* ptr = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB7 RID: 15287 RVA: 0x0009C8B4 File Offset: 0x0009AAB4
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, ref uint ids, bool enabled)
			{
				fixed (uint* ptr = &ids)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ptr, enabled, GL.EntryPoints[62]);
				}
			}

			// Token: 0x06003BB8 RID: 15288 RVA: 0x0009C8DC File Offset: 0x0009AADC
			[CLSCompliant(false)]
			public unsafe static void DebugMessageControl(DebugSourceControl source, DebugTypeControl type, DebugSeverityControl severity, int count, uint* ids, bool enabled)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.UInt32*,System.Boolean), source, type, severity, count, ids, enabled, GL.EntryPoints[62]);
			}

			// Token: 0x06003BB9 RID: 15289 RVA: 0x0009C8F4 File Offset: 0x0009AAF4
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void DebugMessageInsert(All source, All type, int id, All severity, int length, string buf)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[64]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BBA RID: 15290 RVA: 0x0009C924 File Offset: 0x0009AB24
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void DebugMessageInsert(All source, All type, uint id, All severity, int length, string buf)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[64]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BBB RID: 15291 RVA: 0x0009C954 File Offset: 0x0009AB54
			[CLSCompliant(false)]
			public static void DebugMessageInsert(DebugSourceExternal source, DebugType type, int id, DebugSeverity severity, int length, string buf)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[64]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BBC RID: 15292 RVA: 0x0009C984 File Offset: 0x0009AB84
			[CLSCompliant(false)]
			public static void DebugMessageInsert(DebugSourceExternal source, DebugType type, uint id, DebugSeverity severity, int length, string buf)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(buf);
				calli(System.Void(System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32,System.IntPtr), source, type, id, severity, length, intPtr, GL.EntryPoints[64]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BBD RID: 15293 RVA: 0x0009C9B4 File Offset: 0x0009ABB4
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] All[] sources, [Out] All[] types, [Out] int[] ids, [Out] All[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
			{
				fixed (All* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
				{
					All* ptr2 = ptr;
					fixed (All* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (int* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
						{
							int* ptr6 = ptr5;
							fixed (All* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
							{
								All* ptr8 = ptr7;
								fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BBE RID: 15294 RVA: 0x0009CA6C File Offset: 0x0009AC6C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, out All sources, out All types, out int ids, out All severities, out int lengths, [Out] StringBuilder messageLog)
			{
				fixed (All* ptr = &sources)
				{
					All* ptr2 = ptr;
					fixed (All* ptr3 = &types)
					{
						All* ptr4 = ptr3;
						fixed (int* ptr5 = &ids)
						{
							int* ptr6 = ptr5;
							fixed (All* ptr7 = &severities)
							{
								All* ptr8 = ptr7;
								fixed (int* ptr9 = &lengths)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BBF RID: 15295 RVA: 0x0009CAC4 File Offset: 0x0009ACC4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] All* sources, [Out] All* types, [Out] int* ids, [Out] All* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
				int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[150]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			// Token: 0x06003BC0 RID: 15296 RVA: 0x0009CB08 File Offset: 0x0009AD08
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] DebugSourceExternal[] sources, [Out] DebugType[] types, [Out] int[] ids, [Out] DebugSeverity[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
			{
				fixed (DebugSourceExternal* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
				{
					DebugSourceExternal* ptr2 = ptr;
					fixed (DebugType* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
					{
						DebugType* ptr4 = ptr3;
						fixed (int* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
						{
							int* ptr6 = ptr5;
							fixed (DebugSeverity* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
							{
								DebugSeverity* ptr8 = ptr7;
								fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC1 RID: 15297 RVA: 0x0009CBC0 File Offset: 0x0009ADC0
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, out DebugSourceExternal sources, out DebugType types, out int ids, out DebugSeverity severities, out int lengths, [Out] StringBuilder messageLog)
			{
				fixed (DebugSourceExternal* ptr = &sources)
				{
					DebugSourceExternal* ptr2 = ptr;
					fixed (DebugType* ptr3 = &types)
					{
						DebugType* ptr4 = ptr3;
						fixed (int* ptr5 = &ids)
						{
							int* ptr6 = ptr5;
							fixed (DebugSeverity* ptr7 = &severities)
							{
								DebugSeverity* ptr8 = ptr7;
								fixed (int* ptr9 = &lengths)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC2 RID: 15298 RVA: 0x0009CC18 File Offset: 0x0009AE18
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(int count, int bufSize, [Out] DebugSourceExternal* sources, [Out] DebugType* types, [Out] int* ids, [Out] DebugSeverity* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
				int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[150]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			// Token: 0x06003BC3 RID: 15299 RVA: 0x0009CC5C File Offset: 0x0009AE5C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] All[] sources, [Out] All[] types, [Out] uint[] ids, [Out] All[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
			{
				fixed (All* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
				{
					All* ptr2 = ptr;
					fixed (All* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (uint* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
						{
							uint* ptr6 = ptr5;
							fixed (All* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
							{
								All* ptr8 = ptr7;
								fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC4 RID: 15300 RVA: 0x0009CD14 File Offset: 0x0009AF14
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, out All sources, out All types, out uint ids, out All severities, out int lengths, [Out] StringBuilder messageLog)
			{
				fixed (All* ptr = &sources)
				{
					All* ptr2 = ptr;
					fixed (All* ptr3 = &types)
					{
						All* ptr4 = ptr3;
						fixed (uint* ptr5 = &ids)
						{
							uint* ptr6 = ptr5;
							fixed (All* ptr7 = &severities)
							{
								All* ptr8 = ptr7;
								fixed (int* ptr9 = &lengths)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC5 RID: 15301 RVA: 0x0009CD6C File Offset: 0x0009AF6C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] All* sources, [Out] All* types, [Out] uint* ids, [Out] All* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
				int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[150]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			// Token: 0x06003BC6 RID: 15302 RVA: 0x0009CDB0 File Offset: 0x0009AFB0
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] DebugSourceExternal[] sources, [Out] DebugType[] types, [Out] uint[] ids, [Out] DebugSeverity[] severities, [Out] int[] lengths, [Out] StringBuilder messageLog)
			{
				fixed (DebugSourceExternal* ptr = ref (sources != null && sources.Length != 0) ? ref sources[0] : ref *null)
				{
					DebugSourceExternal* ptr2 = ptr;
					fixed (DebugType* ptr3 = ref (types != null && types.Length != 0) ? ref types[0] : ref *null)
					{
						DebugType* ptr4 = ptr3;
						fixed (uint* ptr5 = ref (ids != null && ids.Length != 0) ? ref ids[0] : ref *null)
						{
							uint* ptr6 = ptr5;
							fixed (DebugSeverity* ptr7 = ref (severities != null && severities.Length != 0) ? ref severities[0] : ref *null)
							{
								DebugSeverity* ptr8 = ptr7;
								fixed (int* ptr9 = ref (lengths != null && lengths.Length != 0) ? ref lengths[0] : ref *null)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC7 RID: 15303 RVA: 0x0009CE68 File Offset: 0x0009B068
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, out DebugSourceExternal sources, out DebugType types, out uint ids, out DebugSeverity severities, out int lengths, [Out] StringBuilder messageLog)
			{
				fixed (DebugSourceExternal* ptr = &sources)
				{
					DebugSourceExternal* ptr2 = ptr;
					fixed (DebugType* ptr3 = &types)
					{
						DebugType* ptr4 = ptr3;
						fixed (uint* ptr5 = &ids)
						{
							uint* ptr6 = ptr5;
							fixed (DebugSeverity* ptr7 = &severities)
							{
								DebugSeverity* ptr8 = ptr7;
								fixed (int* ptr9 = &lengths)
								{
									int* ptr10 = ptr9;
									IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
									int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, ptr2, ptr4, ptr6, ptr8, ptr10, intPtr, GL.EntryPoints[150]);
									BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
									Marshal.FreeHGlobal(intPtr);
									return result;
								}
							}
						}
					}
				}
			}

			// Token: 0x06003BC8 RID: 15304 RVA: 0x0009CEC0 File Offset: 0x0009B0C0
			[CLSCompliant(false)]
			public unsafe static int GetDebugMessageLog(uint count, int bufSize, [Out] DebugSourceExternal* sources, [Out] DebugType* types, [Out] uint* ids, [Out] DebugSeverity* severities, [Out] int* lengths, [Out] StringBuilder messageLog)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)messageLog.Capacity);
				int result = calli(System.Int32(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.UInt32*,System.Int32*,System.Int32*,System.IntPtr), count, bufSize, sources, types, ids, severities, lengths, intPtr, GL.EntryPoints[150]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, messageLog);
				Marshal.FreeHGlobal(intPtr);
				return result;
			}

			// Token: 0x06003BC9 RID: 15305 RVA: 0x0009CF04 File Offset: 0x0009B104
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BCA RID: 15306 RVA: 0x0009CF58 File Offset: 0x0009B158
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BCB RID: 15307 RVA: 0x0009CF98 File Offset: 0x0009B198
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetObjectLabel(All identifier, int name, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[167]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BCC RID: 15308 RVA: 0x0009CFD8 File Offset: 0x0009B1D8
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BCD RID: 15309 RVA: 0x0009D02C File Offset: 0x0009B22C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BCE RID: 15310 RVA: 0x0009D06C File Offset: 0x0009B26C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(All identifier, uint name, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[167]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BCF RID: 15311 RVA: 0x0009D0AC File Offset: 0x0009B2AC
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD0 RID: 15312 RVA: 0x0009D100 File Offset: 0x0009B300
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD1 RID: 15313 RVA: 0x0009D140 File Offset: 0x0009B340
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, int name, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[167]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BD2 RID: 15314 RVA: 0x0009D180 File Offset: 0x0009B380
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD3 RID: 15315 RVA: 0x0009D1D4 File Offset: 0x0009B3D4
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, ptr2, intPtr, GL.EntryPoints[167]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD4 RID: 15316 RVA: 0x0009D214 File Offset: 0x0009B414
			[CLSCompliant(false)]
			public unsafe static void GetObjectLabel(ObjectLabelIdentifier identifier, uint name, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.Int32*,System.IntPtr), identifier, name, bufSize, length, intPtr, GL.EntryPoints[167]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BD5 RID: 15317 RVA: 0x0009D254 File Offset: 0x0009B454
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label)
			{
				fixed (int* ptr2 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, ptr3, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD6 RID: 15318 RVA: 0x0009D2A4 File Offset: 0x0009B4A4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, out int length, [Out] StringBuilder label)
			{
				fixed (int* ptr2 = &length)
				{
					int* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, ptr3, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BD7 RID: 15319 RVA: 0x0009D2E4 File Offset: 0x0009B4E4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel(IntPtr ptr, int bufSize, [Out] int* length, [Out] StringBuilder label)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
				calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr, bufSize, length, intPtr, GL.EntryPoints[169]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003BD8 RID: 15320 RVA: 0x0009D320 File Offset: 0x0009B520
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BD9 RID: 15321 RVA: 0x0009D384 File Offset: 0x0009B584
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = &length)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BDA RID: 15322 RVA: 0x0009D3D8 File Offset: 0x0009B5D8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BDB RID: 15323 RVA: 0x0009D428 File Offset: 0x0009B628
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BDC RID: 15324 RVA: 0x0009D490 File Offset: 0x0009B690
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = &length)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BDD RID: 15325 RVA: 0x0009D4E8 File Offset: 0x0009B6E8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BDE RID: 15326 RVA: 0x0009D53C File Offset: 0x0009B73C
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BDF RID: 15327 RVA: 0x0009D5A8 File Offset: 0x0009B7A8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = &length)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BE0 RID: 15328 RVA: 0x0009D600 File Offset: 0x0009B800
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BE1 RID: 15329 RVA: 0x0009D654 File Offset: 0x0009B854
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, [Out] int[] length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = &ptr)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BE2 RID: 15330 RVA: 0x0009D6A8 File Offset: 0x0009B8A8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, out int length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = &ptr)
				{
					T0* ptr3 = ptr2;
					fixed (int* ptr4 = &length)
					{
						int* ptr5 = ptr4;
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
						calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, ptr5, intPtr, GL.EntryPoints[169]);
						BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}

			// Token: 0x06003BE3 RID: 15331 RVA: 0x0009D6E8 File Offset: 0x0009B8E8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int bufSize, [Out] int* length, [Out] StringBuilder label) where T0 : struct
			{
				fixed (T0* ptr2 = &ptr)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)label.Capacity);
					calli(System.Void(System.IntPtr,System.Int32,System.Int32*,System.IntPtr), ptr3, bufSize, length, intPtr, GL.EntryPoints[169]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, label);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003BE4 RID: 15332 RVA: 0x0009D728 File Offset: 0x0009B928
			public static void GetPointer(All pname, [Out] IntPtr @params)
			{
				calli(System.Void(System.Int32,System.IntPtr), pname, @params, GL.EntryPoints[181]);
			}

			// Token: 0x06003BE5 RID: 15333 RVA: 0x0009D73C File Offset: 0x0009B93C
			[CLSCompliant(false)]
			public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[181]);
				}
			}

			// Token: 0x06003BE6 RID: 15334 RVA: 0x0009D770 File Offset: 0x0009B970
			[CLSCompliant(false)]
			public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[,] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[181]);
				}
			}

			// Token: 0x06003BE7 RID: 15335 RVA: 0x0009D7A8 File Offset: 0x0009B9A8
			[CLSCompliant(false)]
			public unsafe static void GetPointer<T1>(All pname, [In] [Out] T1[,,] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[181]);
				}
			}

			// Token: 0x06003BE8 RID: 15336 RVA: 0x0009D7E4 File Offset: 0x0009B9E4
			public unsafe static void GetPointer<T1>(All pname, [In] [Out] ref T1 @params) where T1 : struct
			{
				fixed (T1* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.IntPtr), pname, ptr, GL.EntryPoints[181]);
				}
			}

			// Token: 0x06003BE9 RID: 15337 RVA: 0x0009D808 File Offset: 0x0009BA08
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void ObjectLabel(All identifier, int name, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[236]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BEA RID: 15338 RVA: 0x0009D838 File Offset: 0x0009BA38
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public static void ObjectLabel(All identifier, uint name, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[236]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BEB RID: 15339 RVA: 0x0009D868 File Offset: 0x0009BA68
			[CLSCompliant(false)]
			public static void ObjectLabel(ObjectLabelIdentifier identifier, int name, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[236]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BEC RID: 15340 RVA: 0x0009D898 File Offset: 0x0009BA98
			[CLSCompliant(false)]
			public static void ObjectLabel(ObjectLabelIdentifier identifier, uint name, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), identifier, name, length, intPtr, GL.EntryPoints[236]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BED RID: 15341 RVA: 0x0009D8C8 File Offset: 0x0009BAC8
			public static void ObjectPtrLabel(IntPtr ptr, int length, string label)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
				calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr, length, intPtr, GL.EntryPoints[238]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BEE RID: 15342 RVA: 0x0009D8F8 File Offset: 0x0009BAF8
			[CLSCompliant(false)]
			public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[] ptr, int length, string label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
					calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[238]);
					BindingsBase.FreeStringPtr(intPtr);
				}
			}

			// Token: 0x06003BEF RID: 15343 RVA: 0x0009D93C File Offset: 0x0009BB3C
			[CLSCompliant(false)]
			public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[,] ptr, int length, string label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
					calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[238]);
					BindingsBase.FreeStringPtr(intPtr);
				}
			}

			// Token: 0x06003BF0 RID: 15344 RVA: 0x0009D984 File Offset: 0x0009BB84
			[CLSCompliant(false)]
			public unsafe static void ObjectPtrLabel<T0>([In] [Out] T0[,,] ptr, int length, string label) where T0 : struct
			{
				fixed (T0* ptr2 = ref (ptr != null && ptr.Length != 0) ? ref ptr[0, 0, 0] : ref *null)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
					calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[238]);
					BindingsBase.FreeStringPtr(intPtr);
				}
			}

			// Token: 0x06003BF1 RID: 15345 RVA: 0x0009D9CC File Offset: 0x0009BBCC
			public unsafe static void ObjectPtrLabel<T0>([In] [Out] ref T0 ptr, int length, string label) where T0 : struct
			{
				fixed (T0* ptr2 = &ptr)
				{
					T0* ptr3 = ptr2;
					IntPtr intPtr = BindingsBase.MarshalStringToPtr(label);
					calli(System.Void(System.IntPtr,System.Int32,System.IntPtr), ptr3, length, intPtr, GL.EntryPoints[238]);
					BindingsBase.FreeStringPtr(intPtr);
				}
			}

			// Token: 0x06003BF2 RID: 15346 RVA: 0x0009D9FC File Offset: 0x0009BBFC
			public static void PopDebugGroup()
			{
				calli(System.Void(), GL.EntryPoints[243]);
			}

			// Token: 0x06003BF3 RID: 15347 RVA: 0x0009DA10 File Offset: 0x0009BC10
			[CLSCompliant(false)]
			public static void PushDebugGroup(All source, int id, int length, string message)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(message);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), source, id, length, intPtr, GL.EntryPoints[282]);
				BindingsBase.FreeStringPtr(intPtr);
			}

			// Token: 0x06003BF4 RID: 15348 RVA: 0x0009DA40 File Offset: 0x0009BC40
			[CLSCompliant(false)]
			public static void PushDebugGroup(All source, uint id, int length, string message)
			{
				IntPtr intPtr = BindingsBase.MarshalStringToPtr(message);
				calli(System.Void(System.Int32,System.UInt32,System.Int32,System.IntPtr), source, id, length, intPtr, GL.EntryPoints[282]);
				BindingsBase.FreeStringPtr(intPtr);
			}
		}

		// Token: 0x0200050B RID: 1291
		public static class NV
		{
			// Token: 0x06003BF5 RID: 15349 RVA: 0x0009DA70 File Offset: 0x0009BC70
			public static void BlendBarrier()
			{
				calli(System.Void(), GL.EntryPoints[16]);
			}

			// Token: 0x06003BF6 RID: 15350 RVA: 0x0009DA80 File Offset: 0x0009BC80
			public static void BlendParameter(All pname, int value)
			{
				calli(System.Void(System.Int32,System.Int32), pname, value, GL.EntryPoints[27]);
			}

			// Token: 0x06003BF7 RID: 15351 RVA: 0x0009DA94 File Offset: 0x0009BC94
			[Obsolete("Use strongly-typed overload instead")]
			public static void BlitFramebuffer(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, All mask, All filter)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter, GL.EntryPoints[29]);
			}

			// Token: 0x06003BF8 RID: 15352 RVA: 0x0009DAC0 File Offset: 0x0009BCC0
			public static void BlitFramebuffer(int srcX0, int srcY0, int srcX1, int srcY1, int dstX0, int dstY0, int dstX1, int dstY1, ClearBufferMask mask, BlitFramebufferFilter filter)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter, GL.EntryPoints[29]);
			}

			// Token: 0x06003BF9 RID: 15353 RVA: 0x0009DAEC File Offset: 0x0009BCEC
			[Obsolete("Use strongly-typed overload instead")]
			public static void CopyBufferSubData(All readTarget, All writeTarget, IntPtr readOffset, IntPtr writeOffset, IntPtr size)
			{
				calli(System.Void(System.Int32,System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), readTarget, writeTarget, readOffset, writeOffset, size, GL.EntryPoints[45]);
			}

			// Token: 0x06003BFA RID: 15354 RVA: 0x0009DB04 File Offset: 0x0009BD04
			public static void CopyBufferSubData(BufferTarget readTarget, BufferTarget writeTarget, IntPtr readOffset, IntPtr writeOffset, IntPtr size)
			{
				calli(System.Void(System.Int32,System.Int32,System.IntPtr,System.IntPtr,System.IntPtr), readTarget, writeTarget, readOffset, writeOffset, size, GL.EntryPoints[45]);
			}

			// Token: 0x06003BFB RID: 15355 RVA: 0x0009DB1C File Offset: 0x0009BD1C
			public static void CoverageMask(bool mask)
			{
				calli(System.Void(System.Boolean), mask, GL.EntryPoints[51]);
			}

			// Token: 0x06003BFC RID: 15356 RVA: 0x0009DB2C File Offset: 0x0009BD2C
			public static void CoverageOperation(All operation)
			{
				calli(System.Void(System.Int32), operation, GL.EntryPoints[52]);
			}

			// Token: 0x06003BFD RID: 15357 RVA: 0x0009DB3C File Offset: 0x0009BD3C
			[CLSCompliant(false)]
			public static void DeleteFence(int fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref fences, GL.EntryPoints[66]);
			}

			// Token: 0x06003BFE RID: 15358 RVA: 0x0009DB50 File Offset: 0x0009BD50
			[CLSCompliant(false)]
			public static void DeleteFence(uint fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref fences, GL.EntryPoints[66]);
			}

			// Token: 0x06003BFF RID: 15359 RVA: 0x0009DB64 File Offset: 0x0009BD64
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, int[] fences)
			{
				fixed (int* ptr = ref (fences != null && fences.Length != 0) ? ref fences[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[66]);
				}
			}

			// Token: 0x06003C00 RID: 15360 RVA: 0x0009DB98 File Offset: 0x0009BD98
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, ref int fences)
			{
				fixed (int* ptr = &fences)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[66]);
				}
			}

			// Token: 0x06003C01 RID: 15361 RVA: 0x0009DBB8 File Offset: 0x0009BDB8
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, int* fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, fences, GL.EntryPoints[66]);
			}

			// Token: 0x06003C02 RID: 15362 RVA: 0x0009DBCC File Offset: 0x0009BDCC
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, uint[] fences)
			{
				fixed (uint* ptr = ref (fences != null && fences.Length != 0) ? ref fences[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[66]);
				}
			}

			// Token: 0x06003C03 RID: 15363 RVA: 0x0009DC00 File Offset: 0x0009BE00
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, ref uint fences)
			{
				fixed (uint* ptr = &fences)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[66]);
				}
			}

			// Token: 0x06003C04 RID: 15364 RVA: 0x0009DC20 File Offset: 0x0009BE20
			[CLSCompliant(false)]
			public unsafe static void DeleteFences(int n, uint* fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, fences, GL.EntryPoints[66]);
			}

			// Token: 0x06003C05 RID: 15365 RVA: 0x0009DC34 File Offset: 0x0009BE34
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawArraysInstanced(All mode, int first, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, first, count, primcount, GL.EntryPoints[90]);
			}

			// Token: 0x06003C06 RID: 15366 RVA: 0x0009DC48 File Offset: 0x0009BE48
			public static void DrawArraysInstanced(PrimitiveType mode, int first, int count, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32), mode, first, count, primcount, GL.EntryPoints[90]);
			}

			// Token: 0x06003C07 RID: 15367 RVA: 0x0009DC5C File Offset: 0x0009BE5C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, All[] bufs)
			{
				fixed (All* ptr = ref (bufs != null && bufs.Length != 0) ? ref bufs[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[93]);
				}
			}

			// Token: 0x06003C08 RID: 15368 RVA: 0x0009DC90 File Offset: 0x0009BE90
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, ref All bufs)
			{
				fixed (All* ptr = &bufs)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[93]);
				}
			}

			// Token: 0x06003C09 RID: 15369 RVA: 0x0009DCB0 File Offset: 0x0009BEB0
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, All* bufs)
			{
				calli(System.Void(System.Int32,System.Int32*), n, bufs, GL.EntryPoints[93]);
			}

			// Token: 0x06003C0A RID: 15370 RVA: 0x0009DCC4 File Offset: 0x0009BEC4
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, DrawBufferMode[] bufs)
			{
				fixed (DrawBufferMode* ptr = ref (bufs != null && bufs.Length != 0) ? ref bufs[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[93]);
				}
			}

			// Token: 0x06003C0B RID: 15371 RVA: 0x0009DCF8 File Offset: 0x0009BEF8
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, ref DrawBufferMode bufs)
			{
				fixed (DrawBufferMode* ptr = &bufs)
				{
					calli(System.Void(System.Int32,System.Int32*), n, ptr, GL.EntryPoints[93]);
				}
			}

			// Token: 0x06003C0C RID: 15372 RVA: 0x0009DD18 File Offset: 0x0009BF18
			[CLSCompliant(false)]
			public unsafe static void DrawBuffers(int n, DrawBufferMode* bufs)
			{
				calli(System.Void(System.Int32,System.Int32*), n, bufs, GL.EntryPoints[93]);
			}

			// Token: 0x06003C0D RID: 15373 RVA: 0x0009DD2C File Offset: 0x0009BF2C
			[Obsolete("Use strongly-typed overload instead")]
			public static void DrawElementsInstanced(All mode, int count, All type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[97]);
			}

			// Token: 0x06003C0E RID: 15374 RVA: 0x0009DD44 File Offset: 0x0009BF44
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C0F RID: 15375 RVA: 0x0009DD7C File Offset: 0x0009BF7C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C10 RID: 15376 RVA: 0x0009DDB8 File Offset: 0x0009BFB8
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C11 RID: 15377 RVA: 0x0009DDF4 File Offset: 0x0009BFF4
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void DrawElementsInstanced<T3>(All mode, int count, All type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C12 RID: 15378 RVA: 0x0009DE18 File Offset: 0x0009C018
			public static void DrawElementsInstanced(PrimitiveType mode, int count, DrawElementsType type, IntPtr indices, int primcount)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, indices, primcount, GL.EntryPoints[97]);
			}

			// Token: 0x06003C13 RID: 15379 RVA: 0x0009DE30 File Offset: 0x0009C030
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C14 RID: 15380 RVA: 0x0009DE68 File Offset: 0x0009C068
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C15 RID: 15381 RVA: 0x0009DEA4 File Offset: 0x0009C0A4
			[CLSCompliant(false)]
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] T3[,,] indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = ref (indices != null && indices.Length != 0) ? ref indices[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C16 RID: 15382 RVA: 0x0009DEE0 File Offset: 0x0009C0E0
			public unsafe static void DrawElementsInstanced<T3>(PrimitiveType mode, int count, DrawElementsType type, [In] [Out] ref T3 indices, int primcount) where T3 : struct
			{
				fixed (T3* ptr = &indices)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.IntPtr,System.Int32), mode, count, type, ptr, primcount, GL.EntryPoints[97]);
				}
			}

			// Token: 0x06003C17 RID: 15383 RVA: 0x0009DF04 File Offset: 0x0009C104
			[CLSCompliant(false)]
			public static void FinishFence(int fence)
			{
				calli(System.Void(System.UInt32), fence, GL.EntryPoints[122]);
			}

			// Token: 0x06003C18 RID: 15384 RVA: 0x0009DF14 File Offset: 0x0009C114
			[CLSCompliant(false)]
			public static void FinishFence(uint fence)
			{
				calli(System.Void(System.UInt32), fence, GL.EntryPoints[122]);
			}

			// Token: 0x06003C19 RID: 15385 RVA: 0x0009DF24 File Offset: 0x0009C124
			[CLSCompliant(false)]
			public static int GenFence()
			{
				int result;
				calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[134]);
				return result;
			}

			// Token: 0x06003C1A RID: 15386 RVA: 0x0009DF48 File Offset: 0x0009C148
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, [Out] int[] fences)
			{
				fixed (int* ptr = ref (fences != null && fences.Length != 0) ? ref fences[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[134]);
				}
			}

			// Token: 0x06003C1B RID: 15387 RVA: 0x0009DF7C File Offset: 0x0009C17C
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, out int fences)
			{
				fixed (int* ptr = &fences)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[134]);
				}
			}

			// Token: 0x06003C1C RID: 15388 RVA: 0x0009DFA0 File Offset: 0x0009C1A0
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, [Out] int* fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, fences, GL.EntryPoints[134]);
			}

			// Token: 0x06003C1D RID: 15389 RVA: 0x0009DFB4 File Offset: 0x0009C1B4
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, [Out] uint[] fences)
			{
				fixed (uint* ptr = ref (fences != null && fences.Length != 0) ? ref fences[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[134]);
				}
			}

			// Token: 0x06003C1E RID: 15390 RVA: 0x0009DFE8 File Offset: 0x0009C1E8
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, out uint fences)
			{
				fixed (uint* ptr = &fences)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[134]);
				}
			}

			// Token: 0x06003C1F RID: 15391 RVA: 0x0009E00C File Offset: 0x0009C20C
			[CLSCompliant(false)]
			public unsafe static void GenFences(int n, [Out] uint* fences)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, fences, GL.EntryPoints[134]);
			}

			// Token: 0x06003C20 RID: 15392 RVA: 0x0009E020 File Offset: 0x0009C220
			[CLSCompliant(false)]
			public unsafe static void GetFence(int fence, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, ptr, GL.EntryPoints[154]);
				}
			}

			// Token: 0x06003C21 RID: 15393 RVA: 0x0009E058 File Offset: 0x0009C258
			[CLSCompliant(false)]
			public unsafe static void GetFence(int fence, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, ptr, GL.EntryPoints[154]);
				}
			}

			// Token: 0x06003C22 RID: 15394 RVA: 0x0009E07C File Offset: 0x0009C27C
			[CLSCompliant(false)]
			public unsafe static void GetFence(int fence, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, @params, GL.EntryPoints[154]);
			}

			// Token: 0x06003C23 RID: 15395 RVA: 0x0009E094 File Offset: 0x0009C294
			[CLSCompliant(false)]
			public unsafe static void GetFence(uint fence, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, ptr, GL.EntryPoints[154]);
				}
			}

			// Token: 0x06003C24 RID: 15396 RVA: 0x0009E0CC File Offset: 0x0009C2CC
			[CLSCompliant(false)]
			public unsafe static void GetFence(uint fence, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, ptr, GL.EntryPoints[154]);
				}
			}

			// Token: 0x06003C25 RID: 15397 RVA: 0x0009E0F0 File Offset: 0x0009C2F0
			[CLSCompliant(false)]
			public unsafe static void GetFence(uint fence, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*), fence, pname, @params, GL.EntryPoints[154]);
			}

			// Token: 0x06003C26 RID: 15398 RVA: 0x0009E108 File Offset: 0x0009C308
			[CLSCompliant(false)]
			public static bool IsFence(int fence)
			{
				return calli(System.Byte(System.UInt32), fence, GL.EntryPoints[217]);
			}

			// Token: 0x06003C27 RID: 15399 RVA: 0x0009E11C File Offset: 0x0009C31C
			[CLSCompliant(false)]
			public static bool IsFence(uint fence)
			{
				return calli(System.Byte(System.UInt32), fence, GL.EntryPoints[217]);
			}

			// Token: 0x06003C28 RID: 15400 RVA: 0x0009E130 File Offset: 0x0009C330
			public static void ReadBuffer(All mode)
			{
				calli(System.Void(System.Int32), mode, GL.EntryPoints[286]);
			}

			// Token: 0x06003C29 RID: 15401 RVA: 0x0009E144 File Offset: 0x0009C344
			[Obsolete("Use strongly-typed overload instead")]
			public static void RenderbufferStorageMultisample(All target, int samples, All internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[295]);
			}

			// Token: 0x06003C2A RID: 15402 RVA: 0x0009E15C File Offset: 0x0009C35C
			public static void RenderbufferStorageMultisample(RenderbufferTarget target, int samples, RenderbufferInternalFormat internalformat, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, samples, internalformat, width, height, GL.EntryPoints[295]);
			}

			// Token: 0x06003C2B RID: 15403 RVA: 0x0009E174 File Offset: 0x0009C374
			[CLSCompliant(false)]
			public static void SetFence(int fence, All condition)
			{
				calli(System.Void(System.UInt32,System.Int32), fence, condition, GL.EntryPoints[302]);
			}

			// Token: 0x06003C2C RID: 15404 RVA: 0x0009E188 File Offset: 0x0009C388
			[CLSCompliant(false)]
			public static void SetFence(uint fence, All condition)
			{
				calli(System.Void(System.UInt32,System.Int32), fence, condition, GL.EntryPoints[302]);
			}

			// Token: 0x06003C2D RID: 15405 RVA: 0x0009E19C File Offset: 0x0009C39C
			[CLSCompliant(false)]
			public static bool TestFence(int fence)
			{
				return calli(System.Byte(System.UInt32), fence, GL.EntryPoints[312]);
			}

			// Token: 0x06003C2E RID: 15406 RVA: 0x0009E1B0 File Offset: 0x0009C3B0
			[CLSCompliant(false)]
			public static bool TestFence(uint fence)
			{
				return calli(System.Byte(System.UInt32), fence, GL.EntryPoints[312]);
			}

			// Token: 0x06003C2F RID: 15407 RVA: 0x0009E1C4 File Offset: 0x0009C3C4
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x3(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[350]);
				}
			}

			// Token: 0x06003C30 RID: 15408 RVA: 0x0009E1FC File Offset: 0x0009C3FC
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x3(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[350]);
				}
			}

			// Token: 0x06003C31 RID: 15409 RVA: 0x0009E220 File Offset: 0x0009C420
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x3(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[350]);
			}

			// Token: 0x06003C32 RID: 15410 RVA: 0x0009E238 File Offset: 0x0009C438
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x4(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[351]);
				}
			}

			// Token: 0x06003C33 RID: 15411 RVA: 0x0009E270 File Offset: 0x0009C470
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x4(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[351]);
				}
			}

			// Token: 0x06003C34 RID: 15412 RVA: 0x0009E294 File Offset: 0x0009C494
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix2x4(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[351]);
			}

			// Token: 0x06003C35 RID: 15413 RVA: 0x0009E2AC File Offset: 0x0009C4AC
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x2(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[353]);
				}
			}

			// Token: 0x06003C36 RID: 15414 RVA: 0x0009E2E4 File Offset: 0x0009C4E4
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x2(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[353]);
				}
			}

			// Token: 0x06003C37 RID: 15415 RVA: 0x0009E308 File Offset: 0x0009C508
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x2(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[353]);
			}

			// Token: 0x06003C38 RID: 15416 RVA: 0x0009E320 File Offset: 0x0009C520
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x4(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[354]);
				}
			}

			// Token: 0x06003C39 RID: 15417 RVA: 0x0009E358 File Offset: 0x0009C558
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x4(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[354]);
				}
			}

			// Token: 0x06003C3A RID: 15418 RVA: 0x0009E37C File Offset: 0x0009C57C
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix3x4(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[354]);
			}

			// Token: 0x06003C3B RID: 15419 RVA: 0x0009E394 File Offset: 0x0009C594
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x2(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[356]);
				}
			}

			// Token: 0x06003C3C RID: 15420 RVA: 0x0009E3CC File Offset: 0x0009C5CC
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x2(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[356]);
				}
			}

			// Token: 0x06003C3D RID: 15421 RVA: 0x0009E3F0 File Offset: 0x0009C5F0
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x2(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[356]);
			}

			// Token: 0x06003C3E RID: 15422 RVA: 0x0009E408 File Offset: 0x0009C608
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x3(int location, int count, bool transpose, float[] value)
			{
				fixed (float* ptr = ref (value != null && value.Length != 0) ? ref value[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[357]);
				}
			}

			// Token: 0x06003C3F RID: 15423 RVA: 0x0009E440 File Offset: 0x0009C640
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x3(int location, int count, bool transpose, ref float value)
			{
				fixed (float* ptr = &value)
				{
					calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, ptr, GL.EntryPoints[357]);
				}
			}

			// Token: 0x06003C40 RID: 15424 RVA: 0x0009E464 File Offset: 0x0009C664
			[CLSCompliant(false)]
			public unsafe static void UniformMatrix4x3(int location, int count, bool transpose, float* value)
			{
				calli(System.Void(System.Int32,System.Int32,System.Boolean,System.Single*), location, count, transpose, value, GL.EntryPoints[357]);
			}

			// Token: 0x06003C41 RID: 15425 RVA: 0x0009E47C File Offset: 0x0009C67C
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(int index, int divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[374]);
			}

			// Token: 0x06003C42 RID: 15426 RVA: 0x0009E490 File Offset: 0x0009C690
			[CLSCompliant(false)]
			public static void VertexAttribDivisor(uint index, uint divisor)
			{
				calli(System.Void(System.UInt32,System.UInt32), index, divisor, GL.EntryPoints[374]);
			}
		}

		// Token: 0x0200050C RID: 1292
		public static class Oes
		{
			// Token: 0x06003C43 RID: 15427 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
			[CLSCompliant(false)]
			public static void BindVertexArray(int array)
			{
				calli(System.Void(System.UInt32), array, GL.EntryPoints[14]);
			}

			// Token: 0x06003C44 RID: 15428 RVA: 0x0009E4B4 File Offset: 0x0009C6B4
			[CLSCompliant(false)]
			public static void BindVertexArray(uint array)
			{
				calli(System.Void(System.UInt32), array, GL.EntryPoints[14]);
			}

			// Token: 0x06003C45 RID: 15429 RVA: 0x0009E4C4 File Offset: 0x0009C6C4
			[Obsolete("Use strongly-typed overload instead")]
			public static void CompressedTexImage3D(All target, int level, All internalformat, int width, int height, int depth, int border, int imageSize, IntPtr data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, data, GL.EntryPoints[42]);
			}

			// Token: 0x06003C46 RID: 15430 RVA: 0x0009E4EC File Offset: 0x0009C6EC
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexImage3D<T8>(All target, int level, All internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C47 RID: 15431 RVA: 0x0009E52C File Offset: 0x0009C72C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexImage3D<T8>(All target, int level, All internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[,] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C48 RID: 15432 RVA: 0x0009E570 File Offset: 0x0009C770
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexImage3D<T8>(All target, int level, All internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[,,] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C49 RID: 15433 RVA: 0x0009E5B4 File Offset: 0x0009C7B4
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexImage3D<T8>(All target, int level, All internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] ref T8 data) where T8 : struct
			{
				fixed (T8* ptr = &data)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C4A RID: 15434 RVA: 0x0009E5E0 File Offset: 0x0009C7E0
			public static void CompressedTexImage3D(TextureTarget3d target, int level, CompressedInternalFormat internalformat, int width, int height, int depth, int border, int imageSize, IntPtr data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, data, GL.EntryPoints[42]);
			}

			// Token: 0x06003C4B RID: 15435 RVA: 0x0009E608 File Offset: 0x0009C808
			[CLSCompliant(false)]
			public unsafe static void CompressedTexImage3D<T8>(TextureTarget3d target, int level, CompressedInternalFormat internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C4C RID: 15436 RVA: 0x0009E648 File Offset: 0x0009C848
			[CLSCompliant(false)]
			public unsafe static void CompressedTexImage3D<T8>(TextureTarget3d target, int level, CompressedInternalFormat internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[,] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C4D RID: 15437 RVA: 0x0009E68C File Offset: 0x0009C88C
			[CLSCompliant(false)]
			public unsafe static void CompressedTexImage3D<T8>(TextureTarget3d target, int level, CompressedInternalFormat internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] T8[,,] data) where T8 : struct
			{
				fixed (T8* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C4E RID: 15438 RVA: 0x0009E6D0 File Offset: 0x0009C8D0
			public unsafe static void CompressedTexImage3D<T8>(TextureTarget3d target, int level, CompressedInternalFormat internalformat, int width, int height, int depth, int border, int imageSize, [In] [Out] ref T8 data) where T8 : struct
			{
				fixed (T8* ptr = &data)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, imageSize, ptr, GL.EntryPoints[42]);
				}
			}

			// Token: 0x06003C4F RID: 15439 RVA: 0x0009E6FC File Offset: 0x0009C8FC
			[Obsolete("Use strongly-typed overload instead")]
			public static void CompressedTexSubImage3D(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, IntPtr data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, data, GL.EntryPoints[44]);
			}

			// Token: 0x06003C50 RID: 15440 RVA: 0x0009E728 File Offset: 0x0009C928
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void CompressedTexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C51 RID: 15441 RVA: 0x0009E76C File Offset: 0x0009C96C
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[,] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C52 RID: 15442 RVA: 0x0009E7B4 File Offset: 0x0009C9B4
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void CompressedTexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[,,] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C53 RID: 15443 RVA: 0x0009E7FC File Offset: 0x0009C9FC
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void CompressedTexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] ref T10 data) where T10 : struct
			{
				fixed (T10* ptr = &data)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C54 RID: 15444 RVA: 0x0009E82C File Offset: 0x0009CA2C
			public static void CompressedTexSubImage3D(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, IntPtr data)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, data, GL.EntryPoints[44]);
			}

			// Token: 0x06003C55 RID: 15445 RVA: 0x0009E858 File Offset: 0x0009CA58
			[CLSCompliant(false)]
			public unsafe static void CompressedTexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C56 RID: 15446 RVA: 0x0009E89C File Offset: 0x0009CA9C
			[CLSCompliant(false)]
			public unsafe static void CompressedTexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[,] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C57 RID: 15447 RVA: 0x0009E8E4 File Offset: 0x0009CAE4
			[CLSCompliant(false)]
			public unsafe static void CompressedTexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] T10[,,] data) where T10 : struct
			{
				fixed (T10* ptr = ref (data != null && data.Length != 0) ? ref data[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C58 RID: 15448 RVA: 0x0009E92C File Offset: 0x0009CB2C
			public unsafe static void CompressedTexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, int imageSize, [In] [Out] ref T10 data) where T10 : struct
			{
				fixed (T10* ptr = &data)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, imageSize, ptr, GL.EntryPoints[44]);
				}
			}

			// Token: 0x06003C59 RID: 15449 RVA: 0x0009E95C File Offset: 0x0009CB5C
			[Obsolete("Use strongly-typed overload instead")]
			public static void CopyTexSubImage3D(All target, int level, int xoffset, int yoffset, int zoffset, int x, int y, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, xoffset, yoffset, zoffset, x, y, width, height, GL.EntryPoints[49]);
			}

			// Token: 0x06003C5A RID: 15450 RVA: 0x0009E984 File Offset: 0x0009CB84
			public static void CopyTexSubImage3D(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int x, int y, int width, int height)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32), target, level, xoffset, yoffset, zoffset, x, y, width, height, GL.EntryPoints[49]);
			}

			// Token: 0x06003C5B RID: 15451 RVA: 0x0009E9AC File Offset: 0x0009CBAC
			[CLSCompliant(false)]
			public static void DeleteVertexArray(int arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref arrays, GL.EntryPoints[77]);
			}

			// Token: 0x06003C5C RID: 15452 RVA: 0x0009E9C0 File Offset: 0x0009CBC0
			[CLSCompliant(false)]
			public static void DeleteVertexArray(uint arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), 1, ref arrays, GL.EntryPoints[77]);
			}

			// Token: 0x06003C5D RID: 15453 RVA: 0x0009E9D4 File Offset: 0x0009CBD4
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, int[] arrays)
			{
				fixed (int* ptr = ref (arrays != null && arrays.Length != 0) ? ref arrays[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[77]);
				}
			}

			// Token: 0x06003C5E RID: 15454 RVA: 0x0009EA08 File Offset: 0x0009CC08
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, ref int arrays)
			{
				fixed (int* ptr = &arrays)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[77]);
				}
			}

			// Token: 0x06003C5F RID: 15455 RVA: 0x0009EA28 File Offset: 0x0009CC28
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, int* arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, arrays, GL.EntryPoints[77]);
			}

			// Token: 0x06003C60 RID: 15456 RVA: 0x0009EA3C File Offset: 0x0009CC3C
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, uint[] arrays)
			{
				fixed (uint* ptr = ref (arrays != null && arrays.Length != 0) ? ref arrays[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[77]);
				}
			}

			// Token: 0x06003C61 RID: 15457 RVA: 0x0009EA70 File Offset: 0x0009CC70
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, ref uint arrays)
			{
				fixed (uint* ptr = &arrays)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[77]);
				}
			}

			// Token: 0x06003C62 RID: 15458 RVA: 0x0009EA90 File Offset: 0x0009CC90
			[CLSCompliant(false)]
			public unsafe static void DeleteVertexArrays(int n, uint* arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, arrays, GL.EntryPoints[77]);
			}

			// Token: 0x06003C63 RID: 15459 RVA: 0x0009EAA4 File Offset: 0x0009CCA4
			public static void EGLImageTargetRenderbufferStorage(All target, IntPtr image)
			{
				calli(System.Void(System.Int32,System.IntPtr), target, image, GL.EntryPoints[98]);
			}

			// Token: 0x06003C64 RID: 15460 RVA: 0x0009EAB8 File Offset: 0x0009CCB8
			public static void EGLImageTargetTexture2D(All target, IntPtr image)
			{
				calli(System.Void(System.Int32,System.IntPtr), target, image, GL.EntryPoints[99]);
			}

			// Token: 0x06003C65 RID: 15461 RVA: 0x0009EACC File Offset: 0x0009CCCC
			[CLSCompliant(false)]
			public static void FramebufferTexture3D(All target, All attachment, All textarget, int texture, int level, int zoffset)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, zoffset, GL.EntryPoints[129]);
			}

			// Token: 0x06003C66 RID: 15462 RVA: 0x0009EAE8 File Offset: 0x0009CCE8
			[CLSCompliant(false)]
			public static void FramebufferTexture3D(All target, All attachment, All textarget, uint texture, int level, int zoffset)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.UInt32,System.Int32,System.Int32), target, attachment, textarget, texture, level, zoffset, GL.EntryPoints[129]);
			}

			// Token: 0x06003C67 RID: 15463 RVA: 0x0009EB04 File Offset: 0x0009CD04
			[CLSCompliant(false)]
			public static int GenVertexArray()
			{
				int result;
				calli(System.Void(System.Int32,System.UInt32*), 1, ref result, GL.EntryPoints[141]);
				return result;
			}

			// Token: 0x06003C68 RID: 15464 RVA: 0x0009EB28 File Offset: 0x0009CD28
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, [Out] int[] arrays)
			{
				fixed (int* ptr = ref (arrays != null && arrays.Length != 0) ? ref arrays[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[141]);
				}
			}

			// Token: 0x06003C69 RID: 15465 RVA: 0x0009EB5C File Offset: 0x0009CD5C
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, out int arrays)
			{
				fixed (int* ptr = &arrays)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[141]);
				}
			}

			// Token: 0x06003C6A RID: 15466 RVA: 0x0009EB80 File Offset: 0x0009CD80
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, [Out] int* arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, arrays, GL.EntryPoints[141]);
			}

			// Token: 0x06003C6B RID: 15467 RVA: 0x0009EB94 File Offset: 0x0009CD94
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, [Out] uint[] arrays)
			{
				fixed (uint* ptr = ref (arrays != null && arrays.Length != 0) ? ref arrays[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[141]);
				}
			}

			// Token: 0x06003C6C RID: 15468 RVA: 0x0009EBC8 File Offset: 0x0009CDC8
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, out uint arrays)
			{
				fixed (uint* ptr = &arrays)
				{
					calli(System.Void(System.Int32,System.UInt32*), n, ptr, GL.EntryPoints[141]);
				}
			}

			// Token: 0x06003C6D RID: 15469 RVA: 0x0009EBEC File Offset: 0x0009CDEC
			[CLSCompliant(false)]
			public unsafe static void GenVertexArrays(int n, [Out] uint* arrays)
			{
				calli(System.Void(System.Int32,System.UInt32*), n, arrays, GL.EntryPoints[141]);
			}

			// Token: 0x06003C6E RID: 15470 RVA: 0x0009EC00 File Offset: 0x0009CE00
			[Obsolete("Use strongly-typed overload instead")]
			public static void GetBufferPointer(All target, All pname, [Out] IntPtr @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, @params, GL.EntryPoints[148]);
			}

			// Token: 0x06003C6F RID: 15471 RVA: 0x0009EC18 File Offset: 0x0009CE18
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetBufferPointer<T2>(All target, All pname, [In] [Out] T2[] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C70 RID: 15472 RVA: 0x0009EC50 File Offset: 0x0009CE50
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetBufferPointer<T2>(All target, All pname, [In] [Out] T2[,] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C71 RID: 15473 RVA: 0x0009EC8C File Offset: 0x0009CE8C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetBufferPointer<T2>(All target, All pname, [In] [Out] T2[,,] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C72 RID: 15474 RVA: 0x0009ECC8 File Offset: 0x0009CEC8
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void GetBufferPointer<T2>(All target, All pname, [In] [Out] ref T2 @params) where T2 : struct
			{
				fixed (T2* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C73 RID: 15475 RVA: 0x0009ECEC File Offset: 0x0009CEEC
			public static void GetBufferPointer(BufferTarget target, BufferPointer pname, [Out] IntPtr @params)
			{
				calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, @params, GL.EntryPoints[148]);
			}

			// Token: 0x06003C74 RID: 15476 RVA: 0x0009ED04 File Offset: 0x0009CF04
			[CLSCompliant(false)]
			public unsafe static void GetBufferPointer<T2>(BufferTarget target, BufferPointer pname, [In] [Out] T2[] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C75 RID: 15477 RVA: 0x0009ED3C File Offset: 0x0009CF3C
			[CLSCompliant(false)]
			public unsafe static void GetBufferPointer<T2>(BufferTarget target, BufferPointer pname, [In] [Out] T2[,] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C76 RID: 15478 RVA: 0x0009ED78 File Offset: 0x0009CF78
			[CLSCompliant(false)]
			public unsafe static void GetBufferPointer<T2>(BufferTarget target, BufferPointer pname, [In] [Out] T2[,,] @params) where T2 : struct
			{
				fixed (T2* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C77 RID: 15479 RVA: 0x0009EDB4 File Offset: 0x0009CFB4
			public unsafe static void GetBufferPointer<T2>(BufferTarget target, BufferPointer pname, [In] [Out] ref T2 @params) where T2 : struct
			{
				fixed (T2* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.Int32,System.IntPtr), target, pname, ptr, GL.EntryPoints[148]);
				}
			}

			// Token: 0x06003C78 RID: 15480 RVA: 0x0009EDD8 File Offset: 0x0009CFD8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary(int program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [Out] IntPtr binary)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr3, binary, GL.EntryPoints[182]);
					}
				}
			}

			// Token: 0x06003C79 RID: 15481 RVA: 0x0009EE28 File Offset: 0x0009D028
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C7A RID: 15482 RVA: 0x0009EE8C File Offset: 0x0009D08C
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C7B RID: 15483 RVA: 0x0009EEF4 File Offset: 0x0009D0F4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C7C RID: 15484 RVA: 0x0009EF60 File Offset: 0x0009D160
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = &binary)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C7D RID: 15485 RVA: 0x0009EFB0 File Offset: 0x0009D1B0
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary(int program, int bufSize, out int length, out All binaryFormat, [Out] IntPtr binary)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr3, binary, GL.EntryPoints[182]);
					}
				}
			}

			// Token: 0x06003C7E RID: 15486 RVA: 0x0009EFDC File Offset: 0x0009D1DC
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C7F RID: 15487 RVA: 0x0009F01C File Offset: 0x0009D21C
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C80 RID: 15488 RVA: 0x0009F060 File Offset: 0x0009D260
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C81 RID: 15489 RVA: 0x0009F0A8 File Offset: 0x0009D2A8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, out int length, out All binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = &binary)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C82 RID: 15490 RVA: 0x0009F0D4 File Offset: 0x0009D2D4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary(int program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [Out] IntPtr binary)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, binary, GL.EntryPoints[182]);
			}

			// Token: 0x06003C83 RID: 15491 RVA: 0x0009F0EC File Offset: 0x0009D2EC
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C84 RID: 15492 RVA: 0x0009F128 File Offset: 0x0009D328
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C85 RID: 15493 RVA: 0x0009F168 File Offset: 0x0009D368
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C86 RID: 15494 RVA: 0x0009F1A8 File Offset: 0x0009D3A8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(int program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (T4* ptr = &binary)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C87 RID: 15495 RVA: 0x0009F1D0 File Offset: 0x0009D3D0
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary(uint program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [Out] IntPtr binary)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr3, binary, GL.EntryPoints[182]);
					}
				}
			}

			// Token: 0x06003C88 RID: 15496 RVA: 0x0009F220 File Offset: 0x0009D420
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C89 RID: 15497 RVA: 0x0009F284 File Offset: 0x0009D484
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C8A RID: 15498 RVA: 0x0009F2EC File Offset: 0x0009D4EC
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C8B RID: 15499 RVA: 0x0009F358 File Offset: 0x0009D558
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int[] length, [Out] All[] binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = ref (binaryFormat != null && binaryFormat.Length != 0) ? ref binaryFormat[0] : ref *null)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = &binary)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C8C RID: 15500 RVA: 0x0009F3A8 File Offset: 0x0009D5A8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary(uint program, int bufSize, out int length, out All binaryFormat, [Out] IntPtr binary)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr3, binary, GL.EntryPoints[182]);
					}
				}
			}

			// Token: 0x06003C8D RID: 15501 RVA: 0x0009F3D4 File Offset: 0x0009D5D4
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C8E RID: 15502 RVA: 0x0009F414 File Offset: 0x0009D614
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C8F RID: 15503 RVA: 0x0009F458 File Offset: 0x0009D658
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, out int length, out All binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C90 RID: 15504 RVA: 0x0009F4A0 File Offset: 0x0009D6A0
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, out int length, out All binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					fixed (All* ptr3 = &binaryFormat)
					{
						All* ptr4 = ptr3;
						fixed (T4* ptr5 = &binary)
						{
							calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, ptr2, ptr4, ptr5, GL.EntryPoints[182]);
						}
					}
				}
			}

			// Token: 0x06003C91 RID: 15505 RVA: 0x0009F4CC File Offset: 0x0009D6CC
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary(uint program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [Out] IntPtr binary)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, binary, GL.EntryPoints[182]);
			}

			// Token: 0x06003C92 RID: 15506 RVA: 0x0009F4E4 File Offset: 0x0009D6E4
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C93 RID: 15507 RVA: 0x0009F520 File Offset: 0x0009D720
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[,] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C94 RID: 15508 RVA: 0x0009F560 File Offset: 0x0009D760
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] T4[,,] binary) where T4 : struct
			{
				fixed (T4* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C95 RID: 15509 RVA: 0x0009F5A0 File Offset: 0x0009D7A0
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void GetProgramBinary<T4>(uint program, int bufSize, [Out] int* length, [Out] All* binaryFormat, [In] [Out] ref T4 binary) where T4 : struct
			{
				fixed (T4* ptr = &binary)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.Int32*,System.IntPtr), program, bufSize, length, binaryFormat, ptr, GL.EntryPoints[182]);
				}
			}

			// Token: 0x06003C96 RID: 15510 RVA: 0x0009F5C8 File Offset: 0x0009D7C8
			[CLSCompliant(false)]
			public static bool IsVertexArray(int array)
			{
				return calli(System.Byte(System.UInt32), array, GL.EntryPoints[226]);
			}

			// Token: 0x06003C97 RID: 15511 RVA: 0x0009F5DC File Offset: 0x0009D7DC
			[CLSCompliant(false)]
			public static bool IsVertexArray(uint array)
			{
				return calli(System.Byte(System.UInt32), array, GL.EntryPoints[226]);
			}

			// Token: 0x06003C98 RID: 15512 RVA: 0x0009F5F0 File Offset: 0x0009D7F0
			public static IntPtr MapBuffer(All target, All access)
			{
				return calli(System.IntPtr(System.Int32,System.Int32), target, access, GL.EntryPoints[230]);
			}

			// Token: 0x06003C99 RID: 15513 RVA: 0x0009F604 File Offset: 0x0009D804
			public static void MinSampleShading(float value)
			{
				calli(System.Void(System.Single), value, GL.EntryPoints[232]);
			}

			// Token: 0x06003C9A RID: 15514 RVA: 0x0009F618 File Offset: 0x0009D818
			[CLSCompliant(false)]
			public static void ProgramBinary(int program, All binaryFormat, IntPtr binary, int length)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, binary, length, GL.EntryPoints[246]);
			}

			// Token: 0x06003C9B RID: 15515 RVA: 0x0009F630 File Offset: 0x0009D830
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(int program, All binaryFormat, [In] [Out] T2[] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003C9C RID: 15516 RVA: 0x0009F668 File Offset: 0x0009D868
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(int program, All binaryFormat, [In] [Out] T2[,] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003C9D RID: 15517 RVA: 0x0009F6A4 File Offset: 0x0009D8A4
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(int program, All binaryFormat, [In] [Out] T2[,,] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003C9E RID: 15518 RVA: 0x0009F6E0 File Offset: 0x0009D8E0
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(int program, All binaryFormat, [In] [Out] ref T2 binary, int length) where T2 : struct
			{
				fixed (T2* ptr = &binary)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003C9F RID: 15519 RVA: 0x0009F704 File Offset: 0x0009D904
			[CLSCompliant(false)]
			public static void ProgramBinary(uint program, All binaryFormat, IntPtr binary, int length)
			{
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, binary, length, GL.EntryPoints[246]);
			}

			// Token: 0x06003CA0 RID: 15520 RVA: 0x0009F71C File Offset: 0x0009D91C
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(uint program, All binaryFormat, [In] [Out] T2[] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003CA1 RID: 15521 RVA: 0x0009F754 File Offset: 0x0009D954
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(uint program, All binaryFormat, [In] [Out] T2[,] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003CA2 RID: 15522 RVA: 0x0009F790 File Offset: 0x0009D990
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(uint program, All binaryFormat, [In] [Out] T2[,,] binary, int length) where T2 : struct
			{
				fixed (T2* ptr = ref (binary != null && binary.Length != 0) ? ref binary[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003CA3 RID: 15523 RVA: 0x0009F7CC File Offset: 0x0009D9CC
			[CLSCompliant(false)]
			public unsafe static void ProgramBinary<T2>(uint program, All binaryFormat, [In] [Out] ref T2 binary, int length) where T2 : struct
			{
				fixed (T2* ptr = &binary)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32), program, binaryFormat, ptr, length, GL.EntryPoints[246]);
				}
			}

			// Token: 0x06003CA4 RID: 15524 RVA: 0x0009F7F0 File Offset: 0x0009D9F0
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexImage3D(All target, int level, All internalformat, int width, int height, int depth, int border, All format, All type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, pixels, GL.EntryPoints[316]);
			}

			// Token: 0x06003CA5 RID: 15525 RVA: 0x0009F820 File Offset: 0x0009DA20
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(All target, int level, All internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CA6 RID: 15526 RVA: 0x0009F864 File Offset: 0x0009DA64
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(All target, int level, All internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CA7 RID: 15527 RVA: 0x0009F8AC File Offset: 0x0009DAAC
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(All target, int level, All internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[,,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CA8 RID: 15528 RVA: 0x0009F8F8 File Offset: 0x0009DAF8
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(All target, int level, All internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] ref T9 pixels) where T9 : struct
			{
				fixed (T9* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CA9 RID: 15529 RVA: 0x0009F928 File Offset: 0x0009DB28
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexImage3D(All target, int level, int internalformat, int width, int height, int depth, int border, All format, All type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, pixels, GL.EntryPoints[316]);
			}

			// Token: 0x06003CAA RID: 15530 RVA: 0x0009F958 File Offset: 0x0009DB58
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(All target, int level, int internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CAB RID: 15531 RVA: 0x0009F99C File Offset: 0x0009DB9C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(All target, int level, int internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CAC RID: 15532 RVA: 0x0009F9E4 File Offset: 0x0009DBE4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(All target, int level, int internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] T9[,,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CAD RID: 15533 RVA: 0x0009FA30 File Offset: 0x0009DC30
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(All target, int level, int internalformat, int width, int height, int depth, int border, All format, All type, [In] [Out] ref T9 pixels) where T9 : struct
			{
				fixed (T9* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CAE RID: 15534 RVA: 0x0009FA60 File Offset: 0x0009DC60
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexImage3D(TextureTarget3d target, int level, int internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, pixels, GL.EntryPoints[316]);
			}

			// Token: 0x06003CAF RID: 15535 RVA: 0x0009FA90 File Offset: 0x0009DC90
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, int internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB0 RID: 15536 RVA: 0x0009FAD4 File Offset: 0x0009DCD4
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, int internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB1 RID: 15537 RVA: 0x0009FB1C File Offset: 0x0009DD1C
			[Obsolete("Use strongly-typed overload instead")]
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, int internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[,,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB2 RID: 15538 RVA: 0x0009FB68 File Offset: 0x0009DD68
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, int internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] ref T9 pixels) where T9 : struct
			{
				fixed (T9* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB3 RID: 15539 RVA: 0x0009FB98 File Offset: 0x0009DD98
			public static void TexImage3D(TextureTarget3d target, int level, TextureComponentCount internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, pixels, GL.EntryPoints[316]);
			}

			// Token: 0x06003CB4 RID: 15540 RVA: 0x0009FBC8 File Offset: 0x0009DDC8
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, TextureComponentCount internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB5 RID: 15541 RVA: 0x0009FC0C File Offset: 0x0009DE0C
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, TextureComponentCount internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB6 RID: 15542 RVA: 0x0009FC54 File Offset: 0x0009DE54
			[CLSCompliant(false)]
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, TextureComponentCount internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] T9[,,] pixels) where T9 : struct
			{
				fixed (T9* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB7 RID: 15543 RVA: 0x0009FCA0 File Offset: 0x0009DEA0
			public unsafe static void TexImage3D<T9>(TextureTarget3d target, int level, TextureComponentCount internalformat, int width, int height, int depth, int border, PixelFormat format, PixelType type, [In] [Out] ref T9 pixels) where T9 : struct
			{
				fixed (T9* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, internalformat, width, height, depth, border, format, type, ptr, GL.EntryPoints[316]);
				}
			}

			// Token: 0x06003CB8 RID: 15544 RVA: 0x0009FCD0 File Offset: 0x0009DED0
			public static void TexStorage3DMultisample(All target, int samples, All internalformat, int width, int height, int depth, bool fixedsamplelocations)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Boolean), target, samples, internalformat, width, height, depth, fixedsamplelocations, GL.EntryPoints[326]);
			}

			// Token: 0x06003CB9 RID: 15545 RVA: 0x0009FCF8 File Offset: 0x0009DEF8
			[Obsolete("Use strongly-typed overload instead")]
			public static void TexSubImage3D(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, pixels, GL.EntryPoints[328]);
			}

			// Token: 0x06003CBA RID: 15546 RVA: 0x0009FD28 File Offset: 0x0009DF28
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CBB RID: 15547 RVA: 0x0009FD70 File Offset: 0x0009DF70
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CBC RID: 15548 RVA: 0x0009FDBC File Offset: 0x0009DFBC
			[CLSCompliant(false)]
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,,] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CBD RID: 15549 RVA: 0x0009FE08 File Offset: 0x0009E008
			[Obsolete("Use strongly-typed overload instead")]
			public unsafe static void TexSubImage3D<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] ref T10 pixels) where T10 : struct
			{
				fixed (T10* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CBE RID: 15550 RVA: 0x0009FE3C File Offset: 0x0009E03C
			public static void TexSubImage3D(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, IntPtr pixels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, pixels, GL.EntryPoints[328]);
			}

			// Token: 0x06003CBF RID: 15551 RVA: 0x0009FE6C File Offset: 0x0009E06C
			[CLSCompliant(false)]
			public unsafe static void TexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CC0 RID: 15552 RVA: 0x0009FEB4 File Offset: 0x0009E0B4
			[CLSCompliant(false)]
			public unsafe static void TexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CC1 RID: 15553 RVA: 0x0009FF00 File Offset: 0x0009E100
			[CLSCompliant(false)]
			public unsafe static void TexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,,] pixels) where T10 : struct
			{
				fixed (T10* ptr = ref (pixels != null && pixels.Length != 0) ? ref pixels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CC2 RID: 15554 RVA: 0x0009FF4C File Offset: 0x0009E14C
			public unsafe static void TexSubImage3D<T10>(TextureTarget3d target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] ref T10 pixels) where T10 : struct
			{
				fixed (T10* ptr = &pixels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[328]);
				}
			}

			// Token: 0x06003CC3 RID: 15555 RVA: 0x0009FF80 File Offset: 0x0009E180
			[Obsolete("Use strongly-typed overload instead")]
			public static bool UnmapBuffer(All target)
			{
				return calli(System.Byte(System.Int32), target, GL.EntryPoints[358]);
			}

			// Token: 0x06003CC4 RID: 15556 RVA: 0x0009FF94 File Offset: 0x0009E194
			public static bool UnmapBuffer(BufferTarget target)
			{
				return calli(System.Byte(System.Int32), target, GL.EntryPoints[358]);
			}
		}

		// Token: 0x0200050D RID: 1293
		public static class Qcom
		{
			// Token: 0x06003CC5 RID: 15557 RVA: 0x0009FFA8 File Offset: 0x0009E1A8
			public static void AlphaFunc(All func, float @ref)
			{
				calli(System.Void(System.Int32,System.Single), func, @ref, GL.EntryPoints[3]);
			}

			// Token: 0x06003CC6 RID: 15558 RVA: 0x0009FFB8 File Offset: 0x0009E1B8
			[CLSCompliant(false)]
			public static void DisableDriverControl(int driverControl)
			{
				calli(System.Void(System.UInt32), driverControl, GL.EntryPoints[83]);
			}

			// Token: 0x06003CC7 RID: 15559 RVA: 0x0009FFC8 File Offset: 0x0009E1C8
			[CLSCompliant(false)]
			public static void DisableDriverControl(uint driverControl)
			{
				calli(System.Void(System.UInt32), driverControl, GL.EntryPoints[83]);
			}

			// Token: 0x06003CC8 RID: 15560 RVA: 0x0009FFD8 File Offset: 0x0009E1D8
			[CLSCompliant(false)]
			public static void EnableDriverControl(int driverControl)
			{
				calli(System.Void(System.UInt32), driverControl, GL.EntryPoints[101]);
			}

			// Token: 0x06003CC9 RID: 15561 RVA: 0x0009FFE8 File Offset: 0x0009E1E8
			[CLSCompliant(false)]
			public static void EnableDriverControl(uint driverControl)
			{
				calli(System.Void(System.UInt32), driverControl, GL.EntryPoints[101]);
			}

			// Token: 0x06003CCA RID: 15562 RVA: 0x0009FFF8 File Offset: 0x0009E1F8
			[CLSCompliant(false)]
			public static void EndTiling(int preserveMask)
			{
				calli(System.Void(System.UInt32), preserveMask, GL.EntryPoints[107]);
			}

			// Token: 0x06003CCB RID: 15563 RVA: 0x000A0008 File Offset: 0x0009E208
			[CLSCompliant(false)]
			public static void EndTiling(uint preserveMask)
			{
				calli(System.Void(System.UInt32), preserveMask, GL.EntryPoints[107]);
			}

			// Token: 0x06003CCC RID: 15564 RVA: 0x000A0018 File Offset: 0x0009E218
			public static void ExtGetBufferPointer(All target, [Out] IntPtr @params)
			{
				calli(System.Void(System.Int32,System.IntPtr), target, @params, GL.EntryPoints[108]);
			}

			// Token: 0x06003CCD RID: 15565 RVA: 0x000A002C File Offset: 0x0009E22C
			[CLSCompliant(false)]
			public unsafe static void ExtGetBufferPointer<T1>(All target, [In] [Out] T1[] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), target, ptr, GL.EntryPoints[108]);
				}
			}

			// Token: 0x06003CCE RID: 15566 RVA: 0x000A0060 File Offset: 0x0009E260
			[CLSCompliant(false)]
			public unsafe static void ExtGetBufferPointer<T1>(All target, [In] [Out] T1[,] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), target, ptr, GL.EntryPoints[108]);
				}
			}

			// Token: 0x06003CCF RID: 15567 RVA: 0x000A0098 File Offset: 0x0009E298
			[CLSCompliant(false)]
			public unsafe static void ExtGetBufferPointer<T1>(All target, [In] [Out] T1[,,] @params) where T1 : struct
			{
				fixed (T1* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.IntPtr), target, ptr, GL.EntryPoints[108]);
				}
			}

			// Token: 0x06003CD0 RID: 15568 RVA: 0x000A00D0 File Offset: 0x0009E2D0
			public unsafe static void ExtGetBufferPointer<T1>(All target, [In] [Out] ref T1 @params) where T1 : struct
			{
				fixed (T1* ptr = &@params)
				{
					calli(System.Void(System.Int32,System.IntPtr), target, ptr, GL.EntryPoints[108]);
				}
			}

			// Token: 0x06003CD1 RID: 15569 RVA: 0x000A00F0 File Offset: 0x0009E2F0
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetBuffers([Out] int[] buffers, int maxBuffers, [Out] int[] numBuffers)
			{
				fixed (int* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numBuffers != null && numBuffers.Length != 0) ? ref numBuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD2 RID: 15570 RVA: 0x000A0138 File Offset: 0x0009E338
			[CLSCompliant(false)]
			public unsafe static void ExtGetBuffers([Out] int[] buffers, int maxBuffers, out int numBuffers)
			{
				fixed (int* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numBuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD3 RID: 15571 RVA: 0x000A0170 File Offset: 0x0009E370
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetBuffers(out int buffers, int maxBuffers, out int numBuffers)
			{
				fixed (int* ptr = &buffers)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numBuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD4 RID: 15572 RVA: 0x000A0194 File Offset: 0x0009E394
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetBuffers([Out] int* buffers, int maxBuffers, [Out] int* numBuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), buffers, maxBuffers, numBuffers, GL.EntryPoints[109]);
			}

			// Token: 0x06003CD5 RID: 15573 RVA: 0x000A01A8 File Offset: 0x0009E3A8
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetBuffers([Out] uint[] buffers, int maxBuffers, [Out] int[] numBuffers)
			{
				fixed (uint* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numBuffers != null && numBuffers.Length != 0) ? ref numBuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD6 RID: 15574 RVA: 0x000A01F0 File Offset: 0x0009E3F0
			[CLSCompliant(false)]
			public unsafe static void ExtGetBuffers([Out] uint[] buffers, int maxBuffers, out int numBuffers)
			{
				fixed (uint* ptr = ref (buffers != null && buffers.Length != 0) ? ref buffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numBuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD7 RID: 15575 RVA: 0x000A0228 File Offset: 0x0009E428
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetBuffers(out uint buffers, int maxBuffers, out int numBuffers)
			{
				fixed (uint* ptr = &buffers)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numBuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxBuffers, ptr3, GL.EntryPoints[109]);
					}
				}
			}

			// Token: 0x06003CD8 RID: 15576 RVA: 0x000A024C File Offset: 0x0009E44C
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetBuffers([Out] uint* buffers, int maxBuffers, [Out] int* numBuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), buffers, maxBuffers, numBuffers, GL.EntryPoints[109]);
			}

			// Token: 0x06003CD9 RID: 15577 RVA: 0x000A0260 File Offset: 0x0009E460
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetFramebuffers([Out] int[] framebuffers, int maxFramebuffers, [Out] int[] numFramebuffers)
			{
				fixed (int* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numFramebuffers != null && numFramebuffers.Length != 0) ? ref numFramebuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CDA RID: 15578 RVA: 0x000A02A8 File Offset: 0x0009E4A8
			[CLSCompliant(false)]
			public unsafe static void ExtGetFramebuffers([Out] int[] framebuffers, int maxFramebuffers, out int numFramebuffers)
			{
				fixed (int* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numFramebuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CDB RID: 15579 RVA: 0x000A02E0 File Offset: 0x0009E4E0
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetFramebuffers(out int framebuffers, int maxFramebuffers, out int numFramebuffers)
			{
				fixed (int* ptr = &framebuffers)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numFramebuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CDC RID: 15580 RVA: 0x000A0304 File Offset: 0x0009E504
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetFramebuffers([Out] int* framebuffers, int maxFramebuffers, [Out] int* numFramebuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), framebuffers, maxFramebuffers, numFramebuffers, GL.EntryPoints[110]);
			}

			// Token: 0x06003CDD RID: 15581 RVA: 0x000A0318 File Offset: 0x0009E518
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetFramebuffers([Out] uint[] framebuffers, int maxFramebuffers, [Out] int[] numFramebuffers)
			{
				fixed (uint* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numFramebuffers != null && numFramebuffers.Length != 0) ? ref numFramebuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CDE RID: 15582 RVA: 0x000A0360 File Offset: 0x0009E560
			[CLSCompliant(false)]
			public unsafe static void ExtGetFramebuffers([Out] uint[] framebuffers, int maxFramebuffers, out int numFramebuffers)
			{
				fixed (uint* ptr = ref (framebuffers != null && framebuffers.Length != 0) ? ref framebuffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numFramebuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CDF RID: 15583 RVA: 0x000A0398 File Offset: 0x0009E598
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetFramebuffers(out uint framebuffers, int maxFramebuffers, out int numFramebuffers)
			{
				fixed (uint* ptr = &framebuffers)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numFramebuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxFramebuffers, ptr3, GL.EntryPoints[110]);
					}
				}
			}

			// Token: 0x06003CE0 RID: 15584 RVA: 0x000A03BC File Offset: 0x0009E5BC
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetFramebuffers([Out] uint* framebuffers, int maxFramebuffers, [Out] int* numFramebuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), framebuffers, maxFramebuffers, numFramebuffers, GL.EntryPoints[110]);
			}

			// Token: 0x06003CE1 RID: 15585 RVA: 0x000A03D0 File Offset: 0x0009E5D0
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(int program, All shadertype, [Out] StringBuilder source, [Out] int[] length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr2, ptr, GL.EntryPoints[111]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003CE2 RID: 15586 RVA: 0x000A041C File Offset: 0x0009E61C
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(int program, All shadertype, [Out] StringBuilder source, out int length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = &length)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr2, ptr, GL.EntryPoints[111]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003CE3 RID: 15587 RVA: 0x000A0458 File Offset: 0x0009E658
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(int program, All shadertype, [Out] StringBuilder source, [Out] int* length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr, length, GL.EntryPoints[111]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003CE4 RID: 15588 RVA: 0x000A0490 File Offset: 0x0009E690
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(uint program, All shadertype, [Out] StringBuilder source, [Out] int[] length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr2, ptr, GL.EntryPoints[111]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003CE5 RID: 15589 RVA: 0x000A04DC File Offset: 0x0009E6DC
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(uint program, All shadertype, [Out] StringBuilder source, out int length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				IntPtr intPtr2 = intPtr;
				fixed (int* ptr = &length)
				{
					calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr2, ptr, GL.EntryPoints[111]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003CE6 RID: 15590 RVA: 0x000A0518 File Offset: 0x0009E718
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgramBinarySource(uint program, All shadertype, [Out] StringBuilder source, [Out] int* length)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)source.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.IntPtr,System.Int32*), program, shadertype, intPtr, length, GL.EntryPoints[111]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, source);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003CE7 RID: 15591 RVA: 0x000A0550 File Offset: 0x0009E750
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetProgram([Out] int[] programs, int maxPrograms, [Out] int[] numPrograms)
			{
				fixed (int* ptr = ref (programs != null && programs.Length != 0) ? ref programs[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numPrograms != null && numPrograms.Length != 0) ? ref numPrograms[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CE8 RID: 15592 RVA: 0x000A0598 File Offset: 0x0009E798
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgram([Out] int[] programs, int maxPrograms, out int numPrograms)
			{
				fixed (int* ptr = ref (programs != null && programs.Length != 0) ? ref programs[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numPrograms)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CE9 RID: 15593 RVA: 0x000A05D0 File Offset: 0x0009E7D0
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetProgram(out int programs, int maxPrograms, out int numPrograms)
			{
				fixed (int* ptr = &programs)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numPrograms)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CEA RID: 15594 RVA: 0x000A05F4 File Offset: 0x0009E7F4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgram([Out] int* programs, int maxPrograms, [Out] int* numPrograms)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), programs, maxPrograms, numPrograms, GL.EntryPoints[112]);
			}

			// Token: 0x06003CEB RID: 15595 RVA: 0x000A0608 File Offset: 0x0009E808
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetProgram([Out] uint[] programs, int maxPrograms, [Out] int[] numPrograms)
			{
				fixed (uint* ptr = ref (programs != null && programs.Length != 0) ? ref programs[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numPrograms != null && numPrograms.Length != 0) ? ref numPrograms[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CEC RID: 15596 RVA: 0x000A0650 File Offset: 0x0009E850
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgram([Out] uint[] programs, int maxPrograms, out int numPrograms)
			{
				fixed (uint* ptr = ref (programs != null && programs.Length != 0) ? ref programs[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numPrograms)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CED RID: 15597 RVA: 0x000A0688 File Offset: 0x0009E888
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetProgram(out uint programs, int maxPrograms, out int numPrograms)
			{
				fixed (uint* ptr = &programs)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numPrograms)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxPrograms, ptr3, GL.EntryPoints[112]);
					}
				}
			}

			// Token: 0x06003CEE RID: 15598 RVA: 0x000A06AC File Offset: 0x0009E8AC
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetProgram([Out] uint* programs, int maxPrograms, [Out] int* numPrograms)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), programs, maxPrograms, numPrograms, GL.EntryPoints[112]);
			}

			// Token: 0x06003CEF RID: 15599 RVA: 0x000A06C0 File Offset: 0x0009E8C0
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetRenderbuffers([Out] int[] renderbuffers, int maxRenderbuffers, [Out] int[] numRenderbuffers)
			{
				fixed (int* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numRenderbuffers != null && numRenderbuffers.Length != 0) ? ref numRenderbuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF0 RID: 15600 RVA: 0x000A0708 File Offset: 0x0009E908
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers([Out] int[] renderbuffers, int maxRenderbuffers, out int numRenderbuffers)
			{
				fixed (int* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numRenderbuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF1 RID: 15601 RVA: 0x000A0740 File Offset: 0x0009E940
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers(out int renderbuffers, int maxRenderbuffers, out int numRenderbuffers)
			{
				fixed (int* ptr = &renderbuffers)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numRenderbuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF2 RID: 15602 RVA: 0x000A0764 File Offset: 0x0009E964
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers([Out] int* renderbuffers, int maxRenderbuffers, [Out] int* numRenderbuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), renderbuffers, maxRenderbuffers, numRenderbuffers, GL.EntryPoints[113]);
			}

			// Token: 0x06003CF3 RID: 15603 RVA: 0x000A0778 File Offset: 0x0009E978
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers([Out] uint[] renderbuffers, int maxRenderbuffers, [Out] int[] numRenderbuffers)
			{
				fixed (uint* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numRenderbuffers != null && numRenderbuffers.Length != 0) ? ref numRenderbuffers[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF4 RID: 15604 RVA: 0x000A07C0 File Offset: 0x0009E9C0
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers([Out] uint[] renderbuffers, int maxRenderbuffers, out int numRenderbuffers)
			{
				fixed (uint* ptr = ref (renderbuffers != null && renderbuffers.Length != 0) ? ref renderbuffers[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numRenderbuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF5 RID: 15605 RVA: 0x000A07F8 File Offset: 0x0009E9F8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetRenderbuffers(out uint renderbuffers, int maxRenderbuffers, out int numRenderbuffers)
			{
				fixed (uint* ptr = &renderbuffers)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numRenderbuffers)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxRenderbuffers, ptr3, GL.EntryPoints[113]);
					}
				}
			}

			// Token: 0x06003CF6 RID: 15606 RVA: 0x000A081C File Offset: 0x0009EA1C
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetRenderbuffers([Out] uint* renderbuffers, int maxRenderbuffers, [Out] int* numRenderbuffers)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), renderbuffers, maxRenderbuffers, numRenderbuffers, GL.EntryPoints[113]);
			}

			// Token: 0x06003CF7 RID: 15607 RVA: 0x000A0830 File Offset: 0x0009EA30
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders([Out] int[] shaders, int maxShaders, [Out] int[] numShaders)
			{
				fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numShaders != null && numShaders.Length != 0) ? ref numShaders[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CF8 RID: 15608 RVA: 0x000A0878 File Offset: 0x0009EA78
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders([Out] int[] shaders, int maxShaders, out int numShaders)
			{
				fixed (int* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numShaders)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CF9 RID: 15609 RVA: 0x000A08B0 File Offset: 0x0009EAB0
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders(out int shaders, int maxShaders, out int numShaders)
			{
				fixed (int* ptr = &shaders)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numShaders)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CFA RID: 15610 RVA: 0x000A08D4 File Offset: 0x0009EAD4
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders([Out] int* shaders, int maxShaders, [Out] int* numShaders)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), shaders, maxShaders, numShaders, GL.EntryPoints[114]);
			}

			// Token: 0x06003CFB RID: 15611 RVA: 0x000A08E8 File Offset: 0x0009EAE8
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders([Out] uint[] shaders, int maxShaders, [Out] int[] numShaders)
			{
				fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numShaders != null && numShaders.Length != 0) ? ref numShaders[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CFC RID: 15612 RVA: 0x000A0930 File Offset: 0x0009EB30
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders([Out] uint[] shaders, int maxShaders, out int numShaders)
			{
				fixed (uint* ptr = ref (shaders != null && shaders.Length != 0) ? ref shaders[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numShaders)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CFD RID: 15613 RVA: 0x000A0968 File Offset: 0x0009EB68
			[Obsolete("Use out overload instead")]
			[CLSCompliant(false)]
			public unsafe static void ExtGetShaders(out uint shaders, int maxShaders, out int numShaders)
			{
				fixed (uint* ptr = &shaders)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numShaders)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxShaders, ptr3, GL.EntryPoints[114]);
					}
				}
			}

			// Token: 0x06003CFE RID: 15614 RVA: 0x000A098C File Offset: 0x0009EB8C
			[CLSCompliant(false)]
			[Obsolete("Use out overload instead")]
			public unsafe static void ExtGetShaders([Out] uint* shaders, int maxShaders, [Out] int* numShaders)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), shaders, maxShaders, numShaders, GL.EntryPoints[114]);
			}

			// Token: 0x06003CFF RID: 15615 RVA: 0x000A09A0 File Offset: 0x0009EBA0
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(int texture, All face, int level, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, ptr, GL.EntryPoints[115]);
				}
			}

			// Token: 0x06003D00 RID: 15616 RVA: 0x000A09D8 File Offset: 0x0009EBD8
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(int texture, All face, int level, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, ptr, GL.EntryPoints[115]);
				}
			}

			// Token: 0x06003D01 RID: 15617 RVA: 0x000A09FC File Offset: 0x0009EBFC
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(int texture, All face, int level, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, @params, GL.EntryPoints[115]);
			}

			// Token: 0x06003D02 RID: 15618 RVA: 0x000A0A14 File Offset: 0x0009EC14
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(uint texture, All face, int level, All pname, [Out] int[] @params)
			{
				fixed (int* ptr = ref (@params != null && @params.Length != 0) ? ref @params[0] : ref *null)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, ptr, GL.EntryPoints[115]);
				}
			}

			// Token: 0x06003D03 RID: 15619 RVA: 0x000A0A4C File Offset: 0x0009EC4C
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(uint texture, All face, int level, All pname, out int @params)
			{
				fixed (int* ptr = &@params)
				{
					calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, ptr, GL.EntryPoints[115]);
				}
			}

			// Token: 0x06003D04 RID: 15620 RVA: 0x000A0A70 File Offset: 0x0009EC70
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexLevelParameter(uint texture, All face, int level, All pname, [Out] int* @params)
			{
				calli(System.Void(System.UInt32,System.Int32,System.Int32,System.Int32,System.Int32*), texture, face, level, pname, @params, GL.EntryPoints[115]);
			}

			// Token: 0x06003D05 RID: 15621 RVA: 0x000A0A88 File Offset: 0x0009EC88
			public static void ExtGetTexSubImage(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [Out] IntPtr texels)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, texels, GL.EntryPoints[116]);
			}

			// Token: 0x06003D06 RID: 15622 RVA: 0x000A0AB4 File Offset: 0x0009ECB4
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexSubImage<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[] texels) where T10 : struct
			{
				fixed (T10* ptr = ref (texels != null && texels.Length != 0) ? ref texels[0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[116]);
				}
			}

			// Token: 0x06003D07 RID: 15623 RVA: 0x000A0AF8 File Offset: 0x0009ECF8
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexSubImage<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,] texels) where T10 : struct
			{
				fixed (T10* ptr = ref (texels != null && texels.Length != 0) ? ref texels[0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[116]);
				}
			}

			// Token: 0x06003D08 RID: 15624 RVA: 0x000A0B40 File Offset: 0x0009ED40
			[CLSCompliant(false)]
			public unsafe static void ExtGetTexSubImage<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] T10[,,] texels) where T10 : struct
			{
				fixed (T10* ptr = ref (texels != null && texels.Length != 0) ? ref texels[0, 0, 0] : ref *null)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[116]);
				}
			}

			// Token: 0x06003D09 RID: 15625 RVA: 0x000A0B88 File Offset: 0x0009ED88
			public unsafe static void ExtGetTexSubImage<T10>(All target, int level, int xoffset, int yoffset, int zoffset, int width, int height, int depth, All format, All type, [In] [Out] ref T10 texels) where T10 : struct
			{
				fixed (T10* ptr = &texels)
				{
					calli(System.Void(System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.IntPtr), target, level, xoffset, yoffset, zoffset, width, height, depth, format, type, ptr, GL.EntryPoints[116]);
				}
			}

			// Token: 0x06003D0A RID: 15626 RVA: 0x000A0BB8 File Offset: 0x0009EDB8
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures([Out] int[] textures, int maxTextures, [Out] int[] numTextures)
			{
				fixed (int* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (numTextures != null && numTextures.Length != 0) ? ref numTextures[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxTextures, ptr3, GL.EntryPoints[117]);
					}
				}
			}

			// Token: 0x06003D0B RID: 15627 RVA: 0x000A0C00 File Offset: 0x0009EE00
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures(out int textures, int maxTextures, out int numTextures)
			{
				fixed (int* ptr = &textures)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &numTextures)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxTextures, ptr3, GL.EntryPoints[117]);
					}
				}
			}

			// Token: 0x06003D0C RID: 15628 RVA: 0x000A0C24 File Offset: 0x0009EE24
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures([Out] int* textures, int maxTextures, [Out] int* numTextures)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), textures, maxTextures, numTextures, GL.EntryPoints[117]);
			}

			// Token: 0x06003D0D RID: 15629 RVA: 0x000A0C38 File Offset: 0x0009EE38
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures([Out] uint[] textures, int maxTextures, [Out] int[] numTextures)
			{
				fixed (uint* ptr = ref (textures != null && textures.Length != 0) ? ref textures[0] : ref *null)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = ref (numTextures != null && numTextures.Length != 0) ? ref numTextures[0] : ref *null)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxTextures, ptr3, GL.EntryPoints[117]);
					}
				}
			}

			// Token: 0x06003D0E RID: 15630 RVA: 0x000A0C80 File Offset: 0x0009EE80
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures(out uint textures, int maxTextures, out int numTextures)
			{
				fixed (uint* ptr = &textures)
				{
					uint* ptr2 = ptr;
					fixed (int* ptr3 = &numTextures)
					{
						calli(System.Void(System.UInt32*,System.Int32,System.Int32*), ptr2, maxTextures, ptr3, GL.EntryPoints[117]);
					}
				}
			}

			// Token: 0x06003D0F RID: 15631 RVA: 0x000A0CA4 File Offset: 0x0009EEA4
			[CLSCompliant(false)]
			public unsafe static void ExtGetTextures([Out] uint* textures, int maxTextures, [Out] int* numTextures)
			{
				calli(System.Void(System.UInt32*,System.Int32,System.Int32*), textures, maxTextures, numTextures, GL.EntryPoints[117]);
			}

			// Token: 0x06003D10 RID: 15632 RVA: 0x000A0CB8 File Offset: 0x0009EEB8
			[CLSCompliant(false)]
			public static bool ExtIsProgramBinary(int program)
			{
				return calli(System.Byte(System.UInt32), program, GL.EntryPoints[118]);
			}

			// Token: 0x06003D11 RID: 15633 RVA: 0x000A0CC8 File Offset: 0x0009EEC8
			[CLSCompliant(false)]
			public static bool ExtIsProgramBinary(uint program)
			{
				return calli(System.Byte(System.UInt32), program, GL.EntryPoints[118]);
			}

			// Token: 0x06003D12 RID: 15634 RVA: 0x000A0CD8 File Offset: 0x0009EED8
			public static void ExtTexObjectStateOverride(All target, All pname, int param)
			{
				calli(System.Void(System.Int32,System.Int32,System.Int32), target, pname, param, GL.EntryPoints[119]);
			}

			// Token: 0x06003D13 RID: 15635 RVA: 0x000A0CEC File Offset: 0x0009EEEC
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl([Out] int[] num, int size, [Out] int[] driverControls)
			{
				fixed (int* ptr = ref (num != null && num.Length != 0) ? ref num[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = ref (driverControls != null && driverControls.Length != 0) ? ref driverControls[0] : ref *null)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, size, ptr3, GL.EntryPoints[151]);
					}
				}
			}

			// Token: 0x06003D14 RID: 15636 RVA: 0x000A0D38 File Offset: 0x0009EF38
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl([Out] int[] num, int size, [Out] uint[] driverControls)
			{
				fixed (int* ptr = ref (num != null && num.Length != 0) ? ref num[0] : ref *null)
				{
					int* ptr2 = ptr;
					fixed (uint* ptr3 = ref (driverControls != null && driverControls.Length != 0) ? ref driverControls[0] : ref *null)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, size, ptr3, GL.EntryPoints[151]);
					}
				}
			}

			// Token: 0x06003D15 RID: 15637 RVA: 0x000A0D84 File Offset: 0x0009EF84
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl(out int num, int size, out int driverControls)
			{
				fixed (int* ptr = &num)
				{
					int* ptr2 = ptr;
					fixed (int* ptr3 = &driverControls)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, size, ptr3, GL.EntryPoints[151]);
					}
				}
			}

			// Token: 0x06003D16 RID: 15638 RVA: 0x000A0DAC File Offset: 0x0009EFAC
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl(out int num, int size, out uint driverControls)
			{
				fixed (int* ptr = &num)
				{
					int* ptr2 = ptr;
					fixed (uint* ptr3 = &driverControls)
					{
						calli(System.Void(System.Int32*,System.Int32,System.UInt32*), ptr2, size, ptr3, GL.EntryPoints[151]);
					}
				}
			}

			// Token: 0x06003D17 RID: 15639 RVA: 0x000A0DD4 File Offset: 0x0009EFD4
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl([Out] int* num, int size, [Out] int* driverControls)
			{
				calli(System.Void(System.Int32*,System.Int32,System.UInt32*), num, size, driverControls, GL.EntryPoints[151]);
			}

			// Token: 0x06003D18 RID: 15640 RVA: 0x000A0DEC File Offset: 0x0009EFEC
			[CLSCompliant(false)]
			public unsafe static void GetDriverControl([Out] int* num, int size, [Out] uint* driverControls)
			{
				calli(System.Void(System.Int32*,System.Int32,System.UInt32*), num, size, driverControls, GL.EntryPoints[151]);
			}

			// Token: 0x06003D19 RID: 15641 RVA: 0x000A0E04 File Offset: 0x0009F004
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(int driverControl, int bufSize, [Out] int[] length, [Out] StringBuilder driverControlString)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, ptr2, intPtr, GL.EntryPoints[152]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003D1A RID: 15642 RVA: 0x000A0E54 File Offset: 0x0009F054
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(int driverControl, int bufSize, out int length, [Out] StringBuilder driverControlString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, ptr2, intPtr, GL.EntryPoints[152]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003D1B RID: 15643 RVA: 0x000A0E94 File Offset: 0x0009F094
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(int driverControl, int bufSize, [Out] int* length, [Out] StringBuilder driverControlString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, length, intPtr, GL.EntryPoints[152]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003D1C RID: 15644 RVA: 0x000A0ED0 File Offset: 0x0009F0D0
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(uint driverControl, int bufSize, [Out] int[] length, [Out] StringBuilder driverControlString)
			{
				fixed (int* ptr = ref (length != null && length.Length != 0) ? ref length[0] : ref *null)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, ptr2, intPtr, GL.EntryPoints[152]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003D1D RID: 15645 RVA: 0x000A0F20 File Offset: 0x0009F120
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(uint driverControl, int bufSize, out int length, [Out] StringBuilder driverControlString)
			{
				fixed (int* ptr = &length)
				{
					int* ptr2 = ptr;
					IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
					calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, ptr2, intPtr, GL.EntryPoints[152]);
					BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
					Marshal.FreeHGlobal(intPtr);
				}
			}

			// Token: 0x06003D1E RID: 15646 RVA: 0x000A0F60 File Offset: 0x0009F160
			[CLSCompliant(false)]
			public unsafe static void GetDriverControlString(uint driverControl, int bufSize, [Out] int* length, [Out] StringBuilder driverControlString)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)driverControlString.Capacity);
				calli(System.Void(System.UInt32,System.Int32,System.Int32*,System.IntPtr), driverControl, bufSize, length, intPtr, GL.EntryPoints[152]);
				BindingsBase.MarshalPtrToStringBuilder(intPtr, driverControlString);
				Marshal.FreeHGlobal(intPtr);
			}

			// Token: 0x06003D1F RID: 15647 RVA: 0x000A0F9C File Offset: 0x0009F19C
			[CLSCompliant(false)]
			public static void StartTiling(int x, int y, int width, int height, int preserveMask)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.UInt32,System.UInt32), x, y, width, height, preserveMask, GL.EntryPoints[305]);
			}

			// Token: 0x06003D20 RID: 15648 RVA: 0x000A0FB4 File Offset: 0x0009F1B4
			[CLSCompliant(false)]
			public static void StartTiling(uint x, uint y, uint width, uint height, uint preserveMask)
			{
				calli(System.Void(System.UInt32,System.UInt32,System.UInt32,System.UInt32,System.UInt32), x, y, width, height, preserveMask, GL.EntryPoints[305]);
			}
		}
	}
}
