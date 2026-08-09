using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004E RID: 78
	public struct CMinimumMoney : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0000310C File Offset: 0x0000130C
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.2f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(20, PlantStrengthRepresentation.Default);
			}
			if (strength.Power < 0.5f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(30, PlantStrengthRepresentation.Fresh);
			}
			if (strength.Power < 0.7f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(40, PlantStrengthRepresentation.Premium);
			}
			if (strength.Power < 0.9f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(50, PlantStrengthRepresentation.Gourmet);
			}
			return new ValueTuple<int, PlantStrengthRepresentation>(60, PlantStrengthRepresentation.Signature);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000317C File Offset: 0x0000137C
		public IApplianceProperty Create(PlantStrength strength)
		{
			return new CMinimumMoney
			{
				Amount = this.Amount + this.GetValues(strength).Item1
			};
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000031B4 File Offset: 0x000013B4
		public string Description(PlantStrength strength, string label)
		{
			CMinimumMoney cminimumMoney = (CMinimumMoney)this.Create(strength);
			return string.Format(label, cminimumMoney.Amount);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000031DF File Offset: 0x000013DF
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x04000060 RID: 96
		public int Amount;
	}
}
