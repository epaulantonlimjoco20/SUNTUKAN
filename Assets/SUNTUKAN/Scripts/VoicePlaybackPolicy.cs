namespace Suntukan
{
    public static class VoicePlaybackPolicy
    {
        public static bool CanInterrupt(int incoming,int playing,bool interruptible)
            =>incoming>playing && (interruptible||incoming>=100);
    }
}
