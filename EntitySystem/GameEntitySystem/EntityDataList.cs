using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using TemplatesDatabase;
using XmlUtilities;

namespace GameEntitySystem
{
	// Token: 0x0200000E RID: 14
	public class EntityDataList
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x0000544D File Offset: 0x0000364D
		public EntityDataList()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005458 File Offset: 0x00003658
		public EntityDataList(GameDatabase gameDatabase, XElement entitiesNode, bool ignoreInvalidEntities)
		{
			this.EntitiesData = new List<EntityData>(entitiesNode.Elements().Count<XElement>());
			foreach (XElement item in entitiesNode.Elements())
			{
				try
				{
					this.EntitiesData.Add(new EntityData(gameDatabase, item));
				}
				catch (Exception ex)
				{
					if (!ignoreInvalidEntities)
					{
						throw ex;
					}
					Log.Warning("Ignoring invalid entity. Reason: {0}", new object[]
					{
						ex.Message
					});
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000054FC File Offset: 0x000036FC
		public EntityDataList(GameDatabase gameDatabase, ValuesDictionary valuesDictionary, bool ignoreInvalidEntities)
		{
			this.EntitiesData = new List<EntityData>(valuesDictionary.Values.Count<object>());
			foreach (object obj in valuesDictionary.Values)
			{
				ValuesDictionary item = (ValuesDictionary)obj;
				try
				{
					this.EntitiesData.Add(new EntityData(gameDatabase, item));
				}
				catch (Exception ex)
				{
					if (!ignoreInvalidEntities)
					{
						throw ex;
					}
					Log.Warning("Ignoring invalid entity. Reason: {0}", new object[]
					{
						ex.Message
					});
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000055A4 File Offset: 0x000037A4
		public void Save(XElement entitiesNode)
		{
			foreach (EntityData entityData in this.EntitiesData)
			{
				XElement entityNode = XmlUtils.AddElement(entitiesNode, "Entity");
				entityData.Save(entityNode);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005604 File Offset: 0x00003804
		public void Save(ValuesDictionary valuesDictionary)
		{
			int i = 1;
			foreach (EntityData entityData in this.EntitiesData)
			{
				ValuesDictionary dict = new ValuesDictionary();
				valuesDictionary.SetValue<ValuesDictionary>(i.ToString(), dict);
				entityData.Save(dict);
				i++;
			}
		}

		// Token: 0x0400002B RID: 43
		public List<EntityData> EntitiesData;
	}
}
