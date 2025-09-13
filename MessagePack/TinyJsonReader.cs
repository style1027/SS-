using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace MessagePack
{
	// Token: 0x02000019 RID: 25
	internal class TinyJsonReader : IDisposable
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006A7F File Offset: 0x00004C7F
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00006A87 File Offset: 0x00004C87
		public TinyJsonToken TokenType { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006A90 File Offset: 0x00004C90
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00006A98 File Offset: 0x00004C98
		public ValueType ValueType { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006AA1 File Offset: 0x00004CA1
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public double DoubleValue { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006AB2 File Offset: 0x00004CB2
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00006ABA File Offset: 0x00004CBA
		public long LongValue { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006AC3 File Offset: 0x00004CC3
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00006ACB File Offset: 0x00004CCB
		public ulong ULongValue { get; private set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00006AD4 File Offset: 0x00004CD4
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00006ADC File Offset: 0x00004CDC
		public decimal DecimalValue { get; private set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006AE5 File Offset: 0x00004CE5
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006AED File Offset: 0x00004CED
		public string StringValue { get; private set; }

		// Token: 0x060000F5 RID: 245 RVA: 0x00006AF6 File Offset: 0x00004CF6
		public TinyJsonReader(TextReader reader, bool disposeInnerReader = true)
		{
			this.reader = reader;
			this.disposeInnerReader = disposeInnerReader;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006B0C File Offset: 0x00004D0C
		public bool Read()
		{
			this.ReadNextToken();
			this.ReadValue();
			return this.TokenType > TinyJsonToken.None;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006B23 File Offset: 0x00004D23
		public void Dispose()
		{
			if (this.reader != null && this.disposeInnerReader)
			{
				this.reader.Dispose();
			}
			this.TokenType = TinyJsonToken.None;
			this.ValueType = ValueType.Null;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006B50 File Offset: 0x00004D50
		private void SkipWhiteSpace()
		{
			int num = this.reader.Peek();
			while (num != -1 && char.IsWhiteSpace(checked((char)num)))
			{
				this.reader.Read();
				num = this.reader.Peek();
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006B90 File Offset: 0x00004D90
		private char ReadChar()
		{
			return checked((char)this.reader.Read());
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006BA0 File Offset: 0x00004DA0
		private static bool IsWordBreak(char c)
		{
			if (c <= ':')
			{
				if (c <= '"')
				{
					if (c != ' ' && c != '"')
					{
						return false;
					}
				}
				else if (c != ',' && c != ':')
				{
					return false;
				}
			}
			else if (c <= ']')
			{
				if (c != '[' && c != ']')
				{
					return false;
				}
			}
			else if (c != '{' && c != '}')
			{
				return false;
			}
			return true;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006BF0 File Offset: 0x00004DF0
		private void ReadNextToken()
		{
			this.SkipWhiteSpace();
			int num = this.reader.Peek();
			if (num == -1)
			{
				this.TokenType = TinyJsonToken.None;
				return;
			}
			char c = checked((char)num);
			if (c <= 'f')
			{
				if (c <= '[')
				{
					switch (c)
					{
					case '"':
						this.TokenType = TinyJsonToken.String;
						return;
					case '#':
					case '$':
					case '%':
					case '&':
					case '\'':
					case '(':
					case ')':
					case '*':
					case '+':
					case '.':
					case '/':
						break;
					case ',':
					case ':':
						this.reader.Read();
						this.ReadNextToken();
						return;
					case '-':
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						this.TokenType = TinyJsonToken.Number;
						return;
					default:
						if (c == '[')
						{
							this.TokenType = TinyJsonToken.StartArray;
							return;
						}
						break;
					}
				}
				else
				{
					if (c == ']')
					{
						this.TokenType = TinyJsonToken.EndArray;
						return;
					}
					if (c == 'f')
					{
						this.TokenType = TinyJsonToken.False;
						return;
					}
				}
			}
			else if (c <= 't')
			{
				if (c == 'n')
				{
					this.TokenType = TinyJsonToken.Null;
					return;
				}
				if (c == 't')
				{
					this.TokenType = TinyJsonToken.True;
					return;
				}
			}
			else
			{
				if (c == '{')
				{
					this.TokenType = TinyJsonToken.StartObject;
					return;
				}
				if (c == '}')
				{
					this.TokenType = TinyJsonToken.EndObject;
					return;
				}
			}
			throw new TinyJsonException("Invalid String:" + c.ToString());
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006D40 File Offset: 0x00004F40
		private void ReadValue()
		{
			this.ValueType = ValueType.Null;
			switch (this.TokenType)
			{
			case TinyJsonToken.None:
				return;
			case TinyJsonToken.StartObject:
			case TinyJsonToken.EndObject:
			case TinyJsonToken.StartArray:
			case TinyJsonToken.EndArray:
				this.reader.Read();
				return;
			case TinyJsonToken.Number:
				this.ReadNumber();
				return;
			case TinyJsonToken.String:
				this.ReadString();
				return;
			case TinyJsonToken.True:
				if (this.ReadChar() != 't')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'r')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'u')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'e')
				{
					throw new TinyJsonException("Invalid Token");
				}
				this.ValueType = ValueType.True;
				return;
			case TinyJsonToken.False:
				if (this.ReadChar() != 'f')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'a')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'l')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 's')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'e')
				{
					throw new TinyJsonException("Invalid Token");
				}
				this.ValueType = ValueType.False;
				return;
			case TinyJsonToken.Null:
				if (this.ReadChar() != 'n')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'u')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'l')
				{
					throw new TinyJsonException("Invalid Token");
				}
				if (this.ReadChar() != 'l')
				{
					throw new TinyJsonException("Invalid Token");
				}
				this.ValueType = ValueType.Null;
				return;
			default:
				throw new MessagePackSerializationException("InvalidTokenState:" + this.TokenType.ToString());
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006EF8 File Offset: 0x000050F8
		private void ReadNumber()
		{
			StringBuilder stringBuilder;
			if (this.reusableBuilder == null)
			{
				this.reusableBuilder = new StringBuilder();
				stringBuilder = this.reusableBuilder;
			}
			else
			{
				stringBuilder = this.reusableBuilder;
				stringBuilder.Length = 0;
			}
			bool flag = false;
			int num = this.reader.Peek();
			while (num != -1 && !TinyJsonReader.IsWordBreak(checked((char)num)))
			{
				char c = this.ReadChar();
				stringBuilder.Append(c);
				if (c == '.' || c == 'e' || c == 'E')
				{
					flag = true;
				}
				num = this.reader.Peek();
			}
			string s = stringBuilder.ToString();
			if (flag)
			{
				double doubleValue;
				double.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out doubleValue);
				this.ValueType = ValueType.Double;
				this.DoubleValue = doubleValue;
				return;
			}
			long longValue;
			if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out longValue))
			{
				this.ValueType = ValueType.Long;
				this.LongValue = longValue;
				return;
			}
			ulong ulongValue;
			if (ulong.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulongValue))
			{
				this.ValueType = ValueType.ULong;
				this.ULongValue = ulongValue;
				return;
			}
			decimal decimalValue;
			if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimalValue))
			{
				this.ValueType = ValueType.Decimal;
				this.DecimalValue = decimalValue;
				return;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000700C File Offset: 0x0000520C
		private void ReadString()
		{
			this.reader.Read();
			StringBuilder stringBuilder;
			if (this.reusableBuilder == null)
			{
				this.reusableBuilder = new StringBuilder();
				stringBuilder = this.reusableBuilder;
			}
			else
			{
				stringBuilder = this.reusableBuilder;
				stringBuilder.Length = 0;
			}
			while (this.reader.Peek() != -1)
			{
				char c = this.ReadChar();
				if (c == '"')
				{
					this.ValueType = ValueType.String;
					this.StringValue = stringBuilder.ToString();
					return;
				}
				if (c == '\\')
				{
					if (this.reader.Peek() == -1)
					{
						throw new TinyJsonException("Invalid Json String");
					}
					c = this.ReadChar();
					if (c <= '\\')
					{
						if (c == '"' || c == '/' || c == '\\')
						{
							stringBuilder.Append(c);
						}
					}
					else if (c <= 'f')
					{
						if (c != 'b')
						{
							if (c == 'f')
							{
								stringBuilder.Append('\f');
							}
						}
						else
						{
							stringBuilder.Append('\b');
						}
					}
					else if (c != 'n')
					{
						switch (c)
						{
						case 'r':
							stringBuilder.Append('\r');
							break;
						case 't':
							stringBuilder.Append('\t');
							break;
						case 'u':
							stringBuilder.Append(checked((char)Convert.ToInt32(new string(new char[]
							{
								this.ReadChar(),
								this.ReadChar(),
								this.ReadChar(),
								this.ReadChar()
							}), 16)));
							break;
						}
					}
					else
					{
						stringBuilder.Append('\n');
					}
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			throw new TinyJsonException("Invalid Json String");
		}

		// Token: 0x04000056 RID: 86
		private readonly TextReader reader;

		// Token: 0x04000057 RID: 87
		private readonly bool disposeInnerReader;

		// Token: 0x04000058 RID: 88
		private StringBuilder reusableBuilder;
	}
}
