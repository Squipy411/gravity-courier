using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityCourier
{
    public enum PlatformStyle
    {
        Platform,
        Route,
        Optional,
        Danger,
        Core,
        Gate
    }

    public enum HazardKind
    {
        Laser,
        Crusher,
        StormArc,
        Spinner
    }

    [Serializable]
    public class PlatformDefinition
    {
        public Vector3 position;
        public Vector3 size = new Vector3(7f, 0.7f, 7f);
        public PlatformStyle style;

        public PlatformDefinition(Vector3 position, Vector3 size, PlatformStyle style = PlatformStyle.Platform)
        {
            this.position = position;
            this.size = size;
            this.style = style;
        }
    }

    [Serializable]
    public class MovingPlatformDefinition
    {
        public Vector3 position;
        public Vector3 size = new Vector3(5.5f, 0.65f, 5.5f);
        public Vector3 endOffset;
        public float duration = 2.5f;
    }

    [Serializable]
    public class HazardDefinition
    {
        public HazardKind kind;
        public Vector3 position;
        public Vector3 size = Vector3.one;
        public Vector3 endOffset;
        public float interval = 1.4f;
        public float phase;
        public float speed = 1f;
    }

    [Serializable]
    public class CollectibleDefinition
    {
        public string id;
        public Vector3 position;

        public CollectibleDefinition(string id, Vector3 position)
        {
            this.id = id;
            this.position = position;
        }
    }

    [Serializable]
    public class CheckpointDefinition
    {
        public string id;
        public Vector3 position;

        public CheckpointDefinition(string id, Vector3 position)
        {
            this.id = id;
            this.position = position;
        }
    }

    [Serializable]
    public class BoostPadDefinition
    {
        public Vector3 position;
        public Vector3 direction = Vector3.forward;
        public float strength = 16f;
    }

    [Serializable]
    public class LaunchPadDefinition
    {
        public Vector3 position;
        public Vector3 direction = new Vector3(0f, 1f, 0.2f);
        public float strength = 17f;
    }

    [Serializable]
    public class WindZoneDefinition
    {
        public Vector3 position;
        public Vector3 size = new Vector3(7f, 5f, 7f);
        public Vector3 direction = Vector3.forward;
        public float force = 16f;
    }

    [Serializable]
    public class GravityPadDefinition
    {
        public Vector3 position;
        public float gravityScale = 0.45f;
        public float duration = 2.2f;
    }

    [Serializable]
    public class RechargeRingDefinition
    {
        public Vector3 position;
    }

    [Serializable]
    public class MemoryLogDefinition
    {
        public string id;
        public string text;
        public Vector3 position;
    }

    [Serializable]
    public class DeliveryGateDefinition
    {
        public Vector3 position;
        public Vector3 size = new Vector3(4f, 4f, 1f);
    }

    [Serializable]
    public class GravityCoreDefinition
    {
        public Vector3 position;
    }

    [Serializable]
    public class TutorialMessageDefinition
    {
        public Vector3 position;
        public string text;
    }

    [Serializable]
    public class DecorationDefinition
    {
        public Vector3 position;
        public Vector3 size = Vector3.one;
        public string material = "SkyIsland";
    }

    [Serializable]
    public class LevelDefinition
    {
        public int levelNumber;
        public string levelId;
        public string levelName;
        public string districtName;
        public int difficulty;
        public float parTime;
        public float sRankTime;
        public float aRankTime;
        public float bRankTime;
        public float deliveryTime;
        public Vector3 playerStart;
        public GravityCoreDefinition corePickup = new GravityCoreDefinition();
        public DeliveryGateDefinition deliveryGate = new DeliveryGateDefinition();
        public AbilityUnlock unlockOnComplete;
        public string introMessage;
        public string storyMessage;
        public readonly List<PlatformDefinition> platforms = new List<PlatformDefinition>();
        public readonly List<MovingPlatformDefinition> movingPlatforms = new List<MovingPlatformDefinition>();
        public readonly List<PlatformDefinition> fallingPlatforms = new List<PlatformDefinition>();
        public readonly List<HazardDefinition> hazards = new List<HazardDefinition>();
        public readonly List<CollectibleDefinition> dataChips = new List<CollectibleDefinition>();
        public readonly List<MemoryLogDefinition> memoryLogs = new List<MemoryLogDefinition>();
        public readonly List<CheckpointDefinition> checkpoints = new List<CheckpointDefinition>();
        public readonly List<BoostPadDefinition> boostPads = new List<BoostPadDefinition>();
        public readonly List<LaunchPadDefinition> launchPads = new List<LaunchPadDefinition>();
        public readonly List<WindZoneDefinition> windZones = new List<WindZoneDefinition>();
        public readonly List<GravityPadDefinition> gravityPads = new List<GravityPadDefinition>();
        public readonly List<RechargeRingDefinition> rechargeRings = new List<RechargeRingDefinition>();
        public readonly List<TutorialMessageDefinition> tutorialMessages = new List<TutorialMessageDefinition>();
        public readonly List<DecorationDefinition> decorations = new List<DecorationDefinition>();
    }
}
