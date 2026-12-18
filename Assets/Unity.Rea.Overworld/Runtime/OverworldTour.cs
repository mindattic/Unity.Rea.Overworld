using System;
using System.Collections;
using MindAttic.Overworld.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MindAttic.Overworld.Runtime
{
    /// <summary>
    /// The self-playing showcase, started with <c>--tour</c> (run.ps1's Tour): the devices are switched off and the
    /// tour drives <see cref="HeroInput"/>'s scripted move input and submits the commands the keys would, the way the
    /// <c>-overworld-*</c> scripted runs do. It walks and runs the party around, cycles the weather, swaps the leader,
    /// takes the battle stance and turns and chooses from the ring, opens the inventory, the quick bar, the quest screen,
    /// the hero screen and a book, then plays again, with the FPS counter hidden. A real Escape or click quits. Nothing it does is saved: the game
    /// keeps no save file and the tour never touches the options.
    /// </summary>
    public sealed class OverworldTour : MonoBehaviour
    {
        public const string Flag = "--tour";

        const float RealInputGrace = 2f;

        OverworldBootstrap game;
        float startedAt;

        public static bool Requested(string[] args) => Array.IndexOf(args, Flag) >= 0;

        public static OverworldTour Create(OverworldBootstrap bootstrap)
        {
            var tour = bootstrap.gameObject.AddComponent<OverworldTour>();
            tour.game = bootstrap;
            Debug.Log("Unity.Overworld: tour started (" + Flag + "); Escape or a click quits.");
            return tour;
        }

        void Start()
        {
            startedAt = Time.realtimeSinceStartup;
            if (game.Interface != null && game.Interface.For(PlayerId.One).FpsShown) Submit(new ToggleFps(PlayerId.One));
            StartCoroutine(Loop());
        }

        void Update()
        {
            if (Time.realtimeSinceStartup - startedAt < RealInputGrace || !Application.isFocused) return;
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)))
            {
                Debug.Log("Unity.Overworld: Escape or a click during the tour; quitting.");
                Application.Quit(0);
            }
        }

        IEnumerator Loop()
        {
            yield return Wait(2f);
            while (true)
            {
                yield return Walk();
                yield return WeatherShow();
                yield return Leaders();
                yield return Battle();
                yield return Screens();
                yield return Book();
            }
        }

        IEnumerator Walk()
        {
            yield return Hold(MoveInput.Arrows(right: true), 2.5f);
            yield return Hold(MoveInput.Arrows(up: true, run: true), 2f);
            yield return Hold(MoveInput.Arrows(left: true, up: true), 2f);
            yield return Hold(MoveInput.Arrows(left: true, run: true), 2f);
            yield return Hold(MoveInput.Arrows(down: true), 2.5f);
            yield return Hold(MoveInput.Arrows(right: true, down: true, run: true), 1.5f);
            Stop();
            yield return Wait(1f);
        }

        IEnumerator WeatherShow()
        {
            for (var i = 0; i < 5; i++)
            {
                Submit(new CycleWeather(PlayerId.One));
                yield return Hold(MoveInput.Arrows(right: i % 2 == 0, left: i % 2 == 1), 1.5f);
                Stop();
                yield return Wait(2.5f);
            }
        }

        IEnumerator Leaders()
        {
            for (var i = 0; i < game.Party.Heroes.Count; i++)
            {
                Submit(new CycleLeader(PlayerId.One, 1));
                yield return Wait(0.6f);
                yield return Hold(MoveInput.Arrows(up: i % 2 == 0, down: i % 2 == 1), 1.5f);
                Stop();
                yield return Wait(0.8f);
            }
        }

        IEnumerator Battle()
        {
            Submit(new ToggleBattle(PlayerId.One));
            yield return Wait(2.5f);
            var ring = game.Party.RingOf(PlayerId.One);
            foreach (var step in new[] { 1, 1, -1, -1 })
            {
                Submit(new TurnRing(PlayerId.One, step));
                yield return Until(() => ring.Mode == RingMode.Select, 3f);
                yield return Wait(0.7f);
            }
            Submit(new ChooseFromRing(PlayerId.One));
            yield return Wait(0.5f);
            yield return Hold(MoveInput.Toward(0.4f, 0f), 2f);
            Stop();
            yield return Wait(3f);
            Submit(new ToggleBattle(PlayerId.One));
            yield return Wait(2f);
        }

        IEnumerator Screens()
        {
            Submit(new ToggleInventory(PlayerId.One));
            yield return Wait(3.5f);
            Submit(new ToggleInventory(PlayerId.One));
            yield return Wait(1f);
            Submit(new ToggleQuickBar(PlayerId.One));
            yield return Wait(2.5f);
            Submit(new ToggleQuickBar(PlayerId.One));
            yield return Wait(1f);
            Submit(new ToggleQuestScreen(PlayerId.One));
            yield return Wait(3.5f);
            Submit(new ToggleQuestScreen(PlayerId.One));
            yield return Wait(1f);
            Submit(new ToggleHeroScreen(PlayerId.One));
            yield return Wait(3.5f);
            Submit(new ToggleHeroScreen(PlayerId.One));
            yield return Wait(1f);
        }

        IEnumerator Book()
        {
            if (game.Books == null || game.Books.Library.Books.Count == 0) yield break;
            Submit(new OpenBook(PlayerId.One, 0, 0));
            yield return Wait(3f);
            for (var i = 0; i < 2; i++)
            {
                Submit(new TurnPage(PlayerId.One, 1));
                yield return Wait(2.5f);
            }
            Submit(new ToggleBook(PlayerId.One));
            yield return Wait(1.5f);
        }

        void Submit(ICommand command) => game.Input.Game.Submit(command);

        IEnumerator Hold(MoveInput input, float seconds)
        {
            game.Input.Scripted = input;
            yield return Wait(seconds);
        }

        void Stop() => game.Input.Scripted = MoveInput.Arrows();

        static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
        }

        static IEnumerator Until(Func<bool> done, float timeout)
        {
            var until = Time.realtimeSinceStartup + timeout;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
        }
    }
}
