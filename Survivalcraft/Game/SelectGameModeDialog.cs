using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200013E RID: 318
	public class SelectGameModeDialog : ListSelectionDialog
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x00023E50 File Offset: 0x00022050
		public SelectGameModeDialog(string title, bool allowAdventure, Action<GameMode> selectionHandler) : base(title, SelectGameModeDialog.GetAllowedGameModes(allowAdventure), 140f, delegate(object item)
		{
			GameMode gameMode = (GameMode)item;
			XElement node = ContentManager.Get<XElement>("Widgets/SelectGameModeItem", null);
			ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(null, node, null);
			obj.Children.Find<LabelWidget>("SelectGameModeItem.Name", true).Text = LanguageControl.Get(new string[]
			{
				"GameMode",
				gameMode.ToString()
			});
			obj.Children.Find<LabelWidget>("SelectGameModeItem.Description", true).Text = StringsManager.GetString("GameMode." + gameMode.ToString() + ".Description");
			return obj;
		}, delegate(object item)
		{
			selectionHandler((GameMode)item);
		})
		{
			base.ContentSize = new Vector2(750f, 420f);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00023EBC File Offset: 0x000220BC
		private static IEnumerable<GameMode> GetAllowedGameModes(bool allowAdventure)
		{
			if (!allowAdventure)
			{
				return new GameMode[]
				{
					GameMode.Creative,
					GameMode.Survival,
					GameMode.Challenging,
					GameMode.Harmless,
					GameMode.Cruel
				};
			}
			return new GameMode[]
			{
				GameMode.Creative,
				GameMode.Survival,
				GameMode.Challenging,
				GameMode.Harmless,
				GameMode.Cruel,
				GameMode.Adventure
			};
		}
	}
}
