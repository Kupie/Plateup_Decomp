using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000090 RID: 144
	public struct CBlueprintRefreshChance : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x0400010A RID: 266
		public float Chance;

		// Token: 0x02000091 RID: 145
		[UsedImplicitly]
		public struct PlantProperty : IPlantProperty
		{
			// Token: 0x060000D2 RID: 210 RVA: 0x000065F8 File Offset: 0x000047F8
			[return: TupleElementNames(new string[] { "chance", "rep" })]
			private ValueTuple<float, PlantStrengthRepresentation> GetValues(PlantStrength strength)
			{
				if (strength.Power < 0.1f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.5f, PlantStrengthRepresentation.Default);
				}
				if (strength.Power < 0.3f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.75f, PlantStrengthRepresentation.Fresh);
				}
				if (strength.Power < 0.7f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.8f, PlantStrengthRepresentation.Premium);
				}
				if (strength.Power < 0.9f)
				{
					return new ValueTuple<float, PlantStrengthRepresentation>(0.9f, PlantStrengthRepresentation.Gourmet);
				}
				return new ValueTuple<float, PlantStrengthRepresentation>(1f, PlantStrengthRepresentation.Signature);
			}

			// Token: 0x060000D3 RID: 211 RVA: 0x00006674 File Offset: 0x00004874
			public IApplianceProperty Create(PlantStrength strength)
			{
				return new CBlueprintRefreshChance
				{
					Chance = this.GetValues(strength).Item1
				};
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x000066A2 File Offset: 0x000048A2
			public string Description(PlantStrength strength, string label)
			{
				return string.Format(label, this.GetValues(strength).Item1);
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x000066BB File Offset: 0x000048BB
			public PlantStrengthRepresentation Representation(PlantStrength strength)
			{
				return this.GetValues(strength).Item2;
			}
		}
	}
}
