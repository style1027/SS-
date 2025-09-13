using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;

namespace GameEntitySystem
{
	// Token: 0x02000012 RID: 18
	public class Project : IDisposable
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005876 File Offset: 0x00003A76
		public GameDatabase GameDatabase
		{
			get
			{
				return this.m_gameDatabase;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000587E File Offset: 0x00003A7E
		public DatabaseObject ProjectTemplate
		{
			get
			{
				return this.m_projectTemplate;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005886 File Offset: 0x00003A86
		public ReadOnlyList<Subsystem> Subsystems
		{
			get
			{
				return new ReadOnlyList<Subsystem>(this.m_subsystems);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005893 File Offset: 0x00003A93
		public Dictionary<Entity, bool>.KeyCollection Entities
		{
			get
			{
				return this.m_entities.Keys;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000C6 RID: 198 RVA: 0x000058A0 File Offset: 0x00003AA0
		// (remove) Token: 0x060000C7 RID: 199 RVA: 0x000058D8 File Offset: 0x00003AD8
		public event EventHandler<EntityAddRemoveEventArgs> BeforeEntityAdded;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000C8 RID: 200 RVA: 0x00005910 File Offset: 0x00003B10
		// (remove) Token: 0x060000C9 RID: 201 RVA: 0x00005948 File Offset: 0x00003B48
		public event EventHandler<EntityAddRemoveEventArgs> EntityAdded;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000CA RID: 202 RVA: 0x00005980 File Offset: 0x00003B80
		// (remove) Token: 0x060000CB RID: 203 RVA: 0x000059B8 File Offset: 0x00003BB8
		public event EventHandler<EntityAddRemoveEventArgs> EntityRemoved;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000CC RID: 204 RVA: 0x000059F0 File Offset: 0x00003BF0
		// (remove) Token: 0x060000CD RID: 205 RVA: 0x00005A24 File Offset: 0x00003C24
		public static event Action<Project> OnProjectLoad;

		// Token: 0x060000CE RID: 206 RVA: 0x00005A57 File Offset: 0x00003C57
		public Project()
		{
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005A78 File Offset: 0x00003C78
		public Project(GameDatabase gameDatabase, ProjectData projectData)
		{
			try
			{
				this.m_gameDatabase = gameDatabase;
				this.m_projectTemplate = projectData.ValuesDictionary.DatabaseObject;
				Dictionary<string, Subsystem> dictionary = new Dictionary<string, Subsystem>();
				IEnumerable<ValuesDictionary> source = from x in projectData.ValuesDictionary.Values
				select x as ValuesDictionary;
				Func<ValuesDictionary, bool> <>9__1;
				Func<ValuesDictionary, bool> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = ((ValuesDictionary x) => x != null && x.DatabaseObject != null && x.DatabaseObject.Type == gameDatabase.MemberSubsystemTemplateType));
				}
				foreach (ValuesDictionary item in source.Where(predicate))
				{
					bool value = item.GetValue<bool>("IsOptional");
					string value2 = item.GetValue<string>("Class");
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
						Subsystem subsystem = obj as Subsystem;
						if (subsystem == null)
						{
							throw new InvalidOperationException("Type \"" + value2 + "\" cannot be used as a subsystem because it does not inherit from Subsystem class.");
						}
						subsystem.Initialize(this, item);
						dictionary.Add(item.DatabaseObject.Name, subsystem);
						this.m_subsystems.Add(subsystem);
					}
				}
				Dictionary<Subsystem, bool> loadedSubsystems = new Dictionary<Subsystem, bool>();
				foreach (Subsystem value3 in dictionary.Values)
				{
					this.LoadSubsystem(value3, dictionary, loadedSubsystems, 0);
				}
				if (Project.OnProjectLoad != null)
				{
					Project.OnProjectLoad(this);
				}
				if (projectData.EntityDataList != null)
				{
					List<Entity> entities = this.LoadEntities(projectData.EntityDataList);
					this.AddEntities(entities);
				}
			}
			catch (Exception)
			{
				try
				{
					this.Dispose();
				}
				catch (Exception)
				{
				}
				throw;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005CE4 File Offset: 0x00003EE4
		public Subsystem FindSubsystem(Type type, string name, bool throwOnError)
		{
			foreach (Subsystem subsystem in this.m_subsystems)
			{
				if (type.GetTypeInfo().IsAssignableFrom(subsystem.GetType().GetTypeInfo()) && (name == null || subsystem.ValuesDictionary.DatabaseObject.Name == name))
				{
					return subsystem;
				}
			}
			if (!throwOnError)
			{
				return null;
			}
			if (name != null)
			{
				throw new Exception(string.Concat(new string[]
				{
					"Required subsystem ",
					type.FullName,
					" with name \"",
					name,
					"\" does not exist in project."
				}));
			}
			throw new Exception("Required subsystem " + type.FullName + " does not exist in project.");
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005DC4 File Offset: 0x00003FC4
		public T FindSubsystem<T>() where T : class
		{
			return this.FindSubsystem(typeof(T), null, false) as T;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005DE2 File Offset: 0x00003FE2
		public T FindSubsystem<T>(bool throwOnError) where T : class
		{
			return this.FindSubsystem(typeof(T), null, throwOnError) as T;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005E00 File Offset: 0x00004000
		public virtual bool FindEntityById(ushort Id, Action<Entity> action = null)
		{
			return false;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005E03 File Offset: 0x00004003
		public T FindSubsystem<T>(string name, bool throwOnError) where T : class
		{
			return this.FindSubsystem(typeof(T), name, throwOnError) as T;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005E21 File Offset: 0x00004021
		public IEnumerable<Subsystem> FindSubsystems(Type type)
		{
			Project.<FindSubsystems>d__31 <FindSubsystems>d__ = new Project.<FindSubsystems>d__31(-2);
			<FindSubsystems>d__.<>4__this = this;
			<FindSubsystems>d__.<>3__type = type;
			return <FindSubsystems>d__;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005E38 File Offset: 0x00004038
		public virtual IEnumerable<T> FindSubsystems<T>() where T : class
		{
			Project.<FindSubsystems>d__32<T> <FindSubsystems>d__ = new Project.<FindSubsystems>d__32<T>(-2);
			<FindSubsystems>d__.<>4__this = this;
			return <FindSubsystems>d__;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005E48 File Offset: 0x00004048
		public virtual void GenerateEntityId(Entity entity)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005E4C File Offset: 0x0000404C
		public virtual Entity CreateEntity(ValuesDictionary valuesDictionary)
		{
			Entity result;
			try
			{
				Entity entity = new Entity(this, valuesDictionary);
				IdToEntityMap idToEntityMap = new IdToEntityMap(new Dictionary<int, Entity>());
				entity.publicLoadEntity(valuesDictionary, idToEntityMap);
				result = entity;
			}
			catch (Exception innerException)
			{
				throw new Exception("Error creating entity from template \"" + valuesDictionary.DatabaseObject.Name + "\".", innerException);
			}
			return result;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005EAC File Offset: 0x000040AC
		public virtual void AddEntity(Entity entity)
		{
			if (entity.Project != this)
			{
				throw new Exception("Entity does not belong to this project.");
			}
			if (!entity.IsAddedToProject)
			{
				this.m_entities.Add(entity, true);
				entity.m_isAddedToProject = true;
				this.FireEntityAddedEvents(entity);
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005EE8 File Offset: 0x000040E8
		public virtual void RemoveEntity(Entity entity, bool disposeEntity)
		{
			if (entity.Project != this)
			{
				throw new Exception("Entity does not belong to this project.");
			}
			if (entity.IsAddedToProject)
			{
				this.m_entities.Remove(entity);
				entity.m_isAddedToProject = false;
				this.FireEntityRemovedEvents(entity);
				if (disposeEntity)
				{
					entity.Dispose();
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00005F38 File Offset: 0x00004138
		public void AddEntities(IEnumerable<Entity> entities)
		{
			foreach (Entity entity in entities)
			{
				this.AddEntity(entity);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005F80 File Offset: 0x00004180
		public void RemoveEntities(IEnumerable<Entity> entities, bool disposeEntities)
		{
			foreach (Entity entity in entities)
			{
				this.RemoveEntity(entity, disposeEntities);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005FCC File Offset: 0x000041CC
		public virtual List<Entity> LoadEntities(EntityDataList entityDataList)
		{
			List<Entity> list = new List<Entity>(entityDataList.EntitiesData.Count);
			Dictionary<int, Entity> dictionary = new Dictionary<int, Entity>();
			IdToEntityMap idToEntityMap = new IdToEntityMap(dictionary);
			foreach (EntityData entitiesDatum in entityDataList.EntitiesData)
			{
				try
				{
					Entity entity = new Entity(this, entitiesDatum.ValuesDictionary);
					list.Add(entity);
					if (entitiesDatum.Id != 0)
					{
						dictionary.Add(entitiesDatum.Id, entity);
					}
				}
				catch (Exception innerException)
				{
					throw new Exception("Error creating entity from template \"" + entitiesDatum.ValuesDictionary.DatabaseObject.Name + "\".", innerException);
				}
			}
			int num = 0;
			foreach (EntityData entitiesDatum2 in entityDataList.EntitiesData)
			{
				list[num].publicLoadEntity(entitiesDatum2.ValuesDictionary, idToEntityMap);
				num++;
			}
			return list;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000060F8 File Offset: 0x000042F8
		public virtual EntityDataList SaveEntities(IEnumerable<Entity> entities)
		{
			Dictionary<Entity, bool> dictionary = Project.DetermineNotOwnedEntities(entities);
			int num = 1;
			Dictionary<Entity, int> dictionary2 = new Dictionary<Entity, int>();
			EntityToIdMap entityToIdMap = new EntityToIdMap(dictionary2);
			foreach (Entity key in dictionary.Keys)
			{
				dictionary2.Add(key, (int)key.EntityId);
				num++;
			}
			EntityDataList entityDataList = new EntityDataList();
			entityDataList.EntitiesData = new List<EntityData>(dictionary.Keys.Count);
			foreach (Entity key2 in dictionary.Keys)
			{
				EntityData entityData = new EntityData();
				entityData.Id = entityToIdMap.FindId(key2);
				entityData.ValuesDictionary = new ValuesDictionary();
				entityData.ValuesDictionary.DatabaseObject = key2.ValuesDictionary.DatabaseObject;
				key2.InternalSaveEntity(entityData.ValuesDictionary, entityToIdMap);
				entityDataList.EntitiesData.Add(entityData);
			}
			return entityDataList;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006224 File Offset: 0x00004424
		public virtual ProjectData Save()
		{
			ProjectData projectData = new ProjectData();
			projectData.ValuesDictionary = new ValuesDictionary();
			projectData.ValuesDictionary.DatabaseObject = this.ProjectTemplate;
			foreach (Subsystem subsystem in this.Subsystems)
			{
				ValuesDictionary valuesDictionary = new ValuesDictionary();
				subsystem.Save(valuesDictionary);
				if (valuesDictionary.Count > 0)
				{
					projectData.ValuesDictionary.SetValue<ValuesDictionary>(subsystem.ValuesDictionary.DatabaseObject.Name, valuesDictionary);
				}
			}
			projectData.EntityDataList = this.SaveEntities(this.Entities);
			return projectData;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000062E0 File Offset: 0x000044E0
		public virtual void Dispose()
		{
			if (this.m_entities != null)
			{
				foreach (Entity entity in this.m_entities.Keys)
				{
					entity.Dispose();
				}
			}
			if (this.m_subsystems != null)
			{
				foreach (Subsystem subsystem in this.m_subsystems)
				{
					subsystem.Dispose();
				}
			}
			Project.OnProjectLoad = null;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000638C File Offset: 0x0000458C
		public virtual void FireEntityAddedEvents(Entity entity)
		{
			EventHandler<EntityAddRemoveEventArgs> beforeEntityAdded = this.BeforeEntityAdded;
			if (beforeEntityAdded != null)
			{
				beforeEntityAdded(this, new EntityAddRemoveEventArgs(entity));
			}
			foreach (Component component in entity.Components)
			{
				component.OnEntityAdded();
			}
			foreach (Subsystem subsystem in this.Subsystems)
			{
				subsystem.OnEntityAdded(entity);
			}
			EventHandler<EntityAddRemoveEventArgs> entityAdded = this.EntityAdded;
			if (entityAdded != null)
			{
				entityAdded(this, new EntityAddRemoveEventArgs(entity));
			}
			entity.FireEntityAddedEvent();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006458 File Offset: 0x00004658
		public virtual void FireEntityRemovedEvents(Entity entity)
		{
			foreach (Component component in entity.Components)
			{
				component.OnEntityRemoved();
			}
			foreach (Subsystem subsystem in this.Subsystems)
			{
				subsystem.OnEntityRemoved(entity);
			}
			EventHandler<EntityAddRemoveEventArgs> entityRemoved = this.EntityRemoved;
			if (entityRemoved != null)
			{
				entityRemoved(this, new EntityAddRemoveEventArgs(entity));
			}
			entity.FireEntityRemovedEvent();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000650C File Offset: 0x0000470C
		public static Dictionary<Entity, bool> DetermineNotOwnedEntities(IEnumerable<Entity> entities)
		{
			Dictionary<Entity, bool> dictionary = new Dictionary<Entity, bool>();
			List<Entity> list = new List<Entity>();
			foreach (Entity entity in entities)
			{
				dictionary.Add(entity, true);
				List<Entity> list2 = entity.InternalGetOwnedEntities();
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				List<Entity> list3 = list[i].InternalGetOwnedEntities();
				if (list3 != null)
				{
					list.AddRange(list3);
				}
				dictionary.Remove(list[i]);
			}
			return dictionary;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000065B8 File Offset: 0x000047B8
		public virtual void LoadSubsystem(Subsystem subsystem, Dictionary<string, Subsystem> subsystemsByName, Dictionary<Subsystem, bool> loadedSubsystems, int depth)
		{
			double realTime = Time.RealTime;
			if (depth > 100)
			{
				throw new InvalidOperationException("Too deep dependencies recursion while loading subsystem \"" + subsystem.ValuesDictionary.DatabaseObject.Name + "\".");
			}
			if (loadedSubsystems.ContainsKey(subsystem))
			{
				return;
			}
			string value = subsystem.ValuesDictionary.GetValue<string>("Dependencies", string.Empty);
			if (!string.IsNullOrEmpty(value))
			{
				string[] array = value.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					Subsystem value2;
					if (!subsystemsByName.TryGetValue(text, out value2))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Dependency subsystem \"",
							text,
							"\" not found when loading subsystem \"",
							subsystem.ValuesDictionary.DatabaseObject.Name,
							"\"."
						}));
					}
					this.LoadSubsystem(value2, subsystemsByName, loadedSubsystems, depth + 1);
				}
			}
			subsystem.Load(subsystem.ValuesDictionary);
			loadedSubsystems.Add(subsystem, true);
			Console.WriteLine(string.Format("Load Subsystem Name : {0} time: {1}ms", subsystem.GetType().Name, MathUtils.Round((Time.RealTime - realTime) * 1000.0)));
		}

		// Token: 0x04000038 RID: 56
		public GameDatabase m_gameDatabase;

		// Token: 0x04000039 RID: 57
		public DatabaseObject m_projectTemplate;

		// Token: 0x0400003A RID: 58
		public List<Subsystem> m_subsystems = new List<Subsystem>();

		// Token: 0x0400003B RID: 59
		public Dictionary<Entity, bool> m_entities = new Dictionary<Entity, bool>();
	}
}
