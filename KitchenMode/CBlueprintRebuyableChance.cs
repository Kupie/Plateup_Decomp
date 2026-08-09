using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000092 RID: 146
	public struct CBlueprintRebuyableChance : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400010B RID: 267
		public float Chance;

		// Token: 0x02000093 RID: 147
		[UsedImplicitly]
		public struct PlantProperty : IPlantProperty
		{
			// Token: 0x060000D6 RID: 214 RVA: 0x000066CC File Offset: 0x000048CC
			[return: TupleElementNames(new string[] { "value", "rep" })]
			private ValueTuple<float, PlantStrengthRepresentation> GetValues(PlantStrength strength)
			{
				if (strength.Power < 0.2f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.1f, PlantStrengthRepresentation.Default);
				}
				if (strength.Power < 0.5f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.2f, PlantStrengthRepresentation.Fresh);
				}
				if (strength.Power < 0.7f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.3f, PlantStrengthRepresentation.Premium);
				}
				if (strength.Power < 0.9f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.4f, PlantStrengthRepresentation.Gourmet);
				}
				return new ValueTuple<float, PlantStrengthRepresentation>(0.5f, PlantStrengthRepresentation.Signature);
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x00006748 File Offset: 0x00004948
			public IApplianceProperty Create(PlantStrength strength)
			{
				return new CBlueprintRebuyableChance
				{
					Chance = this.GetValues(strength).Item1
				};
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00006778 File Offset: 0x00004978
			public string Description(PlantStrength strength, string label)
			{
				CBlueprintRebuyableChance cblueprintRebuyableChance = (CBlueprintRebuyableChance)this.Create(strength);
				return string.Format(label, cblueprintRebuyableChance.Chance);
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x000067A3 File Offset: 0x000049A3
			public PlantStrengthRepresentation Representation(PlantStrength strength)
			{
				return this.GetValues(strength).Item2;
			}
		}
	}
}
