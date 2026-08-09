using System;

namespace Kitchen.Layouts
{
	// Token: 0x02000006 RID: 6
	public static class FeatureTypeExtensions
	{
		// Token: 0x0600000C RID: 12 RVA: 0x000022B4 File Offset: 0x000004B4
		public static bool IsDoor(this FeatureType type)
		{
			return type == FeatureType.Door || type == FeatureType.FrontDoor || type == FeatureType.DoorReversed || type == FeatureType.LightDoor || type == FeatureType.MissingDoor || type == FeatureType.EmployeesOnlyDoor || type == FeatureType.GreenhouseDoor || type == FeatureType.GarageDoor;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022D9 File Offset: 0x000004D9
		public static bool IsReaching(this FeatureType type)
		{
			return type.IsDoor() || type == FeatureType.Hatch;
		}
	}
}
