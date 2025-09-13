using System;
using System.Xml.Linq;
using TemplatesDatabase;
using XmlUtilities;

namespace GameEntitySystem
{
	// Token: 0x02000013 RID: 19
	public class ProjectData
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x000066F2 File Offset: 0x000048F2
		public ProjectData()
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000066FA File Offset: 0x000048FA
		public ProjectData(GameDatabase gameDatabase, DatabaseObject projectTemplate, ValuesDictionary overrides)
		{
			this.ValuesDictionary = new ValuesDictionary();
			this.ValuesDictionary.PopulateFromDatabaseObject(projectTemplate);
			if (overrides != null)
			{
				this.ValuesDictionary.ApplyOverrides(overrides);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006728 File Offset: 0x00004928
		public ProjectData(GameDatabase gameDatabase, byte[] msgPack, ValuesDictionary overrides, bool ignoreInvalidEntities)
		{
			ValuesDictionary valuesDictionary = new ValuesDictionary();
			valuesDictionary.ApplyOverridesUseMessagePack(msgPack);
			Guid attributeValue = valuesDictionary.GetValue<Guid>("Guid", Guid.Empty);
			string attributeValue2 = valuesDictionary.GetValue<string>("Name", string.Empty);
			DatabaseObject databaseObject;
			if (attributeValue != Guid.Empty)
			{
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue, gameDatabase.ProjectTemplateType, true);
			}
			else
			{
				if (string.IsNullOrEmpty(attributeValue2))
				{
					throw new InvalidOperationException("Project template guid or name must be specified.");
				}
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue2, gameDatabase.ProjectTemplateType, true);
			}
			this.ValuesDictionary = new ValuesDictionary();
			this.ValuesDictionary.PopulateFromDatabaseObject(databaseObject);
			ValuesDictionary Subsystems = valuesDictionary.GetValue<ValuesDictionary>("Subsystems", new ValuesDictionary());
			if (Subsystems.Count > 0)
			{
				this.ValuesDictionary.ApplyOverrides(Subsystems);
			}
			if (overrides != null)
			{
				this.ValuesDictionary.ApplyOverrides(overrides);
			}
			ValuesDictionary Entities = valuesDictionary.GetValue<ValuesDictionary>("Entities", new ValuesDictionary());
			if (Entities.Count > 0)
			{
				this.EntityDataList = new EntityDataList(gameDatabase, Entities, ignoreInvalidEntities);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000682C File Offset: 0x00004A2C
		public ProjectData(GameDatabase gameDatabase, XElement projectNode, ValuesDictionary overrides, bool ignoreInvalidEntities)
		{
			Guid attributeValue = XmlUtils.GetAttributeValue<Guid>(projectNode, "Guid", Guid.Empty);
			string attributeValue2 = XmlUtils.GetAttributeValue<string>(projectNode, "Name", string.Empty);
			DatabaseObject databaseObject;
			if (attributeValue != Guid.Empty)
			{
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue, gameDatabase.ProjectTemplateType, true);
			}
			else
			{
				if (string.IsNullOrEmpty(attributeValue2))
				{
					throw new InvalidOperationException("Project template guid or name must be specified.");
				}
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue2, gameDatabase.ProjectTemplateType, true);
			}
			this.ValuesDictionary = new ValuesDictionary();
			this.ValuesDictionary.PopulateFromDatabaseObject(databaseObject);
			XElement xElement = XmlUtils.FindChildElement(projectNode, "Subsystems", false);
			if (xElement != null)
			{
				this.ValuesDictionary.ApplyOverrides(xElement);
			}
			if (overrides != null)
			{
				this.ValuesDictionary.ApplyOverrides(overrides);
			}
			XElement xElement2 = XmlUtils.FindChildElement(projectNode, "Entities", false);
			if (xElement2 != null)
			{
				this.EntityDataList = new EntityDataList(gameDatabase, xElement2, ignoreInvalidEntities);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006910 File Offset: 0x00004B10
		public void Save(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Guid", this.ValuesDictionary.DatabaseObject.Guid);
			XmlUtils.SetAttributeValue(projectNode, "Name", this.ValuesDictionary.DatabaseObject.Name);
			XElement node = XmlUtils.AddElement(projectNode, "Subsystems");
			this.ValuesDictionary.Save(node);
			if (this.EntityDataList != null)
			{
				XElement entitiesNode = XmlUtils.AddElement(projectNode, "Entities");
				this.EntityDataList.Save(entitiesNode);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006990 File Offset: 0x00004B90
		public void Save(ValuesDictionary rootNode)
		{
			ValuesDictionary EntityList = new ValuesDictionary();
			rootNode.SetValue<Guid>("Guid", this.ValuesDictionary.DatabaseObject.Guid);
			rootNode.SetValue<string>("Name", this.ValuesDictionary.DatabaseObject.Name);
			rootNode.SetValue<ValuesDictionary>("Subsystems", this.ValuesDictionary);
			rootNode.SetValue<ValuesDictionary>("Entities", EntityList);
			if (this.EntityDataList != null)
			{
				this.EntityDataList.Save(EntityList);
			}
		}

		// Token: 0x04000040 RID: 64
		public ValuesDictionary ValuesDictionary;

		// Token: 0x04000041 RID: 65
		public EntityDataList EntityDataList;
	}
}
