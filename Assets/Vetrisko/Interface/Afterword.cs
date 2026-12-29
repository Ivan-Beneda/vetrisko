using UnityEngine.UIElements;
using E=UnityEngine.UIElements.VisualElement;
using L=UnityEngine.UIElements.Label;
using B=UnityEngine.UIElements.Button;

namespace Vetrisko.Play
{
    public sealed partial class Fieldbook
    {
        E silk;
        L speechName,speechLine,spools;
        B holdScene;
        int lineNumber;
        bool? pausedScene;

        void Postscript()
        {
            desk.AddToClassList("last-light");
            var top=Node(desk,"line spool");
            var marker=Node(top,"line frame-counter");
            PrintSymbol(marker,"Lens","mini");
            spools=Text(marker,"","small coin","spools");
            Node(top,"expand");
            holdScene=Button(top,"",game.HoldLantern,"small","lantern-pause");
            primary=Button(top,T("Preskočiť","Skip"),game.CloseLantern,"small","lantern-end");
            var caption=Node(desk,"witness");
            silk=Node(Node(caption,"film-edge"),"film-running");
            speechName=Text(caption,"","coin","speaker");
            speechLine=Text(caption,"","prose center","words");
            lineNumber=-1;
            pausedScene=null;
            Caption(false);
        }

        void Caption(bool announce)
        {
            var story=game.Memory;
            if(story==null)return;
            if(lineNumber!=story.Scene)
            {
                lineNumber=story.Scene;
                Set(spools,(story.Scene+1)+" / 3");
                Set(speechName,story.Voice(A));
                Set(speechLine,story.Caption(A));
                if(announce)BrowserHints.Read(speechName.text+"  "+speechLine.text);
            }
            if(pausedScene!=story.Paused)
            {
                pausedScene=story.Paused;
                string label=story.Paused?T("Pokračovať","Continue"):T("Pauza","Pause");
                holdScene.text=game.Touch||Tall?label:label+"   P";
                holdScene.EnableInClassList("selected",story.Paused);
                if(announce)BrowserHints.Read(story.Paused?T("Pozastavené","Paused"):T("Pokračuješ","Resuming"));
            }
            Bar(silk,game.Calm?(story.Scene+1)/3f:story.Time/LanternStory.Duration);
        }
    }
}
