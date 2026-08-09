using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000094 RID: 148
	public struct CMoneyGrant : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x060000DA RID: 218 RVA: 0x000067B4 File Offset: 0x000049B4
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<int, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.2f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(30, PlantStrengthRepresentation.Default);
			}
			if (strength.Power < 0.5f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(50, PlantStrengthRepresentation.Fresh);
			}
			if (strength.Power < 0.7f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(100, PlantStrengthRepresentation.Premium);
			}
			if (strength.Power < 0.9f)
			{
				return new ValueTuple<int, PlantStrengthRepresentation>(120, PlantStrengthRepresentation.Gourmet);
			}
			return new ValueTuple<int, PlantStrengthRepresentation>(140, PlantStrengthRepresentation.Signature);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00006824 File Offset: 0x00004A24
		public IApplianceProperty Create(PlantStrength strength)
		{
			return new CMoneyGrant
			{
				ResetPerDay = this.ResetPerDay,
				Amount = this.Amount + this.GetValues(strength).Item1
			};
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006868 File Offset: 0x00004A68
		public string Description(PlantStrength strength, string label)
		{
			CMoneyGrant cmoneyGrant = (CMoneyGrant)this.Create(strength);
			return string.Format(label, cmoneyGrant.Amount);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006893 File Offset: 0x00004A93
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x0400010C RID: 268
		public int Amount;

		// Token: 0x0400010D RID: 269
		public bool ResetPerDay;

		// Token: 0x0400010E RID: 270
		public bool Granted;
	}
}
