using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public static class CourierRushDatabase
    {
        public const int TemplateCount = 12;

        public static LevelDefinition BuildRun(int seed)
        {
            var random = new System.Random(seed);
            var order = new List<int>();
            for (int i = 0; i < TemplateCount; i++)
            {
                order.Add(i + 1);
            }

            for (int i = 0; i < order.Count; i++)
            {
                int swap = random.Next(i, order.Count);
                int temp = order[i];
                order[i] = order[swap];
                order[swap] = temp;
            }

            var level = new LevelDefinition
            {
                levelNumber = 0,
                levelId = "courier-rush",
                levelName = "Courier Rush",
                districtName = "Rush Route",
                difficulty = 8,
                deliveryTime = 145f,
                parTime = 110f,
                sRankTime = 95f,
                aRankTime = 115f,
                bRankTime = 140f,
                introMessage = "Courier Rush: twelve fair room templates, shuffled into one unstable delivery route.",
                storyMessage = "NOVA: Training route complete. Courier adaptation profile updated.",
                playerStart = new Vector3(0f, 2f, -2f)
            };

            Vector3 cursor = Vector3.zero;
            level.platforms.Add(new PlatformDefinition(cursor, new Vector3(9f, 0.65f, 8f), PlatformStyle.Platform));
            level.corePickup.position = cursor + new Vector3(0f, 1.25f, 2f);
            for (int i = 0; i < order.Count; i++)
            {
                AppendRoom(order[i], i, ref cursor, level);
            }

            level.platforms.Add(new PlatformDefinition(cursor + new Vector3(0f, 0f, 16f), new Vector3(10f, 0.65f, 9f), PlatformStyle.Gate));
            level.deliveryGate.position = cursor + new Vector3(0f, 2.1f, 18.5f);
            return level;
        }

        private static void AppendRoom(int template, int index, ref Vector3 cursor, LevelDefinition level)
        {
            float z = cursor.z + 18f;
            switch (template)
            {
                case 1: SimpleGapChain(level, z, index); break;
                case 2: BoostSprint(level, z, index); break;
                case 3: MovingTiming(level, z, index); break;
                case 4: LaserHallway(level, z, index); break;
                case 5: WindJump(level, z, index); break;
                case 6: FallingRoute(level, z, index); break;
                case 7: LaunchStair(level, z, index); break;
                case 8: GravityCurve(level, z, index); break;
                case 9: SpinnerRoom(level, z, index); break;
                case 10: ChipRisk(level, z, index); break;
                case 11: VerticalClimb(level, z, index); break;
                default: MixedHard(level, z, index); break;
            }

            level.checkpoints.Add(new CheckpointDefinition("rush_room_" + (index + 1), new Vector3(0f, RoomY(index) + 1.1f, z + 13f)));
            cursor = new Vector3(0f, RoomY(index), z + 18f);
        }

        private static float RoomY(int index)
        {
            return Mathf.Sin(index * 0.7f) * 1.5f;
        }

        private static void SimpleGapChain(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, -3f, RoomY(i), z, 5f, 6f);
            AddPlatform(level, 3f, RoomY(i) + 0.3f, z + 9f, 5f, 6f);
            AddChips(level, i, new Vector3(0f, RoomY(i) + 1.4f, z + 4.5f));
        }

        private static void BoostSprint(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 6f, 7f);
            AddPlatform(level, 0f, RoomY(i), z + 15f, 7f, 7f);
            level.boostPads.Add(new BoostPadDefinition { position = new Vector3(0f, RoomY(i) + 0.5f, z - 1f), direction = Vector3.forward, strength = 21f });
        }

        private static void MovingTiming(LevelDefinition level, float z, int i)
        {
            level.movingPlatforms.Add(new MovingPlatformDefinition { position = new Vector3(-5f, RoomY(i), z), endOffset = new Vector3(10f, 0f, 0f), size = new Vector3(5f, 0.65f, 5f), duration = 2.2f });
            level.movingPlatforms.Add(new MovingPlatformDefinition { position = new Vector3(5f, RoomY(i), z + 12f), endOffset = new Vector3(-10f, 0f, 0f), size = new Vector3(5f, 0.65f, 5f), duration = 2.4f });
        }

        private static void LaserHallway(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 8f, 18f);
            for (int j = 0; j < 3; j++)
            {
                level.hazards.Add(new HazardDefinition { kind = HazardKind.Laser, position = new Vector3(0f, RoomY(i) + 1.4f, z + j * 5f), size = new Vector3(8.5f, 0.22f, 0.22f), interval = 1.1f, phase = j * 0.31f });
            }
        }

        private static void WindJump(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, -4f, RoomY(i), z, 5f, 6f);
            AddPlatform(level, 5f, RoomY(i) + 0.8f, z + 13f, 6f, 6f);
            level.windZones.Add(new WindZoneDefinition { position = new Vector3(0f, RoomY(i) + 2.5f, z + 6f), size = new Vector3(11f, 5f, 12f), direction = new Vector3(0.8f, 0.08f, 1f).normalized, force = 18f });
        }

        private static void FallingRoute(LevelDefinition level, float z, int i)
        {
            level.fallingPlatforms.Add(new PlatformDefinition(new Vector3(-3f, RoomY(i), z), new Vector3(5f, 0.65f, 5f), PlatformStyle.Danger));
            level.fallingPlatforms.Add(new PlatformDefinition(new Vector3(3f, RoomY(i) + 0.4f, z + 9f), new Vector3(5f, 0.65f, 5f), PlatformStyle.Danger));
            AddPlatform(level, 0f, RoomY(i), z + 17f, 6f, 6f);
        }

        private static void LaunchStair(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 6f, 6f);
            AddPlatform(level, 0f, RoomY(i) + 4f, z + 14f, 7f, 7f);
            level.launchPads.Add(new LaunchPadDefinition { position = new Vector3(0f, RoomY(i) + 0.5f, z), direction = new Vector3(0f, 0.9f, 0.45f), strength = 20f });
        }

        private static void GravityCurve(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, -5f, RoomY(i) + 2f, z, 5f, 6f);
            AddPlatform(level, 5f, RoomY(i), z + 14f, 6f, 6f);
            level.gravityPads.Add(new GravityPadDefinition { position = new Vector3(-5f, RoomY(i) + 2.55f, z), gravityScale = 0.35f, duration = 2.8f });
            level.rechargeRings.Add(new RechargeRingDefinition { position = new Vector3(0f, RoomY(i) + 4f, z + 7f) });
        }

        private static void SpinnerRoom(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z + 6f, 9f, 14f);
            level.hazards.Add(new HazardDefinition { kind = HazardKind.Spinner, position = new Vector3(0f, RoomY(i) + 1f, z + 6f), size = new Vector3(8f, 0.22f, 0.22f), speed = 95f });
        }

        private static void ChipRisk(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 6f, 6f);
            AddPlatform(level, -7f, RoomY(i) + 0.8f, z + 8f, 4f, 4f);
            AddPlatform(level, 0f, RoomY(i), z + 16f, 7f, 7f);
            AddChips(level, i, new Vector3(-7f, RoomY(i) + 2.1f, z + 8f));
            level.hazards.Add(new HazardDefinition { kind = HazardKind.StormArc, position = new Vector3(-7f, RoomY(i) + 1.5f, z + 8f), size = new Vector3(4f, 0.22f, 0.22f), interval = 1.1f });
        }

        private static void VerticalClimb(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 5f, 5f);
            AddPlatform(level, 3f, RoomY(i) + 2f, z + 7f, 5f, 5f);
            AddPlatform(level, -2f, RoomY(i) + 4f, z + 14f, 6f, 5f);
            level.launchPads.Add(new LaunchPadDefinition { position = new Vector3(0f, RoomY(i) + 0.5f, z), direction = new Vector3(0.15f, 0.85f, 0.5f), strength = 18f });
        }

        private static void MixedHard(LevelDefinition level, float z, int i)
        {
            AddPlatform(level, 0f, RoomY(i), z, 6f, 6f);
            level.movingPlatforms.Add(new MovingPlatformDefinition { position = new Vector3(5f, RoomY(i) + 1f, z + 9f), endOffset = new Vector3(-10f, 0f, 0f), size = new Vector3(5f, 0.65f, 5f), duration = 2.1f });
            AddPlatform(level, 0f, RoomY(i) + 1.4f, z + 18f, 7f, 7f);
            level.boostPads.Add(new BoostPadDefinition { position = new Vector3(0f, RoomY(i) + 0.5f, z), direction = Vector3.forward, strength = 20f });
            level.hazards.Add(new HazardDefinition { kind = HazardKind.Laser, position = new Vector3(0f, RoomY(i) + 2.5f, z + 18f), size = new Vector3(7f, 0.22f, 0.22f), interval = 1.05f });
        }

        private static void AddPlatform(LevelDefinition level, float x, float y, float z, float width, float depth)
        {
            level.platforms.Add(new PlatformDefinition(new Vector3(x, y, z), new Vector3(width, 0.65f, depth), PlatformStyle.Route));
        }

        private static void AddChips(LevelDefinition level, int room, Vector3 position)
        {
            level.dataChips.Add(new CollectibleDefinition("rush-chip-" + room + "a", position + Vector3.left * 0.8f));
            level.dataChips.Add(new CollectibleDefinition("rush-chip-" + room + "b", position + Vector3.right * 0.8f));
        }
    }
}
