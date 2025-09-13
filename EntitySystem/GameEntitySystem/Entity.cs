using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;

namespace GameEntitySystem
{
	// Token: 0x0200000B RID: 11
	public class Entity : IDisposable
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004B93 File Offset: 0x00002D93
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00004B9B File Offset: 0x00002D9B
		public ushort EntityId { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00004BA4 File Offset: 0x00002DA4
		public Project Project
		{
			get
			{
				return this.m_project;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004BAC File Offset: 0x00002DAC
		public ValuesDictionary ValuesDictionary
		{
			get
			{
				return this.m_valuesDictionary;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004BB4 File Offset: 0x00002DB4
		public bool IsAddedToProject
		{
			get
			{
				return this.m_isAddedToProject;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004BBC File Offset: 0x00002DBC
		public ReadOnlyList<Component> Components
		{
			get
			{
				return new ReadOnlyList<Component>(this.m_components);
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600008B RID: 139 RVA: 0x00004BCC File Offset: 0x00002DCC
		// (remove) Token: 0x0600008C RID: 140 RVA: 0x00004C04 File Offset: 0x00002E04
		public event EventHandler EntityAdded;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600008D RID: 141 RVA: 0x00004C3C File Offset: 0x00002E3C
		// (remove) Token: 0x0600008E RID: 142 RVA: 0x00004C74 File Offset: 0x00002E74
		public event EventHandler EntityRemoved;

		// Token: 0x0600008F RID: 143 RVA: 0x00004CAC File Offset: 0x00002EAC
		public Entity(Project project, ValuesDictionary valuesDictionary)
		{
			if (valuesDictionary.DatabaseObject.Type != project.GameDatabase.EntityTemplateType)
			{
				throw new InvalidOperationException("ValuesDictionary was not created from EntityTemplate.");
			}
			this.m_project = project;
			this.m_valuesDictionary = valuesDictionary;
			List<KeyValuePair<int, Component>> list = new List<KeyValuePair<int, Component>>();
			IEnumerable<ValuesDictionary> source = from x in valuesDictionary.Values
			select x as ValuesDictionary;
			Func<ValuesDictionary, bool> <>9__3;
			Func<ValuesDictionary, bool> predicate;
			if ((predicate = <>9__3) == null)
			{
				predicate = (<>9__3 = ((ValuesDictionary x) => x != null && x.DatabaseObject != null && x.DatabaseObject.Type == project.GameDatabase.MemberComponentTemplateType));
			}
			foreach (ValuesDictionary item in source.Where(predicate))
			{
				bool value = item.GetValue<bool>("IsOptional");
				string value2 = item.GetValue<string>("Class");
				int value3 = item.GetValue<int>("LoadOrder");
				Type type = TypeCache.FindType(value2, false, !value);
				if (type != null)
				{
					object obj;
					try
					{
						obj = Activator.CreateInstance(type);
					}
					catch (TargetInvocationException ex)
					{
						throw ex.InnerException;
					}
					Component component = obj as Component;
					if (component == null)
					{
						throw new InvalidOperationException("Type \"" + value2 + "\" cannot be used as a component because it does not inherit from Component class.");
					}
					component.Initialize(this, item);
					list.Add(new KeyValuePair<int, Component>(value3, component));
				}
			}
			list.Sort((KeyValuePair<int, Component> x, KeyValuePair<int, Component> y) => x.Key - y.Key);
			this.m_components = new List<Component>(from x in list
			select x.Value);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004E94 File Offset: 0x00003094
		public Component FindComponent(Type type, string name, bool throwOnError)
		{
			foreach (Component component in this.m_components)
			{
				if (type.GetTypeInfo().IsAssignableFrom(component.GetType().GetTypeInfo()) && (string.IsNullOrEmpty(name) || component.ValuesDictionary.DatabaseObject.Name == name))
				{
					return component;
				}
			}
			if (!throwOnError)
			{
				return null;
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new Exception("Required component " + type.FullName + " does not exist in entity.");
			}
			throw new Exception(string.Concat(new string[]
			{
				"Required component ",
				type.FullName,
				" with name \"",
				name,
				"\" does not exist in entity."
			}));
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004F7C File Offset: 0x0000317C
		public T FindComponent<T>() where T : class
		{
			return this.FindComponent(typeof(T), null, false) as T;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004F9A File Offset: 0x0000319A
		public T FindComponent<T>(bool throwOnError) where T : class
		{
			return this.FindComponent(typeof(T), null, throwOnError) as T;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004FB8 File Offset: 0x000031B8
		public T FindComponent<T>(string name, bool throwOnError) where T : class
		{
			return this.FindComponent(typeof(T), name, throwOnError) as T;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004FD6 File Offset: 0x000031D6
		public Entity.FilteredComponentsEnumerable<T> FindComponents<T>() where T : class
		{
			return new Entity.FilteredComponentsEnumerable<T>(this);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004FE0 File Offset: 0x000031E0
		public void Dispose()
		{
			foreach (Component component in this.m_components)
			{
				try
				{
					component.Dispose();
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005044 File Offset: 0x00003244
		public List<Entity> InternalGetOwnedEntities()
		{
			List<Entity> list = null;
			foreach (Component component in this.m_components)
			{
				IEnumerable<Entity> ownedEntities = component.GetOwnedEntities();
				list = ((list != null) ? list : new List<Entity>());
				list.AddRange(ownedEntities);
			}
			return list;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000050AC File Offset: 0x000032AC
		public void publicLoadEntity(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			foreach (Component component in this.m_components)
			{
				try
				{
					component.Load(component.ValuesDictionary, idToEntityMap);
				}
				catch (Exception innerException)
				{
					throw new InvalidOperationException("Error loading component " + component.GetType().FullName + ".", innerException);
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005138 File Offset: 0x00003338
		public void InternalSaveEntity(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			foreach (Component component in this.Components)
			{
				ValuesDictionary valuesDictionary2 = new ValuesDictionary();
				component.Save(valuesDictionary2, entityToIdMap);
				if (valuesDictionary2.Count > 0)
				{
					valuesDictionary.SetValue<ValuesDictionary>(component.ValuesDictionary.DatabaseObject.Name, valuesDictionary2);
				}
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000051B8 File Offset: 0x000033B8
		public void FireEntityAddedEvent()
		{
			EventHandler entityAdded = this.EntityAdded;
			if (entityAdded == null)
			{
				return;
			}
			entityAdded(this, EventArgs.Empty);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000051D0 File Offset: 0x000033D0
		public void FireEntityRemovedEvent()
		{
			EventHandler entityRemoved = this.EntityRemoved;
			if (entityRemoved == null)
			{
				return;
			}
			entityRemoved(this, EventArgs.Empty);
		}

		// Token: 0x04000021 RID: 33
		private Project m_project;

		// Token: 0x04000022 RID: 34
		private ValuesDictionary m_valuesDictionary;

		// Token: 0x04000023 RID: 35
		private List<Component> m_components = new List<Component>();

		// Token: 0x04000024 RID: 36
		public bool m_isAddedToProject;

		// Token: 0x0200001B RID: 27
		public struct FilteredComponentsEnumerable<T> : IEnumerable<T>, IEnumerable where T : class
		{
			// Token: 0x06000122 RID: 290 RVA: 0x0000756D File Offset: 0x0000576D
			public FilteredComponentsEnumerable(Entity entity)
			{
				this.m_entity = entity;
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00007576 File Offset: 0x00005776
			public Entity.FilteredComponentsEnumerator<T> GetEnumerator()
			{
				return new Entity.FilteredComponentsEnumerator<T>(this.m_entity);
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00007583 File Offset: 0x00005783
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return new Entity.FilteredComponentsEnumerator<T>(this.m_entity);
			}

			// Token: 0x06000125 RID: 293 RVA: 0x00007595 File Offset: 0x00005795
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new Entity.FilteredComponentsEnumerator<T>(this.m_entity);
			}

			// Token: 0x0400006E RID: 110
			private Entity m_entity;
		}

		// Token: 0x0200001C RID: 28
		public struct FilteredComponentsEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator where T : class
		{
			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000126 RID: 294 RVA: 0x000075A7 File Offset: 0x000057A7
			public T Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000127 RID: 295 RVA: 0x000075AF File Offset: 0x000057AF
			object IEnumerator.Current
			{
				get
				{
					return this.m_current;
				}
			}

			// Token: 0x06000128 RID: 296 RVA: 0x000075BC File Offset: 0x000057BC
			public FilteredComponentsEnumerator(Entity entity)
			{
				this.m_entity = entity;
				this.m_index = 0;
				this.m_current = default(T);
			}

			// Token: 0x06000129 RID: 297 RVA: 0x000075D8 File Offset: 0x000057D8
			public void Dispose()
			{
			}

			// Token: 0x0600012A RID: 298 RVA: 0x000075DC File Offset: 0x000057DC
			public bool MoveNext()
			{
				while (this.m_index < this.m_entity.m_components.Count)
				{
					List<Component> components = this.m_entity.m_components;
					int index = this.m_index;
					this.m_index = index + 1;
					T val = components[index] as T;
					if (val != null)
					{
						this.m_current = val;
						return true;
					}
				}
				this.m_current = default(T);
				return false;
			}

			// Token: 0x0600012B RID: 299 RVA: 0x0000764D File Offset: 0x0000584D
			public void Reset()
			{
				this.m_index = 0;
				this.m_current = default(T);
			}

			// Token: 0x0400006F RID: 111
			private Entity m_entity;

			// Token: 0x04000070 RID: 112
			private int m_index;

			// Token: 0x04000071 RID: 113
			private T m_current;
		}
	}
}
