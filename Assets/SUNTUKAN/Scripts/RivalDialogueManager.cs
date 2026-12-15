namespace Suntukan
{
    public static class RivalDialogueManager
    {
        public static void Enqueue(VoiceConversation conversation,FighterVoiceController a,FighterVoiceController b,bool intro)
        {
            if(conversation==null||a==null||b==null)return;
            foreach(var turn in conversation.turns)
            {
                var speaker=turn.characterId==a.CharacterId?a:turn.characterId==b.CharacterId?b:null;
                if(speaker?.Profile!=null)VoiceAudioManager.Instance?.QueueLine(speaker,speaker.Profile.Find(turn.lineId),intro);
            }
        }
        public static void Intro(FighterVoiceController a,FighterVoiceController b,string stage,string mode)
        {
            if(a==null||b==null)return;
            if(a.CharacterId==b.CharacterId)
            {
                VoiceAudioManager.Instance?.Queue(a,"Mirror",true);VoiceAudioManager.Instance?.Queue(b,"Mirror",true);return;
            }
            var exchange=VoiceContent.Conversation("Rival",a.CharacterId,b.CharacterId,stage,mode);
            if(exchange!=null)Enqueue(exchange,a,b,true);
            else{VoiceAudioManager.Instance?.Queue(a,"Intro",true);VoiceAudioManager.Instance?.Queue(b,"Intro",true);}
        }
    }
}
