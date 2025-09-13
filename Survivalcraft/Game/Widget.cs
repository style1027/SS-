using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Serialization;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000402 RID: 1026
	public class Widget : IDisposable
	{
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600232E RID: 9006 RVA: 0x0013A10B File Offset: 0x0013830B
		// (set) Token: 0x0600232F RID: 9007 RVA: 0x0013A114 File Offset: 0x00138314
		public WidgetInput WidgetsHierarchyInput
		{
			get
			{
				return this.m_widgetsHierarchyInput;
			}
			set
			{
				if (value == null)
				{
					if (this.m_widgetsHierarchyInput != null)
					{
						this.m_widgetsHierarchyInput.m_widget = null;
						this.m_widgetsHierarchyInput = null;
					}
					return;
				}
				if (value.m_widget != null && value.m_widget != this)
				{
					throw new InvalidOperationException("WidgetInput already assigned to another widget.");
				}
				value.m_widget = this;
				this.m_widgetsHierarchyInput = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x0013A16C File Offset: 0x0013836C
		public WidgetInput Input
		{
			get
			{
				Widget widget = this;
				while (widget.WidgetsHierarchyInput == null)
				{
					widget = widget.ParentWidget;
					if (widget == null)
					{
						return WidgetInput.EmptyInput;
					}
				}
				return widget.WidgetsHierarchyInput;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06002331 RID: 9009 RVA: 0x0013A199 File Offset: 0x00138399
		// (set) Token: 0x06002332 RID: 9010 RVA: 0x0013A1A1 File Offset: 0x001383A1
		public Matrix LayoutTransform
		{
			get
			{
				return this.m_layoutTransform;
			}
			set
			{
				this.m_layoutTransform = value;
				this.m_isLayoutTransformIdentity = (value == Matrix.Identity);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06002333 RID: 9011 RVA: 0x0013A1BB File Offset: 0x001383BB
		// (set) Token: 0x06002334 RID: 9012 RVA: 0x0013A1C3 File Offset: 0x001383C3
		public Matrix RenderTransform
		{
			get
			{
				return this.m_renderTransform;
			}
			set
			{
				this.m_renderTransform = value;
				this.m_isRenderTransformIdentity = (value == Matrix.Identity);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06002335 RID: 9013 RVA: 0x0013A1DD File Offset: 0x001383DD
		public Matrix GlobalTransform
		{
			get
			{
				return this.m_globalTransform;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x0013A1E8 File Offset: 0x001383E8
		public float GlobalScale
		{
			get
			{
				if (this.m_globalScale == null)
				{
					this.m_globalScale = new float?(this.m_globalTransform.Right.Length());
				}
				return this.m_globalScale.Value;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x0013A22B File Offset: 0x0013842B
		public Matrix InvertedGlobalTransform
		{
			get
			{
				if (this.m_invertedGlobalTransform == null)
				{
					this.m_invertedGlobalTransform = new Matrix?(Matrix.Invert(this.m_globalTransform));
				}
				return this.m_invertedGlobalTransform.Value;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06002338 RID: 9016 RVA: 0x0013A25B File Offset: 0x0013845B
		public BoundingRectangle GlobalBounds
		{
			get
			{
				return this.m_globalBounds;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x0013A263 File Offset: 0x00138463
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x0013A26B File Offset: 0x0013846B
		public Color ColorTransform
		{
			get
			{
				return this.m_colorTransform;
			}
			set
			{
				this.m_colorTransform = value;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x0013A274 File Offset: 0x00138474
		public Color GlobalColorTransform
		{
			get
			{
				return this.m_globalColorTransform;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x0013A27C File Offset: 0x0013847C
		// (set) Token: 0x0600233D RID: 9021 RVA: 0x0013A284 File Offset: 0x00138484
		public virtual string Title { get; set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600233E RID: 9022 RVA: 0x0013A28D File Offset: 0x0013848D
		// (set) Token: 0x0600233F RID: 9023 RVA: 0x0013A295 File Offset: 0x00138495
		public virtual string Name { get; set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06002340 RID: 9024 RVA: 0x0013A29E File Offset: 0x0013849E
		// (set) Token: 0x06002341 RID: 9025 RVA: 0x0013A2A6 File Offset: 0x001384A6
		public object Tag { get; set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x0013A2AF File Offset: 0x001384AF
		// (set) Token: 0x06002343 RID: 9027 RVA: 0x0013A2B7 File Offset: 0x001384B7
		public virtual bool IsVisible
		{
			get
			{
				return this.m_isVisible;
			}
			set
			{
				if (value != this.m_isVisible)
				{
					this.m_isVisible = value;
					if (!this.m_isVisible)
					{
						this.UpdateCeases();
					}
				}
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x0013A2D7 File Offset: 0x001384D7
		// (set) Token: 0x06002345 RID: 9029 RVA: 0x0013A2DF File Offset: 0x001384DF
		public virtual bool IsEnabled
		{
			get
			{
				return this.m_isEnabled;
			}
			set
			{
				if (value != this.m_isEnabled)
				{
					this.m_isEnabled = value;
					if (!this.m_isEnabled)
					{
						this.UpdateCeases();
					}
				}
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x0013A2FF File Offset: 0x001384FF
		// (set) Token: 0x06002347 RID: 9031 RVA: 0x0013A307 File Offset: 0x00138507
		public virtual bool IsHitTestVisible { get; set; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x0013A310 File Offset: 0x00138510
		public bool IsVisibleGlobal
		{
			get
			{
				return this.IsVisible && (this.ParentWidget == null || this.ParentWidget.IsVisibleGlobal);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x0013A331 File Offset: 0x00138531
		public bool IsEnabledGlobal
		{
			get
			{
				return this.IsEnabled && (this.ParentWidget == null || this.ParentWidget.IsEnabledGlobal);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x0013A352 File Offset: 0x00138552
		// (set) Token: 0x0600234B RID: 9035 RVA: 0x0013A35A File Offset: 0x0013855A
		public bool ClampToBounds { get; set; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600234C RID: 9036 RVA: 0x0013A363 File Offset: 0x00138563
		// (set) Token: 0x0600234D RID: 9037 RVA: 0x0013A36B File Offset: 0x0013856B
		public virtual Vector2 Margin { get; set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x0013A374 File Offset: 0x00138574
		// (set) Token: 0x0600234F RID: 9039 RVA: 0x0013A37C File Offset: 0x0013857C
		public virtual WidgetAlignment HorizontalAlignment { get; set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x0013A385 File Offset: 0x00138585
		// (set) Token: 0x06002351 RID: 9041 RVA: 0x0013A38D File Offset: 0x0013858D
		public virtual WidgetAlignment VerticalAlignment { get; set; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x0013A396 File Offset: 0x00138596
		public Vector2 ActualSize
		{
			get
			{
				return this.m_actualSize;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x0013A39E File Offset: 0x0013859E
		// (set) Token: 0x06002354 RID: 9044 RVA: 0x0013A3A6 File Offset: 0x001385A6
		public Vector2 DesiredSize
		{
			get
			{
				return this.m_desiredSize;
			}
			set
			{
				this.m_desiredSize = value;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x0013A3AF File Offset: 0x001385AF
		public Vector2 ParentDesiredSize
		{
			get
			{
				return this.m_parentDesiredSize;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x0013A3B7 File Offset: 0x001385B7
		// (set) Token: 0x06002357 RID: 9047 RVA: 0x0013A3BF File Offset: 0x001385BF
		public bool IsUpdateEnabled { get; set; } = true;

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x0013A3C8 File Offset: 0x001385C8
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x0013A3D0 File Offset: 0x001385D0
		public bool IsDrawEnabled { get; set; } = true;

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x0013A3D9 File Offset: 0x001385D9
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x0013A3E1 File Offset: 0x001385E1
		public bool IsDrawRequired { get; set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x0013A3EA File Offset: 0x001385EA
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x0013A3F2 File Offset: 0x001385F2
		public bool IsOverdrawRequired { get; set; }

		// Token: 0x17000595 RID: 1429
		// (set) Token: 0x0600235E RID: 9054 RVA: 0x0013A3FB File Offset: 0x001385FB
		public XElement Style
		{
			set
			{
				this.LoadContents(null, value);
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x0013A405 File Offset: 0x00138605
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x0013A40D File Offset: 0x0013860D
		public ContainerWidget ParentWidget { get; set; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x0013A416 File Offset: 0x00138616
		public Widget RootWidget
		{
			get
			{
				if (this.ParentWidget == null)
				{
					return this;
				}
				return this.ParentWidget.RootWidget;
			}
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x0013A430 File Offset: 0x00138630
		public Widget()
		{
			this.IsVisible = true;
			this.IsHitTestVisible = true;
			this.IsEnabled = true;
			this.DesiredSize = new Vector2(float.PositiveInfinity);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x0013A4B0 File Offset: 0x001386B0
		public static Widget LoadWidget(object eventsTarget, XElement node, ContainerWidget parentWidget)
		{
			if (node.Name.LocalName.Contains("."))
			{
				throw new NotImplementedException("Node property specification not implemented.");
			}
			Widget widget = Activator.CreateInstance(Widget.FindTypeFromXmlName(node.Name.LocalName, node.Name.NamespaceName)) as Widget;
			if (widget == null)
			{
				throw new Exception("Type \"" + node.Name.LocalName + "\" is not a Widget.");
			}
			ModsManager.HookAction("OnWidgetConstruct", delegate(ModLoader loader)
			{
				loader.OnWidgetConstruct(ref widget);
				return false;
			});
			if (parentWidget != null)
			{
				parentWidget.Children.Add(widget);
			}
			widget.LoadContents(eventsTarget, node);
			return widget;
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x0013A575 File Offset: 0x00138775
		public void LoadContents(object eventsTarget, XElement node)
		{
			this.LoadProperties(eventsTarget, node);
			this.LoadChildren(eventsTarget, node);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x0013A588 File Offset: 0x00138788
		public void LoadProperties(object eventsTarget, XElement node)
		{
			IEnumerable<PropertyInfo> runtimeProperties = base.GetType().GetRuntimeProperties();
			using (IEnumerator<XAttribute> enumerator = node.Attributes().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					XAttribute attribute = enumerator.Current;
					if (!attribute.IsNamespaceDeclaration && !attribute.Name.LocalName.StartsWith("_"))
					{
						if (attribute.Name.LocalName.Contains('.'))
						{
							string[] array = attribute.Name.LocalName.Split(new char[]
							{
								'.'
							});
							if (array.Length != 2)
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Attached property reference must have form \"TypeName.PropertyName\", property \"",
									attribute.Name.LocalName,
									"\" in widget of type \"",
									base.GetType().FullName,
									"\"."
								}));
							}
							Type type = Widget.FindTypeFromXmlName(array[0], (attribute.Name.NamespaceName != string.Empty) ? attribute.Name.NamespaceName : node.Name.NamespaceName);
							string setterName = "Set" + array[1];
							MethodInfo methodInfo = type.GetRuntimeMethods().FirstOrDefault((MethodInfo mi) => mi.Name == setterName && mi.IsPublic && mi.IsStatic);
							if (!(methodInfo != null))
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Attached property public static setter method \"",
									setterName,
									"\" not found, property \"",
									attribute.Name.LocalName,
									"\" in widget of type \"",
									base.GetType().FullName,
									"\"."
								}));
							}
							ParameterInfo[] parameters = methodInfo.GetParameters();
							if (parameters.Length != 2 || !(parameters[0].ParameterType == typeof(Widget)))
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Attached property setter method must take 2 parameters and first one must be of type Widget, property \"",
									attribute.Name.LocalName,
									"\" in widget of type \"",
									base.GetType().FullName,
									"\"."
								}));
							}
							object obj = HumanReadableConverter.ConvertFromString(parameters[1].ParameterType, attribute.Value);
							methodInfo.Invoke(null, new object[]
							{
								this,
								obj
							});
						}
						else
						{
							PropertyInfo propertyInfo = (from pi in runtimeProperties
							where pi.Name == attribute.Name.LocalName
							select pi).FirstOrDefault<PropertyInfo>();
							if (!(propertyInfo != null))
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Property \"",
									attribute.Name.LocalName,
									"\" not found in widget of type \"",
									base.GetType().FullName,
									"\"."
								}));
							}
							if (attribute.Value.StartsWith("{") && attribute.Value.EndsWith("}"))
							{
								string name = attribute.Value.Substring(1, attribute.Value.Length - 2);
								object value = ContentManager.Get(propertyInfo.PropertyType, name, null);
								propertyInfo.SetValue(this, value, null);
							}
							else
							{
								object obj2 = HumanReadableConverter.ConvertFromString(propertyInfo.PropertyType, attribute.Value);
								if (propertyInfo.PropertyType == typeof(string))
								{
									obj2 = ((string)obj2).Replace("\\n", "\n").Replace("\\t", "\t");
								}
								propertyInfo.SetValue(this, obj2, null);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x0013A980 File Offset: 0x00138B80
		public void LoadChildren(object eventsTarget, XElement node)
		{
			if (node.HasElements)
			{
				ContainerWidget containerWidget = this as ContainerWidget;
				if (containerWidget == null)
				{
					throw new Exception("Type \"" + node.Name.LocalName + "\" is not a ContainerWidget, but it contains child widgets.");
				}
				foreach (XElement item in node.Elements())
				{
					if (Widget.IsNodeIncludedOnCurrentPlatform(item))
					{
						Widget widget = null;
						string attributeValue = XmlUtils.GetAttributeValue<string>(item, "Name", null);
						if (attributeValue != null)
						{
							widget = containerWidget.Children.Find(attributeValue, false);
						}
						if (widget != null)
						{
							widget.LoadContents(eventsTarget, item);
						}
						else
						{
							Widget.LoadWidget(eventsTarget, item, containerWidget);
						}
					}
				}
			}
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x0013AA3C File Offset: 0x00138C3C
		public bool IsChildWidgetOf(ContainerWidget containerWidget)
		{
			return containerWidget == this.ParentWidget || (this.ParentWidget != null && this.ParentWidget.IsChildWidgetOf(containerWidget));
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x0013AA5F File Offset: 0x00138C5F
		public virtual void ChangeParent(ContainerWidget parentWidget)
		{
			if (parentWidget != this.ParentWidget)
			{
				this.ParentWidget = parentWidget;
				if (parentWidget == null)
				{
					this.UpdateCeases();
				}
			}
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x0013AA7C File Offset: 0x00138C7C
		public void Measure(Vector2 parentAvailableSize)
		{
			if (this.MeasureOverride1 != null)
			{
				this.MeasureOverride1(parentAvailableSize);
				return;
			}
			this.MeasureOverride(parentAvailableSize);
			if (this.DesiredSize.X != float.PositiveInfinity && this.DesiredSize.Y != float.PositiveInfinity)
			{
				BoundingRectangle boundingRectangle = this.TransformBoundsToParent(this.DesiredSize);
				this.m_parentDesiredSize = boundingRectangle.Size();
				this.m_parentOffset = -boundingRectangle.Min;
				return;
			}
			this.m_parentDesiredSize = this.DesiredSize;
			this.m_parentOffset = Vector2.Zero;
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x0013AB0E File Offset: 0x00138D0E
		public virtual void MeasureOverride(Vector2 parentAvailableSize)
		{
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x0013AB10 File Offset: 0x00138D10
		public void Arrange(Vector2 position, Vector2 parentActualSize)
		{
			float num = this.m_layoutTransform.M11 * this.m_layoutTransform.M11;
			float num2 = this.m_layoutTransform.M12 * this.m_layoutTransform.M12;
			float num3 = this.m_layoutTransform.M21 * this.m_layoutTransform.M21;
			float num4 = this.m_layoutTransform.M22 * this.m_layoutTransform.M22;
			this.m_actualSize.X = (num * parentActualSize.X + num3 * parentActualSize.Y) / (num + num3);
			this.m_actualSize.Y = (num2 * parentActualSize.X + num4 * parentActualSize.Y) / (num2 + num4);
			this.m_parentOffset = -this.TransformBoundsToParent(this.m_actualSize).Min;
			this.m_globalColorTransform = ((this.ParentWidget != null) ? (this.ParentWidget.m_globalColorTransform * this.m_colorTransform) : this.m_colorTransform);
			if (this.m_isRenderTransformIdentity)
			{
				this.m_globalTransform = this.m_layoutTransform;
			}
			else
			{
				this.m_globalTransform = (this.m_isLayoutTransformIdentity ? this.m_renderTransform : (this.m_renderTransform * this.m_layoutTransform));
			}
			this.m_globalTransform.M41 = this.m_globalTransform.M41 + (position.X + this.m_parentOffset.X);
			this.m_globalTransform.M42 = this.m_globalTransform.M42 + (position.Y + this.m_parentOffset.Y);
			if (this.ParentWidget != null)
			{
				this.m_globalTransform *= this.ParentWidget.GlobalTransform;
			}
			this.m_invertedGlobalTransform = null;
			this.m_globalScale = null;
			this.m_globalBounds = this.TransformBoundsToGlobal(this.m_actualSize);
			this.ArrangeOverride();
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x0013ACD8 File Offset: 0x00138ED8
		public virtual void ArrangeOverride()
		{
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x0013ACDA File Offset: 0x00138EDA
		public virtual void UpdateCeases()
		{
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x0013ACDC File Offset: 0x00138EDC
		public virtual void Update()
		{
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x0013ACDE File Offset: 0x00138EDE
		public virtual void Draw(Widget.DrawContext dc)
		{
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x0013ACE0 File Offset: 0x00138EE0
		public virtual void Overdraw(Widget.DrawContext dc)
		{
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x0013ACE4 File Offset: 0x00138EE4
		public virtual bool HitTest(Vector2 point)
		{
			Vector2 vector = this.ScreenToWidget(point);
			return vector.X >= 0f && vector.Y >= 0f && vector.X <= this.ActualSize.X && vector.Y <= this.ActualSize.Y;
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x0013AD3E File Offset: 0x00138F3E
		public Widget HitTestGlobal(Vector2 point, Func<Widget, bool> predicate = null)
		{
			return Widget.HitTestGlobal(this.RootWidget, point, predicate);
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x0013AD4D File Offset: 0x00138F4D
		public Vector2 ScreenToWidget(Vector2 p)
		{
			return Vector2.Transform(p, this.InvertedGlobalTransform);
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x0013AD5B File Offset: 0x00138F5B
		public Vector2 WidgetToScreen(Vector2 p)
		{
			return Vector2.Transform(p, this.GlobalTransform);
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x0013AD69 File Offset: 0x00138F69
		public virtual void Dispose()
		{
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x0013AD6C File Offset: 0x00138F6C
		public static bool TestOverlap(Widget w1, Widget w2)
		{
			return w2.m_globalBounds.Min.X < w1.m_globalBounds.Max.X - 0.001f && w2.m_globalBounds.Min.Y < w1.m_globalBounds.Max.Y - 0.001f && w1.m_globalBounds.Min.X < w2.m_globalBounds.Max.X - 0.001f && w1.m_globalBounds.Min.Y < w2.m_globalBounds.Max.Y - 0.001f;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x0013AE24 File Offset: 0x00139024
		public static bool IsNodeIncludedOnCurrentPlatform(XElement node)
		{
			string attributeValue = XmlUtils.GetAttributeValue<string>(node, "_IncludePlatforms", null);
			string attributeValue2 = XmlUtils.GetAttributeValue<string>(node, "_ExcludePlatforms", null);
			if (attributeValue != null && attributeValue2 == null)
			{
				if (attributeValue.Split(new char[]
				{
					' '
				}).Contains(VersionsManager.Platform.ToString()))
				{
					return true;
				}
			}
			else
			{
				if (attributeValue2 == null || attributeValue != null)
				{
					return true;
				}
				if (!attributeValue2.Split(new char[]
				{
					' '
				}).Contains(VersionsManager.Platform.ToString()))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x0013AEB4 File Offset: 0x001390B4
		public static void UpdateWidgetsHierarchy(Widget rootWidget)
		{
			if (rootWidget.IsUpdateEnabled)
			{
				bool isMouseCursorVisible = false;
				Widget.UpdateWidgetsHierarchy(rootWidget, ref isMouseCursorVisible);
				Mouse.IsMouseVisible = isMouseCursorVisible;
			}
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x0013AED9 File Offset: 0x001390D9
		public static void LayoutWidgetsHierarchy(Widget rootWidget, Vector2 availableSize)
		{
			rootWidget.Measure(availableSize);
			rootWidget.Arrange(Vector2.Zero, availableSize);
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x0013AEF0 File Offset: 0x001390F0
		public static void DrawWidgetsHierarchy(Widget rootWidget)
		{
			Widget.DrawContext drawContext = (Widget.m_drawContextsCache.Count > 0) ? Widget.m_drawContextsCache.Dequeue() : new Widget.DrawContext();
			try
			{
				drawContext.DrawWidgetsHierarchy(rootWidget);
			}
			finally
			{
				Widget.m_drawContextsCache.Enqueue(drawContext);
			}
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x0013AF44 File Offset: 0x00139144
		public BoundingRectangle TransformBoundsToParent(Vector2 size)
		{
			float num = this.m_layoutTransform.M11 * size.X;
			float num2 = this.m_layoutTransform.M21 * size.Y;
			float x = num + num2;
			float num3 = this.m_layoutTransform.M12 * size.X;
			float num4 = this.m_layoutTransform.M22 * size.Y;
			float x2 = num3 + num4;
			float x3 = MathUtils.Min(0f, num, num2, x);
			float x4 = MathUtils.Max(0f, num, num2, x);
			float y = MathUtils.Min(0f, num3, num4, x2);
			float y2 = MathUtils.Max(0f, num3, num4, x2);
			return new BoundingRectangle(x3, y, x4, y2);
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x0013AFF8 File Offset: 0x001391F8
		public BoundingRectangle TransformBoundsToGlobal(Vector2 size)
		{
			float num = this.m_globalTransform.M11 * size.X;
			float num2 = this.m_globalTransform.M21 * size.Y;
			float x = num + num2;
			float num3 = this.m_globalTransform.M12 * size.X;
			float num4 = this.m_globalTransform.M22 * size.Y;
			float x2 = num3 + num4;
			float num5 = MathUtils.Min(0f, num, num2, x);
			float num6 = MathUtils.Max(0f, num, num2, x);
			float num7 = MathUtils.Min(0f, num3, num4, x2);
			float y = MathUtils.Max(0f, num3, num4, x2) + this.m_globalTransform.M42;
			return new BoundingRectangle(num5 + this.m_globalTransform.M41, num7 + this.m_globalTransform.M42, num6 + this.m_globalTransform.M41, y);
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x0013B0DC File Offset: 0x001392DC
		public static Type FindTypeFromXmlName(string name, string namespaceName)
		{
			if (string.IsNullOrEmpty(namespaceName))
			{
				throw new InvalidOperationException("Namespace must be specified when creating types in XML.");
			}
			Uri uri = new Uri(namespaceName);
			if (uri.Scheme == "runtime-namespace")
			{
				return TypeCache.FindType(uri.AbsolutePath + "." + name, false, true);
			}
			throw new InvalidOperationException("Unknown uri scheme when loading widget. Scheme must be runtime-namespace.");
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x0013B138 File Offset: 0x00139338
		public static Widget HitTestGlobal(Widget widget, Vector2 point, Func<Widget, bool> predicate)
		{
			if (widget != null && widget.IsVisible && (!widget.ClampToBounds || widget.HitTest(point)))
			{
				ContainerWidget containerWidget = widget as ContainerWidget;
				if (containerWidget != null)
				{
					WidgetsList children = containerWidget.Children;
					for (int num = children.Count - 1; num >= 0; num--)
					{
						Widget widget2 = Widget.HitTestGlobal(children[num], point, predicate);
						if (widget2 != null)
						{
							return widget2;
						}
					}
				}
				if (widget.IsHitTestVisible && widget.HitTest(point) && (predicate == null || predicate(widget)))
				{
					return widget;
				}
			}
			return null;
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x0013B1BC File Offset: 0x001393BC
		public static void UpdateWidgetsHierarchy(Widget widget, ref bool isMouseCursorVisible)
		{
			if (!widget.IsVisible || !widget.IsEnabled)
			{
				return;
			}
			if (widget.WidgetsHierarchyInput != null)
			{
				widget.WidgetsHierarchyInput.Update();
				isMouseCursorVisible |= widget.WidgetsHierarchyInput.IsMouseCursorVisible;
			}
			ContainerWidget containerWidget = widget as ContainerWidget;
			if (containerWidget != null)
			{
				WidgetsList children = containerWidget.Children;
				for (int num = children.Count - 1; num >= 0; num--)
				{
					if (num < children.Count)
					{
						Widget.UpdateWidgetsHierarchy(children[num], ref isMouseCursorVisible);
					}
				}
			}
			widget.Update();
		}

		// Token: 0x04001852 RID: 6226
		public Action<Vector2> MeasureOverride1;

		// Token: 0x04001853 RID: 6227
		public bool m_isVisible;

		// Token: 0x04001854 RID: 6228
		public static Vector2? GlobalClickPoint;

		// Token: 0x04001855 RID: 6229
		public bool m_isEnabled;

		// Token: 0x04001856 RID: 6230
		public Vector2 m_actualSize;

		// Token: 0x04001857 RID: 6231
		public Vector2 m_desiredSize;

		// Token: 0x04001858 RID: 6232
		public Vector2 m_parentDesiredSize;

		// Token: 0x04001859 RID: 6233
		public BoundingRectangle m_globalBounds;

		// Token: 0x0400185A RID: 6234
		public Vector2 m_parentOffset;

		// Token: 0x0400185B RID: 6235
		public bool m_isLayoutTransformIdentity = true;

		// Token: 0x0400185C RID: 6236
		public bool m_isRenderTransformIdentity = true;

		// Token: 0x0400185D RID: 6237
		public Matrix m_layoutTransform = Matrix.Identity;

		// Token: 0x0400185E RID: 6238
		public Matrix m_renderTransform = Matrix.Identity;

		// Token: 0x0400185F RID: 6239
		public Matrix m_globalTransform = Matrix.Identity;

		// Token: 0x04001860 RID: 6240
		public Matrix? m_invertedGlobalTransform;

		// Token: 0x04001861 RID: 6241
		public float? m_globalScale;

		// Token: 0x04001862 RID: 6242
		public Color m_colorTransform = Color.White;

		// Token: 0x04001863 RID: 6243
		public Color m_globalColorTransform;

		// Token: 0x04001864 RID: 6244
		public WidgetInput m_widgetsHierarchyInput;

		// Token: 0x04001865 RID: 6245
		public static Queue<Widget.DrawContext> m_drawContextsCache = new Queue<Widget.DrawContext>();

		// Token: 0x04001866 RID: 6246
		public static int LayersLimit = -1;

		// Token: 0x04001867 RID: 6247
		public static bool DrawWidgetBounds = false;

		// Token: 0x0200072D RID: 1837
		public class DrawContext
		{
			// Token: 0x060031A0 RID: 12704 RVA: 0x001698D0 File Offset: 0x00167AD0
			public void DrawWidgetsHierarchy(Widget rootWidget)
			{
				this.m_drawItems.Clear();
				this.CollateDrawItems(rootWidget, Display.ScissorRectangle);
				this.AssignDrawItemsLayers();
				this.RenderDrawItems();
				this.ReturnDrawItemsToCache();
			}

			// Token: 0x060031A1 RID: 12705 RVA: 0x001698FC File Offset: 0x00167AFC
			public void CollateDrawItems(Widget widget, Rectangle scissorRectangle)
			{
				if (!widget.IsVisible || !widget.IsDrawEnabled)
				{
					return;
				}
				bool flag = widget.GlobalBounds.Intersection(new BoundingRectangle((float)scissorRectangle.Left, (float)scissorRectangle.Top, (float)scissorRectangle.Right, (float)scissorRectangle.Bottom));
				Rectangle? scissorRectangle2 = null;
				if (widget.ClampToBounds && flag)
				{
					scissorRectangle2 = new Rectangle?(scissorRectangle);
					int num = (int)MathUtils.Floor(widget.GlobalBounds.Min.X - 0.5f);
					int num2 = (int)MathUtils.Floor(widget.GlobalBounds.Min.Y - 0.5f);
					int num3 = (int)MathUtils.Ceiling(widget.GlobalBounds.Max.X - 0.5f);
					int num4 = (int)MathUtils.Ceiling(widget.GlobalBounds.Max.Y - 0.5f);
					scissorRectangle = Rectangle.Intersection(new Rectangle(num, num2, num3 - num, num4 - num2), scissorRectangle2.Value);
					Widget.DrawItem drawItemFromCache = this.GetDrawItemFromCache();
					drawItemFromCache.ScissorRectangle = new Rectangle?(scissorRectangle);
					this.m_drawItems.Add(drawItemFromCache);
				}
				if (widget.IsDrawRequired && flag)
				{
					Widget.DrawItem drawItemFromCache2 = this.GetDrawItemFromCache();
					drawItemFromCache2.Widget = widget;
					this.m_drawItems.Add(drawItemFromCache2);
				}
				if (flag || !widget.ClampToBounds)
				{
					ContainerWidget containerWidget = widget as ContainerWidget;
					if (containerWidget != null)
					{
						foreach (Widget child in containerWidget.Children)
						{
							this.CollateDrawItems(child, scissorRectangle);
						}
					}
				}
				if (widget.IsOverdrawRequired && flag)
				{
					Widget.DrawItem drawItemFromCache3 = this.GetDrawItemFromCache();
					drawItemFromCache3.Widget = widget;
					drawItemFromCache3.IsOverdraw = true;
					this.m_drawItems.Add(drawItemFromCache3);
				}
				if (scissorRectangle2 != null)
				{
					Widget.DrawItem drawItemFromCache4 = this.GetDrawItemFromCache();
					drawItemFromCache4.ScissorRectangle = scissorRectangle2;
					this.m_drawItems.Add(drawItemFromCache4);
				}
				WidgetInput widgetsHierarchyInput = widget.WidgetsHierarchyInput;
				if (widgetsHierarchyInput == null)
				{
					return;
				}
				widgetsHierarchyInput.Draw(this);
			}

			// Token: 0x060031A2 RID: 12706 RVA: 0x00169B10 File Offset: 0x00167D10
			public void AssignDrawItemsLayers()
			{
				for (int i = 0; i < this.m_drawItems.Count; i++)
				{
					Widget.DrawItem drawItem = this.m_drawItems[i];
					for (int j = i + 1; j < this.m_drawItems.Count; j++)
					{
						Widget.DrawItem drawItem2 = this.m_drawItems[j];
						if (drawItem.ScissorRectangle != null || drawItem2.ScissorRectangle != null)
						{
							drawItem2.Layer = MathUtils.Max(drawItem2.Layer, drawItem.Layer + 1);
						}
						else if (Widget.TestOverlap(drawItem.Widget, drawItem2.Widget))
						{
							drawItem2.Layer = MathUtils.Max(drawItem2.Layer, drawItem.Layer + 1);
						}
					}
				}
				this.m_drawItems.Sort();
			}

			// Token: 0x060031A3 RID: 12707 RVA: 0x00169BD8 File Offset: 0x00167DD8
			public void RenderDrawItems()
			{
				Rectangle scissorRectangle = Display.ScissorRectangle;
				int num = 0;
				foreach (Widget.DrawItem drawItem in this.m_drawItems)
				{
					if (Widget.LayersLimit >= 0 && drawItem.Layer > Widget.LayersLimit)
					{
						break;
					}
					if (drawItem.Layer != num)
					{
						num = drawItem.Layer;
						this.PrimitivesRenderer3D.Flush(Matrix.Identity, true, int.MaxValue);
						this.PrimitivesRenderer2D.Flush(true, int.MaxValue);
					}
					if (drawItem.Widget != null)
					{
						if (drawItem.IsOverdraw)
						{
							drawItem.Widget.Overdraw(this);
						}
						else
						{
							drawItem.Widget.Draw(this);
						}
					}
					else
					{
						Display.ScissorRectangle = Rectangle.Intersection(scissorRectangle, drawItem.ScissorRectangle.Value);
					}
				}
				this.PrimitivesRenderer3D.Flush(Matrix.Identity, true, int.MaxValue);
				this.PrimitivesRenderer2D.Flush(true, int.MaxValue);
				Display.ScissorRectangle = scissorRectangle;
				this.CursorPrimitivesRenderer2D.Flush(true, int.MaxValue);
			}

			// Token: 0x060031A4 RID: 12708 RVA: 0x00169D04 File Offset: 0x00167F04
			public Widget.DrawItem GetDrawItemFromCache()
			{
				if (Widget.DrawContext.m_drawItemsCache.Count > 0)
				{
					Widget.DrawItem result = Widget.DrawContext.m_drawItemsCache[Widget.DrawContext.m_drawItemsCache.Count - 1];
					Widget.DrawContext.m_drawItemsCache.RemoveAt(Widget.DrawContext.m_drawItemsCache.Count - 1);
					return result;
				}
				return new Widget.DrawItem();
			}

			// Token: 0x060031A5 RID: 12709 RVA: 0x00169D54 File Offset: 0x00167F54
			public void ReturnDrawItemsToCache()
			{
				foreach (Widget.DrawItem drawItem in this.m_drawItems)
				{
					drawItem.Widget = null;
					drawItem.Layer = 0;
					drawItem.IsOverdraw = false;
					drawItem.ScissorRectangle = null;
					Widget.DrawContext.m_drawItemsCache.Add(drawItem);
				}
			}

			// Token: 0x040023F7 RID: 9207
			public List<Widget.DrawItem> m_drawItems = new List<Widget.DrawItem>();

			// Token: 0x040023F8 RID: 9208
			public static List<Widget.DrawItem> m_drawItemsCache = new List<Widget.DrawItem>();

			// Token: 0x040023F9 RID: 9209
			public readonly PrimitivesRenderer2D PrimitivesRenderer2D = new PrimitivesRenderer2D();

			// Token: 0x040023FA RID: 9210
			public readonly PrimitivesRenderer3D PrimitivesRenderer3D = new PrimitivesRenderer3D();

			// Token: 0x040023FB RID: 9211
			public readonly PrimitivesRenderer2D CursorPrimitivesRenderer2D = new PrimitivesRenderer2D();
		}

		// Token: 0x0200072E RID: 1838
		public class DrawItem : IComparable<Widget.DrawItem>
		{
			// Token: 0x060031A8 RID: 12712 RVA: 0x00169E0C File Offset: 0x0016800C
			public int CompareTo(Widget.DrawItem other)
			{
				return this.Layer - other.Layer;
			}

			// Token: 0x040023FC RID: 9212
			public int Layer;

			// Token: 0x040023FD RID: 9213
			public bool IsOverdraw;

			// Token: 0x040023FE RID: 9214
			public Widget Widget;

			// Token: 0x040023FF RID: 9215
			public Rectangle? ScissorRectangle;
		}
	}
}
