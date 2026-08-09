using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200009F RID: 159
	[CreateAssetMenu(fileName = "Recipe Localisation", menuName = "Kitchen/Localisation/Recipe")]
	public class RecipeLocalisation : LocalisationSet<RecipeInfo>
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x00008D2C File Offset: 0x00006F2C
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x1700005D RID: 93
		public string this[Dish i]
		{
			get
			{
				string text;
				if (this.Text.TryGetValue(i, out text))
				{
					return text;
				}
				return "";
			}
		}

		// Token: 0x1700005E RID: 94
		public string this[int i]
		{
			get
			{
				foreach (KeyValuePair<Dish, string> keyValuePair in this.Text)
				{
					if (keyValuePair.Key.ID == i)
					{
						return keyValuePair.Value;
					}
				}
				return "";
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00008DC0 File Offset: 0x00006FC0
		public bool Has(Dish i)
		{
			return this.Text.ContainsKey(i);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00008DD0 File Offset: 0x00006FD0
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			RecipeInfo recipeInfo = this.Info.Get(locale);
			if (recipeInfo == null)
			{
				return false;
			}
			this.Text = new Dictionary<Dish, string>();
			foreach (KeyValuePair<Dish, string> keyValuePair in recipeInfo.Text)
			{
				this.Text.Add(keyValuePair.Key, subs.Parse(keyValuePair.Value));
			}
			return true;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00008E6C File Offset: 0x0000706C
		public override LocalisationObject<RecipeInfo> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x0400033F RID: 831
		[OdinSerialize]
		public LocalisationObject<RecipeInfo> Info;

		// Token: 0x04000340 RID: 832
		[HideInInspector]
		[NonSerialized]
		public Dictionary<Dish, string> Text;
	}
}
