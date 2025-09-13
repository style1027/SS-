using System;
using TemplatesDatabase;

namespace GameEntitySystem
{
	// Token: 0x02000010 RID: 16
	public class GameDatabase
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000056B6 File Offset: 0x000038B6
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000056BE File Offset: 0x000038BE
		public Database Database { get; private set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000056C7 File Offset: 0x000038C7
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000056CF File Offset: 0x000038CF
		public DatabaseObjectType FolderType { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000056D8 File Offset: 0x000038D8
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000056E0 File Offset: 0x000038E0
		public DatabaseObjectType ProjectTemplateType { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000056E9 File Offset: 0x000038E9
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000056F1 File Offset: 0x000038F1
		public DatabaseObjectType MemberSubsystemTemplateType { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000056FA File Offset: 0x000038FA
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00005702 File Offset: 0x00003902
		public DatabaseObjectType SubsystemTemplateType { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000570B File Offset: 0x0000390B
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005713 File Offset: 0x00003913
		public DatabaseObjectType EntityTemplateType { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x0000571C File Offset: 0x0000391C
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00005724 File Offset: 0x00003924
		public DatabaseObjectType MemberComponentTemplateType { get; private set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000572D File Offset: 0x0000392D
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00005735 File Offset: 0x00003935
		public DatabaseObjectType ComponentTemplateType { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BA RID: 186 RVA: 0x0000573E File Offset: 0x0000393E
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00005746 File Offset: 0x00003946
		public DatabaseObjectType ParameterSetType { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000574F File Offset: 0x0000394F
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00005757 File Offset: 0x00003957
		public DatabaseObjectType ParameterType { get; private set; }

		// Token: 0x060000BE RID: 190 RVA: 0x00005760 File Offset: 0x00003960
		public GameDatabase(Database database)
		{
			this.Database = database;
			this.FolderType = database.FindDatabaseObjectType("Folder", true);
			this.ProjectTemplateType = database.FindDatabaseObjectType("ProjectTemplate", true);
			this.MemberSubsystemTemplateType = database.FindDatabaseObjectType("MemberSubsystemTemplate", true);
			this.SubsystemTemplateType = database.FindDatabaseObjectType("SubsystemTemplate", true);
			this.EntityTemplateType = database.FindDatabaseObjectType("EntityTemplate", true);
			this.MemberComponentTemplateType = database.FindDatabaseObjectType("MemberComponentTemplate", true);
			this.ComponentTemplateType = database.FindDatabaseObjectType("ComponentTemplate", true);
			this.ParameterSetType = database.FindDatabaseObjectType("ParameterSet", true);
			this.ParameterType = database.FindDatabaseObjectType("Parameter", true);
		}
	}
}
