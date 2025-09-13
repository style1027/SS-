using System;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003CF RID: 975
	public class CraftingRecipeSlotWidget : CanvasWidget
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x001254B0 File Offset: 0x001236B0
		public CraftingRecipeSlotWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/CraftingRecipeSlot", null);
			base.LoadContents(this, node);
			this.m_blockIconWidget = this.Children.Find<BlockIconWidget>("CraftingRecipeSlotWidget.Icon", true);
			this.m_labelWidget = this.Children.Find<LabelWidget>("CraftingRecipeSlotWidget.Count", true);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x00125505 File Offset: 0x00123705
		public void SetIngredient(string ingredient)
		{
			this.m_ingredient = ingredient;
			this.m_resultValue = 0;
			this.m_resultCount = 0;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x0012551C File Offset: 0x0012371C
		public void SetResult(int value, int count)
		{
			this.m_resultValue = value;
			this.m_resultCount = count;
			this.m_ingredient = null;
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x00125534 File Offset: 0x00123734
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			this.m_blockIconWidget.IsVisible = false;
			this.m_labelWidget.IsVisible = false;
			if (!string.IsNullOrEmpty(this.m_ingredient))
			{
				string craftingId;
				int? data;
				CraftingRecipesManager.DecodeIngredient(this.m_ingredient, out craftingId, out data);
				Block[] array = BlocksManager.FindBlocksByCraftingId(craftingId);
				if (array.Length != 0)
				{
					Block block = array[(int)(1.0 * Time.RealTime) % array.Length];
					if (block != null)
					{
						this.m_blockIconWidget.Value = Terrain.MakeBlockValue(block.BlockIndex, 0, (data != null) ? data.Value : 4);
						this.m_blockIconWidget.Light = 15;
						this.m_blockIconWidget.IsVisible = true;
					}
				}
			}
			else if (this.m_resultValue != 0)
			{
				this.m_blockIconWidget.Value = this.m_resultValue;
				this.m_blockIconWidget.Light = 15;
				this.m_labelWidget.Text = this.m_resultCount.ToString();
				this.m_blockIconWidget.IsVisible = true;
				this.m_labelWidget.IsVisible = true;
			}
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x04001686 RID: 5766
		public BlockIconWidget m_blockIconWidget;

		// Token: 0x04001687 RID: 5767
		public LabelWidget m_labelWidget;

		// Token: 0x04001688 RID: 5768
		public string m_ingredient;

		// Token: 0x04001689 RID: 5769
		public int m_resultValue;

		// Token: 0x0400168A RID: 5770
		public int m_resultCount;
	}
}
