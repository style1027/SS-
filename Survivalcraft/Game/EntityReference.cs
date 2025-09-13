using System;
using System.Globalization;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020002BB RID: 699
	public struct EntityReference
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x000E4EE4 File Offset: 0x000E30E4
		public string ReferenceString
		{
			get
			{
				if (this.m_referenceType == EntityReference.ReferenceType.Null)
				{
					return "null:";
				}
				if (this.m_referenceType == EntityReference.ReferenceType.Local)
				{
					return "local:" + this.m_componentReference;
				}
				if (this.m_referenceType == EntityReference.ReferenceType.ByEntityId)
				{
					return "id:" + this.m_entityReference + ":" + this.m_componentReference;
				}
				if (this.m_referenceType == EntityReference.ReferenceType.ByEntityName)
				{
					return "name:" + this.m_entityReference + ":" + this.m_componentReference;
				}
				throw new Exception("Unknown entity reference type.");
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001885 RID: 6277 RVA: 0x000E4F70 File Offset: 0x000E3170
		public static EntityReference Null
		{
			get
			{
				return default(EntityReference);
			}
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x000E4F88 File Offset: 0x000E3188
		public Entity GetEntity(Entity localEntity, IdToEntityMap idToEntityMap, bool throwIfNotFound)
		{
			Entity entity;
			if (this.m_referenceType == EntityReference.ReferenceType.Null)
			{
				entity = null;
			}
			else if (this.m_referenceType == EntityReference.ReferenceType.Local)
			{
				entity = localEntity;
			}
			else if (this.m_referenceType == EntityReference.ReferenceType.ByEntityId)
			{
				int id = int.Parse(this.m_entityReference, CultureInfo.InvariantCulture);
				entity = idToEntityMap.FindEntity(id);
			}
			else
			{
				if (this.m_referenceType != EntityReference.ReferenceType.ByEntityName)
				{
					throw new Exception("Unknown entity reference type.");
				}
				entity = localEntity.Project.FindSubsystem<SubsystemNames>(true).FindEntityByName(this.m_entityReference);
			}
			if (entity != null)
			{
				return entity;
			}
			if (throwIfNotFound)
			{
				throw new Exception("Required entity \"" + this.ReferenceString + "\" not found.");
			}
			return null;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x000E5024 File Offset: 0x000E3224
		public T GetComponent<T>(Entity localEntity, IdToEntityMap idToEntityMap, bool throwIfNotFound) where T : class
		{
			Entity entity = this.GetEntity(localEntity, idToEntityMap, throwIfNotFound);
			if (entity == null)
			{
				return default(T);
			}
			return entity.FindComponent<T>(this.m_componentReference, throwIfNotFound);
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x000E5058 File Offset: 0x000E3258
		public bool IsNullOrEmpty()
		{
			return this.m_referenceType == EntityReference.ReferenceType.Null || (this.m_referenceType == EntityReference.ReferenceType.Local && string.IsNullOrEmpty(this.m_componentReference)) || (this.m_referenceType == EntityReference.ReferenceType.ByEntityId && this.m_entityReference == "0") || (this.m_referenceType == EntityReference.ReferenceType.ByEntityName && string.IsNullOrEmpty(this.m_entityReference));
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x000E50B8 File Offset: 0x000E32B8
		public static EntityReference Local(Component component)
		{
			return new EntityReference
			{
				m_referenceType = EntityReference.ReferenceType.Local,
				m_componentReference = ((component != null) ? component.ValuesDictionary.DatabaseObject.Name : string.Empty)
			};
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000E50F8 File Offset: 0x000E32F8
		public static EntityReference FromId(Component component, EntityToIdMap entityToIdMap)
		{
			int num = entityToIdMap.FindId((component != null) ? component.Entity : null);
			return new EntityReference
			{
				m_referenceType = EntityReference.ReferenceType.ByEntityId,
				m_entityReference = num.ToString(CultureInfo.InvariantCulture),
				m_componentReference = ((component != null) ? component.ValuesDictionary.DatabaseObject.Name : string.Empty)
			};
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000E5160 File Offset: 0x000E3360
		public static EntityReference FromId(Entity entity, EntityToIdMap entityToIdMap)
		{
			int num = entityToIdMap.FindId(entity);
			return new EntityReference
			{
				m_referenceType = EntityReference.ReferenceType.ByEntityId,
				m_entityReference = num.ToString(CultureInfo.InvariantCulture),
				m_componentReference = string.Empty
			};
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000E51A8 File Offset: 0x000E33A8
		public static EntityReference FromName(Component component)
		{
			string entityReference = (component != null) ? component.Entity.FindComponent<ComponentName>(null, true).Name : string.Empty;
			return new EntityReference
			{
				m_referenceType = EntityReference.ReferenceType.ByEntityName,
				m_entityReference = entityReference,
				m_componentReference = ((component != null) ? component.ValuesDictionary.DatabaseObject.Name : string.Empty)
			};
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000E520C File Offset: 0x000E340C
		public static EntityReference FromName(Entity entity)
		{
			string entityReference = (entity != null) ? entity.FindComponent<ComponentName>(null, true).Name : string.Empty;
			return new EntityReference
			{
				m_referenceType = EntityReference.ReferenceType.ByEntityName,
				m_entityReference = entityReference,
				m_componentReference = string.Empty
			};
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000E5258 File Offset: 0x000E3458
		public static EntityReference FromReferenceString(string referenceString)
		{
			EntityReference result = default(EntityReference);
			if (string.IsNullOrEmpty(referenceString))
			{
				result.m_referenceType = EntityReference.ReferenceType.Null;
				result.m_entityReference = string.Empty;
				result.m_componentReference = string.Empty;
			}
			else
			{
				string[] array = referenceString.Split(new char[]
				{
					':'
				});
				if (array.Length == 1)
				{
					result.m_referenceType = EntityReference.ReferenceType.Local;
					result.m_entityReference = string.Empty;
					result.m_componentReference = array[0];
				}
				else
				{
					if (array.Length != 2 && array.Length != 3)
					{
						throw new Exception("Invalid entity reference. Too many tokens.");
					}
					if (array[0] == "null" && array.Length == 2)
					{
						result.m_referenceType = EntityReference.ReferenceType.Null;
						result.m_entityReference = string.Empty;
						result.m_componentReference = string.Empty;
					}
					else if (array[0] == "local" && array.Length == 2)
					{
						result.m_referenceType = EntityReference.ReferenceType.Local;
						result.m_componentReference = array[1];
					}
					else if (array[0] == "id")
					{
						result.m_referenceType = EntityReference.ReferenceType.ByEntityId;
						result.m_entityReference = array[1];
						result.m_componentReference = ((array.Length == 3) ? array[2] : string.Empty);
					}
					else
					{
						if (!(array[0] == "name"))
						{
							throw new Exception("Unknown entity reference type.");
						}
						result.m_referenceType = EntityReference.ReferenceType.ByEntityId;
						result.m_entityReference = array[1];
						result.m_componentReference = ((array.Length == 3) ? array[2] : string.Empty);
					}
				}
			}
			return result;
		}

		// Token: 0x0400109A RID: 4250
		public EntityReference.ReferenceType m_referenceType;

		// Token: 0x0400109B RID: 4251
		public string m_entityReference;

		// Token: 0x0400109C RID: 4252
		public string m_componentReference;

		// Token: 0x0200066D RID: 1645
		public enum ReferenceType
		{
			// Token: 0x0400218E RID: 8590
			Null,
			// Token: 0x0400218F RID: 8591
			Local,
			// Token: 0x04002190 RID: 8592
			ByEntityId,
			// Token: 0x04002191 RID: 8593
			ByEntityName
		}
	}
}
