// DecompilerFi decompiler from Assembly-CSharp.dll class: ProtoBuf.Entity
using SilentOrbit.ProtocolBuffers;
using System;
using System.IO;

namespace ProtoBuf
{
	[Serializable]
	public class Entity
	{
		public BaseNetworkable baseNetworkable
		{
			get;
			set;
		}

		public BaseEntity baseEntity
		{
			get;
			set;
		}

		public BasePlayer basePlayer
		{
			get;
			set;
		}

		public WorldItem worldItem
		{
			get;
			set;
		}

		public BaseResource resource
		{
			get;
			set;
		}

		public BuildingBlock buildingBlock
		{
			get;
			set;
		}

		public Environment environment
		{
			get;
			set;
		}

		public Corpse corpse
		{
			get;
			set;
		}

		public ParentInfo parent
		{
			get;
			set;
		}

		public KeyLock keyLock
		{
			get;
			set;
		}

		public CodeLock codeLock
		{
			get;
			set;
		}

		public EntitySlots entitySlots
		{
			get;
			set;
		}

		public BuildingPrivilege buildingPrivilege
		{
			get;
			set;
		}

		public StorageBox storageBox
		{
			get;
			set;
		}

		public HeldEntity heldEntity
		{
			get;
			set;
		}

		public BaseProjectile baseProjectile
		{
			get;
			set;
		}

		public BaseNPC baseNPC
		{
			get;
			set;
		}

		public Loot loot
		{
			get;
			set;
		}

		public GenericSpawner genericSpawner
		{
			get;
			set;
		}

		public SleepingBag sleepingBag
		{
			get;
			set;
		}

		public LootableCorpse lootableCorpse
		{
			get;
			set;
		}

		public Sign sign
		{
			get;
			set;
		}

		public BaseCombat baseCombat
		{
			get;
			set;
		}

		public MapEntity mapEntity
		{
			get;
			set;
		}

		public ResearchTable researchTable
		{
			get;
			set;
		}

		public DudExplosive dudExplosive
		{
			get;
			set;
		}

		public bool createdThisFrame
		{
			get;
			set;
		}

		public static Entity Deserialize(Stream stream)
		{
			Entity entity = new Entity();
			Deserialize(stream, entity);
			return entity;
		}

		public static Entity DeserializeLengthDelimited(Stream stream)
		{
			Entity entity = new Entity();
			DeserializeLengthDelimited(stream, entity);
			return entity;
		}

		public static Entity DeserializeLength(Stream stream, int length)
		{
			Entity entity = new Entity();
			DeserializeLength(stream, length, entity);
			return entity;
		}

