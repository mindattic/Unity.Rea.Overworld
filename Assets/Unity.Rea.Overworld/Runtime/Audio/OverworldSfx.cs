using System;
using MindAttic.Overworld.Core;
using UnityEngine;

namespace MindAttic.Overworld.Runtime
{
    /// <summary>
    /// The sounds the original never had a file for, synthesised at start-up (no samples): the ring turning and an entry
    /// chosen or refused, the inventory, quick bar, quest and hero screens opening and closing, the inventory cursor, a
    /// swap, a drop, an item used, picked up or given, gold, a quest started, an objective and a quest completed, a book
    /// opened, closed and paged, an enemy hit, a spell cast, the leader or team changing, the weather turning, pause and
    /// sleep. Played on its own source at the content's effect volume, beside <see cref="OverworldAudio"/>'s original
    /// effects, and silenced with them by the session mute (<see cref="SessionAudio"/>).
    /// </summary>
    public sealed class OverworldSfx : MonoBehaviour
    {
        const int Rate = 44100;

        static readonly System.Random Rng = new System.Random(11);

        Game game;
        AudioSource source;
        AudioClip tick, choose, refuse, open, close, swap, drop, use, pickup, coin, questStart, objective, questDone,
            page, hit, spell, select, wind, pause, sleep;
        bool bookShown, questOpen;

        public static OverworldSfx Create(Game game, float volume)
        {
            var go = new GameObject("OverworldSfx");
            var sfx = go.AddComponent<OverworldSfx>();
            sfx.Initialize(game, volume);
            return sfx;
        }

        void Initialize(Game game, float volume)
        {
            this.game = game;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = volume;

            tick = Make(0.05f, t => Sine(1800f, t) * Env(t, 0.001f, 0.05f) * 0.3f);
            choose = Make(0.18f, t => Square(t < 0.07f ? 784f : 1175f, t) * Env(t % 0.09f, 0.002f, 0.09f) * 0.25f);
            refuse = Make(0.22f, t => Square(140f, t) * Env(t, 0.005f, 0.22f) * 0.3f);
            open = Make(0.2f, t => Noise() * Env(t, 0.02f, 0.2f) * 0.25f + Sine(500f + 1500f * t, t) * Env(t, 0.01f, 0.2f) * 0.2f);
            close = Make(0.18f, t => Noise() * Env(t, 0.02f, 0.18f) * 0.25f + Sine(1200f - 1600f * t, t) * Env(t, 0.01f, 0.18f) * 0.2f);
            swap = Make(0.16f, t => Noise() * Env(t % 0.08f, 0.002f, 0.07f) * 0.35f);
            drop = Make(0.25f, t => Sine(120f - 200f * t, t) * Env(t, 0.003f, 0.25f) * 0.6f + Noise() * Env(t, 0.001f, 0.05f) * 0.3f);
            use = Make(0.35f, t => Sine(300f + 60f * Mathf.Sin(t * 50f), t) * Env(t, 0.01f, 0.35f) * 0.45f);
            pickup = Make(0.25f, t => Sine(t < 0.08f ? 988f : 1319f, t) * Env(t % 0.125f, 0.002f, 0.12f) * 0.4f);
            coin = Make(0.3f, t => (Sine(1976f, t) + Sine(2637f, t) * 0.6f) * Env(t, 0.001f, 0.3f) * 0.25f);
            questStart = Make(0.7f, t => (Sine(262f, t) + Sine(392f, t) * 0.6f) * Env(t, 0.05f, 0.7f) * 0.35f);
            objective = Make(0.45f, t => Sine(t < 0.15f ? 659f : t < 0.3f ? 784f : 1047f, t) * Env(t % 0.15f, 0.003f, 0.15f) * 0.4f);
            questDone = Make(1.1f, t => (Square(t < 0.15f ? 523f : t < 0.3f ? 659f : t < 0.45f ? 784f : 1047f, t) * 0.15f +
                                        Sine(t < 0.45f ? 262f : 523f, t) * 0.25f) * Env(t, 0.005f, 1.1f));
            page = Make(0.22f, t => Noise() * Mathf.Sin(Mathf.PI * t / 0.22f) * 0.3f * (0.6f + 0.4f * Mathf.Sin(t * 120f)));
            hit = Make(0.2f, t => Noise() * Env(t, 0.001f, 0.08f) * 0.5f + Sine(80f, t) * Env(t, 0.002f, 0.2f) * 0.6f);
            spell = Make(0.8f, t => Noise() * Mathf.Sin(Mathf.PI * t / 0.8f) * 0.3f + Sine(200f + 600f * t, t) * Env(t, 0.05f, 0.8f) * 0.2f);
            select = Make(0.12f, t => Sine(t < 0.06f ? 660f : 990f, t) * Env(t % 0.06f, 0.002f, 0.06f) * 0.35f);
            wind = Make(1.4f, t => Noise() * Mathf.Sin(Mathf.PI * t / 1.4f) * 0.25f * (0.6f + 0.4f * Mathf.Sin(t * 5f)));
            pause = Make(0.15f, t => Sine(t < 0.07f ? 880f : 440f, t) * Env(t % 0.075f, 0.002f, 0.075f) * 0.35f);
            sleep = Make(1.2f, t => Sine(t < 0.4f ? 392f : t < 0.8f ? 330f : 262f, t) * Env(t % 0.4f, 0.03f, 0.4f) * 0.35f);

            game.EventRaised += OnEvent;
        }

