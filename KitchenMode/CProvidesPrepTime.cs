using System;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003BD RID: 957
	public struct CProvidesPrepTime : IApplianceProperty, IAttachableProperty, IComponentData, IPlantProperty
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x0002A660 File Offset: 0x00028860
		[return: TupleElementNames(new string[] { "value", "rep" })]
		private ValueTuple<float, PlantStrengthRepresentation> GetValues(PlantStrength strength)
		{
			if (strength.Power < 0.2f)
			{
				return new ValueTuple<float, PlantStrengthRepresentation>(0.1f, PlantStrengthRepresentation.Default);
			}
			if (strength.Power < 0.5f)
			{
				return new ValueTuple<float, PlantStrengthRepresentation>(0.12f, PlantStrengthRepresentation.Fresh);
			}
			if (strength.Power < 0.7f)
			{
				return new ValueTuple<float, PlantStrengthRepresentation>(0.14f, PlantStrengthRepresentation.Premium);
			}
			if (strength.Power < 0.9f)
			{
				return new ValueTuple<float, PlantStrengthRepresentation>(0.16f, PlantStrengthRepresentation.Gourmet);
			}
			return new ValueTuple<float, PlantStrengthRepresentation>(0.2f, PlantStrengthRepresentation.Signature);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002A6DC File Offset: 0x000288DC
		public IApplianceProperty Create(PlantStrength strength)
		{
			return new CProvidesPrepTime
			{
				Time = this.GetValues(strength).Item1
			};
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002A70C File Offset: 0x0002890C
		public string Description(PlantStrength strength, string label)
		{
			CProvidesPrepTime cprovidesPrepTime = (CProvidesPrepTime)this.Create(strength);
			return string.Format(label, cprovidesPrepTime.Time);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002A737 File Offset: 0x00028937
		public PlantStrengthRepresentation Representation(PlantStrength strength)
		{
			return this.GetValues(strength).Item2;
		}

		// Token: 0x040009E9 RID: 2537
		public float Time;
	}
}
