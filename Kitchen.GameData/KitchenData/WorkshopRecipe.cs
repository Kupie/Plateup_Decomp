using System;
using System.Collections.Generic;
using KitchenData.Workshop;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000F5 RID: 245
	[CreateAssetMenu(fileName = "WorkshopRecipe", menuName = "Kitchen/Workshop/Recipe")]
	public class WorkshopRecipe : GameDataObject
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0000AE4C File Offset: 0x0000904C
		public bool IsSatisfied(List<Appliance> inputs, out Appliance output)
		{
			output = null;
			return inputs.Count == this.Conditions.Count && this.IsSatisfied(inputs, this.Conditions, 0, 0) && this.GroupConditions.TrueForAll((IWorkshopGroupCondition c) => c.Matches(inputs)) && this.Output.GetResult(inputs, out output);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000AEC8 File Offset: 0x000090C8
		private bool IsSatisfied(List<Appliance> inputs, List<IWorkshopIndividualCondition> conditions, int condition_mask, int input_mask)
		{
			for (int i = 0; i < conditions.Count; i++)
			{
				if (!condition_mask.GetBit(i))
				{
					for (int j = 0; j < inputs.Count; j++)
					{
						if (!input_mask.GetBit(j) && conditions[i].Matches(inputs[j]))
						{
							if (input_mask.CountBits() + 1 >= inputs.Count)
							{
								return true;
							}
							int num = condition_mask.SetBit(i);
							int num2 = input_mask.SetBit(j);
							if (this.IsSatisfied(inputs, conditions, num, num2))
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000AF52 File Offset: 0x00009152
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x040004A9 RID: 1193
		public List<IWorkshopIndividualCondition> Conditions = new List<IWorkshopIndividualCondition>();

		// Token: 0x040004AA RID: 1194
		public List<IWorkshopGroupCondition> GroupConditions = new List<IWorkshopGroupCondition>();

		// Token: 0x040004AB RID: 1195
		public IWorkshopProduct Output;
	}
}
