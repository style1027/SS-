using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;

namespace Game
{
	// Token: 0x0200015E RID: 350
	public class SurvivalCraftModLoader : ModLoader
	{
		// Token: 0x0600072A RID: 1834 RVA: 0x0002BCC6 File Offset: 0x00029EC6
		public override void __ModInitialize()
		{
			ModsManager.RegisterHook("OnCameraChange", this);
			ModsManager.RegisterHook("OnPlayerDead", this);
			ModsManager.RegisterHook("OnModelRendererDrawExtra", this);
			ModsManager.RegisterHook("GetMaxInstancesCount", this);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0002BCF4 File Offset: 0x00029EF4
		public override void OnCameraChange(ComponentPlayer m_componentPlayer, ComponentGui componentGui)
		{
			GameWidget gameWidget = m_componentPlayer.GameWidget;
			if (gameWidget.ActiveCamera is FppCamera)
			{
				gameWidget.ActiveCamera = gameWidget.FindCamera<TppCamera>(true);
				componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 9), Color.White, false, false);
				return;
			}
			if (gameWidget.ActiveCamera is TppCamera)
			{
				gameWidget.ActiveCamera = gameWidget.FindCamera<OrbitCamera>(true);
				componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 10), Color.White, false, false);
				return;
			}
			if (gameWidget.ActiveCamera is OrbitCamera)
			{
				gameWidget.ActiveCamera = gameWidget.FindCamera<FixedCamera>(true);
				componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 11), Color.White, false, false);
				return;
			}
			bool isAdmin = false;
			if (componentGui.m_componentPlayer != null && componentGui.m_componentPlayer.PlayerData != null)
			{
				isAdmin = (componentGui.m_componentPlayer.PlayerData.ServerManager || componentGui.m_componentPlayer.PlayerData.ServerMaster);
			}
			if ((componentGui.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative || isAdmin) && gameWidget.ActiveCamera is FixedCamera)
			{
				gameWidget.ActiveCamera = gameWidget.FindCamera<DebugCamera>(true);
				componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 19), Color.White, false, false);
				return;
			}
			gameWidget.ActiveCamera = gameWidget.FindCamera<FppCamera>(true);
			componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentGui.fName, 12), Color.White, false, false);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0002BE52 File Offset: 0x0002A052
		public override bool OnPlayerSpawned(PlayerData.SpawnMode spawnMode, ComponentPlayer componentPlayer, Vector3 position)
		{
			return false;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0002BE58 File Offset: 0x0002A058
		public override void OnPlayerDead(PlayerData playerData)
		{
			playerData.GameWidget.ActiveCamera = playerData.GameWidget.FindCamera<DeathCamera>(true);
			if (playerData.ComponentPlayer != null)
			{
				string text = playerData.ComponentPlayer.ComponentHealth.CauseOfDeath;
				if (string.IsNullOrEmpty(text))
				{
					text = LanguageControl.Get(PlayerData.fName, 12);
				}
				string arg = string.Format(LanguageControl.Get(PlayerData.fName, 13), text);
				if (playerData.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Cruel)
				{
					playerData.ComponentPlayer.ComponentGui.DisplayLargeMessage(LanguageControl.Get(PlayerData.fName, 6), string.Format(LanguageControl.Get(PlayerData.fName, 7), arg, LanguageControl.Get(new string[]
					{
						"GameMode",
						playerData.m_subsystemGameInfo.WorldSettings.GameMode.ToString()
					})), 30f, 1.5f);
				}
				else if (playerData.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Adventure && !playerData.m_subsystemGameInfo.WorldSettings.IsAdventureRespawnAllowed)
				{
					playerData.ComponentPlayer.ComponentGui.DisplayLargeMessage(LanguageControl.Get(PlayerData.fName, 6), string.Format(LanguageControl.Get(PlayerData.fName, 8), arg), 30f, 1.5f);
				}
				else
				{
					playerData.ComponentPlayer.ComponentGui.DisplayLargeMessage(LanguageControl.Get(PlayerData.fName, 6), string.Format(LanguageControl.Get(PlayerData.fName, 9), arg), 30f, 1.5f);
				}
				if (CommonLib.WorkType == WorkType.Server)
				{
					playerData.SubsystemGameWidgets.AddMessage(playerData.Name + " <c=red>" + text + "</c>", null, 0, null);
				}
			}
			playerData.Level = MathUtils.Max(MathUtils.Floor(playerData.Level / 2f), 1f);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0002C020 File Offset: 0x0002A220
		public override void OnModelRendererDrawExtra(SubsystemModelsRenderer modelsRenderer, ComponentModel componentModel, Camera camera, float? alphaThreshold)
		{
			if (componentModel is ComponentHumanModel)
			{
				ComponentPlayer m_componentPlayer = componentModel.Entity.FindComponent<ComponentPlayer>();
				if (m_componentPlayer != null && camera.GameWidget.PlayerData != m_componentPlayer.PlayerData)
				{
					ComponentCreature m_componentCreature = m_componentPlayer.ComponentMiner.ComponentCreature;
					Vector3 position = Vector3.Transform(m_componentCreature.ComponentBody.Position + 1.02f * Vector3.UnitY * m_componentCreature.ComponentBody.BoxSize.Y, camera.ViewMatrix);
					if (position.Z < 0f)
					{
						Color color = Color.Lerp(Color.White, Color.Transparent, MathUtils.Saturate((position.Length() - 4f) / 3f));
						if (color.A > 8)
						{
							Vector3 right = Vector3.TransformNormal(0.005f * Vector3.Normalize(Vector3.Cross(camera.ViewDirection, Vector3.UnitY)), camera.ViewMatrix);
							Vector3 down = Vector3.TransformNormal(-0.005f * Vector3.UnitY, camera.ViewMatrix);
							BitmapFont font = LabelWidget.BitmapFont;
							modelsRenderer.PrimitivesRenderer.FontBatch(font, 1, DepthStencilState.DepthRead, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, SamplerState.LinearClamp).QueueText(m_componentPlayer.PlayerData.Name, position, right, down, color, TextAnchor.HorizontalCenter | TextAnchor.Bottom);
						}
					}
				}
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002C17A File Offset: 0x0002A37A
		public override int GetMaxInstancesCount()
		{
			return 7;
		}
	}
}
