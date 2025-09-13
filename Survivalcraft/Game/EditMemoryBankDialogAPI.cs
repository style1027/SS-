using System;
using System.Collections.Generic;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x020003D6 RID: 982
	public class EditMemoryBankDialogAPI : Dialog
	{
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00126BE0 File Offset: 0x00124DE0
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x00126BE8 File Offset: 0x00124DE8
		public byte LastOutput { get; set; }

		// Token: 0x060020B1 RID: 8369 RVA: 0x00126BF4 File Offset: 0x00124DF4
		public EditMemoryBankDialogAPI(MemoryBankData memoryBankData, Action onCancel)
		{
			this.memory = memoryBankData;
			this.Data.Clear();
			this.Data.AddRange(this.memory.Data);
			CanvasWidget canvasWidget = new CanvasWidget
			{
				Size = new Vector2(600f, 500f),
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center
			};
			RectangleWidget rectangleWidget = new RectangleWidget
			{
				FillColor = new Color(0, 0, 0, 255),
				OutlineColor = new Color(128, 128, 128, 128),
				OutlineThickness = 2f
			};
			StackPanelWidget stackPanel = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical
			};
			LabelWidget labelWidget = new LabelWidget
			{
				Text = LanguageControl.GetContentWidgets(base.GetType().Name, 0),
				HorizontalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(0f, 10f)
			};
			StackPanelWidget stackPanelWidget = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Near,
				VerticalAlignment = WidgetAlignment.Near,
				Margin = new Vector2(10f, 10f)
			};
			this.Children.Add(canvasWidget);
			canvasWidget.Children.Add(rectangleWidget);
			canvasWidget.Children.Add(stackPanel);
			stackPanel.Children.Add(labelWidget);
			stackPanel.Children.Add(stackPanelWidget);
			stackPanelWidget.Children.Add(this.initData());
			stackPanelWidget.Children.Add(this.initButton());
			this.MainView = stackPanel;
			this.onCancel = onCancel;
			this.lastvalue = (int)this.memory.Read(0);
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x00126DB0 File Offset: 0x00124FB0
		public byte Read(int address)
		{
			if (address >= 0 && address < this.Data.Count)
			{
				return this.Data.Array[address];
			}
			return 0;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00126DD4 File Offset: 0x00124FD4
		public void Write(int address, byte data)
		{
			if (address >= 0 && address < this.Data.Count)
			{
				this.Data.Array[address] = data;
				return;
			}
			if (address >= 0 && address < 256 && data != 0)
			{
				this.Data.Count = MathUtils.Max(this.Data.Count, address + 1);
				this.Data.Array[address] = data;
			}
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00126E40 File Offset: 0x00125040
		public void LoadString(string data)
		{
			string[] array = data.Split(new char[]
			{
				';'
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 1)
			{
				string text = array[0];
				text = text.TrimEnd(new char[]
				{
					'0'
				});
				this.Data.Clear();
				for (int i = 0; i < MathUtils.Min(text.Length, 256); i++)
				{
					int num = MemoryBankData.m_hexChars.IndexOf(char.ToUpperInvariant(text[i]));
					if (num < 0)
					{
						num = 0;
					}
					this.Data.Add((byte)num);
				}
			}
			if (array.Length >= 2)
			{
				string text2 = array[1];
				int num2 = MemoryBankData.m_hexChars.IndexOf(char.ToUpperInvariant(text2[0]));
				if (num2 < 0)
				{
					num2 = 0;
				}
				this.LastOutput = (byte)num2;
			}
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00126F01 File Offset: 0x00125101
		public string SaveString()
		{
			return this.SaveString(true);
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00126F0C File Offset: 0x0012510C
		public string SaveString(bool saveLastOutput)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = this.Data.Count;
			for (int i = 0; i < num; i++)
			{
				int index = MathUtils.Clamp((int)this.Data.Array[i], 0, 15);
				stringBuilder.Append(MemoryBankData.m_hexChars[index]);
			}
			if (saveLastOutput)
			{
				stringBuilder.Append(';');
				stringBuilder.Append(MemoryBankData.m_hexChars[MathUtils.Clamp((int)this.LastOutput, 0, 15)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x00126F90 File Offset: 0x00125190
		public Widget initData()
		{
			StackPanelWidget stack = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical,
				VerticalAlignment = WidgetAlignment.Center,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(10f, 0f)
			};
			for (int i = 0; i < 17; i++)
			{
				StackPanelWidget line = new StackPanelWidget
				{
					Direction = LayoutDirection.Horizontal
				};
				for (int j = 0; j < 17; j++)
				{
					int addr = (i - 1) * 16 + (j - 1);
					if (j > 0 && i > 0)
					{
						ClickTextWidget clickTextWidget = new ClickTextWidget(new Vector2(22f), string.Format("{0}", MemoryBankData.m_hexChars[(int)this.Read(addr)]), delegate()
						{
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							this.clickpos = addr;
							this.isclick = true;
						}, false);
						this.list.Add(clickTextWidget);
						line.Children.Add(clickTextWidget);
					}
					else
					{
						int p;
						if (i == 0 && j > 0)
						{
							p = j - 1;
						}
						else
						{
							if (j != 0 || i <= 0)
							{
								ClickTextWidget click = new ClickTextWidget(new Vector2(22f), "", null, false);
								line.Children.Add(click);
								goto IL_181;
							}
							p = i - 1;
						}
						ClickTextWidget clickTextWidget2 = new ClickTextWidget(new Vector2(22f), MemoryBankData.m_hexChars[p].ToString(), delegate()
						{
						}, false);
						clickTextWidget2.labelWidget.Color = Color.DarkGray;
						line.Children.Add(clickTextWidget2);
					}
					IL_181:;
				}
				stack.Children.Add(line);
			}
			return stack;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x00127144 File Offset: 0x00125344
		public Widget makeFuncButton(string txt, Action func)
		{
			return new ClickTextWidget(new Vector2(40f), txt, func, true)
			{
				BorderColor = Color.White,
				Margin = new Vector2(2f),
				labelWidget = 
				{
					FontScale = ((txt.Length > 1) ? 0.7f : 1f),
					Color = Color.White
				}
			};
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x001271B0 File Offset: 0x001253B0
		public Widget initButton()
		{
			StackPanelWidget stack = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical,
				VerticalAlignment = WidgetAlignment.Center,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(10f, 10f)
			};
			for (int i = 0; i < 6; i++)
			{
				StackPanelWidget stackPanelWidget = new StackPanelWidget
				{
					Direction = LayoutDirection.Horizontal
				};
				for (int j = 0; j < 3; j++)
				{
					int cc = i * 3 + j;
					if (cc < 15)
					{
						int pp = cc + 1;
						stackPanelWidget.Children.Add(this.makeFuncButton(string.Format("{0}", MemoryBankData.m_hexChars[pp]), delegate
						{
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							if (!this.isSetPos)
							{
								this.Write(this.clickpos, (byte)pp);
								this.lastvalue = pp;
								this.clickpos++;
								if (this.clickpos >= 255)
								{
									this.clickpos = 0;
								}
								this.isclick = true;
								return;
							}
							if (this.setPosN == 0)
							{
								this.clickpos = 16 * pp;
							}
							else if (this.setPosN == 1)
							{
								this.clickpos += pp;
							}
							this.setPosN++;
							if (this.setPosN == 2)
							{
								if (this.clickpos > 255)
								{
									this.clickpos = 0;
								}
								this.setPosN = 0;
								this.isclick = true;
								this.isSetPos = false;
							}
						}));
					}
					else if (cc == 15)
					{
						stackPanelWidget.Children.Add(this.makeFuncButton(string.Format("{0}", MemoryBankData.m_hexChars[0]), delegate
						{
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							if (!this.isSetPos)
							{
								this.Write(this.clickpos, 0);
								this.lastvalue = 0;
								this.clickpos++;
								if (this.clickpos >= 255)
								{
									this.clickpos = 0;
								}
								this.isclick = true;
								return;
							}
							if (this.setPosN == 0)
							{
								this.clickpos = 0;
							}
							else if (this.setPosN == 1)
							{
								this.clickpos = this.clickpos;
							}
							this.setPosN++;
							if (this.setPosN == 2)
							{
								if (this.clickpos > 255)
								{
									this.clickpos = 0;
								}
								this.setPosN = 0;
								this.isclick = true;
								this.isSetPos = false;
							}
						}));
					}
					else if (cc == 16)
					{
						stackPanelWidget.Children.Add(this.makeFuncButton(LanguageControl.GetContentWidgets(base.GetType().Name, 1), delegate
						{
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							for (int ai = 0; ai < this.Data.Count; ai++)
							{
								this.Write(ai, 0);
							}
							this.isclick = true;
						}));
					}
					else if (cc == 17)
					{
						stackPanelWidget.Children.Add(this.makeFuncButton(LanguageControl.GetContentWidgets(base.GetType().Name, 2), delegate
						{
							AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
							DynamicArray<byte> tmp = new DynamicArray<byte>();
							tmp.AddRange(this.Data);
							tmp.Count = 256;
							for (int c = 0; c < 16; c++)
							{
								for (int d = 0; d < 16; d++)
								{
									this.Write(c + d * 16, tmp[c * 16 + d]);
								}
							}
							this.clickpos = 0;
							this.isclick = true;
						}));
					}
				}
				stack.Children.Add(stackPanelWidget);
			}
			LabelWidget labelWidget = new LabelWidget
			{
				FontScale = 0.8f,
				Text = LanguageControl.GetContentWidgets(base.GetType().Name, 3),
				HorizontalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(0f, 10f),
				Color = Color.DarkGray
			};
			stack.Children.Add(labelWidget);
			stack.Children.Add(this.makeTextBox(delegate(TextBoxWidget textBoxWidget)
			{
				this.LoadString(textBoxWidget.Text);
				this.isclick = true;
			}, this.memory.SaveString(false)));
			stack.Children.Add(EditMemoryBankDialogAPI.MakeButton(LanguageControl.GetContentWidgets(base.GetType().Name, 4), delegate
			{
				for (int k = 0; k < this.Data.Count; k++)
				{
					this.memory.Write(k, this.Data[k]);
				}
				Action action = this.onCancel;
				if (action != null)
				{
					action();
				}
				AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				DialogsManager.HideDialog(this);
			}));
			stack.Children.Add(EditMemoryBankDialogAPI.MakeButton(LanguageControl.GetContentWidgets(base.GetType().Name, 5), delegate
			{
				AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				DialogsManager.HideDialog(this);
				this.isclick = true;
			}));
			return stack;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x00127424 File Offset: 0x00125624
		public Widget makeTextBox(Action<TextBoxWidget> ac, string text = "")
		{
			CanvasWidget canvasWidget = new CanvasWidget
			{
				HorizontalAlignment = WidgetAlignment.Center
			};
			RectangleWidget rectangleWidget = new RectangleWidget
			{
				FillColor = Color.Black,
				OutlineColor = Color.White,
				Size = new Vector2(120f, 30f)
			};
			StackPanelWidget stack = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical
			};
			TextBoxWidget textBox = new TextBoxWidget
			{
				VerticalAlignment = WidgetAlignment.Center,
				Color = new Color(255, 255, 255),
				Margin = new Vector2(4f, 0f),
				Size = new Vector2(120f, 30f),
				MaximumLength = 256
			};
			textBox.FontScale = 0.7f;
			textBox.Text = text;
			textBox.TextChanged += ac;
			stack.Children.Add(textBox);
			canvasWidget.Children.Add(rectangleWidget);
			canvasWidget.Children.Add(stack);
			return canvasWidget;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x00127518 File Offset: 0x00125718
		private static Widget MakeButton(string txt, Action tas)
		{
			return new ClickTextWidget(new Vector2(120f, 30f), txt, tas, false)
			{
				BorderColor = Color.White,
				Margin = new Vector2(0f, 3f),
				labelWidget = 
				{
					FontScale = 0.7f,
					Color = Color.Green
				}
			};
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x00127580 File Offset: 0x00125780
		public override void Update()
		{
			if (base.Input.Back || base.Input.Cancel)
			{
				DialogsManager.HideDialog(this);
			}
			if (this.isSetPos)
			{
				this.list[this.clickpos].BorderColor = Color.Red;
				return;
			}
			if (!this.isclick)
			{
				return;
			}
			for (int i = 0; i < this.list.Count; i++)
			{
				if (i == this.clickpos)
				{
					this.list[i].BorderColor = Color.Yellow;
				}
				else
				{
					this.list[i].BorderColor = Color.Transparent;
				}
				this.list[i].labelWidget.Text = string.Format("{0}", MemoryBankData.m_hexChars[(int)this.Read(i)]);
			}
			this.isclick = false;
		}

		// Token: 0x040016B9 RID: 5817
		public MemoryBankData memory;

		// Token: 0x040016BA RID: 5818
		public DynamicArray<byte> Data = new DynamicArray<byte>();

		// Token: 0x040016BB RID: 5819
		public StackPanelWidget MainView;

		// Token: 0x040016BC RID: 5820
		public Action onCancel;

		// Token: 0x040016BD RID: 5821
		public int clickpos;

		// Token: 0x040016BE RID: 5822
		public bool isSetPos;

		// Token: 0x040016BF RID: 5823
		public int setPosN;

		// Token: 0x040016C0 RID: 5824
		public int lastvalue;

		// Token: 0x040016C1 RID: 5825
		public bool isclick = true;

		// Token: 0x040016C2 RID: 5826
		public List<ClickTextWidget> list = new List<ClickTextWidget>();
	}
}
