using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000234 RID: 564
	public class ComponentFrame : Component
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x000B7004 File Offset: 0x000B5204
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x000B707C File Offset: 0x000B527C
		public virtual Vector3 Position
		{
			get
			{
				if (this.m_position.X != this.m_px.Get() || this.m_position.Y != this.m_py.Get() || this.m_position.Z != this.m_pz.Get())
				{
					Program.RamDataChangeException(base.GetType().FullName, "Position");
				}
				return this.m_position;
			}
			set
			{
				if (value != this.m_position)
				{
					this.m_cachedMatrixValid = false;
					this.m_position = value;
					this.m_px.Set(value.X);
					this.m_py.Set(value.Y);
					this.m_pz.Set(value.Z);
					Action<ComponentFrame> positionChanged = this.PositionChanged;
					if (positionChanged == null)
					{
						return;
					}
					positionChanged(this);
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x000B70E9 File Offset: 0x000B52E9
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x000B70F1 File Offset: 0x000B52F1
		public Quaternion Rotation
		{
			get
			{
				return this.m_rotation;
			}
			set
			{
				value = Quaternion.Normalize(value);
				if (value != this.m_rotation)
				{
					this.m_cachedMatrixValid = false;
					this.m_rotation = value;
					Action<ComponentFrame> rotationChanged = this.RotationChanged;
					if (rotationChanged == null)
					{
						return;
					}
					rotationChanged(this);
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x000B7128 File Offset: 0x000B5328
		public Matrix Matrix
		{
			get
			{
				if (!this.m_cachedMatrixValid)
				{
					this.m_cachedMatrix = Matrix.CreateFromQuaternion(this.Rotation);
					this.m_cachedMatrix.Translation = this.Position;
				}
				return this.m_cachedMatrix;
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060012BD RID: 4797 RVA: 0x000B715C File Offset: 0x000B535C
		// (remove) Token: 0x060012BE RID: 4798 RVA: 0x000B7194 File Offset: 0x000B5394
		public event Action<ComponentFrame> PositionChanged;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060012BF RID: 4799 RVA: 0x000B71CC File Offset: 0x000B53CC
		// (remove) Token: 0x060012C0 RID: 4800 RVA: 0x000B7204 File Offset: 0x000B5404
		public event Action<ComponentFrame> RotationChanged;

		// Token: 0x060012C1 RID: 4801 RVA: 0x000B723C File Offset: 0x000B543C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.Position = valuesDictionary.GetValue<Vector3>("Position");
			this.Rotation = valuesDictionary.GetValue<Quaternion>("Rotation");
			this.RotationChanged += delegate(ComponentFrame obj)
			{
				this.SendRotation = new Quaternion?(obj.Rotation);
			};
			this.PositionChanged += delegate(ComponentFrame obj)
			{
				this.SendPosition = new Vector3?(obj.Position);
			};
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x000B728F File Offset: 0x000B548F
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<Vector3>("Position", this.Position);
			valuesDictionary.SetValue<Quaternion>("Rotation", this.Rotation);
		}

		// Token: 0x04000BE3 RID: 3043
		private Vector3 m_position;

		// Token: 0x04000BE4 RID: 3044
		private Quaternion m_rotation;

		// Token: 0x04000BE5 RID: 3045
		private bool m_cachedMatrixValid;

		// Token: 0x04000BE6 RID: 3046
		private Matrix m_cachedMatrix;

		// Token: 0x04000BE7 RID: 3047
		private SafeFloat m_px = new SafeFloat();

		// Token: 0x04000BE8 RID: 3048
		private SafeFloat m_py = new SafeFloat();

		// Token: 0x04000BE9 RID: 3049
		private SafeFloat m_pz = new SafeFloat();

		// Token: 0x04000BEC RID: 3052
		public Quaternion? SendRotation;

		// Token: 0x04000BED RID: 3053
		public Vector3? SendPosition;
	}
}
