#if UNITY_EDITOR
using UnityEngine;
namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        public FighterData[] EditorRoster => roster;
        public void EditorSelectHero(int player, int hero) => PickChampion(player, hero);
        public int EditorSelectionCount(int player) => pickCount[player];
        public void EditorTickSelection() => UpdateCharacters();
        public void EditorStartSelectedMatch() => StartFight();
        public void EditorResultAction(int index) => ActivateResult(index);
        bool reviewFrozen;
        public void ReviewMenu(ScreenId target)
        {
            DestroyMatch();reviewFrozen=false;characterClock=15;screen=target;previousMenu="Main";menuIndex=0;controlRow=0;settings=new MatchSettings();
            if(target==ScreenId.Characters){characterCursor[0]=0;characterCursor[1]=1;pickCount[0]=pickCount[1]=0;characterLocked[0]=characterLocked[1]=false;}
        }
        public void ReviewSetup(ScreenId target,bool tag)
        {
            ReviewMenu(target);settings=new MatchSettings{tagTeam=tag};mode=MatchMode.Local;
            if(target==ScreenId.Mode)menuIndex=tag?1:0;
            teamSelection[0,0]=0;teamSelection[0,1]=6;teamSelection[1,0]=1;teamSelection[1,1]=2;
            characterCursor[0]=0;characterCursor[1]=1;
            pickCount[0]=pickCount[1]=target==ScreenId.Characters?0:TeamSize;
            joinIndex[0]=joinIndex[1]=0;joinLocked[0]=joinLocked[1]=false;joinRow=0;settingsRow=0;stageCursor=0;selectedStage=resolvedStage=1;
            if(target==ScreenId.VS)transitionClock=20;
            if(target==ScreenId.RandomReveal)
            {
                transitionClock=20;randomTick=0;randomCandidates=new int[arenas.Length];for(int i=0;i<arenas.Length;i++)randomCandidates[i]=i;
            }
            if(target==ScreenId.Results)
            {
                ReviewVictory(0);
            }
        }
        public void ReviewCharacterPair(int first,int second)
        {
            ReviewSetup(ScreenId.Characters,false);
            characterCursor[0]=Mathf.Clamp(first,0,roster.Length-1);
            characterCursor[1]=Mathf.Clamp(second,0,roster.Length-1);
        }
        public void ReviewPause(){screen=ScreenId.Pause;menuIndex=0;}
        public void ReviewOpponent(bool local,bool tag)
        {
            ReviewSetup(ScreenId.Opponent,tag);menuIndex=local?1:0;
        }
        public void ReviewCrouch(int fighter,bool both=false)
        {
            ReviewMatch(fighter,(fighter+1)%8,1,false);
            for(int step=0;step<14;step++)for(int side=0;side<(both?2:1);side++)match.fighters[side].Tick(new FighterCommand{crouch=true},match.fighters[1-side],1f/60,true);
        }
        public void ReviewAction(int fighter)
        {
            ReviewMatch(fighter,(fighter+1)%8,1,false);
            match.fighters[0].EnterAt(new Vector2(-.9f,match.stage.floor));match.fighters[1].EnterAt(new Vector2(.9f,match.stage.floor));
            match.fighters[0].Tick(new FighterCommand{heavy=true},match.fighters[1],1f/60,true);
        }
        public void ReviewStep(int count){for(int step=0;step<Mathf.Clamp(count,1,120);step++)match.Tick(1f/60);}
        public void ReviewFinalRound(bool tag=false)
        {
            ReviewMatch(0,1,1,tag);match.EndRound(0,"TEST");for(int frame=0;frame<270;frame++)match.Tick(1f/60);
            match.EndRound(1,"TEST");while(match.phase==RoundPhase.Ending)match.Tick(1f/60);
            reviewFrozen=true;screen=ScreenId.Fight;
        }
        public void ReviewHit(){match.fighters[0].GrantMeter(75);match.fighters[1].ReceiveHit(match.fighters[0],match.fighters[0].data.GetAttack(AttackKind.Heavy));}
        public void ReviewRoster(int index,bool moves,bool sprites=false)
        {
            DestroyMatch();reviewFrozen=false;rosterIndex=Mathf.Clamp(index,0,7);rosterMoves=moves;rosterSprites=sprites;screen=ScreenId.Roster;
        }
        public void ReviewVictory(int index,bool tag=false,bool intro=false)
        {
            ReviewMatch(index,(index+1)%8,1,tag);
            examMatch.EditorSimulateManholeFall(1);
            screen=ScreenId.Results;resultsOpenedAt=Time.unscaledTime-(intro?0:1.6f);
        }
        public void ReviewMatch(int first,int second,int arena,bool tag=false)
        {
            DestroyMatch();reviewFrozen=false;settings=new MatchSettings{tagTeam=false,totalRounds=1,timerSeconds=0};mode=MatchMode.Local;
            teamSelection[0,0]=Mathf.Clamp(first,0,7);teamSelection[1,0]=Mathf.Clamp(second,0,7);
            selectedStage=resolvedStage=Mathf.Clamp(arena,0,arenas.Length-1);StartFight();
        }
        public void ReviewFall(int loser,float progress)
        {
            ReviewMatch(0,3,0);
            examMatch.EditorPreviewManholeFall(loser,progress);
            reviewFrozen=true;
        }
    }
}
#endif
