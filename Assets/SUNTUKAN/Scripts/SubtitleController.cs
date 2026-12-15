namespace Suntukan
{
    // The game's existing IMGUI renderer draws this audio-backed state with its approved font.
    // Missing clips and interrupted sources cannot create phantom subtitles.
    public static class SubtitleController
    {
        public static VoiceAudioManager.Playback Current=>VoiceAudioManager.Instance?.Subtitle();
    }
}
