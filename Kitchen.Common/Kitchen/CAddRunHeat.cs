using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000445 RID: 1093
	public struct CAddRunHeat : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x00037816 File Offset: 0x00035A16
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.2f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(1, PlantStrengthRepresentation.Default);
			}
			return new ValueTuple<int, PlantStrengthRepresentation>(2, PlantStrengthRepresentation.Gourmet);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00037834 File Offset: 0x00035A34
		public IApplianceProperty Create(PlantStrength strength)
		{
			return new CAddRunHeat
			{
				Heat = this.GetValues(strength).Item1
			};
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00037864 File Offset: 0x00035A64
		public string Description(PlantStrength strength, string label)
		{
			CAddRunHeat caddRunHeat = (CAddRunHeat)this.Create(strength);
			return string.Format(label, caddRunHeat.Heat);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0003788F File Offset: 0x00035A8F
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x04000B7E RID: 2942
		public int Heat;
	}
}
