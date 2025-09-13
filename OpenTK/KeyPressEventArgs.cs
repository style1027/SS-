using System;

namespace OpenTK
{
	// Token: 0x0200004F RID: 79
	public class KeyPressEventArgs : EventArgs
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x00014CA4 File Offset: 0x00012EA4
		public KeyPressEventArgs(char keyChar)
		{
			this.KeyChar = keyChar;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00014CB4 File Offset: 0x00012EB4
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00014CBC File Offset: 0x00012EBC
		public char KeyChar
		{
			get
			{
				return this.key_char;
			}
			internal set
			{
				this.key_char = value;
			}
		}

		// Token: 0x04000155 RID: 341
		private char key_char;
	}
}
