using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenTK.Input
{
	// Token: 0x0200051A RID: 1306
	public struct KeyboardState : IEquatable<KeyboardState>
	{
		// Token: 0x1700028D RID: 653
		public bool this[Key key]
		{
			get
			{
				return this.IsKeyDown(key);
			}
			internal set
			{
				this.SetKeyState(key, value);
			}
		}

		// Token: 0x1700028E RID: 654
		public bool this[short code]
		{
			get
			{
				return this.IsKeyDown((Key)code);
			}
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x000A187C File Offset: 0x0009FA7C
		public bool IsKeyDown(Key key)
		{
			return this.ReadBit((int)key);
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x000A1888 File Offset: 0x0009FA88
		public bool IsKeyDown(short code)
		{
			return code >= 0 && code < 131 && this.ReadBit((int)code);
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x000A18A0 File Offset: 0x0009FAA0
		public bool IsKeyUp(Key key)
		{
			return !this.ReadBit((int)key);
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000A18AC File Offset: 0x0009FAAC
		public bool IsKeyUp(short code)
		{
			return !this.IsKeyDown(code);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06003D7D RID: 15741 RVA: 0x000A18B8 File Offset: 0x0009FAB8
		// (set) Token: 0x06003D7E RID: 15742 RVA: 0x000A18C0 File Offset: 0x0009FAC0
		public bool IsConnected
		{
			get
			{
				return this.is_connected;
			}
			internal set
			{
				this.is_connected = value;
			}
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x000A18CC File Offset: 0x0009FACC
		public static bool operator ==(KeyboardState left, KeyboardState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x000A18D8 File Offset: 0x0009FAD8
		public static bool operator !=(KeyboardState left, KeyboardState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x000A18E8 File Offset: 0x0009FAE8
		public override bool Equals(object obj)
		{
			return obj is KeyboardState && this == (KeyboardState)obj;
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x000A1908 File Offset: 0x0009FB08
		public unsafe override int GetHashCode()
		{
			fixed (int* ptr = &this.Keys.FixedElementField)
			{
				int num = 0;
				for (int i = 0; i < 33; i++)
				{
					num ^= ptr[i].GetHashCode();
				}
				return num;
			}
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x000A1944 File Offset: 0x0009FB44
		internal void SetKeyState(Key key, bool down)
		{
			if (down)
			{
				this.EnableBit((int)key);
				return;
			}
			this.DisableBit((int)key);
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x000A1958 File Offset: 0x0009FB58
		internal unsafe bool ReadBit(int offset)
		{
			KeyboardState.ValidateOffset(offset);
			int num = offset / 32;
			int num2 = offset % 32;
			fixed (int* ptr = &this.Keys.FixedElementField)
			{
				return (long)(ptr[num] & 1 << num2) != 0L;
			}
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x000A199C File Offset: 0x0009FB9C
		internal unsafe void EnableBit(int offset)
		{
			KeyboardState.ValidateOffset(offset);
			int num = offset / 32;
			int num2 = offset % 32;
			fixed (int* ptr = &this.Keys.FixedElementField)
			{
				ptr[num] |= 1 << num2;
			}
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x000A19DC File Offset: 0x0009FBDC
		internal unsafe void DisableBit(int offset)
		{
			KeyboardState.ValidateOffset(offset);
			int num = offset / 32;
			int num2 = offset % 32;
			fixed (int* ptr = &this.Keys.FixedElementField)
			{
				ptr[num] &= ~(1 << num2);
			}
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x000A1A1C File Offset: 0x0009FC1C
		internal unsafe void MergeBits(KeyboardState other)
		{
			int* ptr = &other.Keys.FixedElementField;
			fixed (int* ptr2 = &this.Keys.FixedElementField)
			{
				for (int i = 0; i < 33; i++)
				{
					ptr2[i] |= ptr[i];
				}
			}
			this.IsConnected |= other.IsConnected;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x000A1A7C File Offset: 0x0009FC7C
		internal void SetIsConnected(bool value)
		{
			this.IsConnected = value;
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x000A1A88 File Offset: 0x0009FC88
		private static void ValidateOffset(int offset)
		{
			if (offset < 0 || offset >= 132)
			{
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x000A1A9C File Offset: 0x0009FC9C
		public unsafe bool Equals(KeyboardState other)
		{
			bool flag = true;
			int* ptr = &other.Keys.FixedElementField;
			fixed (int* ptr2 = &this.Keys.FixedElementField)
			{
				int num = 0;
				while (flag && num < 33)
				{
					flag &= (ptr2[num] == ptr[num]);
					num++;
				}
			}
			return flag;
		}

		// Token: 0x04004DA7 RID: 19879
		private const int IntSize = 4;

		// Token: 0x04004DA8 RID: 19880
		private const int NumInts = 33;

		// Token: 0x04004DA9 RID: 19881
		[FixedBuffer(typeof(int), 33)]
		private KeyboardState.<Keys>e__FixedBuffer1 Keys;

		// Token: 0x04004DAA RID: 19882
		private bool is_connected;

		// Token: 0x0200051B RID: 1307
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 132)]
		public struct <Keys>e__FixedBuffer1
		{
			// Token: 0x04004DAB RID: 19883
			public int FixedElementField;
		}
	}
}
