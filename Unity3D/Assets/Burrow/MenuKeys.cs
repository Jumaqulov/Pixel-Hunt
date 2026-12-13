using UnityEngine;

namespace MosaicBurrow
{
    // Keep keyboard traversal in the same order as the visible, enabled controls.
    // Use the last completed repaint for wrapping, even if a click ends a pass early.
    internal static class MenuKeys
    {
        private static int screen=-1, current, count, index;
        private static bool keyboard, activate;
        private static KeyCode heldKey;
        private static int pending=-1;
        private static float downAt,fireAt;
        private static bool painted,reduced;
        internal static bool NeedsLayout => pending>=0;
        internal static bool Depressed => pending==index || (heldKey!=KeyCode.None && index==current);

        internal static void Begin(int view,bool reducedMotion)
        {
            reduced=reducedMotion;
            EnamelKey.Begin(screen!=view,reduced);
            if(screen!=view)
            {
                screen=view;
                current=count=0;
                pending=-1;
                heldKey=KeyCode.None;
                GUIUtility.keyboardControl=0;
            }
            index=0;
            activate=false;
            Event e=Event.current;
            if(e.type==EventType.MouseDown){keyboard=false;downAt=Time.unscaledTime;heldKey=KeyCode.None;}
            if(e.type==EventType.Ignore)heldKey=KeyCode.None;
            if(e.type==EventType.KeyUp && heldKey!=KeyCode.None && e.keyCode==heldKey)
            {
                heldKey=KeyCode.None;
                activate=true;
                e.Use();
                return;
            }
            if(view==0 || e.type!=EventType.KeyDown)return;
            if(heldKey!=KeyCode.None || pending>=0){e.Use();return;}
            int step=0;
            switch(e.keyCode)
            {
                case KeyCode.Tab: step=e.shift?-1:1; break;
                case KeyCode.UpArrow: case KeyCode.LeftArrow: step=-1; break;
                case KeyCode.DownArrow: case KeyCode.RightArrow: step=1; break;
                case KeyCode.Space: case KeyCode.Return: case KeyCode.KeypadEnter:
                    heldKey=e.keyCode;downAt=Time.unscaledTime;break;
                default:return;
            }
            keyboard=true;
            if(count>0)current=(current+step+count)%count;
            e.Use();
        }

        internal static void End()
        {
            if(Event.current.type!=EventType.Repaint)return;
            count=index;
            if(current>=count)current=0;
        }

        internal static bool Button(Rect r)
        {
            int id=index++;
            bool selected=id==current;
            if(selected && keyboard && Event.current.type==EventType.Repaint)
            {
                Ring(r,4,new Color(.11f,.05f,.17f));
                Ring(r,2,Color.yellow);
            }
            bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none) || (selected && activate);
            // Even a very short tap should show the lowered cap before changing
            // screens. Long holds and reduced motion activate on release.
            if(clicked && pending<0)
            {
                if(reduced || Time.unscaledTime-downAt>=.065f)return true;
                pending=id;fireAt=downAt+.065f;painted=false;
            }
            if(pending!=id)return false;
            if(Event.current.type==EventType.Repaint)painted=true;
            if(!painted || Event.current.type!=EventType.Layout || Time.unscaledTime<fireAt)return false;
            pending=-1;
            return true;
        }

        private static void Ring(Rect r,float margin,Color color)
        {
            r.xMin-=margin;r.xMax+=margin;r.yMin-=margin;r.yMax+=margin;
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,2.2f,Mathf.Min(r.width,r.height)*.5f);
        }
    }
}
