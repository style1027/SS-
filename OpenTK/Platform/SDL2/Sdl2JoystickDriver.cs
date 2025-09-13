using System;
using System.Collections.Generic;
using OpenTK.Input;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005E5 RID: 1509
	internal class Sdl2JoystickDriver : IJoystickDriver2, IGamePadDriver, IDisposable
	{
		// Token: 0x060046EE RID: 18158 RVA: 0x000C3410 File Offset: 0x000C1610
		private JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> OpenJoystick(int id)
		{
			JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = null;
			IntPtr intPtr = SDL.JoystickOpen(id);
			if (intPtr != IntPtr.Zero)
			{
				int axes = SDL.JoystickNumAxes(intPtr);
				int buttons = SDL.JoystickNumButtons(intPtr);
				int hatCount = SDL.JoystickNumHats(intPtr);
				int ballCount = SDL.JoystickNumBalls(intPtr);
				joystickDevice = new JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>(id, axes, buttons);
				joystickDevice.Description = SDL.JoystickName(intPtr);
				joystickDevice.Details.Handle = intPtr;
				joystickDevice.Details.Guid = SDL.JoystickGetGUID(intPtr).ToGuid();
				joystickDevice.Details.HatCount = hatCount;
				joystickDevice.Details.BallCount = ballCount;
			}
			return joystickDevice;
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x000C34B8 File Offset: 0x000C16B8
		private bool IsJoystickValid(int id)
		{
			return id >= 0 && id < this.joysticks.Count;
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x000C34D0 File Offset: 0x000C16D0
		private bool IsJoystickInstanceValid(int instance_id)
		{
			return this.sdl_instanceid_to_joysticks.ContainsKey(instance_id);
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x000C34E0 File Offset: 0x000C16E0
		private HatPosition TranslateHat(HatPosition value)
		{
			if ((value & HatPosition.LeftUp) == value)
			{
				return HatPosition.UpLeft;
			}
			if ((value & HatPosition.Down) == value)
			{
				return HatPosition.UpRight;
			}
			if ((value & HatPosition.LeftDown) == value)
			{
				return HatPosition.DownLeft;
			}
			if ((value & HatPosition.Down) == value)
			{
				return HatPosition.DownRight;
			}
			if ((value & HatPosition.Up) == value)
			{
				return HatPosition.Up;
			}
			if ((value & HatPosition.Right) == value)
			{
				return HatPosition.Right;
			}
			if ((value & HatPosition.Down) == value)
			{
				return HatPosition.Down;
			}
			if ((value & HatPosition.Left) == value)
			{
				return HatPosition.Left;
			}
			return HatPosition.Centered;
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x000C3538 File Offset: 0x000C1738
		public void ProcessJoystickEvent(JoyDeviceEvent ev)
		{
			int which = ev.Which;
			if (which < 0)
			{
				return;
			}
			switch (ev.Type)
			{
			case EventType.JOYDEVICEADDED:
			{
				IntPtr value = SDL.JoystickOpen(which);
				if (value != IntPtr.Zero)
				{
					int num = which;
					int key = this.last_joystick_instance++;
					JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = this.OpenJoystick(which);
					if (joystickDevice != null)
					{
						joystickDevice.Details.IsConnected = true;
						if (num < this.joysticks.Count)
						{
							this.joysticks[num] = joystickDevice;
						}
						else
						{
							this.joysticks.Add(joystickDevice);
						}
						this.sdl_instanceid_to_joysticks.Add(key, num);
						return;
					}
				}
				break;
			}
			case EventType.JOYDEVICEREMOVED:
				if (this.IsJoystickInstanceValid(which))
				{
					int key2 = which;
					int index = this.sdl_instanceid_to_joysticks[key2];
					JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice2 = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
					joystickDevice2.Details.IsConnected = false;
					this.sdl_instanceid_to_joysticks.Remove(key2);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x000C3640 File Offset: 0x000C1840
		public void ProcessJoystickEvent(JoyAxisEvent ev)
		{
			int which = ev.Which;
			if (this.IsJoystickInstanceValid(which))
			{
				int index = this.sdl_instanceid_to_joysticks[which];
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				float value = (float)ev.Value * 3.0517578E-05f;
				joystickDevice.SetAxis((JoystickAxis)ev.Axis, value);
				joystickDevice.Details.PacketNumber = Math.Max(0, joystickDevice.Details.PacketNumber + 1);
			}
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x000C36B8 File Offset: 0x000C18B8
		public void ProcessJoystickEvent(JoyBallEvent ev)
		{
			int which = ev.Which;
			if (this.IsJoystickInstanceValid(which))
			{
				int index = this.sdl_instanceid_to_joysticks[which];
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				joystickDevice.Details.PacketNumber = Math.Max(0, joystickDevice.Details.PacketNumber + 1);
			}
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x000C3714 File Offset: 0x000C1914
		public void ProcessJoystickEvent(JoyButtonEvent ev)
		{
			int which = ev.Which;
			if (this.IsJoystickInstanceValid(which))
			{
				int index = this.sdl_instanceid_to_joysticks[which];
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				joystickDevice.SetButton((JoystickButton)ev.Button, ev.State == State.Pressed);
				joystickDevice.Details.PacketNumber = Math.Max(0, joystickDevice.Details.PacketNumber + 1);
			}
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x000C3788 File Offset: 0x000C1988
		public void ProcessJoystickEvent(JoyHatEvent ev)
		{
			int which = ev.Which;
			if (this.IsJoystickInstanceValid(which))
			{
				int index = this.sdl_instanceid_to_joysticks[which];
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				if (ev.Hat >= 0 && ev.Hat < 4)
				{
					joystickDevice.Details.Hat[(int)ev.Hat] = new JoystickHatState(this.TranslateHat(ev.Value));
				}
				joystickDevice.Details.PacketNumber = Math.Max(0, joystickDevice.Details.PacketNumber + 1);
			}
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x000C3828 File Offset: 0x000C1A28
		public GamePadCapabilities GetCapabilities(int index)
		{
			return this.gamepad_driver.GetCapabilities(index);
		}

		// Token: 0x060046F8 RID: 18168 RVA: 0x000C3838 File Offset: 0x000C1A38
		public GamePadState GetState(int index)
		{
			return this.gamepad_driver.GetState(index);
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x000C3848 File Offset: 0x000C1A48
		public string GetName(int index)
		{
			return this.gamepad_driver.GetName(index);
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x000C3858 File Offset: 0x000C1A58
		public bool SetVibration(int index, float left, float right)
		{
			return false;
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x000C385C File Offset: 0x000C1A5C
		JoystickState IJoystickDriver2.GetState(int index)
		{
			JoystickState result = default(JoystickState);
			if (this.IsJoystickValid(index))
			{
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				for (int i = 0; i < joystickDevice.Axis.Count; i++)
				{
					result.SetAxis((JoystickAxis)i, (short)(joystickDevice.Axis[i] * 32767f + 0.5f));
				}
				for (int j = 0; j < joystickDevice.Button.Count; j++)
				{
					result.SetButton((JoystickButton)j, joystickDevice.Button[j]);
				}
				for (int k = 0; k < joystickDevice.Details.HatCount; k++)
				{
					result.SetHat((JoystickHat)k, joystickDevice.Details.Hat[k]);
				}
				result.SetIsConnected(joystickDevice.Details.IsConnected);
				result.SetPacketNumber(joystickDevice.Details.PacketNumber);
			}
			return result;
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x000C3950 File Offset: 0x000C1B50
		JoystickCapabilities IJoystickDriver2.GetCapabilities(int index)
		{
			if (this.IsJoystickValid(index))
			{
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				return new JoystickCapabilities(joystickDevice.Axis.Count, joystickDevice.Button.Count, joystickDevice.Details.HatCount, joystickDevice.Details.IsConnected);
			}
			return default(JoystickCapabilities);
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x000C39B4 File Offset: 0x000C1BB4
		Guid IJoystickDriver2.GetGuid(int index)
		{
			Guid result = default(Guid);
			if (this.IsJoystickValid(index))
			{
				JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)this.joysticks[index];
				return joystickDevice.Details.Guid;
			}
			return result;
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x000C39F4 File Offset: 0x000C1BF4
		private void Dispose(bool manual)
		{
			if (!this.disposed)
			{
				if (manual)
				{
					foreach (JoystickDevice joystickDevice in this.joysticks)
					{
						JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails> joystickDevice2 = (JoystickDevice<Sdl2JoystickDriver.Sdl2JoystickDetails>)joystickDevice;
						IntPtr handle = joystickDevice2.Details.Handle;
						SDL.JoystickClose(handle);
					}
					this.joysticks.Clear();
				}
				this.disposed = true;
			}
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x000C3A78 File Offset: 0x000C1C78
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x000C3A88 File Offset: 0x000C1C88
		~Sdl2JoystickDriver()
		{
			this.Dispose(false);
		}

		// Token: 0x04005595 RID: 21909
		private const float RangeMultiplier = 3.0517578E-05f;

		// Token: 0x04005596 RID: 21910
		private readonly MappedGamePadDriver gamepad_driver = new MappedGamePadDriver();

		// Token: 0x04005597 RID: 21911
		private bool disposed;

		// Token: 0x04005598 RID: 21912
		private int last_joystick_instance;

		// Token: 0x04005599 RID: 21913
		private readonly List<JoystickDevice> joysticks = new List<JoystickDevice>(4);

		// Token: 0x0400559A RID: 21914
		private readonly Dictionary<int, int> sdl_instanceid_to_joysticks = new Dictionary<int, int>();

		// Token: 0x020005E6 RID: 1510
		private class Sdl2JoystickDetails
		{
			// Token: 0x1700044A RID: 1098
			// (get) Token: 0x06004701 RID: 18177 RVA: 0x000C3AB8 File Offset: 0x000C1CB8
			// (set) Token: 0x06004702 RID: 18178 RVA: 0x000C3AC0 File Offset: 0x000C1CC0
			public IntPtr Handle { get; set; }

			// Token: 0x1700044B RID: 1099
			// (get) Token: 0x06004703 RID: 18179 RVA: 0x000C3ACC File Offset: 0x000C1CCC
			// (set) Token: 0x06004704 RID: 18180 RVA: 0x000C3AD4 File Offset: 0x000C1CD4
			public Guid Guid { get; set; }

			// Token: 0x1700044C RID: 1100
			// (get) Token: 0x06004705 RID: 18181 RVA: 0x000C3AE0 File Offset: 0x000C1CE0
			// (set) Token: 0x06004706 RID: 18182 RVA: 0x000C3AE8 File Offset: 0x000C1CE8
			public int PacketNumber { get; set; }

			// Token: 0x1700044D RID: 1101
			// (get) Token: 0x06004707 RID: 18183 RVA: 0x000C3AF4 File Offset: 0x000C1CF4
			// (set) Token: 0x06004708 RID: 18184 RVA: 0x000C3AFC File Offset: 0x000C1CFC
			public int HatCount { get; set; }

			// Token: 0x1700044E RID: 1102
			// (get) Token: 0x06004709 RID: 18185 RVA: 0x000C3B08 File Offset: 0x000C1D08
			// (set) Token: 0x0600470A RID: 18186 RVA: 0x000C3B10 File Offset: 0x000C1D10
			public int BallCount { get; set; }

			// Token: 0x1700044F RID: 1103
			// (get) Token: 0x0600470B RID: 18187 RVA: 0x000C3B1C File Offset: 0x000C1D1C
			// (set) Token: 0x0600470C RID: 18188 RVA: 0x000C3B24 File Offset: 0x000C1D24
			public bool IsConnected { get; set; }

			// Token: 0x0400559B RID: 21915
			public readonly JoystickHatState[] Hat = new JoystickHatState[4];
		}
	}
}
