using System;
using Kitchen.Layouts;
using KitchenData;

namespace Kitchen
{
	// Token: 0x020002F2 RID: 754
	public class WorkshopDecorator : Decorator
	{
		// Token: 0x06000931 RID: 2353 RVA: 0x00027722 File Offset: 0x00025922
		public override bool Decorate(Room room)
		{
			return this.Configuration is WorkshopDecorator.DecorationsConfiguration;
		}

		// Token: 0x020002F3 RID: 755
		public class DecorationsConfiguration : IDecorationConfiguration
		{
			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000933 RID: 2355 RVA: 0x00027734 File Offset: 0x00025934
			public IDecorator Decorator
			{
				get
				{
					return new WorkshopDecorator();
				}
			}
		}
	}
}