		public static Entity Deserialize(byte[] buffer)
		{
			Entity entity = new Entity();
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, entity);
				return entity;
			}
		}

		public void FromProto(Stream stream)
		{
			Deserialize(stream, this);
		}

		public static Entity Deserialize(byte[] buffer, Entity instance)
		{
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				Deserialize(stream, instance);
				return instance;
			}
		}

		public static Entity Deserialize(Stream stream, Entity instance)
		{
			while (true)
			{
				int num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch (num)
				{
				case 10:
					if (instance.baseNetworkable == null)
					{
						instance.baseNetworkable = BaseNetworkable.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseNetworkable.DeserializeLengthDelimited(stream, instance.baseNetworkable);
					}
					continue;
				case 18:
					if (instance.baseEntity == null)
					{
						instance.baseEntity = BaseEntity.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseEntity.DeserializeLengthDelimited(stream, instance.baseEntity);
					}
					continue;
				case 26:
					if (instance.basePlayer == null)
					{
						instance.basePlayer = BasePlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						BasePlayer.DeserializeLengthDelimited(stream, instance.basePlayer);
					}
					continue;
				case 34:
					if (instance.worldItem == null)
					{
						instance.worldItem = WorldItem.DeserializeLengthDelimited(stream);
					}
					else
					{
						WorldItem.DeserializeLengthDelimited(stream, instance.worldItem);
					}
					continue;
				case 42:
					if (instance.resource == null)
					{
						instance.resource = BaseResource.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseResource.DeserializeLengthDelimited(stream, instance.resource);
					}
					continue;
				case 50:
					if (instance.buildingBlock == null)
					{
						instance.buildingBlock = BuildingBlock.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingBlock.DeserializeLengthDelimited(stream, instance.buildingBlock);
					}
					continue;
				case 58:
					if (instance.environment == null)
					{
						instance.environment = Environment.DeserializeLengthDelimited(stream);
					}
					else
					{
						Environment.DeserializeLengthDelimited(stream, instance.environment);
					}
					continue;
				case 66:
					if (instance.corpse == null)
					{
						instance.corpse = Corpse.DeserializeLengthDelimited(stream);
					}
					else
					{
						Corpse.DeserializeLengthDelimited(stream, instance.corpse);
					}
					continue;
				case 82:
					if (instance.parent == null)
					{
						instance.parent = ParentInfo.DeserializeLengthDelimited(stream);
					}
					else
					{
						ParentInfo.DeserializeLengthDelimited(stream, instance.parent);
					}
					continue;
				case 90:
					if (instance.keyLock == null)
					{
						instance.keyLock = KeyLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						KeyLock.DeserializeLengthDelimited(stream, instance.keyLock);
					}
					continue;
				case 98:
					if (instance.codeLock == null)
					{
						instance.codeLock = CodeLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						CodeLock.DeserializeLengthDelimited(stream, instance.codeLock);
					}
					continue;
				case 106:
					if (instance.entitySlots == null)
					{
						instance.entitySlots = EntitySlots.DeserializeLengthDelimited(stream);
					}
					else
					{
						EntitySlots.DeserializeLengthDelimited(stream, instance.entitySlots);
					}
					continue;
				case 114:
					if (instance.buildingPrivilege == null)
					{
						instance.buildingPrivilege = BuildingPrivilege.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingPrivilege.DeserializeLengthDelimited(stream, instance.buildingPrivilege);
					}
					continue;
				case 122:
					if (instance.storageBox == null)
					{
						instance.storageBox = StorageBox.DeserializeLengthDelimited(stream);
					}
					else
					{
						StorageBox.DeserializeLengthDelimited(stream, instance.storageBox);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.heldEntity == null)
						{
							instance.heldEntity = HeldEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							HeldEntity.DeserializeLengthDelimited(stream, instance.heldEntity);
						}
					}
					break;
				case 17u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseProjectile == null)
						{
							instance.baseProjectile = BaseProjectile.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseProjectile.DeserializeLengthDelimited(stream, instance.baseProjectile);
						}
					}
					break;
				case 18u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseNPC == null)
						{
							instance.baseNPC = BaseNPC.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseNPC.DeserializeLengthDelimited(stream, instance.baseNPC);
						}
					}
					break;
				case 19u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.loot == null)
						{
							instance.loot = Loot.DeserializeLengthDelimited(stream);
						}
						else
						{
							Loot.DeserializeLengthDelimited(stream, instance.loot);
						}
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.genericSpawner == null)
						{
							instance.genericSpawner = GenericSpawner.DeserializeLengthDelimited(stream);
						}
						else
						{
							GenericSpawner.DeserializeLengthDelimited(stream, instance.genericSpawner);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sleepingBag == null)
						{
							instance.sleepingBag = SleepingBag.DeserializeLengthDelimited(stream);
						}
						else
						{
							SleepingBag.DeserializeLengthDelimited(stream, instance.sleepingBag);
						}
					}
					break;
				case 22u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.lootableCorpse == null)
						{
							instance.lootableCorpse = LootableCorpse.DeserializeLengthDelimited(stream);
						}
						else
						{
							LootableCorpse.DeserializeLengthDelimited(stream, instance.lootableCorpse);
						}
					}
					break;
				case 23u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sign == null)
						{
							instance.sign = Sign.DeserializeLengthDelimited(stream);
						}
						else
						{
							Sign.DeserializeLengthDelimited(stream, instance.sign);
						}
					}
					break;
				case 24u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseCombat == null)
						{
							instance.baseCombat = BaseCombat.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseCombat.DeserializeLengthDelimited(stream, instance.baseCombat);
						}
					}
					break;
				case 25u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.mapEntity == null)
						{
							instance.mapEntity = MapEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							MapEntity.DeserializeLengthDelimited(stream, instance.mapEntity);
						}
					}
					break;
				case 26u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.researchTable == null)
						{
							instance.researchTable = ResearchTable.DeserializeLengthDelimited(stream);
						}
						else
						{
							ResearchTable.DeserializeLengthDelimited(stream, instance.researchTable);
						}
					}
					break;
				case 27u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.dudExplosive == null)
						{
							instance.dudExplosive = DudExplosive.DeserializeLengthDelimited(stream);
						}
						else
						{
							DudExplosive.DeserializeLengthDelimited(stream, instance.dudExplosive);
						}
					}
					break;
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.createdThisFrame = ProtocolParser.ReadBool(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static Entity DeserializeLengthDelimited(Stream stream, Entity instance)
		{
			long num = ProtocolParser.ReadUInt32(stream);
			num += stream.Position;
			while (true)
			{
				if (stream.Position >= num)
				{
					if (stream.Position == num)
					{
						break;
					}
					throw new InvalidOperationException("Read past max limit");
				}
				int num2 = stream.ReadByte();
				if (num2 == -1)
				{
					throw new EndOfStreamException();
				}
				switch (num2)
				{
				case 10:
					if (instance.baseNetworkable == null)
					{
						instance.baseNetworkable = BaseNetworkable.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseNetworkable.DeserializeLengthDelimited(stream, instance.baseNetworkable);
					}
					continue;
				case 18:
					if (instance.baseEntity == null)
					{
						instance.baseEntity = BaseEntity.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseEntity.DeserializeLengthDelimited(stream, instance.baseEntity);
					}
					continue;
				case 26:
					if (instance.basePlayer == null)
					{
						instance.basePlayer = BasePlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						BasePlayer.DeserializeLengthDelimited(stream, instance.basePlayer);
					}
					continue;
				case 34:
					if (instance.worldItem == null)
					{
						instance.worldItem = WorldItem.DeserializeLengthDelimited(stream);
					}
					else
					{
						WorldItem.DeserializeLengthDelimited(stream, instance.worldItem);
					}
					continue;
				case 42:
					if (instance.resource == null)
					{
						instance.resource = BaseResource.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseResource.DeserializeLengthDelimited(stream, instance.resource);
					}
					continue;
				case 50:
					if (instance.buildingBlock == null)
					{
						instance.buildingBlock = BuildingBlock.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingBlock.DeserializeLengthDelimited(stream, instance.buildingBlock);
					}
					continue;
				case 58:
					if (instance.environment == null)
					{
						instance.environment = Environment.DeserializeLengthDelimited(stream);
					}
					else
					{
						Environment.DeserializeLengthDelimited(stream, instance.environment);
					}
					continue;
				case 66:
					if (instance.corpse == null)
					{
						instance.corpse = Corpse.DeserializeLengthDelimited(stream);
					}
					else
					{
						Corpse.DeserializeLengthDelimited(stream, instance.corpse);
					}
					continue;
				case 82:
					if (instance.parent == null)
					{
						instance.parent = ParentInfo.DeserializeLengthDelimited(stream);
					}
					else
					{
						ParentInfo.DeserializeLengthDelimited(stream, instance.parent);
					}
					continue;
				case 90:
					if (instance.keyLock == null)
					{
						instance.keyLock = KeyLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						KeyLock.DeserializeLengthDelimited(stream, instance.keyLock);
					}
					continue;
				case 98:
					if (instance.codeLock == null)
					{
						instance.codeLock = CodeLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						CodeLock.DeserializeLengthDelimited(stream, instance.codeLock);
					}
					continue;
				case 106:
					if (instance.entitySlots == null)
					{
						instance.entitySlots = EntitySlots.DeserializeLengthDelimited(stream);
					}
					else
					{
						EntitySlots.DeserializeLengthDelimited(stream, instance.entitySlots);
					}
					continue;
				case 114:
					if (instance.buildingPrivilege == null)
					{
						instance.buildingPrivilege = BuildingPrivilege.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingPrivilege.DeserializeLengthDelimited(stream, instance.buildingPrivilege);
					}
					continue;
				case 122:
					if (instance.storageBox == null)
					{
						instance.storageBox = StorageBox.DeserializeLengthDelimited(stream);
					}
					else
					{
						StorageBox.DeserializeLengthDelimited(stream, instance.storageBox);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.heldEntity == null)
						{
							instance.heldEntity = HeldEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							HeldEntity.DeserializeLengthDelimited(stream, instance.heldEntity);
						}
					}
					break;
				case 17u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseProjectile == null)
						{
							instance.baseProjectile = BaseProjectile.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseProjectile.DeserializeLengthDelimited(stream, instance.baseProjectile);
						}
					}
					break;
				case 18u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseNPC == null)
						{
							instance.baseNPC = BaseNPC.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseNPC.DeserializeLengthDelimited(stream, instance.baseNPC);
						}
					}
					break;
				case 19u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.loot == null)
						{
							instance.loot = Loot.DeserializeLengthDelimited(stream);
						}
						else
						{
							Loot.DeserializeLengthDelimited(stream, instance.loot);
						}
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.genericSpawner == null)
						{
							instance.genericSpawner = GenericSpawner.DeserializeLengthDelimited(stream);
						}
						else
						{
							GenericSpawner.DeserializeLengthDelimited(stream, instance.genericSpawner);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sleepingBag == null)
						{
							instance.sleepingBag = SleepingBag.DeserializeLengthDelimited(stream);
						}
						else
						{
							SleepingBag.DeserializeLengthDelimited(stream, instance.sleepingBag);
						}
					}
					break;
				case 22u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.lootableCorpse == null)
						{
							instance.lootableCorpse = LootableCorpse.DeserializeLengthDelimited(stream);
						}
						else
						{
							LootableCorpse.DeserializeLengthDelimited(stream, instance.lootableCorpse);
						}
					}
					break;
				case 23u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sign == null)
						{
							instance.sign = Sign.DeserializeLengthDelimited(stream);
						}
						else
						{
							Sign.DeserializeLengthDelimited(stream, instance.sign);
						}
					}
					break;
				case 24u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseCombat == null)
						{
							instance.baseCombat = BaseCombat.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseCombat.DeserializeLengthDelimited(stream, instance.baseCombat);
						}
					}
					break;
				case 25u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.mapEntity == null)
						{
							instance.mapEntity = MapEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							MapEntity.DeserializeLengthDelimited(stream, instance.mapEntity);
						}
					}
					break;
				case 26u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.researchTable == null)
						{
							instance.researchTable = ResearchTable.DeserializeLengthDelimited(stream);
						}
						else
						{
							ResearchTable.DeserializeLengthDelimited(stream, instance.researchTable);
						}
					}
					break;
				case 27u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.dudExplosive == null)
						{
							instance.dudExplosive = DudExplosive.DeserializeLengthDelimited(stream);
						}
						else
						{
							DudExplosive.DeserializeLengthDelimited(stream, instance.dudExplosive);
						}
					}
					break;
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.createdThisFrame = ProtocolParser.ReadBool(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static Entity DeserializeLength(Stream stream, int length, Entity instance)
		{
			long num = stream.Position + length;
			while (true)
			{
				if (stream.Position >= num)
				{
					if (stream.Position == num)
					{
						break;
					}
					throw new InvalidOperationException("Read past max limit");
				}
				int num2 = stream.ReadByte();
				if (num2 == -1)
				{
					throw new EndOfStreamException();
				}
				switch (num2)
				{
				case 10:
					if (instance.baseNetworkable == null)
					{
						instance.baseNetworkable = BaseNetworkable.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseNetworkable.DeserializeLengthDelimited(stream, instance.baseNetworkable);
					}
					continue;
				case 18:
					if (instance.baseEntity == null)
					{
						instance.baseEntity = BaseEntity.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseEntity.DeserializeLengthDelimited(stream, instance.baseEntity);
					}
					continue;
				case 26:
					if (instance.basePlayer == null)
					{
						instance.basePlayer = BasePlayer.DeserializeLengthDelimited(stream);
					}
					else
					{
						BasePlayer.DeserializeLengthDelimited(stream, instance.basePlayer);
					}
					continue;
				case 34:
					if (instance.worldItem == null)
					{
						instance.worldItem = WorldItem.DeserializeLengthDelimited(stream);
					}
					else
					{
						WorldItem.DeserializeLengthDelimited(stream, instance.worldItem);
					}
					continue;
				case 42:
					if (instance.resource == null)
					{
						instance.resource = BaseResource.DeserializeLengthDelimited(stream);
					}
					else
					{
						BaseResource.DeserializeLengthDelimited(stream, instance.resource);
					}
					continue;
				case 50:
					if (instance.buildingBlock == null)
					{
						instance.buildingBlock = BuildingBlock.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingBlock.DeserializeLengthDelimited(stream, instance.buildingBlock);
					}
					continue;
				case 58:
					if (instance.environment == null)
					{
						instance.environment = Environment.DeserializeLengthDelimited(stream);
					}
					else
					{
						Environment.DeserializeLengthDelimited(stream, instance.environment);
					}
					continue;
				case 66:
					if (instance.corpse == null)
					{
						instance.corpse = Corpse.DeserializeLengthDelimited(stream);
					}
					else
					{
						Corpse.DeserializeLengthDelimited(stream, instance.corpse);
					}
					continue;
				case 82:
					if (instance.parent == null)
					{
						instance.parent = ParentInfo.DeserializeLengthDelimited(stream);
					}
					else
					{
						ParentInfo.DeserializeLengthDelimited(stream, instance.parent);
					}
					continue;
				case 90:
					if (instance.keyLock == null)
					{
						instance.keyLock = KeyLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						KeyLock.DeserializeLengthDelimited(stream, instance.keyLock);
					}
					continue;
				case 98:
					if (instance.codeLock == null)
					{
						instance.codeLock = CodeLock.DeserializeLengthDelimited(stream);
					}
					else
					{
						CodeLock.DeserializeLengthDelimited(stream, instance.codeLock);
					}
					continue;
				case 106:
					if (instance.entitySlots == null)
					{
						instance.entitySlots = EntitySlots.DeserializeLengthDelimited(stream);
					}
					else
					{
						EntitySlots.DeserializeLengthDelimited(stream, instance.entitySlots);
					}
					continue;
				case 114:
					if (instance.buildingPrivilege == null)
					{
						instance.buildingPrivilege = BuildingPrivilege.DeserializeLengthDelimited(stream);
					}
					else
					{
						BuildingPrivilege.DeserializeLengthDelimited(stream, instance.buildingPrivilege);
					}
					continue;
				case 122:
					if (instance.storageBox == null)
					{
						instance.storageBox = StorageBox.DeserializeLengthDelimited(stream);
					}
					else
					{
						StorageBox.DeserializeLengthDelimited(stream, instance.storageBox);
					}
					continue;
				}
				Key key = ProtocolParser.ReadKey((byte)num2, stream);
				switch (key.Field)
				{
				case 0u:
					throw new InvalidDataException("Invalid field id: 0, something went wrong in the stream");
				case 16u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.heldEntity == null)
						{
							instance.heldEntity = HeldEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							HeldEntity.DeserializeLengthDelimited(stream, instance.heldEntity);
						}
					}
					break;
				case 17u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseProjectile == null)
						{
							instance.baseProjectile = BaseProjectile.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseProjectile.DeserializeLengthDelimited(stream, instance.baseProjectile);
						}
					}
					break;
				case 18u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseNPC == null)
						{
							instance.baseNPC = BaseNPC.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseNPC.DeserializeLengthDelimited(stream, instance.baseNPC);
						}
					}
					break;
				case 19u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.loot == null)
						{
							instance.loot = Loot.DeserializeLengthDelimited(stream);
						}
						else
						{
							Loot.DeserializeLengthDelimited(stream, instance.loot);
						}
					}
					break;
				case 20u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.genericSpawner == null)
						{
							instance.genericSpawner = GenericSpawner.DeserializeLengthDelimited(stream);
						}
						else
						{
							GenericSpawner.DeserializeLengthDelimited(stream, instance.genericSpawner);
						}
					}
					break;
				case 21u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sleepingBag == null)
						{
							instance.sleepingBag = SleepingBag.DeserializeLengthDelimited(stream);
						}
						else
						{
							SleepingBag.DeserializeLengthDelimited(stream, instance.sleepingBag);
						}
					}
					break;
				case 22u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.lootableCorpse == null)
						{
							instance.lootableCorpse = LootableCorpse.DeserializeLengthDelimited(stream);
						}
						else
						{
							LootableCorpse.DeserializeLengthDelimited(stream, instance.lootableCorpse);
						}
					}
					break;
				case 23u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.sign == null)
						{
							instance.sign = Sign.DeserializeLengthDelimited(stream);
						}
						else
						{
							Sign.DeserializeLengthDelimited(stream, instance.sign);
						}
					}
					break;
				case 24u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.baseCombat == null)
						{
							instance.baseCombat = BaseCombat.DeserializeLengthDelimited(stream);
						}
						else
						{
							BaseCombat.DeserializeLengthDelimited(stream, instance.baseCombat);
						}
					}
					break;
				case 25u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.mapEntity == null)
						{
							instance.mapEntity = MapEntity.DeserializeLengthDelimited(stream);
						}
						else
						{
							MapEntity.DeserializeLengthDelimited(stream, instance.mapEntity);
						}
					}
					break;
				case 26u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.researchTable == null)
						{
							instance.researchTable = ResearchTable.DeserializeLengthDelimited(stream);
						}
						else
						{
							ResearchTable.DeserializeLengthDelimited(stream, instance.researchTable);
						}
					}
					break;
				case 27u:
					if (key.WireType == Wire.LengthDelimited)
					{
						if (instance.dudExplosive == null)
						{
							instance.dudExplosive = DudExplosive.DeserializeLengthDelimited(stream);
						}
						else
						{
							DudExplosive.DeserializeLengthDelimited(stream, instance.dudExplosive);
						}
					}
					break;
				case 100u:
					if (key.WireType == Wire.Varint)
					{
						instance.createdThisFrame = ProtocolParser.ReadBool(stream);
					}
					break;
				default:
					ProtocolParser.SkipKey(stream, key);
					break;
				}
			}
			return instance;
		}

		public static void Serialize(Stream stream, Entity instance)
		{
			using (MemoryStream memoryStream = new MemoryStream(0))
			{
				if (instance.baseNetworkable != null)
				{
					stream.WriteByte(10);
					memoryStream.SetLength(0L);
					BaseNetworkable.Serialize(memoryStream, instance.baseNetworkable);
					uint num = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num);
				}
				if (instance.baseEntity != null)
				{
					stream.WriteByte(18);
					memoryStream.SetLength(0L);
					BaseEntity.Serialize(memoryStream, instance.baseEntity);
					uint num2 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num2);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num2);
				}
				if (instance.basePlayer != null)
				{
					stream.WriteByte(26);
					memoryStream.SetLength(0L);
					BasePlayer.Serialize(memoryStream, instance.basePlayer);
					uint num3 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num3);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num3);
				}
				if (instance.worldItem != null)
				{
					stream.WriteByte(34);
					memoryStream.SetLength(0L);
					WorldItem.Serialize(memoryStream, instance.worldItem);
					uint num4 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num4);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num4);
				}
				if (instance.resource != null)
				{
					stream.WriteByte(42);
					memoryStream.SetLength(0L);
					BaseResource.Serialize(memoryStream, instance.resource);
					uint num5 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num5);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num5);
				}
				if (instance.buildingBlock != null)
				{
					stream.WriteByte(50);
					memoryStream.SetLength(0L);
					BuildingBlock.Serialize(memoryStream, instance.buildingBlock);
					uint num6 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num6);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num6);
				}
				if (instance.environment != null)
				{
					stream.WriteByte(58);
					memoryStream.SetLength(0L);
					Environment.Serialize(memoryStream, instance.environment);
					uint num7 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num7);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num7);
				}
				if (instance.corpse != null)
				{
					stream.WriteByte(66);
					memoryStream.SetLength(0L);
					Corpse.Serialize(memoryStream, instance.corpse);
					uint num8 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num8);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num8);
				}
				if (instance.parent != null)
				{
					stream.WriteByte(82);
					memoryStream.SetLength(0L);
					ParentInfo.Serialize(memoryStream, instance.parent);
					uint num9 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num9);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num9);
				}
				if (instance.keyLock != null)
				{
					stream.WriteByte(90);
					memoryStream.SetLength(0L);
					KeyLock.Serialize(memoryStream, instance.keyLock);
					uint num10 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num10);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num10);
				}
				if (instance.codeLock != null)
				{
					stream.WriteByte(98);
					memoryStream.SetLength(0L);
					CodeLock.Serialize(memoryStream, instance.codeLock);
					uint num11 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num11);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num11);
				}
				if (instance.entitySlots != null)
				{
					stream.WriteByte(106);
					memoryStream.SetLength(0L);
					EntitySlots.Serialize(memoryStream, instance.entitySlots);
					uint num12 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num12);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num12);
				}
				if (instance.buildingPrivilege != null)
				{
					stream.WriteByte(114);
					memoryStream.SetLength(0L);
					BuildingPrivilege.Serialize(memoryStream, instance.buildingPrivilege);
					uint num13 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num13);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num13);
				}
				if (instance.storageBox != null)
				{
					stream.WriteByte(122);
					memoryStream.SetLength(0L);
					StorageBox.Serialize(memoryStream, instance.storageBox);
					uint num14 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num14);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num14);
				}
				if (instance.heldEntity != null)
				{
					stream.Write(new byte[2]
					{
						130,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					HeldEntity.Serialize(memoryStream, instance.heldEntity);
					uint num15 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num15);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num15);
				}
				if (instance.baseProjectile != null)
				{
					stream.Write(new byte[2]
					{
						138,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					BaseProjectile.Serialize(memoryStream, instance.baseProjectile);
					uint num16 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num16);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num16);
				}
				if (instance.baseNPC != null)
				{
					stream.Write(new byte[2]
					{
						146,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					BaseNPC.Serialize(memoryStream, instance.baseNPC);
					uint num17 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num17);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num17);
				}
				if (instance.loot != null)
				{
					stream.Write(new byte[2]
					{
						154,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					Loot.Serialize(memoryStream, instance.loot);
					uint num18 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num18);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num18);
				}
				if (instance.genericSpawner != null)
				{
					stream.Write(new byte[2]
					{
						162,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					GenericSpawner.Serialize(memoryStream, instance.genericSpawner);
					uint num19 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num19);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num19);
				}
				if (instance.sleepingBag != null)
				{
					stream.Write(new byte[2]
					{
						170,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					SleepingBag.Serialize(memoryStream, instance.sleepingBag);
					uint num20 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num20);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num20);
				}
				if (instance.lootableCorpse != null)
				{
					stream.Write(new byte[2]
					{
						178,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					LootableCorpse.Serialize(memoryStream, instance.lootableCorpse);
					uint num21 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num21);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num21);
				}
				if (instance.sign != null)
				{
					stream.Write(new byte[2]
					{
						186,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					Sign.Serialize(memoryStream, instance.sign);
					uint num22 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num22);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num22);
				}
				if (instance.baseCombat != null)
				{
					stream.Write(new byte[2]
					{
						194,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					BaseCombat.Serialize(memoryStream, instance.baseCombat);
					uint num23 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num23);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num23);
				}
				if (instance.mapEntity != null)
				{
					stream.Write(new byte[2]
					{
						202,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					MapEntity.Serialize(memoryStream, instance.mapEntity);
					uint num24 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num24);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num24);
				}
				if (instance.researchTable != null)
				{
					stream.Write(new byte[2]
					{
						210,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					ResearchTable.Serialize(memoryStream, instance.researchTable);
					uint num25 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num25);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num25);
				}
				if (instance.dudExplosive != null)
				{
					stream.Write(new byte[2]
					{
						218,
						1
					}, 0, 2);
					memoryStream.SetLength(0L);
					DudExplosive.Serialize(memoryStream, instance.dudExplosive);
					uint num26 = (uint)memoryStream.Length;
					ProtocolParser.WriteUInt32(stream, num26);
					stream.Write(memoryStream.GetBuffer(), 0, (int)num26);
				}
				stream.Write(new byte[2]
				{
					160,
					6
				}, 0, 2);
				ProtocolParser.WriteBool(stream, instance.createdThisFrame);
			}
		}

		public byte[] ToProtoBytes()
		{
			return SerializeToBytes(this);
		}

		public void ToProto(Stream stream)
		{
			Serialize(stream, this);
		}

		public static byte[] SerializeToBytes(Entity instance)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Serialize(memoryStream, instance);
				return memoryStream.ToArray();
				IL_0019:
				byte[] result;
				return result;
			}
		}

		public static void SerializeLengthDelimited(Stream stream, Entity instance)
		{
			byte[] array = SerializeToBytes(instance);
			ProtocolParser.WriteUInt32(stream, (uint)array.Length);
			stream.Write(array, 0, array.Length);
		}
	}
}
