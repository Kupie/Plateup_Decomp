using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005C7 RID: 1479
	public struct SWeatherPrecipitation : IComponentData
	{
		// Token: 0x04000EFC RID: 3836
		public bool IsActive;

		// Token: 0x04000EFD RID: 3837
		public WeatherMode Mode;
	}
}
