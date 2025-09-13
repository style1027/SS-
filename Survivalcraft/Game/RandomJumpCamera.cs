using System;
using Engine;

namespace Game
{
	// Token: 0x02000336 RID: 822
	public class RandomJumpCamera : BasePerspectiveCamera
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x000FAF19 File Offset: 0x000F9119
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x000FAF1C File Offset: 0x000F911C
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000FAF1F File Offset: 0x000F911F
		public RandomJumpCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000FAF3E File Offset: 0x000F913E
		public override void Activate(Camera previousCamera)
		{
			base.SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000FAF58 File Offset: 0x000F9158
		public override void Update(float dt)
		{
			if (this.m_random.Float(0f, 1f) < 0.1f * dt)
			{
				this.m_frequency = this.m_random.Float(0.33f, 5f) * 0.5f;
			}
			if (this.m_random.Float(0f, 1f) < this.m_frequency * dt)
			{
				SubsystemPlayers subsystemPlayers = base.GameWidget.SubsystemGameWidgets.Project.FindSubsystem<SubsystemPlayers>(true);
				if (subsystemPlayers.PlayersData.Count > 0)
				{
					Vector3 spawnPosition = subsystemPlayers.PlayersData[0].SpawnPosition;
					spawnPosition.X += this.m_random.Float(-150f, 150f);
					spawnPosition.Y = this.m_random.Float(70f, 120f);
					spawnPosition.Z += this.m_random.Float(-150f, 150f);
					Vector3 direction = this.m_random.Vector3(1f);
					base.SetupPerspectiveCamera(spawnPosition, direction, Vector3.UnitY);
				}
			}
			if (this.m_random.Float(0f, 1f) < 0.5f * this.m_frequency * dt)
			{
				base.GameWidget.SubsystemGameWidgets.Project.FindSubsystem<SubsystemTimeOfDay>(true).TimeOfDayOffset = (double)this.m_random.Float(0f, 1f);
			}
			if (this.m_random.Float(0f, 1f) < 1f * dt * 0.5f)
			{
				GameManager.SaveProject(false, false);
			}
		}

		// Token: 0x04001308 RID: 4872
		public const float frequencyFactor = 0.5f;

		// Token: 0x04001309 RID: 4873
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400130A RID: 4874
		public float m_frequency = 0.5f;
	}
}
