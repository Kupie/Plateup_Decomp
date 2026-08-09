using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000043 RID: 67
	public class RecipeInfo : Localisation
	{
		// Token: 0x060000AD RID: 173 RVA: 0x000059B4 File Offset: 0x00003BB4
		public void CopyKeys(RecipeInfo other, bool confirm = false)
		{
			this.Text = new Dictionary<Dish, string>();
			foreach (KeyValuePair<Dish, string> keyValuePair in other.Text)
			{
				this.Text[keyValuePair.Key] = "XXX";
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005A24 File Offset: 0x00003C24
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<Dish, string> keyValuePair in this.Text)
			{
				context.Add(keyValuePair.Key.ID.ToString(), keyValuePair.Value);
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005A98 File Offset: 0x00003C98
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Text = new Dictionary<Dish, string>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			context.GetAll(dictionary);
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				int num = int.Parse(keyValuePair.Key);
				if (num == 0)
				{
					Debug.LogWarning("Failed to import a recipe; dish ID was 0");
				}
				try
				{
					this.Text.Add(context.Constructor.Get<Dish>(num), keyValuePair.Value);
				}
				catch (KeyNotFoundException)
				{
					Debug.LogWarning(string.Format("Dish import failed, no such dish: {0}", num));
				}
			}
		}

		// Token: 0x04000156 RID: 342
		public Dictionary<Dish, string> Text;
	}
}
