using System;
using System.Collections.Generic;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D5 RID: 469
	public class SubsystemGameInfo : Subsystem, IUpdateable
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0008AD3A File Offset: 0x00088F3A
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x0008AD42 File Offset: 0x00088F42
		public WorldSettings WorldSettings { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0008AD4B File Offset: 0x00088F4B
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x0008AD53 File Offset: 0x00088F53
		public string DirectoryName { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0008AD5C File Offset: 0x00088F5C
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x0008AD64 File Offset: 0x00088F64
		public double TotalElapsedGameTime { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0008AD6D File Offset: 0x00088F6D
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0008AD75 File Offset: 0x00088F75
		public float TotalElapsedGameTimeDelta { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0008AD7E File Offset: 0x00088F7E
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x0008AD86 File Offset: 0x00088F86
		public int WorldSeed { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0008AD8F File Offset: 0x00088F8F
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0008AD92 File Offset: 0x00088F92
		public IEnumerable<ActiveExternalContentInfo> GetActiveExternalContent()
		{
			SubsystemGameInfo.<GetActiveExternalContent>d__24 <GetActiveExternalContent>d__ = new SubsystemGameInfo.<GetActiveExternalContent>d__24(-2);
			<GetActiveExternalContent>d__.<>4__this = this;
			return <GetActiveExternalContent>d__;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0008ADA4 File Offset: 0x00088FA4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.TimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>();
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.WorldSettings = new WorldSettings();
			this.WorldSettings.Load(valuesDictionary);
			this.DirectoryName = valuesDictionary.GetValue<string>("WorldDirectoryName");
			this.TotalElapsedGameTime = valuesDictionary.GetValue<double>("TotalElapsedGameTime");
			this.WorldSeed = valuesDictionary.GetValue<int>("WorldSeed");
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0008AE1E File Offset: 0x0008901E
		public override void Save(ValuesDictionary valuesDictionary)
		{
			this.WorldSettings.Save(valuesDictionary, false);
			valuesDictionary.SetValue<int>("WorldSeed", this.WorldSeed);
			valuesDictionary.SetValue<double>("TotalElapsedGameTime", this.TotalElapsedGameTime);
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0008AE50 File Offset: 0x00089050
		public void Update(float dt)
		{
			this.TotalElapsedGameTime += (double)dt;
			this.TotalElapsedGameTimeDelta = ((this.m_lastTotalElapsedGameTime != null) ? ((float)(this.TotalElapsedGameTime - this.m_lastTotalElapsedGameTime.Value)) : 0f);
			this.m_lastTotalElapsedGameTime = new double?(this.TotalElapsedGameTime);
			if (this.WorldSettings.AreSeasonsChanging && this.m_subsystemTime.PeriodicGameTimeEvent(10.0, 5.0))
			{
				float num = this.WorldSettings.YearDays * 1200f;
				this.WorldSettings.TimeOfYear = IntervalUtils.Normalize(this.WorldSettings.TimeOfYear + 10f / num);
			}
			if (this.m_subsystemTime.GameTime >= 600.0 && this.m_subsystemTime.GameTime - (double)this.m_subsystemTime.GameTimeDelta < 600.0 && UserManager.ActiveUser != null)
			{
				foreach (ActiveExternalContentInfo item in this.GetActiveExternalContent())
				{
					CommunityContentManager.SendPlayTime(item.Address, UserManager.ActiveUser.UniqueId, this.m_subsystemTime.GameTime, null, delegate
					{
					}, delegate
					{
					});
				}
			}
			if (CommonLib.WorkType != WorkType.Client && this.m_subsystemTime.PeriodicGameTimeEvent(1.0, 0.0))
			{
				CommonLib.Net.QueuePackage(new SubsystemTimePackage(this.TotalElapsedGameTime, this.TimeOfDay.TimeOfDayOffset));
			}
		}

		// Token: 0x04000834 RID: 2100
		public double? m_lastTotalElapsedGameTime;

		// Token: 0x04000835 RID: 2101
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400083B RID: 2107
		public SubsystemTimeOfDay TimeOfDay;
	}
}
