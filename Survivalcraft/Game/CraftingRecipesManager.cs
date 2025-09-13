using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x020003BA RID: 954
	public static class CraftingRecipesManager
	{
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001F81 RID: 8065 RVA: 0x0012004E File Offset: 0x0011E24E
		public static ReadOnlyList<CraftingRecipe> Recipes
		{
			get
			{
				return new ReadOnlyList<CraftingRecipe>(CraftingRecipesManager.m_recipes);
			}
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x0012005C File Offset: 0x0011E25C
		public static void Initialize()
		{
			if (CraftingRecipesManager.Initialize1 != null)
			{
				CraftingRecipesManager.Initialize1();
				return;
			}
			CraftingRecipesManager.m_recipes.Clear();
			XElement source = null;
			foreach (ModEntity modEntity in ModsManager.ModList)
			{
				modEntity.LoadCr(ref source);
			}
			IEnumerable<XElement> source2 = source.Descendants("Recipe");
			using (IEnumerator<XElement> enumerator2 = source2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					XElement item = enumerator2.Current;
					CraftingRecipe craftingRecipe = new CraftingRecipe();
					string attributeValue = XmlUtils.GetAttributeValue<string>(item, "Result");
					string desc = XmlUtils.GetAttributeValue<string>(item, "Description");
					if (desc.StartsWith("[") && desc.EndsWith("]"))
					{
						desc = LanguageControl.GetBlock(attributeValue, "CRDescription:" + desc.Substring(1, desc.Length - 2));
					}
					craftingRecipe.ResultValue = CraftingRecipesManager.DecodeResult(attributeValue);
					craftingRecipe.ResultCount = XmlUtils.GetAttributeValue<int>(item, "ResultCount");
					string attributeValue2 = XmlUtils.GetAttributeValue<string>(item, "Remains", string.Empty);
					if (!string.IsNullOrEmpty(attributeValue2))
					{
						craftingRecipe.RemainsValue = CraftingRecipesManager.DecodeResult(attributeValue2);
						craftingRecipe.RemainsCount = XmlUtils.GetAttributeValue<int>(item, "RemainsCount");
					}
					craftingRecipe.RequiredHeatLevel = XmlUtils.GetAttributeValue<float>(item, "RequiredHeatLevel");
					craftingRecipe.RequiredPlayerLevel = XmlUtils.GetAttributeValue<float>(item, "RequiredPlayerLevel", 1f);
					craftingRecipe.Description = desc;
					craftingRecipe.Message = XmlUtils.GetAttributeValue<string>(item, "Message", null);
					if (craftingRecipe.ResultCount > BlocksManager.Blocks[Terrain.ExtractContents(craftingRecipe.ResultValue)].MaxStacking)
					{
						throw new InvalidOperationException("In recipe for \"" + attributeValue + "\" ResultCount is larger than max stacking of result block.");
					}
					if (craftingRecipe.RemainsValue != 0 && craftingRecipe.RemainsCount > BlocksManager.Blocks[Terrain.ExtractContents(craftingRecipe.RemainsValue)].MaxStacking)
					{
						throw new InvalidOperationException("In Recipe for \"" + attributeValue2 + "\" RemainsCount is larger than max stacking of remains block.");
					}
					Dictionary<char, string> dictionary = new Dictionary<char, string>();
					foreach (XAttribute item2 in from a in item.Attributes()
					where a.Name.LocalName.Length == 1 && char.IsLower(a.Name.LocalName[0])
					select a)
					{
						string craftingId;
						int? data;
						CraftingRecipesManager.DecodeIngredient(item2.Value, out craftingId, out data);
						if (BlocksManager.FindBlocksByCraftingId(craftingId).Length == 0)
						{
							throw new InvalidOperationException("Block with craftingId \"" + item2.Value + "\" not found.");
						}
						if (data != null && (data.Value < 0 || data.Value > 262143))
						{
							throw new InvalidOperationException("Data in recipe ingredient \"" + item2.Value + "\" must be between 0 and 0x3FFFF.");
						}
						dictionary.Add(item2.Name.LocalName[0], item2.Value);
					}
					string[] array = item.Value.Trim().Split(new string[]
					{
						"\n"
					}, StringSplitOptions.None);
					for (int i = 0; i < array.Length; i++)
					{
						int num = array[i].IndexOf('"');
						int num2 = array[i].LastIndexOf('"');
						if (num < 0 || num2 < 0 || num2 <= num)
						{
							throw new InvalidOperationException("Invalid recipe line.");
						}
						string text = array[i].Substring(num + 1, num2 - num - 1);
						for (int j = 0; j < text.Length; j++)
						{
							char c = text[j];
							if (char.IsLower(c))
							{
								string text2 = dictionary[c];
								craftingRecipe.Ingredients[j + i * 3] = text2;
							}
						}
					}
					bool flag = false;
					ModsManager.HookAction("OnCraftingRecipeDecode", delegate(ModLoader modLoader)
					{
						modLoader.OnCraftingRecipeDecode(CraftingRecipesManager.m_recipes, item, out flag);
						return flag;
					});
					if (!flag)
					{
						CraftingRecipesManager.m_recipes.Add(craftingRecipe);
					}
				}
			}
			Block[] blocks = BlocksManager.Blocks;
			foreach (Block block in blocks)
			{
				CraftingRecipesManager.m_recipes.AddRange(block.GetProceduralCraftingRecipes());
			}
			Action initialized = CraftingRecipesManager.Initialized;
			if (initialized != null)
			{
				initialized();
			}
			CraftingRecipesManager.m_recipes.Sort(delegate(CraftingRecipe r1, CraftingRecipe r2)
			{
				int y = r1.Ingredients.Count((string s) => !string.IsNullOrEmpty(s));
				int x = r2.Ingredients.Count((string s) => !string.IsNullOrEmpty(s));
				return Comparer<int>.Default.Compare(x, y);
			});
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x00120570 File Offset: 0x0011E770
		public static CraftingRecipe FindMatchingRecipe(SubsystemTerrain terrain, string[] ingredients, float heatLevel, ComponentPlayer componentPlayer)
		{
			float playerLevel = (componentPlayer != null) ? componentPlayer.PlayerData.Level : 1f;
			CraftingRecipe craftingRecipe = null;
			Block[] blocks = BlocksManager.Blocks;
			for (int i = 0; i < blocks.Length; i++)
			{
				CraftingRecipe adHocCraftingRecipe = blocks[i].GetAdHocCraftingRecipe(terrain, ingredients, heatLevel, componentPlayer);
				if (adHocCraftingRecipe != null && CraftingRecipesManager.MatchRecipe(adHocCraftingRecipe.Ingredients, ingredients))
				{
					craftingRecipe = adHocCraftingRecipe;
					break;
				}
			}
			if (craftingRecipe == null)
			{
				foreach (CraftingRecipe recipe in CraftingRecipesManager.Recipes)
				{
					if (!recipe.IsAdHocCraftingRecipe && CraftingRecipesManager.MatchRecipe(recipe.Ingredients, ingredients))
					{
						craftingRecipe = recipe;
						break;
					}
				}
			}
			if (craftingRecipe != null)
			{
				if (heatLevel < craftingRecipe.RequiredHeatLevel)
				{
					CraftingRecipe craftingRecipe2;
					if (heatLevel > 0f)
					{
						(craftingRecipe2 = new CraftingRecipe()).Message = LanguageControl.Get(CraftingRecipesManager.fName, 1);
					}
					else
					{
						(craftingRecipe2 = new CraftingRecipe()).Message = LanguageControl.Get(CraftingRecipesManager.fName, 0);
					}
					craftingRecipe = craftingRecipe2;
				}
				else if (playerLevel < craftingRecipe.RequiredPlayerLevel)
				{
					CraftingRecipe craftingRecipe3;
					if (craftingRecipe.RequiredHeatLevel > 0f)
					{
						(craftingRecipe3 = new CraftingRecipe()).Message = string.Format(LanguageControl.Get(CraftingRecipesManager.fName, 3), craftingRecipe.RequiredPlayerLevel);
					}
					else
					{
						(craftingRecipe3 = new CraftingRecipe()).Message = string.Format(LanguageControl.Get(CraftingRecipesManager.fName, 2), craftingRecipe.RequiredPlayerLevel);
					}
					craftingRecipe = craftingRecipe3;
				}
			}
			if (craftingRecipe != null && terrain.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.IsBlockDiable(craftingRecipe.ResultValue))
			{
				if (componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage("此物品已被禁用", Color.Red, false, true);
				}
				return null;
			}
			return craftingRecipe;
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x00120720 File Offset: 0x0011E920
		public static int DecodeResult(string result)
		{
			bool flag2 = false;
			int result2 = 0;
			ModsManager.HookAction("DecodeResult", delegate(ModLoader modLoader)
			{
				result2 = modLoader.DecodeResult(result, out flag2);
				return flag2;
			});
			if (flag2)
			{
				return result2;
			}
			if (!string.IsNullOrEmpty(result))
			{
				string[] array = result.Split(new char[]
				{
					':'
				}, StringSplitOptions.None);
				Block block = BlocksManager.FindBlockByTypeName(array[0], true);
				int data = (array.Length >= 2) ? int.Parse(array[1], CultureInfo.InvariantCulture) : 0;
				return Terrain.MakeBlockValue(block.BlockIndex, 0, data);
			}
			return 0;
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x001207C4 File Offset: 0x0011E9C4
		public static void DecodeIngredient(string ingredient, out string craftingId, out int? data)
		{
			bool flag2 = false;
			string craftingId_R = string.Empty;
			int? data_R = null;
			ModsManager.HookAction("DecodeIngredient", delegate(ModLoader modLoader)
			{
				modLoader.DecodeIngredient(ingredient, out craftingId_R, out data_R, out flag2);
				return flag2;
			});
			if (flag2)
			{
				craftingId = craftingId_R;
				data = data_R;
				return;
			}
			string[] array = ingredient.Split(new char[]
			{
				':'
			}, StringSplitOptions.None);
			craftingId = array[0];
			data = ((array.Length >= 2) ? new int?(int.Parse(array[1], CultureInfo.InvariantCulture)) : null);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00120878 File Offset: 0x0011EA78
		public static bool MatchRecipe(string[] requiredIngredients, string[] actualIngredients)
		{
			bool flag2 = false;
			bool result = false;
			ModsManager.HookAction("MatchRecipe", delegate(ModLoader modLoader)
			{
				result = modLoader.MatchRecipe(requiredIngredients, actualIngredients, out flag2);
				return flag2;
			});
			if (flag2)
			{
				return result;
			}
			if (actualIngredients.Length > 9)
			{
				return false;
			}
			string[] array = new string[9];
			for (int i = 0; i < 2; i++)
			{
				for (int j = -3; j <= 3; j++)
				{
					for (int k = -3; k <= 3; k++)
					{
						bool flip = i != 0;
						if (CraftingRecipesManager.TransformRecipe(array, requiredIngredients, k, j, flip))
						{
							bool flag = true;
							for (int l = 0; l < 9; l++)
							{
								if (!CraftingRecipesManager.CompareIngredients(array[l], actualIngredients[l]))
								{
									flag = false;
									break;
								}
							}
							if (flag)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x0012095C File Offset: 0x0011EB5C
		public static bool TransformRecipe(string[] transformedIngredients, string[] ingredients, int shiftX, int shiftY, bool flip)
		{
			for (int i = 0; i < 9; i++)
			{
				transformedIngredients[i] = null;
			}
			for (int j = 0; j < 3; j++)
			{
				for (int k = 0; k < 3; k++)
				{
					int num = (flip ? (3 - k - 1) : k) + shiftX;
					int num2 = j + shiftY;
					string text = ingredients[k + j * 3];
					if (num >= 0 && num2 >= 0 && num < 3 && num2 < 3)
					{
						transformedIngredients[num + num2 * 3] = text;
					}
					else if (!string.IsNullOrEmpty(text))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x001209DC File Offset: 0x0011EBDC
		public static bool CompareIngredients(string requiredIngredient, string actualIngredient)
		{
			if (requiredIngredient == null)
			{
				return actualIngredient == null;
			}
			if (actualIngredient == null)
			{
				return requiredIngredient == null;
			}
			string craftingId;
			int? data;
			CraftingRecipesManager.DecodeIngredient(requiredIngredient, out craftingId, out data);
			string craftingId2;
			int? data2;
			CraftingRecipesManager.DecodeIngredient(actualIngredient, out craftingId2, out data2);
			if (data2 == null)
			{
				throw new InvalidOperationException("Actual ingredient data not specified.");
			}
			return craftingId == craftingId2 && (data == null || data.Value == data2.Value);
		}

		// Token: 0x04001604 RID: 5636
		public static List<CraftingRecipe> m_recipes = new List<CraftingRecipe>();

		// Token: 0x04001605 RID: 5637
		public static Action Initialize1;

		// Token: 0x04001606 RID: 5638
		public static Action Initialized;

		// Token: 0x04001607 RID: 5639
		public static string fName = "CraftingRecipesManager";
	}
}
