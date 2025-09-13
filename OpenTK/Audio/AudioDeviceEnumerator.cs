using System;
using System.Collections.Generic;
using System.Diagnostics;
using OpenTK.Audio.OpenAL;

namespace OpenTK.Audio
{
	// Token: 0x02000542 RID: 1346
	internal static class AudioDeviceEnumerator
	{
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060043FF RID: 17407 RVA: 0x000B8660 File Offset: 0x000B6860
		internal static IList<string> AvailablePlaybackDevices
		{
			get
			{
				return AudioDeviceEnumerator.available_playback_devices.AsReadOnly();
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06004400 RID: 17408 RVA: 0x000B866C File Offset: 0x000B686C
		internal static IList<string> AvailableRecordingDevices
		{
			get
			{
				return AudioDeviceEnumerator.available_recording_devices.AsReadOnly();
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06004401 RID: 17409 RVA: 0x000B8678 File Offset: 0x000B6878
		internal static string DefaultPlaybackDevice
		{
			get
			{
				return AudioDeviceEnumerator.default_playback_device;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06004402 RID: 17410 RVA: 0x000B8680 File Offset: 0x000B6880
		internal static string DefaultRecordingDevice
		{
			get
			{
				return AudioDeviceEnumerator.default_recording_device;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06004403 RID: 17411 RVA: 0x000B8688 File Offset: 0x000B6888
		internal static bool IsOpenALSupported
		{
			get
			{
				return AudioDeviceEnumerator.openal_supported;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x000B8690 File Offset: 0x000B6890
		internal static AudioDeviceEnumerator.AlcVersion Version
		{
			get
			{
				return AudioDeviceEnumerator.version;
			}
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x000B8698 File Offset: 0x000B6898
		static AudioDeviceEnumerator()
		{
			IntPtr intPtr = IntPtr.Zero;
			ContextHandle contextHandle = ContextHandle.Zero;
			try
			{
				intPtr = Alc.OpenDevice(null);
				contextHandle = Alc.CreateContext(intPtr, null);
				bool flag = Alc.MakeContextCurrent(contextHandle);
				AlcError error = Alc.GetError(intPtr);
				if (!flag || error != AlcError.NoError)
				{
					throw new AudioContextException(string.Concat(new string[]
					{
						"Failed to create dummy Context. Device (",
						intPtr.ToString(),
						") Context (",
						contextHandle.Handle.ToString(),
						") MakeContextCurrent ",
						flag ? "succeeded" : "failed",
						", Alc Error (",
						error.ToString(),
						") ",
						Alc.GetString(IntPtr.Zero, (AlcGetString)error)
					}));
				}
				if (Alc.IsExtensionPresent(IntPtr.Zero, "ALC_ENUMERATION_EXT"))
				{
					AudioDeviceEnumerator.version = AudioDeviceEnumerator.AlcVersion.Alc1_1;
					if (Alc.IsExtensionPresent(IntPtr.Zero, "ALC_ENUMERATE_ALL_EXT"))
					{
						AudioDeviceEnumerator.available_playback_devices.AddRange(Alc.GetString(IntPtr.Zero, AlcGetStringList.AllDevicesSpecifier));
						AudioDeviceEnumerator.default_playback_device = Alc.GetString(IntPtr.Zero, AlcGetString.DefaultAllDevicesSpecifier);
					}
					else
					{
						AudioDeviceEnumerator.available_playback_devices.AddRange(Alc.GetString(IntPtr.Zero, AlcGetStringList.DeviceSpecifier));
						AudioDeviceEnumerator.default_playback_device = Alc.GetString(IntPtr.Zero, AlcGetString.DefaultDeviceSpecifier);
					}
				}
				else
				{
					AudioDeviceEnumerator.version = AudioDeviceEnumerator.AlcVersion.Alc1_0;
				}
				AlcError error2 = Alc.GetError(intPtr);
				if (error2 != AlcError.NoError)
				{
					throw new AudioContextException("Alc Error occured when querying available playback devices. " + error2.ToString());
				}
				if (AudioDeviceEnumerator.version == AudioDeviceEnumerator.AlcVersion.Alc1_1 && Alc.IsExtensionPresent(IntPtr.Zero, "ALC_EXT_CAPTURE"))
				{
					AudioDeviceEnumerator.available_recording_devices.AddRange(Alc.GetString(IntPtr.Zero, AlcGetStringList.CaptureDeviceSpecifier));
					AudioDeviceEnumerator.default_recording_device = Alc.GetString(IntPtr.Zero, AlcGetString.CaptureDefaultDeviceSpecifier);
				}
				AlcError error3 = Alc.GetError(intPtr);
				if (error3 != AlcError.NoError)
				{
					throw new AudioContextException("Alc Error occured when querying available recording devices. " + error3.ToString());
				}
			}
			catch (DllNotFoundException ex)
			{
				Trace.WriteLine(ex.ToString());
				AudioDeviceEnumerator.openal_supported = false;
			}
			catch (AudioContextException ex2)
			{
				Trace.WriteLine(ex2.ToString());
				AudioDeviceEnumerator.openal_supported = false;
			}
			finally
			{
				Alc.MakeContextCurrent(ContextHandle.Zero);
				if (contextHandle != ContextHandle.Zero && contextHandle.Handle != IntPtr.Zero)
				{
					Alc.DestroyContext(contextHandle);
				}
				if (intPtr != IntPtr.Zero)
				{
					Alc.CloseDevice(intPtr);
				}
			}
		}

		// Token: 0x04004E6C RID: 20076
		private static readonly List<string> available_playback_devices = new List<string>();

		// Token: 0x04004E6D RID: 20077
		private static readonly List<string> available_recording_devices = new List<string>();

		// Token: 0x04004E6E RID: 20078
		private static string default_playback_device;

		// Token: 0x04004E6F RID: 20079
		private static string default_recording_device;

		// Token: 0x04004E70 RID: 20080
		private static bool openal_supported = true;

		// Token: 0x04004E71 RID: 20081
		private static AudioDeviceEnumerator.AlcVersion version;

		// Token: 0x02000543 RID: 1347
		internal enum AlcVersion
		{
			// Token: 0x04004E73 RID: 20083
			Alc1_0,
			// Token: 0x04004E74 RID: 20084
			Alc1_1
		}
	}
}
