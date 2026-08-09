using System;

namespace KitchenData
{
	// Token: 0x02000080 RID: 128
	public interface IPlantProperty
	{
		// Token: 0x0600013C RID: 316
		IApplianceProperty Create(PlantStrength strength);

		// Token: 0x0600013D RID: 317
		string Description(PlantStrength strength, string label);

		// Token: 0x0600013E RID: 318
		PlantStrengthRepresentation Representation(PlantStrength strength);
	}
}
