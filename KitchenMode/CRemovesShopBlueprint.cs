using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000A6 RID: 166
	public struct CRemovesShopBlueprint : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x0000692F File Offset: 0x00004B2F
		public CRemovesShopBlueprint(int c)
		{
			this.Count = c;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006938 File Offset: 0x00004B38
		public static CRemovesShopBlueprint One
		{
			get
			{
				return new CRemovesShopBlueprint
				{
					Count = 1
				};
			}
		}

		// Token: 0x0400012C RID: 300
		public int Count;

		// Token: 0x020000A7 RID: 167
		[UsedImplicitly]
		public struct PlantProperty : IPlantProperty
		{
			// Token: 0x060000E2 RID: 226 RVA: 0x00006958 File Offset: 0x00004B58
			[return: TupleElementNames(new string[] { "value", "rep" })]
			private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
			{
				if (strength.Power < 0.2f)
				{
					return new ValueTuple<int, PlantStrengthRepresentation>(1, PlantStrengthRepresentation.Default);
				}
				if (strength.Power < 0.5f)
				{
					return new ValueTuple<int, PlantStrengthRepresentation>(2, PlantStrengthRepresentation.Fresh);
				}
				if (strength.Power < 0.7f)
				{
					return new ValueTuple<int, PlantStrengthRepresentation>(3, PlantStrengthRepresentation.Premium);
				}
				if (strength.Power < 0.9f)
				{
					return new ValueTuple<int, PlantStrengthRepresentation>(4, PlantStrengthRepresentation.Gourmet);
				}
				return new ValueTuple<int, PlantStrengthRepresentation>(5, PlantStrengthRepresentation.Signature);
			}

			// Token: 0x060000E3 RID: 227 RVA: 0x000069C0 File Offset: 0x00004BC0
			public IApplianceProperty Create(PlantStrength strength)
			{
				return new CRemovesShopBlueprint
				{
					Count = -this.GetValues(strength).Item1
				};
			}

			// Token: 0x060000E4 RID: 228 RVA: 0x000069F0 File Offset: 0x00004BF0
			public string Description(PlantStrength strength, string label)
			{
				CRemovesShopBlueprint cremovesShopBlueprint = (CRemovesShopBlueprint)this.Create(strength);
				return string.Format(label, -cremovesShopBlueprint.Count);
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00006A1C File Offset: 0x00004C1C
			public PlantStrengthRepresentation Representation(PlantStrength strength)
			{
				return this.GetValues(strength).Item2;
			}
		}
	}
}