        void OnDestroy()
        {
            if (game != null) game.EventRaised -= OnEvent;
        }

        void OnEvent(IGameEvent e)
        {
            switch (e)
            {
                case RingTurned _: Play(tick); break;
                case RingEntryChosen chosen: Play(chosen.Taken ? choose : refuse); break;
                case InventoryToggled toggled: Play(toggled.Open ? open : close); break;
                case QuickBarToggled _: Play(swap); break;
                case HeroScreenToggled toggled: Play(toggled.Open ? open : close); break;
                case QuestScreenChanged changed:
                    Play(changed.Open != questOpen ? (changed.Open ? open : close) : page);
                    questOpen = changed.Open;
                    break;
                case InventoryCursorMoved _: Play(tick); break;
                case InventorySwapped _: Play(swap); break;
                case ItemDropped _: Play(drop); break;
                case ItemUsed _: Play(use); break;
                case PickupCollected _:
                case DroppedItemCollected _:
                case ItemGiven _: Play(pickup); break;
                case GoldChanged gold: if (gold.Gold > gold.Previous) Play(coin); break;
                case QuestStarted _: Play(questStart); break;
                case QuestObjectiveCompleted _: Play(objective); break;
                case QuestCompleted _: Play(questDone); break;
                case BookChanged book:
                    Play(book.Shown != bookShown ? (book.Shown ? open : close) : page);
                    bookShown = book.Shown;
                    break;
                case EnemyHit _: Play(hit); break;
                case SpellCast _: Play(spell); break;
                case LeaderChanged _:
                case TeamChanged _: Play(select); break;
                case WeatherChanged _: Play(wind); break;
                case PauseToggled _: Play(pause); break;
                case SleepStarted _: Play(sleep); break;
            }
        }

        void Play(AudioClip clip)
        {
            if (clip != null) source.PlayOneShot(clip);
        }

        static AudioClip Make(float seconds, Func<float, float> wave)
        {
            var n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (var i = 0; i < n; i++) data[i] = Mathf.Clamp(wave(i / (float)Rate), -1f, 1f);
            var clip = AudioClip.Create("sfx_gen", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        static float Square(float hz, float t) => Mathf.Repeat(hz * t, 1f) < 0.5f ? 1f : -1f;

        static float Noise() => (float)(Rng.NextDouble() * 2.0 - 1.0);

        static float Env(float t, float attack, float length)
        {
            if (t < 0f || t > length) return 0f;
            if (t < attack) return t / attack;
            var k = 1f - (t - attack) / Mathf.Max(0.0001f, length - attack);
            return k * k;
        }
    }
}
