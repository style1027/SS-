using System;
using System.Runtime.InteropServices;
using System.Security;

namespace OpenTK.Audio.OpenAL
{
	// Token: 0x02000577 RID: 1399
	public static class AL
	{
		// Token: 0x06004522 RID: 17698
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alEnable", ExactSpelling = true)]
		public static extern void Enable(ALCapability capability);

		// Token: 0x06004523 RID: 17699
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDisable", ExactSpelling = true)]
		public static extern void Disable(ALCapability capability);

		// Token: 0x06004524 RID: 17700
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alIsEnabled", ExactSpelling = true)]
		public static extern bool IsEnabled(ALCapability capability);

		// Token: 0x06004525 RID: 17701
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alGetString", ExactSpelling = true)]
		private static extern IntPtr GetStringPrivate(ALGetString param);

		// Token: 0x06004526 RID: 17702 RVA: 0x000BE5A8 File Offset: 0x000BC7A8
		public static string Get(ALGetString param)
		{
			return Marshal.PtrToStringAnsi(AL.GetStringPrivate(param));
		}

		// Token: 0x06004527 RID: 17703 RVA: 0x000BE5B8 File Offset: 0x000BC7B8
		public static string GetErrorString(ALError param)
		{
			return Marshal.PtrToStringAnsi(AL.GetStringPrivate((ALGetString)param));
		}

		// Token: 0x06004528 RID: 17704
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetInteger", ExactSpelling = true)]
		public static extern int Get(ALGetInteger param);

		// Token: 0x06004529 RID: 17705
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetFloat", ExactSpelling = true)]
		public static extern float Get(ALGetFloat param);

		// Token: 0x0600452A RID: 17706
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetError", ExactSpelling = true)]
		public static extern ALError GetError();

		// Token: 0x0600452B RID: 17707
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alIsExtensionPresent", ExactSpelling = true)]
		public static extern bool IsExtensionPresent([In] string extname);

		// Token: 0x0600452C RID: 17708
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alGetProcAddress", ExactSpelling = true)]
		public static extern IntPtr GetProcAddress([In] string fname);

