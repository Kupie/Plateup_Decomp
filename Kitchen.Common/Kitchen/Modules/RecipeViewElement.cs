using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000614 RID: 1556
	public class RecipeViewElement : Element
	{
		// Token: 0x06001316 RID: 4886 RVA: 0x0004E63F File Offset: 0x0004C83F
		public void SetPlayer(int player_id)
		{
			this.CurrentUser = player_id;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0004E648 File Offset: 0x0004C848
		private void Start()
		{
			if (this.Text != null)
			{
				global::UnityEngine.Object.Destroy(this.Text);
			}
			if (this.LeftPrompt != null)
			{
				global::UnityEngine.Object.Destroy(this.LeftPrompt);
			}
			if (this.RightPrompt != null)
			{
				global::UnityEngine.Object.Destroy(this.RightPrompt);
			}
			this.Text = base.Add<TextPanelElement>();
			(this.LeftPrompt = base.Add<InputPromptElement>()).Attach(this.Text, true, 0.25f);
			(this.RightPrompt = base.Add<InputPromptElement>()).Attach(this.Text, false, 0.25f);
			this.UpdateRecipe();
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0004E6F4 File Offset: 0x0004C8F4
		public override Bounds BoundingBox
		{
			get
			{
				if (!(this.Text == null))
				{
					return this.Text.BoundingBox;
				}
				return default(Bounds);
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0004E724 File Offset: 0x0004C924
		public override bool HandleInteraction(InputState state)
		{
			bool flag = false;
			if (state.MenuRight == ButtonState.Pressed)
			{
				this.CurrentIndex++;
				flag = true;
			}
			if (state.MenuLeft == ButtonState.Pressed)
			{
				this.CurrentIndex--;
				flag = true;
			}
			if (flag)
			{
				this.UpdateRecipe();
				return true;
			}
			return false;
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0004E774 File Offset: 0x0004C974
		private List<Dish> GetRecipes()
		{
			List<Dish> list = new List<Dish>();
			foreach (Dish dish in GameInfo.CurrentlyAvailableDishes)
			{
				if (!dish.SkipOwnRecipe)
				{
					list.Add(dish);
					foreach (Dish dish2 in dish.AlsoAddRecipes)
					{
						if (!list.Contains(dish2))
						{
							list.Add(dish2);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0004E824 File Offset: 0x0004CA24
		private void UpdateRecipe()
		{
			if (GameInfo.CurrentlyAvailableDishes.Count == 0)
			{
				this.Text.SetText("Recipes", "Recipes will appear here during the game!");
				return;
			}
			List<Dish> recipes = this.GetRecipes();
			this.CurrentIndex = MathsHelpers.Wrap(this.CurrentIndex, 0, recipes.Count - 1);
			this.LeftPrompt.SetButtonForUser(Controls.MenuLeft, this.CurrentUser);
			this.RightPrompt.SetButtonForUser(Controls.MenuRight, this.CurrentUser);
			this.LeftPrompt.SetShown(this.CurrentIndex > 0);
			this.RightPrompt.SetShown(this.CurrentIndex < recipes.Count - 1);
			this.Text.SetRecipe(recipes[this.CurrentIndex]);
		}

		// Token: 0x04001034 RID: 4148
		private TextPanelElement Text;

		// Token: 0x04001035 RID: 4149
		private InputPromptElement LeftPrompt;

		// Token: 0x04001036 RID: 4150
		private InputPromptElement RightPrompt;

		// Token: 0x04001037 RID: 4151
		private int CurrentIndex;

		// Token: 0x04001038 RID: 4152
		private int CurrentUser;
	}
}
