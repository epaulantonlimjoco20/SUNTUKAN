using System;
using UnityEngine;

namespace Suntukan
{
    [CreateAssetMenu(menuName = "SUNTUKAN/Stage")]
    public sealed class StageData : ScriptableObject
    {
        public string stageName;
        [TextArea] public string atmosphere;
        public Sprite artwork;
        public Sprite preview;
        public AudioClip music;
        public StageFeature feature;
        public float leftBoundary = -7.1f;
        public float rightBoundary = 7.1f;
        public float floorHeight = -3.2f;
        [Range(.2f,.95f)] public float sourceGroundY = .85f;
        public float breakThreshold = 5.5f;
        public bool breakLeftWall;
        public bool breakRightWall = true;
        public Sprite transitionArtwork;
        public float transitionFloor = -3.15f;
        public bool hazardLeft = true, hazardRight = true;
        public bool Playable => artwork != null && leftBoundary < rightBoundary;
        public bool SupportsEnvironmentalKO => feature == StageFeature.RingOut;
    }
}
