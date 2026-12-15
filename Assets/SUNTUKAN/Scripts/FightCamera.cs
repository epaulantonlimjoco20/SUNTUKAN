using UnityEngine;
namespace Suntukan
{
    public sealed class FightCamera : MonoBehaviour
    {
        public const float NormalSize=4.85f, MaximumSize=5.85f;
        MatchDirector match;
        Camera view;
        float trauma,cinematic;
        Vector3 velocity;
        public void Initialize(MatchDirector director)
        {
            match=director;view=GetComponent<Camera>();velocity=Vector3.zero;trauma=cinematic=0;
            view.orthographicSize=NormalSize;
            transform.position=new Vector3(0,match.stage.floor-.95f+NormalSize,-10);
        }
        public void Impact(float strength,bool ultimate=false){trauma=Mathf.Max(trauma,strength);if(ultimate)cinematic=.6f;}
        void LateUpdate()
        {
            if(match==null || match.fighters[0]==null || match.fighters[1]==null)return;
            var a=match.fighters[0];var b=match.fighters[1];const float aspect=16f/9;
            float distance=Mathf.Abs(a.transform.position.x-b.transform.position.x);
            Bounds bounds=match.stage.ArtworkBounds;
            float ceiling=Mathf.Min(MaximumSize,bounds.extents.y-.02f,bounds.extents.x/aspect-.02f);
            float size=Mathf.Clamp((distance+5.5f)/(aspect*2),NormalSize,ceiling);
            cinematic=Mathf.Max(0,cinematic-Time.unscaledDeltaTime);
            size-=cinematic*.12f;
            view.orthographicSize=Mathf.MoveTowards(view.orthographicSize,size,Time.unscaledDeltaTime*(size>view.orthographicSize?3.2f:.45f));
            float halfWidth=view.orthographicSize*aspect;
            float left=bounds.min.x+halfWidth,right=bounds.max.x-halfWidth;
            float center=(a.transform.position.x+b.transform.position.x)*.5f;
            center=left<=right?Mathf.Clamp(center,left,right):bounds.center.x;
            float bottom=match.stage.floor-.95f;
            float y=Mathf.Clamp(bottom+view.orthographicSize,bounds.min.y+view.orthographicSize,bounds.max.y-view.orthographicSize);
            var target=new Vector3(center,y,-10);
            Vector3 smooth=Vector3.SmoothDamp(transform.position,target,ref velocity,.18f,20,Time.unscaledDeltaTime);
            trauma=Mathf.MoveTowards(trauma,0,Time.unscaledDeltaTime*2.5f);
            float shake=trauma*trauma*.06f;
            smooth+=new Vector3(Mathf.Sin(Time.unscaledTime*93),Mathf.Cos(Time.unscaledTime*117),0)*shake;
            smooth.x=Mathf.Clamp(smooth.x,left,right);
            smooth.y=Mathf.Clamp(smooth.y,bounds.min.y+view.orthographicSize,bounds.max.y-view.orthographicSize);
            float unit=view.orthographicSize*2/1080;
            transform.position=new Vector3(Mathf.Round(smooth.x/unit)*unit,Mathf.Round(smooth.y/unit)*unit,-10);
        }
    }
}