		// Token: 0x0600452D RID: 17709
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "alGetEnumValue", ExactSpelling = true)]
		public static extern int GetEnumValue([In] string ename);

		// Token: 0x0600452E RID: 17710
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alListenerf", ExactSpelling = true)]
		public static extern void Listener(ALListenerf param, float value);

		// Token: 0x0600452F RID: 17711
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alListener3f", ExactSpelling = true)]
		public static extern void Listener(ALListener3f param, float value1, float value2, float value3);

		// Token: 0x06004530 RID: 17712 RVA: 0x000BE5C8 File Offset: 0x000BC7C8
		public static void Listener(ALListener3f param, ref Vector3 values)
		{
			AL.Listener(param, values.X, values.Y, values.Z);
		}

		// Token: 0x06004531 RID: 17713
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alListenerfv", ExactSpelling = true)]
		private unsafe static extern void ListenerPrivate(ALListenerfv param, float* values);

		// Token: 0x06004532 RID: 17714 RVA: 0x000BE5E4 File Offset: 0x000BC7E4
		public unsafe static void Listener(ALListenerfv param, ref float[] values)
		{
			fixed (float* ptr = &values[0])
			{
				AL.ListenerPrivate(param, ptr);
			}
		}

		// Token: 0x06004533 RID: 17715 RVA: 0x000BE608 File Offset: 0x000BC808
		public unsafe static void Listener(ALListenerfv param, ref Vector3 at, ref Vector3 up)
		{
			fixed (float* ptr = ref (new float[]
			{
				at.X,
				at.Y,
				at.Z,
				up.X,
				up.Y,
				up.Z
			})[0])
			{
				AL.ListenerPrivate(param, ptr);
			}
		}

		// Token: 0x06004534 RID: 17716
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetListenerf", ExactSpelling = true)]
		public static extern void GetListener(ALListenerf param, out float value);

		// Token: 0x06004535 RID: 17717
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetListener3f", ExactSpelling = true)]
		public static extern void GetListener(ALListener3f param, out float value1, out float value2, out float value3);

		// Token: 0x06004536 RID: 17718 RVA: 0x000BE668 File Offset: 0x000BC868
		public static void GetListener(ALListener3f param, out Vector3 values)
		{
			AL.GetListener(param, out values.X, out values.Y, out values.Z);
		}

		// Token: 0x06004537 RID: 17719
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetListenerfv", ExactSpelling = true)]
		public unsafe static extern void GetListener(ALListenerfv param, float* values);

		// Token: 0x06004538 RID: 17720 RVA: 0x000BE684 File Offset: 0x000BC884
		public unsafe static void GetListener(ALListenerfv param, out Vector3 at, out Vector3 up)
		{
			float[] array = new float[6];
			fixed (float* ptr = &array[0])
			{
				AL.GetListener(param, ptr);
				at.X = array[0];
				at.Y = array[1];
				at.Z = array[2];
				up.X = array[3];
				up.Y = array[4];
				up.Z = array[5];
			}
		}

		// Token: 0x06004539 RID: 17721
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGenSources", ExactSpelling = true)]
		private unsafe static extern void GenSourcesPrivate(int n, [Out] uint* sources);

		// Token: 0x0600453A RID: 17722 RVA: 0x000BE6E4 File Offset: 0x000BC8E4
		[CLSCompliant(false)]
		public unsafe static void GenSources(int n, out uint sources)
		{
			fixed (uint* ptr = &sources)
			{
				AL.GenSourcesPrivate(n, ptr);
			}
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x000BE700 File Offset: 0x000BC900
		public unsafe static void GenSources(int n, out int sources)
		{
			fixed (int* ptr = &sources)
			{
				AL.GenSourcesPrivate(n, (uint*)ptr);
			}
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x000BE71C File Offset: 0x000BC91C
		public static void GenSources(int[] sources)
		{
			uint[] array = new uint[sources.Length];
			AL.GenSources(array.Length, out array[0]);
			for (int i = 0; i < array.Length; i++)
			{
				sources[i] = (int)array[i];
			}
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x000BE758 File Offset: 0x000BC958
		public static int[] GenSources(int n)
		{
			uint[] array = new uint[n];
			AL.GenSources(array.Length, out array[0]);
			int[] array2 = new int[n];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (int)array[i];
			}
			return array2;
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x000BE798 File Offset: 0x000BC998
		public static int GenSource()
		{
			int result;
			AL.GenSources(1, out result);
			return result;
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x000BE7B0 File Offset: 0x000BC9B0
		[CLSCompliant(false)]
		public static void GenSource(out uint source)
		{
			AL.GenSources(1, out source);
		}

		// Token: 0x06004540 RID: 17728
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDeleteSources", ExactSpelling = true)]
		public unsafe static extern void DeleteSources(int n, [In] uint* sources);

		// Token: 0x06004541 RID: 17729
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDeleteSources", ExactSpelling = true)]
		public static extern void DeleteSources(int n, ref uint sources);

		// Token: 0x06004542 RID: 17730
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDeleteSources", ExactSpelling = true)]
		public static extern void DeleteSources(int n, ref int sources);

		// Token: 0x06004543 RID: 17731 RVA: 0x000BE7BC File Offset: 0x000BC9BC
		[CLSCompliant(false)]
		public static void DeleteSources(uint[] sources)
		{
			if (sources == null)
			{
				throw new ArgumentNullException();
			}
			if (sources.Length == 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			AL.DeleteBuffers(sources.Length, ref sources[0]);
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x000BE7E4 File Offset: 0x000BC9E4
		public static void DeleteSources(int[] sources)
		{
			if (sources == null)
			{
				throw new ArgumentNullException();
			}
			if (sources.Length == 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			AL.DeleteBuffers(sources.Length, ref sources[0]);
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x000BE80C File Offset: 0x000BCA0C
		[CLSCompliant(false)]
		public static void DeleteSource(ref uint source)
		{
			AL.DeleteSources(1, ref source);
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x000BE818 File Offset: 0x000BCA18
		public static void DeleteSource(int source)
		{
			AL.DeleteSources(1, ref source);
		}

		// Token: 0x06004547 RID: 17735
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alIsSource", ExactSpelling = true)]
		public static extern bool IsSource(uint sid);

		// Token: 0x06004548 RID: 17736 RVA: 0x000BE824 File Offset: 0x000BCA24
		public static bool IsSource(int sid)
		{
			return AL.IsSource((uint)sid);
		}

		// Token: 0x06004549 RID: 17737
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourcef", ExactSpelling = true)]
		public static extern void Source(uint sid, ALSourcef param, float value);

		// Token: 0x0600454A RID: 17738 RVA: 0x000BE82C File Offset: 0x000BCA2C
		public static void Source(int sid, ALSourcef param, float value)
		{
			AL.Source((uint)sid, param, value);
		}

		// Token: 0x0600454B RID: 17739
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSource3f", ExactSpelling = true)]
		public static extern void Source(uint sid, ALSource3f param, float value1, float value2, float value3);

		// Token: 0x0600454C RID: 17740 RVA: 0x000BE838 File Offset: 0x000BCA38
		public static void Source(int sid, ALSource3f param, float value1, float value2, float value3)
		{
			AL.Source((uint)sid, param, value1, value2, value3);
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x000BE848 File Offset: 0x000BCA48
		[CLSCompliant(false)]
		public static void Source(uint sid, ALSource3f param, ref Vector3 values)
		{
			AL.Source(sid, param, values.X, values.Y, values.Z);
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x000BE864 File Offset: 0x000BCA64
		public static void Source(int sid, ALSource3f param, ref Vector3 values)
		{
			AL.Source((uint)sid, param, values.X, values.Y, values.Z);
		}

		// Token: 0x0600454F RID: 17743
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourcei", ExactSpelling = true)]
		public static extern void Source(uint sid, ALSourcei param, int value);

		// Token: 0x06004550 RID: 17744 RVA: 0x000BE880 File Offset: 0x000BCA80
		public static void Source(int sid, ALSourcei param, int value)
		{
			AL.Source((uint)sid, param, value);
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x000BE88C File Offset: 0x000BCA8C
		[CLSCompliant(false)]
		public static void Source(uint sid, ALSourceb param, bool value)
		{
			AL.Source(sid, (ALSourcei)param, value ? 1 : 0);
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x000BE89C File Offset: 0x000BCA9C
		public static void Source(int sid, ALSourceb param, bool value)
		{
			AL.Source((uint)sid, (ALSourcei)param, value ? 1 : 0);
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x000BE8AC File Offset: 0x000BCAAC
		[CLSCompliant(false)]
		public static void BindBufferToSource(uint source, uint buffer)
		{
			AL.Source(source, ALSourcei.Buffer, (int)buffer);
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x000BE8BC File Offset: 0x000BCABC
		public static void BindBufferToSource(int source, int buffer)
		{
			AL.Source((uint)source, ALSourcei.Buffer, buffer);
		}

		// Token: 0x06004555 RID: 17749
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSource3i", ExactSpelling = true)]
		public static extern void Source(uint sid, ALSource3i param, int value1, int value2, int value3);

		// Token: 0x06004556 RID: 17750 RVA: 0x000BE8CC File Offset: 0x000BCACC
		public static void Source(int sid, ALSource3i param, int value1, int value2, int value3)
		{
			AL.Source((uint)sid, param, value1, value2, value3);
		}

		// Token: 0x06004557 RID: 17751
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetSourcef", ExactSpelling = true)]
		public static extern void GetSource(uint sid, ALSourcef param, out float value);

		// Token: 0x06004558 RID: 17752 RVA: 0x000BE8DC File Offset: 0x000BCADC
		public static void GetSource(int sid, ALSourcef param, out float value)
		{
			AL.GetSource((uint)sid, param, out value);
		}

		// Token: 0x06004559 RID: 17753
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetSource3f", ExactSpelling = true)]
		public static extern void GetSource(uint sid, ALSource3f param, out float value1, out float value2, out float value3);

		// Token: 0x0600455A RID: 17754 RVA: 0x000BE8E8 File Offset: 0x000BCAE8
		public static void GetSource(int sid, ALSource3f param, out float value1, out float value2, out float value3)
		{
			AL.GetSource((uint)sid, param, out value1, out value2, out value3);
		}

		// Token: 0x0600455B RID: 17755 RVA: 0x000BE8F8 File Offset: 0x000BCAF8
		[CLSCompliant(false)]
		public static void GetSource(uint sid, ALSource3f param, out Vector3 values)
		{
			AL.GetSource(sid, param, out values.X, out values.Y, out values.Z);
		}

		// Token: 0x0600455C RID: 17756 RVA: 0x000BE914 File Offset: 0x000BCB14
		public static void GetSource(int sid, ALSource3f param, out Vector3 values)
		{
			AL.GetSource((uint)sid, param, out values.X, out values.Y, out values.Z);
		}

		// Token: 0x0600455D RID: 17757
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetSourcei", ExactSpelling = true)]
		public static extern void GetSource(uint sid, ALGetSourcei param, out int value);

		// Token: 0x0600455E RID: 17758 RVA: 0x000BE930 File Offset: 0x000BCB30
		public static void GetSource(int sid, ALGetSourcei param, out int value)
		{
			AL.GetSource((uint)sid, param, out value);
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x000BE93C File Offset: 0x000BCB3C
		[CLSCompliant(false)]
		public static void GetSource(uint sid, ALSourceb param, out bool value)
		{
			int num;
			AL.GetSource(sid, (ALGetSourcei)param, out num);
			value = (num != 0);
		}

		// Token: 0x06004560 RID: 17760 RVA: 0x000BE95C File Offset: 0x000BCB5C
		public static void GetSource(int sid, ALSourceb param, out bool value)
		{
			int num;
			AL.GetSource((uint)sid, (ALGetSourcei)param, out num);
			value = (num != 0);
		}

		// Token: 0x06004561 RID: 17761
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourcePlayv")]
		public unsafe static extern void SourcePlay(int ns, [In] uint* sids);

		// Token: 0x06004562 RID: 17762 RVA: 0x000BE97C File Offset: 0x000BCB7C
		[CLSCompliant(false)]
		public unsafe static void SourcePlay(int ns, uint[] sids)
		{
			fixed (uint* ptr = sids)
			{
				AL.SourcePlay(ns, ptr);
			}
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x000BE9AC File Offset: 0x000BCBAC
		public static void SourcePlay(int ns, int[] sids)
		{
			uint[] array = new uint[ns];
			for (int i = 0; i < ns; i++)
			{
				array[i] = (uint)sids[i];
			}
			AL.SourcePlay(ns, array);
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x000BE9DC File Offset: 0x000BCBDC
		[CLSCompliant(false)]
		public unsafe static void SourcePlay(int ns, ref uint sids)
		{
			fixed (uint* ptr = &sids)
			{
				AL.SourcePlay(ns, ptr);
			}
		}

		// Token: 0x06004565 RID: 17765
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourceStopv")]
		public unsafe static extern void SourceStop(int ns, [In] uint* sids);

		// Token: 0x06004566 RID: 17766 RVA: 0x000BE9F8 File Offset: 0x000BCBF8
		[CLSCompliant(false)]
		public unsafe static void SourceStop(int ns, uint[] sids)
		{
			fixed (uint* ptr = sids)
			{
				AL.SourceStop(ns, ptr);
			}
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x000BEA28 File Offset: 0x000BCC28
		public static void SourceStop(int ns, int[] sids)
		{
			uint[] array = new uint[ns];
			for (int i = 0; i < ns; i++)
			{
				array[i] = (uint)sids[i];
			}
			AL.SourceStop(ns, array);
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x000BEA58 File Offset: 0x000BCC58
		[CLSCompliant(false)]
		public unsafe static void SourceStop(int ns, ref uint sids)
		{
			fixed (uint* ptr = &sids)
			{
				AL.SourceStop(ns, ptr);
			}
		}

		// Token: 0x06004569 RID: 17769
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourceRewindv")]
		public unsafe static extern void SourceRewind(int ns, [In] uint* sids);

		// Token: 0x0600456A RID: 17770 RVA: 0x000BEA74 File Offset: 0x000BCC74
		[CLSCompliant(false)]
		public unsafe static void SourceRewind(int ns, uint[] sids)
		{
			fixed (uint* ptr = sids)
			{
				AL.SourceRewind(ns, ptr);
			}
		}

		// Token: 0x0600456B RID: 17771 RVA: 0x000BEAA4 File Offset: 0x000BCCA4
		public static void SourceRewind(int ns, int[] sids)
		{
			uint[] array = new uint[ns];
			for (int i = 0; i < ns; i++)
			{
				array[i] = (uint)sids[i];
			}
			AL.SourceRewind(ns, array);
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x000BEAD4 File Offset: 0x000BCCD4
		[CLSCompliant(false)]
		public unsafe static void SourceRewind(int ns, ref uint sids)
		{
			fixed (uint* ptr = &sids)
			{
				AL.SourceRewind(ns, ptr);
			}
		}

		// Token: 0x0600456D RID: 17773
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourcePausev")]
		public unsafe static extern void SourcePause(int ns, [In] uint* sids);

		// Token: 0x0600456E RID: 17774 RVA: 0x000BEAF0 File Offset: 0x000BCCF0
		[CLSCompliant(false)]
		public unsafe static void SourcePause(int ns, uint[] sids)
		{
			fixed (uint* ptr = sids)
			{
				AL.SourcePause(ns, ptr);
			}
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x000BEB20 File Offset: 0x000BCD20
		public static void SourcePause(int ns, int[] sids)
		{
			uint[] array = new uint[ns];
			for (int i = 0; i < ns; i++)
			{
				array[i] = (uint)sids[i];
			}
			AL.SourcePause(ns, array);
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x000BEB50 File Offset: 0x000BCD50
		[CLSCompliant(false)]
		public unsafe static void SourcePause(int ns, ref uint sids)
		{
			fixed (uint* ptr = &sids)
			{
				AL.SourcePause(ns, ptr);
			}
		}

		// Token: 0x06004571 RID: 17777
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourcePlay", ExactSpelling = true)]
		public static extern void SourcePlay(uint sid);

		// Token: 0x06004572 RID: 17778 RVA: 0x000BEB6C File Offset: 0x000BCD6C
		public static void SourcePlay(int sid)
		{
			AL.SourcePlay((uint)sid);
		}

		// Token: 0x06004573 RID: 17779
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourceStop", ExactSpelling = true)]
		public static extern void SourceStop(uint sid);

		// Token: 0x06004574 RID: 17780 RVA: 0x000BEB74 File Offset: 0x000BCD74
		public static void SourceStop(int sid)
		{
			AL.SourceStop((uint)sid);
		}

		// Token: 0x06004575 RID: 17781
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourceRewind", ExactSpelling = true)]
		public static extern void SourceRewind(uint sid);

		// Token: 0x06004576 RID: 17782 RVA: 0x000BEB7C File Offset: 0x000BCD7C
		public static void SourceRewind(int sid)
		{
			AL.SourceRewind((uint)sid);
		}

		// Token: 0x06004577 RID: 17783
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSourcePause", ExactSpelling = true)]
		public static extern void SourcePause(uint sid);

		// Token: 0x06004578 RID: 17784 RVA: 0x000BEB84 File Offset: 0x000BCD84
		public static void SourcePause(int sid)
		{
			AL.SourcePause((uint)sid);
		}

		// Token: 0x06004579 RID: 17785
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourceQueueBuffers")]
		public unsafe static extern void SourceQueueBuffers(uint sid, int numEntries, [In] uint* bids);

		// Token: 0x0600457A RID: 17786 RVA: 0x000BEB8C File Offset: 0x000BCD8C
		[CLSCompliant(false)]
		public unsafe static void SourceQueueBuffers(uint sid, int numEntries, uint[] bids)
		{
			fixed (uint* ptr = bids)
			{
				AL.SourceQueueBuffers(sid, numEntries, ptr);
			}
		}

		// Token: 0x0600457B RID: 17787 RVA: 0x000BEBBC File Offset: 0x000BCDBC
		public static void SourceQueueBuffers(int sid, int numEntries, int[] bids)
		{
			uint[] array = new uint[numEntries];
			for (int i = 0; i < numEntries; i++)
			{
				array[i] = (uint)bids[i];
			}
			AL.SourceQueueBuffers((uint)sid, numEntries, array);
		}

		// Token: 0x0600457C RID: 17788 RVA: 0x000BEBEC File Offset: 0x000BCDEC
		[CLSCompliant(false)]
		public unsafe static void SourceQueueBuffers(uint sid, int numEntries, ref uint bids)
		{
			fixed (uint* ptr = &bids)
			{
				AL.SourceQueueBuffers(sid, numEntries, ptr);
			}
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x000BEC08 File Offset: 0x000BCE08
		public unsafe static void SourceQueueBuffer(int source, int buffer)
		{
			AL.SourceQueueBuffers((uint)source, 1, (uint*)(&buffer));
		}

		// Token: 0x0600457E RID: 17790
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourceUnqueueBuffers")]
		public unsafe static extern void SourceUnqueueBuffers(uint sid, int numEntries, [In] uint* bids);

		// Token: 0x0600457F RID: 17791
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", EntryPoint = "alSourceUnqueueBuffers")]
		public static extern void SourceUnqueueBuffers(uint sid, int numEntries, [Out] uint[] bids);

		// Token: 0x06004580 RID: 17792
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", EntryPoint = "alSourceUnqueueBuffers")]
		public static extern void SourceUnqueueBuffers(int sid, int numEntries, [Out] int[] bids);

		// Token: 0x06004581 RID: 17793
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", EntryPoint = "alSourceUnqueueBuffers")]
		public static extern void SourceUnqueueBuffers(uint sid, int numEntries, ref uint bids);

		// Token: 0x06004582 RID: 17794
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", EntryPoint = "alSourceUnqueueBuffers")]
		public static extern void SourceUnqueueBuffers(int sid, int numEntries, ref int bids);

		// Token: 0x06004583 RID: 17795 RVA: 0x000BEC14 File Offset: 0x000BCE14
		public unsafe static int SourceUnqueueBuffer(int sid)
		{
			uint result;
			AL.SourceUnqueueBuffers((uint)sid, 1, &result);
			return (int)result;
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x000BEC2C File Offset: 0x000BCE2C
		public static int[] SourceUnqueueBuffers(int sid, int numEntries)
		{
			if (numEntries <= 0)
			{
				throw new ArgumentOutOfRangeException("numEntries", "Must be greater than zero.");
			}
			int[] array = new int[numEntries];
			AL.SourceUnqueueBuffers(sid, numEntries, array);
			return array;
		}

		// Token: 0x06004585 RID: 17797
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGenBuffers", ExactSpelling = true)]
		public unsafe static extern void GenBuffers(int n, [Out] uint* buffers);

		// Token: 0x06004586 RID: 17798
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGenBuffers", ExactSpelling = true)]
		public unsafe static extern void GenBuffers(int n, [Out] int* buffers);

		// Token: 0x06004587 RID: 17799 RVA: 0x000BEC60 File Offset: 0x000BCE60
		[CLSCompliant(false)]
		public unsafe static void GenBuffers(int n, out uint buffers)
		{
			fixed (uint* ptr = &buffers)
			{
				AL.GenBuffers(n, ptr);
			}
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x000BEC7C File Offset: 0x000BCE7C
		public unsafe static void GenBuffers(int n, out int buffers)
		{
			fixed (int* ptr = &buffers)
			{
				AL.GenBuffers(n, ptr);
			}
		}

		// Token: 0x06004589 RID: 17801 RVA: 0x000BEC98 File Offset: 0x000BCE98
		public static int[] GenBuffers(int n)
		{
			int[] array = new int[n];
			AL.GenBuffers(array.Length, out array[0]);
			return array;
		}

		// Token: 0x0600458A RID: 17802 RVA: 0x000BECBC File Offset: 0x000BCEBC
		public static int GenBuffer()
		{
			int result;
			AL.GenBuffers(1, out result);
			return result;
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x000BECD4 File Offset: 0x000BCED4
		[CLSCompliant(false)]
		public static void GenBuffer(out uint buffer)
		{
			AL.GenBuffers(1, out buffer);
		}

		// Token: 0x0600458C RID: 17804
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDeleteBuffers", ExactSpelling = true)]
		public unsafe static extern void DeleteBuffers(int n, [In] uint* buffers);

		// Token: 0x0600458D RID: 17805
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDeleteBuffers", ExactSpelling = true)]
		public unsafe static extern void DeleteBuffers(int n, [In] int* buffers);

		// Token: 0x0600458E RID: 17806 RVA: 0x000BECE0 File Offset: 0x000BCEE0
		[CLSCompliant(false)]
		public unsafe static void DeleteBuffers(int n, [In] ref uint buffers)
		{
			fixed (uint* ptr = &buffers)
			{
				AL.DeleteBuffers(n, ptr);
			}
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x000BECFC File Offset: 0x000BCEFC
		public unsafe static void DeleteBuffers(int n, [In] ref int buffers)
		{
			fixed (int* ptr = &buffers)
			{
				AL.DeleteBuffers(n, ptr);
			}
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x000BED18 File Offset: 0x000BCF18
		[CLSCompliant(false)]
		public static void DeleteBuffers(uint[] buffers)
		{
			if (buffers == null)
			{
				throw new ArgumentNullException();
			}
			if (buffers.Length == 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			AL.DeleteBuffers(buffers.Length, ref buffers[0]);
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x000BED40 File Offset: 0x000BCF40
		public static void DeleteBuffers(int[] buffers)
		{
			if (buffers == null)
			{
				throw new ArgumentNullException();
			}
			if (buffers.Length == 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			AL.DeleteBuffers(buffers.Length, ref buffers[0]);
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x000BED68 File Offset: 0x000BCF68
		[CLSCompliant(false)]
		public static void DeleteBuffer(ref uint buffer)
		{
			AL.DeleteBuffers(1, ref buffer);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x000BED74 File Offset: 0x000BCF74
		public static void DeleteBuffer(int buffer)
		{
			AL.DeleteBuffers(1, ref buffer);
		}

		// Token: 0x06004594 RID: 17812
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alIsBuffer", ExactSpelling = true)]
		public static extern bool IsBuffer(uint bid);

		// Token: 0x06004595 RID: 17813 RVA: 0x000BED80 File Offset: 0x000BCF80
		public static bool IsBuffer(int bid)
		{
			return AL.IsBuffer((uint)bid);
		}

		// Token: 0x06004596 RID: 17814
		[CLSCompliant(false)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alBufferData", ExactSpelling = true)]
		public static extern void BufferData(uint bid, ALFormat format, IntPtr buffer, int size, int freq);

		// Token: 0x06004597 RID: 17815 RVA: 0x000BED98 File Offset: 0x000BCF98
		public static void BufferData(int bid, ALFormat format, IntPtr buffer, int size, int freq)
		{
			AL.BufferData((uint)bid, format, buffer, size, freq);
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x000BEDA8 File Offset: 0x000BCFA8
		public static void BufferData<TBuffer>(int bid, ALFormat format, TBuffer[] buffer, int size, int freq) where TBuffer : struct
		{
			if (!BlittableValueType.Check<TBuffer>(buffer))
			{
				throw new ArgumentException("buffer");
			}
			GCHandle gchandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			try
			{
				AL.BufferData(bid, format, gchandle.AddrOfPinnedObject(), size, freq);
			}
			finally
			{
				gchandle.Free();
			}
		}

		// Token: 0x06004599 RID: 17817
		[SuppressUnmanagedCodeSecurity]
		[CLSCompliant(false)]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alGetBufferi", ExactSpelling = true)]
		public static extern void GetBuffer(uint bid, ALGetBufferi param, out int value);

		// Token: 0x0600459A RID: 17818 RVA: 0x000BEDFC File Offset: 0x000BCFFC
		public static void GetBuffer(int bid, ALGetBufferi param, out int value)
		{
			AL.GetBuffer((uint)bid, param, out value);
		}

		// Token: 0x0600459B RID: 17819
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDopplerFactor", ExactSpelling = true)]
		public static extern void DopplerFactor(float value);

		// Token: 0x0600459C RID: 17820
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDopplerVelocity", ExactSpelling = true)]
		public static extern void DopplerVelocity(float value);

		// Token: 0x0600459D RID: 17821
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alSpeedOfSound", ExactSpelling = true)]
		public static extern void SpeedOfSound(float value);

		// Token: 0x0600459E RID: 17822
		[SuppressUnmanagedCodeSecurity]
		[DllImport("openal32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "alDistanceModel", ExactSpelling = true)]
		public static extern void DistanceModel(ALDistanceModel distancemodel);

		// Token: 0x0600459F RID: 17823 RVA: 0x000BEE08 File Offset: 0x000BD008
		[CLSCompliant(false)]
		public static ALSourceState GetSourceState(uint sid)
		{
			int result;
			AL.GetSource(sid, ALGetSourcei.SourceState, out result);
			return (ALSourceState)result;
		}

		// Token: 0x060045A0 RID: 17824 RVA: 0x000BEE24 File Offset: 0x000BD024
		public static ALSourceState GetSourceState(int sid)
		{
			int result;
			AL.GetSource(sid, ALGetSourcei.SourceState, out result);
			return (ALSourceState)result;
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x000BEE40 File Offset: 0x000BD040
		[CLSCompliant(false)]
		public static ALSourceType GetSourceType(uint sid)
		{
			int result;
			AL.GetSource(sid, ALGetSourcei.SourceType, out result);
			return (ALSourceType)result;
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x000BEE5C File Offset: 0x000BD05C
		public static ALSourceType GetSourceType(int sid)
		{
			int result;
			AL.GetSource(sid, ALGetSourcei.SourceType, out result);
			return (ALSourceType)result;
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x000BEE78 File Offset: 0x000BD078
		public static ALDistanceModel GetDistanceModel()
		{
			return (ALDistanceModel)AL.Get(ALGetInteger.DistanceModel);
		}

		// Token: 0x04005012 RID: 20498
		internal const string Lib = "openal32.dll";

		// Token: 0x04005013 RID: 20499
		private const CallingConvention Style = CallingConvention.Cdecl;
	}
}
