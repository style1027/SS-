using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Engine;
using Engine.Graphics;
using Engine.Serialization;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000184 RID: 388
	public class AutoCanvasWidget : CanvasWidget
	{
		// Token: 0x060009AF RID: 2479 RVA: 0x00062F74 File Offset: 0x00061174
		static AutoCanvasWidget()
		{
			Type type = typeof(Color);
			Color color = default(Color);
			foreach (FieldInfo fieldInfo in type.GetFields())
			{
				if (fieldInfo.IsStatic)
				{
					AutoCanvasWidget.colorMap.Add(fieldInfo.Name.ToLower(), (Color)fieldInfo.GetValue(color));
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00062FE9 File Offset: 0x000611E9
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x00062FF4 File Offset: 0x000611F4
		public string ContentText
		{
			get
			{
				return this.Text;
			}
			set
			{
				this.RenderItems.Clear();
				this.Caches.Clear();
				this.Text = value;
				try
				{
					bool EnteBefore = false;
					bool EnterContent = false;
					bool EnterEnd = false;
					bool EnterEndEnd = false;
					int BP = 0;
					AutoCanvasWidget.Item item = null;
					for (int i = 0; i < this.Text.Length; i++)
					{
						char c = this.Text[i];
						if (c != '<')
						{
							if (c != '>')
							{
								if (c != '\\')
								{
									if (EnterContent)
									{
										this.Caches.Append(c);
									}
									if (EnterEnd)
									{
										if (EnterEndEnd)
										{
											this.Caches.Append(c);
										}
										else
										{
											if (c != '/')
											{
												throw new Exception("Invalid char " + c.ToString() + " at position " + i.ToString());
											}
											BP = i + 1;
											EnterEndEnd = true;
										}
									}
								}
								else
								{
									i++;
								}
							}
							else if (EnteBefore)
							{
								string tmpa = this.Text.Substring(BP, i - BP);
								item.SetName(tmpa);
								EnteBefore = false;
								EnterContent = true;
							}
							else
							{
								if (!EnterEndEnd)
								{
									throw new Exception("Invalid char " + c.ToString() + " at position " + i.ToString());
								}
								string check = this.Caches.ToString();
								this.Caches.Clear();
								this.RenderItems.Add(item);
								EnterEnd = false;
								EnterEndEnd = false;
								BP = i + 1;
								if (item.TagName != check)
								{
									throw new Exception("Invalid element " + check + " <> " + item.TagName);
								}
								item = new AutoCanvasWidget.Item();
							}
						}
						else
						{
							if (EnteBefore)
							{
								throw new Exception("Invalid char " + c.ToString() + " at position " + i.ToString());
							}
							if (EnterContent)
							{
								item.SetContent(this.Caches.ToString());
								EnterContent = false;
								EnterEnd = true;
								this.Caches.Clear();
							}
							else
							{
								EnteBefore = true;
								item = new AutoCanvasWidget.Item();
								string tmpa2 = this.Text.Substring(BP, i - BP);
								BP = i + 1;
								item.SetBeforeText(tmpa2);
							}
						}
					}
					if (BP != this.Text.Length)
					{
						item = new AutoCanvasWidget.Item();
						item.SetBeforeText(this.Text.Substring(BP, this.Text.Length - BP));
						this.RenderItems.Add(item);
					}
					if (EnteBefore || EnterContent || EnterEnd || EnterEndEnd)
					{
						throw new Exception("Invalid element start or end");
					}
					this.ParseSuccess = true;
				}
				catch
				{
					this.RenderItems.Clear();
					this.ParseSuccess = false;
					this.RenderItems.Add(new AutoCanvasWidget.Item
					{
						BeforeText = this.Text
					});
				}
				this.ApplyRenderItems();
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x000632C8 File Offset: 0x000614C8
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x000632D0 File Offset: 0x000614D0
		public bool ParseSuccess { get; set; }

		// Token: 0x060009B5 RID: 2485 RVA: 0x00063302 File Offset: 0x00061502
		public void Add(Widget widget)
		{
			this.Children.Add(widget);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00063310 File Offset: 0x00061510
		public void Remove(Widget widget)
		{
			this.Children.Remove(widget);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00063320 File Offset: 0x00061520
		public string RemoveEndChar()
		{
			if (this.RenderItems.Count > 0)
			{
				AutoCanvasWidget.Item item = this.RenderItems[this.RenderItems.Count - 1];
				if (string.IsNullOrEmpty(item.TagName))
				{
					item.BeforeText = item.BeforeText.Remove(item.BeforeText.Length - 1, 1);
					if (item.BeforeText.Length == 0)
					{
						this.RenderItems.Remove(item);
					}
				}
				else if (!string.IsNullOrEmpty(item.BeforeText))
				{
					item.TagName = string.Empty;
					item.Content = string.Empty;
					item.Value = string.Empty;
				}
				else
				{
					this.RenderItems.Remove(item);
				}
			}
			this.Caches.Clear();
			foreach (AutoCanvasWidget.Item c in this.RenderItems)
			{
				this.Caches.Append(c.ToString());
			}
			this.ApplyRenderItems();
			return this.Caches.ToString();
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0006344C File Offset: 0x0006164C
		public void ApplyRenderItems()
		{
			this.Children.Clear();
			using (List<AutoCanvasWidget.Item>.Enumerator enumerator = this.RenderItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AutoCanvasWidget.Item item2 = enumerator.Current;
					LabelWidget labelWidget = new LabelWidget
					{
						Text = item2.BeforeText,
						Margin = new Vector2(0f, -5f),
						FontScale = 1f,
						WordWrap = true
					};
					base.AddChildren(labelWidget);
					if (!string.IsNullOrEmpty(item2.TagName))
					{
						string tagName = item2.TagName;
						if (!(tagName == "c"))
						{
							if (!(tagName == "em"))
							{
								if (!(tagName == "b"))
								{
									if (!(tagName == "p"))
									{
										LabelWidget labelWidget2 = new LabelWidget
										{
											Text = item2.Content,
											Margin = new Vector2(0f, -5f),
											Color = Color.White,
											FontScale = 1f,
											WordWrap = true
										};
										base.AddChildren(labelWidget2);
									}
									else
									{
										LabelWidget labelWidget2 = new LabelWidget
										{
											Text = "*位置*",
											Margin = new Vector2(0f, -5f),
											Color = Color.SkyBlue,
											FontScale = 1f,
											WordWrap = true
										};
										ClickableWidget clickWidget = new ClickableWidget();
										CanvasWidget c = new CanvasWidget
										{
											Size = new Vector2(82f, 32f)
										};
										c.AddChildren(clickWidget);
										c.AddChildren(labelWidget2);
										this.events.Add(clickWidget, delegate
										{
											Vector3 pp = HumanReadableConverter.ConvertFromString<Vector3>(item2.Content);
											if (CommonLib.MainPlayer != null)
											{
												CommonLib.MainPlayer.ComponentBody.Position = pp;
											}
										});
										base.AddChildren(c);
									}
								}
								else
								{
									int id2 = 0;
									int.TryParse(item2.Content, out id2);
									BlockIconWidget block = new BlockIconWidget
									{
										VerticalAlignment = WidgetAlignment.Center,
										Depth = 0f
									};
									block.Size = new Vector2(24f);
									block.Value = Terrain.ExtractContents(id2);
									base.AddChildren(block);
								}
							}
							else
							{
								int id3;
								int.TryParse(item2.Content, out id3);
								id3 = MathUtils.Clamp(id3, 10, 90);
								base.AddChildren(new RectangleWidget
								{
									Size = new Vector2(24f),
									VerticalAlignment = WidgetAlignment.Far,
									HorizontalAlignment = WidgetAlignment.Center,
									FillColor = Color.White,
									OutlineColor = Color.Transparent,
									Subtexture = new Subtexture(ContentManager.Get<Texture2D>("Textures/emojis/" + id3.ToString(), null), Vector2.Zero, Vector2.One)
								});
							}
						}
						else
						{
							LabelWidget labelWidget2 = new LabelWidget
							{
								Text = item2.Content,
								Margin = new Vector2(0f, -5f),
								Color = Color.White,
								FontScale = 1f,
								WordWrap = true
							};
							Color color;
							if (AutoCanvasWidget.colorMap.TryGetValue(item2.Value.ToLower(), out color))
							{
								labelWidget2.Color = color;
							}
							else
							{
								object result;
								HumanReadableConverter.TryConvertFromString(typeof(Color), item2.Content, out result);
								if (result != null)
								{
									Color color2 = (Color)result;
									labelWidget2.Color = color2;
								}
							}
							base.AddChildren(labelWidget2);
						}
					}
				}
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000637FC File Offset: 0x000619FC
		public override void Update()
		{
			foreach (KeyValuePair<ClickableWidget, Action> item in this.events)
			{
				if (item.Key.IsClicked)
				{
					Action value = item.Value;
					if (value != null)
					{
						value();
					}
				}
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00063868 File Offset: 0x00061A68
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			float currentX = 0f;
			float currentY = 0f;
			float currentLineHeight = 0f;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					child.Measure(new Vector2(parentAvailableSize.X, 0f));
					currentLineHeight = MathUtils.Max(currentLineHeight, child.DesiredSize.Y);
					if (currentX + child.DesiredSize.X > parentAvailableSize.X)
					{
						currentY += currentLineHeight;
						currentX = 0f;
						currentLineHeight = MathUtils.Max(0f, child.DesiredSize.Y);
					}
					currentX += child.DesiredSize.X;
				}
			}
			base.DesiredSize = new Vector2(currentX, currentY + currentLineHeight);
			base.Size = base.DesiredSize;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00063964 File Offset: 0x00061B64
		public override void ArrangeOverride()
		{
			float startX = 0f;
			float startY = 0f;
			float currentLineHeight = 0f;
			for (int i = 0; i < this.Children.Count; i++)
			{
				Widget widget = this.Children[i];
				if (widget.IsVisible)
				{
					widget.Arrange(new Vector2(startX, startY), new Vector2(widget.DesiredSize.X, widget.DesiredSize.Y));
					currentLineHeight = MathUtils.Max(currentLineHeight, widget.ActualSize.Y);
					if (widget.ActualSize.X + startX > base.ActualSize.X)
					{
						startY += currentLineHeight;
						startX = 0f;
						currentLineHeight = MathUtils.Max(0f, widget.ActualSize.Y);
						widget.Arrange(new Vector2(startX, startY) + widget.Margin, widget.ActualSize);
					}
					startX += widget.ActualSize.X;
				}
			}
		}

		// Token: 0x040005C1 RID: 1473
		public static Dictionary<string, Color> colorMap = new Dictionary<string, Color>();

		// Token: 0x040005C2 RID: 1474
		public string Text;

		// Token: 0x040005C3 RID: 1475
		private StringBuilder Caches = new StringBuilder();

		// Token: 0x040005C4 RID: 1476
		public List<AutoCanvasWidget.Item> RenderItems = new List<AutoCanvasWidget.Item>();

		// Token: 0x040005C6 RID: 1478
		public Dictionary<ClickableWidget, Action> events = new Dictionary<ClickableWidget, Action>();

		// Token: 0x02000570 RID: 1392
		public class Item
		{
			// Token: 0x06002CC7 RID: 11463 RVA: 0x0015D868 File Offset: 0x0015BA68
			public void SetName(string name)
			{
				string[] vs = name.Split(new char[]
				{
					'='
				}, StringSplitOptions.None);
				if (vs.Length == 2)
				{
					this.TagName = vs[0];
					this.Value = vs[1];
					return;
				}
				this.TagName = name;
			}

			// Token: 0x06002CC8 RID: 11464 RVA: 0x0015D8A8 File Offset: 0x0015BAA8
			public void SetContent(string text)
			{
				this.Content = this.Format(text);
			}

			// Token: 0x06002CC9 RID: 11465 RVA: 0x0015D8B7 File Offset: 0x0015BAB7
			public void SetBeforeText(string text)
			{
				this.BeforeText = this.Format(text);
			}

			// Token: 0x06002CCA RID: 11466 RVA: 0x0015D8C6 File Offset: 0x0015BAC6
			public string Format(string text)
			{
				if (text == null)
				{
					return string.Empty;
				}
				return text.Replace("\\<", "<").Replace("\\>", ">").Replace("\\\\", "\\");
			}

			// Token: 0x06002CCB RID: 11467 RVA: 0x0015D900 File Offset: 0x0015BB00
			public override string ToString()
			{
				if (string.IsNullOrEmpty(this.TagName))
				{
					return this.BeforeText;
				}
				if (string.IsNullOrEmpty(this.Value))
				{
					return string.Format("{3}<{0}>{1}</{2}>", new object[]
					{
						this.TagName,
						this.Content,
						this.TagName,
						this.BeforeText
					});
				}
				return string.Format("{4}<{0}={3}>{1}</{2}>", new object[]
				{
					this.TagName,
					this.Content,
					this.TagName,
					this.Value,
					this.BeforeText
				});
			}

			// Token: 0x04001E5B RID: 7771
			public string BeforeText = string.Empty;

			// Token: 0x04001E5C RID: 7772
			public string TagName = string.Empty;

			// Token: 0x04001E5D RID: 7773
			public string Content = string.Empty;

			// Token: 0x04001E5E RID: 7774
			public string Value = string.Empty;
		}
	}
}
