using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000081 RID: 129
	[CreateAssetMenu(fileName = "Plant", menuName = "Kitchen/Plants/Plant")]
	public class Plant : Appliance
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000075B8 File Offset: 0x000057B8
		public List<IApplianceProperty> GetAppliancePlantProperties(PlantStrength strength)
		{
			List<IApplianceProperty> list = new List<IApplianceProperty>();
			foreach (IPlantProperty plantProperty in this.PlantProperties)
			{
				list.Add(plantProperty.Create(strength));
			}
			return list;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007618 File Offset: 0x00005818
		public string GetShortDescription(PlantStrength strength)
		{
			using (List<IPlantProperty>.Enumerator enumerator = this.PlantProperties.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					IPlantProperty plantProperty = enumerator.Current;
					return plantProperty.Description(strength, GameData.Main.GlobalLocalisation.LocalisePlantProperty(plantProperty.GetType()));
				}
			}
			if (this.Sections.Count > 0)
			{
				return this.Sections[0].Description;
			}
			return this.Description;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000076AC File Offset: 0x000058AC
		public PlantStrengthRepresentation GetRepresentation(PlantStrength strength)
		{
			using (List<IPlantProperty>.Enumerator enumerator = this.PlantProperties.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current.Representation(strength);
				}
			}
			return PlantStrengthRepresentation.Default;
		}

		// Token: 0x0400028D RID: 653
		public bool IsSeedling;

		// Token: 0x0400028E RID: 654
		public List<IPlantProperty> PlantProperties = new List<IPlantProperty>();
	}
}
