using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.NetworkSupport;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003F1 RID: 1009
	public class Player : ILiveness
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00031D19 File Offset: 0x0002FF19
		private EntityManager EntMan
		{
			get
			{
				return this.World.EntityManager;
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00031D26 File Offset: 0x0002FF26
		public Player(World world, InputIdentifier id, int index, bool is_connected = false)
		{
			this.World = world;
			this.Identifier = id;
			this.Index = index;
			this.State = PlayerState.Null;
			this.InputQueue = new InputQueue();
			this.StartJoining();
			if (is_connected)
			{
				this.CompleteJoining();
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00031D65 File Offset: 0x0002FF65
		public Player(World world, Entity entity)
		{
			this.World = world;
			this.Entity = entity;
			this.CreateFromEntity();
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00031D81 File Offset: 0x0002FF81
		public void Update(float dt)
		{
			this.InputQueue.ApplyUpdates();
			this.UpdateProgression(dt);
			this.UpdateToEntity();
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00031D9B File Offset: 0x0002FF9B
		public void ReportNewInput(InputState input)
		{
			this.InputQueue.Enqueue(input);
			this.RefreshLiveness();
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00031DB0 File Offset: 0x0002FFB0
		public void Disconnect()
		{
			Entity entity = this.EntMan.CreateEntity(new ComponentType[] { typeof(CDisconnectPlayerEvent) });
			this.EntMan.SetComponentData<CDisconnectPlayerEvent>(entity, new CDisconnectPlayerEvent
			{
				Player = this.Entity
			});
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00031E10 File Offset: 0x00030010
		private void UpdateProgression(float dt)
		{
			switch (this.State)
			{
			case PlayerState.Null:
				return;
			case PlayerState.Joining:
				this.CheckProgression();
				if (this.InputQueue.State.IsAnyButtonHeldOrPressed)
				{
					this.JoiningProgress += dt;
					return;
				}
				this.JoiningProgress -= dt * 0.2f;
				return;
			case PlayerState.Active:
				this.DeactivationProgress += dt;
				return;
			default:
				return;
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00031E82 File Offset: 0x00030082
		private void CheckProgression()
		{
			if (this.State == PlayerState.Joining)
			{
				if (this.JoiningProgress > 1f)
				{
					this.DeactivationProgress = 0f;
					this.CompleteJoining();
					return;
				}
				if (this.JoiningProgress < 0f)
				{
					this.Disconnect();
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00031EBF File Offset: 0x000300BF
		public bool IsLive
		{
			get
			{
				return this.State != PlayerState.Null && this.DeactivationProgress < 15f;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00031ED8 File Offset: 0x000300D8
		public bool IsGoodQuality
		{
			get
			{
				return this.DeactivationProgress < 0.5f;
			}
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00031EE7 File Offset: 0x000300E7
		public void RefreshLiveness()
		{
			this.DeactivationProgress = 0f;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00031EF4 File Offset: 0x000300F4
		public void UpdateToEntity()
		{
			if (this.State == PlayerState.Null)
			{
				return;
			}
			CInputData cinputData;
			if (this.EntMan.RequireComponent(this.Entity, out cinputData))
			{
				this.EntMan.SetComponentData<CInputData>(this.Entity, new CInputData
				{
					State = this.InputQueue.State
				});
			}
			CJoiningPlayer cjoiningPlayer;
			if (this.EntMan.RequireComponent(this.Entity, out cjoiningPlayer))
			{
				cjoiningPlayer.Progress = this.JoiningProgress;
				this.EntMan.SetComponentData<CJoiningPlayer>(this.Entity, cjoiningPlayer);
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00031F88 File Offset: 0x00030188
		public bool IsEntityValid()
		{
			return this.Entity != default(Entity) && this.EntMan.HasComponent<CPlayer>(this.Entity);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00031FC4 File Offset: 0x000301C4
		private void CreateFromEntity()
		{
			if (!this.IsEntityValid())
			{
				this.State = PlayerState.Null;
				return;
			}
			CPlayer componentData = this.EntMan.GetComponentData<CPlayer>(this.Entity);
			this.Identifier = new InputIdentifier(componentData.InputSource, componentData.ID);
			CJoiningPlayer cjoiningPlayer;
			if (this.EntMan.RequireComponent(this.Entity, out cjoiningPlayer))
			{
				this.State = PlayerState.Joining;
				this.JoiningProgress = cjoiningPlayer.Progress;
				return;
			}
			this.State = PlayerState.Active;
			this.JoiningProgress = 0f;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00032050 File Offset: 0x00030250
		private Color PickOptimalColour()
		{
			List<PlayerInfo> list = Players.Main.All();
			int num = 4;
			for (int i = 0; i < num; i++)
			{
				bool flag = false;
				float num2 = (float)i / (float)num;
				foreach (PlayerInfo playerInfo in list)
				{
					float num3;
					float num4;
					float num5;
					Color.RGBToHSV(playerInfo.Profile.Colour, out num3, out num4, out num5);
					if (Mathf.Abs(num2 - num3) < 1f / (float)num * 0.5f || Mathf.Abs(num2 - 1f - num3) < 1f / (float)num * 0.5f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return Color.HSVToRGB(num2, 0.75f, 0.75f);
				}
			}
			return Color.HSVToRGB(0f, 0.75f, 0.75f);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0003213C File Offset: 0x0003033C
		private void StartJoining()
		{
			if (this.State != PlayerState.Null)
			{
				return;
			}
			this.Entity = this.EntMan.CreateEntity(new ComponentType[]
			{
				typeof(CJoiningPlayer),
				typeof(CPlayer),
				typeof(CPersistThroughSceneChanges)
			});
			this.EntMan.AddComponentData<CPlayerColour>(this.Entity, new CPlayerColour
			{
				Color = this.PickOptimalColour()
			});
			this.EntMan.AddComponentData<CPlayer>(this.Entity, new CPlayer
			{
				ID = this.Identifier.PlayerID,
				Index = this.Index,
				InputSource = this.Identifier.InputSource
			});
			this.State = PlayerState.Joining;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00032234 File Offset: 0x00030434
		public void CompleteJoining()
		{
			if (this.State != PlayerState.Joining)
			{
				return;
			}
			this.EntMan.RemoveComponent<CJoiningPlayer>(this.Entity);
			this.EntMan.AddComponent<CPersistThroughSceneChanges>(this.Entity);
			this.EntMan.AddComponent<CPlayerCosmetics>(this.Entity);
			this.EntMan.AddComponent<CShoeEffect>(this.Entity);
			this.EntMan.AddComponent<CInputData>(this.Entity);
			this.EntMan.AddComponent<CToolUser>(this.Entity);
			this.EntMan.AddComponent<CUnplacedPlayer>(this.Entity);
			this.EntMan.AddComponentData<CPosition>(this.Entity, CPosition.Hidden);
			this.EntMan.AddComponentData<CItemHolderFilter>(this.Entity, new CItemHolderFilter
			{
				AllowAny = true
			});
			this.EntMan.AddComponentData<CInputDevice>(this.Entity, new CInputDevice
			{
				User = this.Identifier.PlayerID
			});
			this.EntMan.AddComponentData<CRequiresView>(this.Entity, new CRequiresView
			{
				Type = ViewType.Player,
				PhysicsDriven = false
			});
			this.EntMan.AddComponentData<CIsInteractor>(this.Entity, new CIsInteractor
			{
				InteractionOffset = 0.7f,
				InteractionRadius = 0.7f,
				Mode = InteractionMode.Items
			});
			this.EntMan.AddComponentData<CMaintainWhenOutOfBounds>(this.Entity, new CMaintainWhenOutOfBounds
			{
				Radius = 2f
			});
			this.EntMan.AddComponentData<CItemHolder>(this.Entity, default(CItemHolder));
			this.State = PlayerState.Active;
		}

		// Token: 0x04000A3A RID: 2618
		private readonly World World;

		// Token: 0x04000A3B RID: 2619
		public Entity Entity;

		// Token: 0x04000A3C RID: 2620
		public InputIdentifier Identifier;

		// Token: 0x04000A3D RID: 2621
		public PlayerState State;

		// Token: 0x04000A3E RID: 2622
		public readonly InputQueue InputQueue;

		// Token: 0x04000A3F RID: 2623
		public int Index;

		// Token: 0x04000A40 RID: 2624
		public float DeactivationProgress;

		// Token: 0x04000A41 RID: 2625
		public float JoiningProgress;
	}
}
