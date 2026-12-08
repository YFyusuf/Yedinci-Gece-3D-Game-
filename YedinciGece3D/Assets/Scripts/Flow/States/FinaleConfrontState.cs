using System;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Data;
using YedinciGece.Player;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Final: kavşakta yüzleşme. Yağmur durur, Elif oyuncunun önünde belirir; konuşma normal diyalog akışıyla oynar
    /// (patlama cümlesi bu sefer yarıda kalır, Elif gitmez). İçerik <see cref="FinaleDefinition"/>'dan gelir.
    /// </summary>
    public sealed class FinaleConfrontState : IState
    {
        readonly ChapterContext ctx;
        readonly FinaleDefinition finale;
        readonly Transform body;
        readonly Transform viewer;
        readonly ILookControl look;
        readonly RainAmbience rain;
        readonly ThunderStorm storm;
        readonly DialogueState dialogue;

        public FinaleConfrontState(ChapterContext context, FinaleDefinition finale, Transform body, Transform viewer, ILookControl look,
                                   RainAmbience rain, ThunderStorm storm, Action onComplete)
        {
            ctx = context;
            this.finale = finale;
            this.body = body;
            this.viewer = viewer;
            this.look = look;
            this.rain = rain;
            this.storm = storm;
            dialogue = new DialogueState(context, finale.Confrontation, onComplete);
        }

        public void Enter()
        {
            if (rain != null) rain.SetSilenced(true); // yağmur durmuştur
            if (storm != null) storm.enabled = false;
            if (ctx.Elif != null && viewer != null)
            {
                // Yüz yüze: Elif oyuncunun karşısında aynı zeminde durur, oyuncu da onun yüzüne bakar.
                ctx.Elif.AppearFacing(body, viewer, finale.ElifDistance);
                look?.FaceTowards(ctx.Elif.transform.position + Vector3.up * finale.ElifEyeHeight);
            }
            dialogue.Enter();
        }

        public void Tick() => dialogue.Tick();
        public void Exit() => dialogue.Exit();
    }
}
