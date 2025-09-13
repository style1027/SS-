using System;
using System.Xml.Linq;
using TemplatesDatabase;
using XmlUtilities;

namespace GameEntitySystem
{
	// Token: 0x0200000D RID: 13
	public class EntityData
	{
		// Token: 0x0600009D RID: 157 RVA: 0x000051FF File Offset: 0x000033FF
		public EntityData()
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005208 File Offset: 0x00003408
		public EntityData(GameDatabase gameDatabase, XElement entityNode)
		{
			this.Id = XmlUtils.GetAttributeValue<int>(entityNode, "Id");
			Guid attributeValue = XmlUtils.GetAttributeValue<Guid>(entityNode, "Guid", Guid.Empty);
			string attributeValue2 = XmlUtils.GetAttributeValue<string>(entityNode, "Name", string.Empty);
			DatabaseObject databaseObject;
			if (attributeValue != Guid.Empty)
			{
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue, gameDatabase.EntityTemplateType, true);
			}
			else
			{
				if (string.IsNullOrEmpty(attributeValue2))
				{
					throw new InvalidOperationException("Entity template guid or name must be specified.");
				}
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue2, gameDatabase.EntityTemplateType, true);
			}
			this.ValuesDictionary = new ValuesDictionary();
			this.ValuesDictionary.PopulateFromDatabaseObject(databaseObject);
			this.ValuesDictionary.ApplyOverrides(entityNode);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000052BC File Offset: 0x000034BC
		public EntityData(GameDatabase gameDatabase, ValuesDictionary valuesDictionary)
		{
			this.Id = valuesDictionary.GetValue<int>("Id");
			Guid attributeValue = valuesDictionary.GetValue<Guid>("Guid", Guid.Empty);
			string attributeValue2 = valuesDictionary.GetValue<string>("Name", string.Empty);
			DatabaseObject databaseObject;
			if (attributeValue != Guid.Empty)
			{
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue, gameDatabase.EntityTemplateType, true);
			}
			else
			{
				if (string.IsNullOrEmpty(attributeValue2))
				{
					throw new InvalidOperationException("Entity template guid or name must be specified.");
				}
				databaseObject = gameDatabase.Database.FindDatabaseObject(attributeValue2, gameDatabase.EntityTemplateType, true);
			}
			this.ValuesDictionary = new ValuesDictionary();
			this.ValuesDictionary.PopulateFromDatabaseObject(databaseObject);
			this.ValuesDictionary.ApplyOverrides(valuesDictionary.GetValue<ValuesDictionary>("Overrides"));
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000537C File Offset: 0x0000357C
		public void Save(XElement entityNode)
		{
			XmlUtils.SetAttributeValue(entityNode, "Id", this.Id);
			XmlUtils.SetAttributeValue(entityNode, "Guid", this.ValuesDictionary.DatabaseObject.Guid);
			XmlUtils.SetAttributeValue(entityNode, "Name", this.ValuesDictionary.DatabaseObject.Name);
			this.ValuesDictionary.Save(entityNode);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000053E8 File Offset: 0x000035E8
		public void Save(ValuesDictionary valuesDictionary)
		{
			valuesDictionary.SetValue<int>("Id", this.Id);
			valuesDictionary.SetValue<Guid>("Guid", this.ValuesDictionary.DatabaseObject.Guid);
			valuesDictionary.SetValue<string>("Name", this.ValuesDictionary.DatabaseObject.Name);
			valuesDictionary.SetValue<ValuesDictionary>("Overrides", this.ValuesDictionary);
		}

		// Token: 0x04000029 RID: 41
		public int Id;

		// Token: 0x0400002A RID: 42
		public ValuesDictionary ValuesDictionary;
	}
}
