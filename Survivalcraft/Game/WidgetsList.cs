using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Game
{
	// Token: 0x02000406 RID: 1030
	public class WidgetsList : IEnumerable<Widget>, IEnumerable
	{
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x0013CBD3 File Offset: 0x0013ADD3
		public int Count
		{
			get
			{
				return this.m_widgets.Count;
			}
		}

		// Token: 0x170005BA RID: 1466
		public Widget this[int index]
		{
			get
			{
				return this.m_widgets[index];
			}
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x0013CBEE File Offset: 0x0013ADEE
		public WidgetsList(ContainerWidget containerWidget)
		{
			this.m_containerWidget = containerWidget;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x0013CC08 File Offset: 0x0013AE08
		public void Add(Widget widget)
		{
			this.Insert(this.Count, widget);
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0013CC17 File Offset: 0x0013AE17
		public void Add(params Widget[] widgets)
		{
			this.AddRange(widgets);
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x0013CC20 File Offset: 0x0013AE20
		public void AddRange(IEnumerable<Widget> widgets)
		{
			foreach (Widget widget in widgets)
			{
				this.Add(widget);
			}
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0013CC68 File Offset: 0x0013AE68
		public void Insert(int index, Widget widget)
		{
			if (this.m_widgets.Contains(widget))
			{
				throw new InvalidOperationException("Child widget already present in container.");
			}
			if (index < 0 || index > this.m_widgets.Count)
			{
				throw new InvalidOperationException("Widget index out of range.");
			}
			widget.ChangeParent(this.m_containerWidget);
			this.m_widgets.Insert(index, widget);
			this.m_containerWidget.WidgetAdded(widget);
			this.m_version++;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x0013CCE0 File Offset: 0x0013AEE0
		public void InsertBefore(Widget beforeWidget, Widget widget)
		{
			int num = this.m_widgets.IndexOf(beforeWidget);
			if (num < 0)
			{
				throw new InvalidOperationException("Widget not present in container.");
			}
			this.Insert(num, widget);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x0013CD14 File Offset: 0x0013AF14
		public void InsertAfter(Widget afterWidget, Widget widget)
		{
			int num = this.m_widgets.IndexOf(afterWidget);
			if (num < 0)
			{
				throw new InvalidOperationException("Widget not present in container.");
			}
			this.Insert(num + 1, widget);
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x0013CD48 File Offset: 0x0013AF48
		public void Remove(Widget widget)
		{
			int num = this.IndexOf(widget);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return;
			}
			throw new InvalidOperationException("Child widget not present in container.");
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0013CD74 File Offset: 0x0013AF74
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.m_widgets.Count)
			{
				throw new InvalidOperationException("Widget index out of range.");
			}
			Widget widget = this.m_widgets[index];
			widget.ChangeParent(null);
			this.m_widgets.RemoveAt(index);
			this.m_containerWidget.WidgetRemoved(widget);
			this.m_version--;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x0013CDD8 File Offset: 0x0013AFD8
		public void Clear()
		{
			while (this.Count > 0)
			{
				this.RemoveAt(this.Count - 1);
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x0013CDF3 File Offset: 0x0013AFF3
		public int IndexOf(Widget widget)
		{
			return this.m_widgets.IndexOf(widget);
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x0013CE01 File Offset: 0x0013B001
		public bool Contains(Widget widget)
		{
			return this.m_widgets.Contains(widget);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x0013CE10 File Offset: 0x0013B010
		public Widget Find(string name, Type type, bool throwIfNotFound = true)
		{
			foreach (Widget widget2 in this.m_widgets)
			{
				if ((name == null || (widget2.Name != null && widget2.Name == name)) && (type == null || type == widget2.GetType() || widget2.GetType().GetTypeInfo().IsSubclassOf(type)))
				{
					return widget2;
				}
				ContainerWidget containerWidget = widget2 as ContainerWidget;
				if (containerWidget != null)
				{
					Widget widget3 = containerWidget.Children.Find(name, type, false);
					if (widget3 != null)
					{
						return widget3;
					}
				}
			}
			if (throwIfNotFound)
			{
				throw new Exception(string.Format("Required widget \"{0}\" of type \"{1}\" not found.", name, type));
			}
			return null;
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x0013CEE0 File Offset: 0x0013B0E0
		public Widget Find(string name, bool throwIfNotFound = true)
		{
			return this.Find(name, null, throwIfNotFound);
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0013CEEB File Offset: 0x0013B0EB
		public T Find<T>(string name, bool throwIfNotFound = true) where T : class
		{
			return this.Find(name, typeof(T), throwIfNotFound) as T;
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x0013CF09 File Offset: 0x0013B109
		public T Find<T>(bool throwIfNotFound = true) where T : class
		{
			return this.Find(null, typeof(T), throwIfNotFound) as T;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x0013CF27 File Offset: 0x0013B127
		public WidgetsList.Enumerator GetEnumerator()
		{
			return new WidgetsList.Enumerator(this);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x0013CF2F File Offset: 0x0013B12F
		IEnumerator<Widget> IEnumerable<Widget>.GetEnumerator()
		{
			return new WidgetsList.Enumerator(this);
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x0013CF3C File Offset: 0x0013B13C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new WidgetsList.Enumerator(this);
		}

		// Token: 0x040018B4 RID: 6324
		public ContainerWidget m_containerWidget;

		// Token: 0x040018B5 RID: 6325
		public List<Widget> m_widgets = new List<Widget>();

		// Token: 0x040018B6 RID: 6326
		public int m_version;

		// Token: 0x02000733 RID: 1843
		public struct Enumerator : IEnumerator<Widget>, IDisposable, IEnumerator
		{
			// Token: 0x170007FD RID: 2045
			// (get) Token: 0x060031B3 RID: 12723 RVA: 0x00169ECD File Offset: 0x001680CD
			public Widget Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x170007FE RID: 2046
			// (get) Token: 0x060031B4 RID: 12724 RVA: 0x00169ED5 File Offset: 0x001680D5
			object IEnumerator.Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x060031B5 RID: 12725 RVA: 0x00169EDD File Offset: 0x001680DD
			public Enumerator(WidgetsList collection)
			{
				this.m_collection = collection;
				this.m_current = null;
				this.m_index = 0;
				this.m_version = collection.m_version;
			}

			// Token: 0x060031B6 RID: 12726 RVA: 0x00169F00 File Offset: 0x00168100
			public void Dispose()
			{
			}

			// Token: 0x060031B7 RID: 12727 RVA: 0x00169F04 File Offset: 0x00168104
			public bool MoveNext()
			{
				if (this.m_collection.m_version != this.m_version)
				{
					throw new InvalidOperationException("WidgetsList was modified, enumeration cannot continue.");
				}
				if (this.m_index < this.m_collection.m_widgets.Count)
				{
					this.m_current = this.m_collection.m_widgets[this.m_index];
					this.m_index++;
					return true;
				}
				this.m_current = null;
				return false;
			}

			// Token: 0x060031B8 RID: 12728 RVA: 0x00169F7B File Offset: 0x0016817B
			public void Reset()
			{
				if (this.m_collection.m_version != this.m_version)
				{
					throw new InvalidOperationException("SortedMultiCollection was modified, enumeration cannot continue.");
				}
				this.m_index = 0;
				this.m_current = null;
			}

			// Token: 0x04002405 RID: 9221
			public WidgetsList m_collection;

			// Token: 0x04002406 RID: 9222
			public Widget m_current;

			// Token: 0x04002407 RID: 9223
			public int m_index;

			// Token: 0x04002408 RID: 9224
			public int m_version;
		}
	}
}
