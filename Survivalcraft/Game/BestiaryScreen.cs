using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000188 RID: 392
	public class BestiaryScreen : Screen
	{
		// Token: 0x060009D1 RID: 2513 RVA: 0x00064710 File Offset: 0x00062910
		public BestiaryScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/BestiaryScreen", null);
			base.LoadContents(this, node);
			this.m_creaturesList = this.Children.Find<ListPanelWidget>("CreaturesList", true);
			this.m_creaturesList.ItemWidgetFactory = delegate(object item)
			{
				BestiaryCreatureInfo bestiaryCreatureInfo2 = (BestiaryCreatureInfo)item;
				XElement node2 = ContentManager.Get<XElement>("Widgets/BestiaryItem", null);
				ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(this, node2, null);
				ModelWidget modelWidget = obj.Children.Find<ModelWidget>("BestiaryItem.Model", true);
				BestiaryScreen.SetupBestiaryModelWidget(bestiaryCreatureInfo2, modelWidget, (this.m_creaturesList.Items.IndexOf(item) % 2 == 0) ? new Vector3(-1f, 0f, -1f) : new Vector3(1f, 0f, -1f), false, false);
				obj.Children.Find<LabelWidget>("BestiaryItem.Text", true).Text = bestiaryCreatureInfo2.DisplayName;
				obj.Children.Find<LabelWidget>("BestiaryItem.Details", true).Text = bestiaryCreatureInfo2.Description;
				return obj;
			};
			ListPanelWidget creaturesList = this.m_creaturesList;
			creaturesList.ItemClicked = (Action<object>)Delegate.Combine(creaturesList.ItemClicked, new Action<object>(delegate(object item)
			{
				ScreensManager.SwitchScreen("BestiaryDescription", new object[]
				{
					item,
					this.m_creaturesList.Items.Cast<BestiaryCreatureInfo>().ToList<BestiaryCreatureInfo>()
				});
			}));
			List<BestiaryCreatureInfo> list = new List<BestiaryCreatureInfo>();
			foreach (ValuesDictionary entitiesValuesDictionary in DatabaseManager.EntitiesValuesDictionaries)
			{
				ValuesDictionary valuesDictionary = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentCreature));
				if (valuesDictionary != null)
				{
					string value = valuesDictionary.GetValue<string>("DisplayName");
					if (value.StartsWith("[") && value.EndsWith("]"))
					{
						string[] lp = value.Substring(1, value.Length - 2).Split(new string[]
						{
							":"
						}, StringSplitOptions.RemoveEmptyEntries);
						value = LanguageControl.GetDatabase("DisplayName", lp[1]);
					}
					if (!string.IsNullOrEmpty(value))
					{
						int order = -1;
						ValuesDictionary value2 = entitiesValuesDictionary.GetValue<ValuesDictionary>("CreatureEggData", null);
						ValuesDictionary value3 = entitiesValuesDictionary.GetValue<ValuesDictionary>("Player", null);
						if (value2 != null || value3 != null)
						{
							if (value2 != null)
							{
								int value4 = value2.GetValue<int>("EggTypeIndex");
								if (value4 < 0)
								{
									continue;
								}
								order = value4;
							}
							ValuesDictionary valuesDictionary2 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentCreatureModel));
							ValuesDictionary valuesDictionary3 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentBody));
							ValuesDictionary valuesDictionary4 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentHealth));
							ValuesDictionary valuesDictionary5 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentMiner));
							ValuesDictionary valuesDictionary6 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentLocomotion));
							ValuesDictionary valuesDictionary7 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentHerdBehavior));
							ValuesDictionary valuesDictionary8 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentMount));
							ValuesDictionary valuesDictionary9 = DatabaseManager.FindValuesDictionaryForComponent(entitiesValuesDictionary, typeof(ComponentLoot));
							string dy = valuesDictionary.GetValue<string>("Description");
							if (dy.StartsWith("[") && dy.EndsWith("]"))
							{
								string[] lp2 = dy.Substring(1, dy.Length - 2).Split(new string[]
								{
									":"
								}, StringSplitOptions.RemoveEmptyEntries);
								dy = LanguageControl.GetDatabase("Description", lp2[1]);
							}
							BestiaryCreatureInfo bestiaryCreatureInfo = new BestiaryCreatureInfo
							{
								Order = order,
								DisplayName = value,
								Description = dy,
								ModelName = valuesDictionary2.GetValue<string>("ModelName"),
								TextureOverride = valuesDictionary2.GetValue<string>("TextureOverride"),
								Mass = valuesDictionary3.GetValue<float>("Mass"),
								AttackResilience = valuesDictionary4.GetValue<float>("AttackResilience"),
								AttackPower = ((valuesDictionary5 != null) ? valuesDictionary5.GetValue<float>("AttackPower") : 0f),
								MovementSpeed = MathUtils.Max(valuesDictionary6.GetValue<float>("WalkSpeed"), valuesDictionary6.GetValue<float>("FlySpeed"), valuesDictionary6.GetValue<float>("SwimSpeed")),
								JumpHeight = MathUtils.Sqr(valuesDictionary6.GetValue<float>("JumpSpeed")) / 20f,
								IsHerding = (valuesDictionary7 != null),
								CanBeRidden = (valuesDictionary8 != null),
								HasSpawnerEgg = (value2 != null && value2.GetValue<bool>("ShowEgg")),
								Loot = ((valuesDictionary9 != null) ? ComponentLoot.ParseLootList(valuesDictionary9.GetValue<ValuesDictionary>("Loot")) : new List<ComponentLoot.Loot>())
							};
							if (value3 != null && entitiesValuesDictionary.DatabaseObject.Name.ToLower().Contains("female"))
							{
								bestiaryCreatureInfo.AttackPower *= 0.8f;
								bestiaryCreatureInfo.AttackResilience *= 0.8f;
								bestiaryCreatureInfo.MovementSpeed *= 1.03f;
								bestiaryCreatureInfo.JumpHeight *= MathUtils.Sqr(1.03f);
							}
							list.Add(bestiaryCreatureInfo);
						}
					}
				}
			}
			foreach (BestiaryCreatureInfo item2 in from ci in list
			orderby ci.Order
			select ci)
			{
				this.m_creaturesList.AddItem(item2);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00064BA8 File Offset: 0x00062DA8
		public override void Enter(object[] parameters)
		{
			if (ScreensManager.PreviousScreen != ScreensManager.FindScreen<Screen>("BestiaryDescription"))
			{
				this.m_previousScreen = ScreensManager.PreviousScreen;
			}
			this.m_creaturesList.SelectedItem = null;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00064BD4 File Offset: 0x00062DD4
		public override void Update()
		{
			if (GameManager.Project != null)
			{
				GameManager.UpdateProject();
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(this.m_previousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00064C30 File Offset: 0x00062E30
		public static void SetupBestiaryModelWidget(BestiaryCreatureInfo info, ModelWidget modelWidget, Vector3 offset, bool autoRotate, bool autoAspect)
		{
			modelWidget.Model = ContentManager.Get<Model>(info.ModelName, null);
			modelWidget.TextureOverride = ContentManager.Get<Texture2D>(info.TextureOverride, null);
			Matrix[] absoluteTransforms = new Matrix[modelWidget.Model.Bones.Count];
			modelWidget.Model.CopyAbsoluteBoneTransformsTo(absoluteTransforms);
			BoundingBox boundingBox = modelWidget.Model.CalculateAbsoluteBoundingBox(absoluteTransforms);
			float x = MathUtils.Max(boundingBox.Size().X, 1.4f * boundingBox.Size().Y, boundingBox.Size().Z);
			modelWidget.ViewPosition = new Vector3(boundingBox.Center().X, 1.5f, boundingBox.Center().Z) + 2.6f * MathUtils.Pow(x, 0.75f) * offset;
			modelWidget.ViewTarget = boundingBox.Center();
			modelWidget.ViewFov = 0.3f;
			modelWidget.AutoRotationVector = (autoRotate ? new Vector3(0f, MathUtils.Clamp(1.7f / boundingBox.Size().Length(), 0.25f, 1.4f), 0f) : Vector3.Zero);
			if (autoAspect)
			{
				float num = MathUtils.Clamp(boundingBox.Size().XZ.Length() / boundingBox.Size().Y, 1f, 1.5f);
				modelWidget.Size = new Vector2(modelWidget.Size.Y * num, modelWidget.Size.Y);
			}
		}

		// Token: 0x040005D8 RID: 1496
		public ListPanelWidget m_creaturesList;

		// Token: 0x040005D9 RID: 1497
		public Screen m_previousScreen;
	}
}
