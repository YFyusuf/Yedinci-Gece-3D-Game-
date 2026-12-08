using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Data;
using M = YedinciGece.EditorTools.ClueVisualKit;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Her ipucu şeklinin tarifi (Strategy): basit parçalardan fotoğraf çerçevesi, kupa, kolye...
    /// Yeni bir şekil eklemek için <see cref="ClueShape"/>'e ad ve buraya bir tarif eklemek yeterli.
    /// Gerçek model gelince ipucu objesinin altındaki "Görsel" silinip yerine model konabilir.
    /// </summary>
    public static class ClueVisualRecipes
    {
        static readonly Dictionary<ClueShape, Action<ClueVisualKit>> Recipes = new Dictionary<ClueShape, Action<ClueVisualKit>>
        {
            { ClueShape.PhotoTogether, k => Photo(k, M.Mat("Foto_Sicak", new Color(0.85f, 0.55f, 0.35f), 0.5f)) },
            { ClueShape.PhotoFaded, k => Photo(k, M.Mat("Foto_Silik", new Color(0.78f, 0.75f, 0.7f), 0.2f)) },
            { ClueShape.PhotoMertOnly, k => Photo(k, M.Mat("Foto_Soguk", new Color(0.4f, 0.47f, 0.58f), 0.5f)) },
            { ClueShape.Cups, Cups },
            { ClueShape.Book, Book },
            { ClueShape.Tickets, Tickets },
            { ClueShape.Necklace, Necklace },
            { ClueShape.PhoneBroken, k => Phone(k, broken: true) },
            { ClueShape.PhoneLit, k => Phone(k, broken: false) },
            { ClueShape.Trophy, Trophy },
            { ClueShape.Letter, k => Letter(k, pages: 1) },
            { ClueShape.LetterFull, k => Letter(k, pages: 2) },
            { ClueShape.PerfumeBroken, Perfume },
            { ClueShape.RingBox, k => Ring(k, inBox: true) },
            { ClueShape.RingLoose, k => Ring(k, inBox: false) },
            { ClueShape.DiaryPage, DiaryPage },
            { ClueShape.HouseKey, HouseKey },
            { ClueShape.CarKey, CarKey },
            { ClueShape.Glove, Glove },
            { ClueShape.Bracelet, Bracelet },
            { ClueShape.Umbrella, Umbrella },
        };

        public static bool Has(ClueShape shape) => Recipes.ContainsKey(shape);

        public static void Build(ClueShape shape, ClueVisualKit kit) => Recipes[shape](kit);

        // ---------- tarifler ----------

        static void Photo(ClueVisualKit k, Material picture)
        {
            // Arkaya hafif yaslanmış, ayaklı çerçeve.
            var frame = k.Group("Çerçeve", new Vector3(0f, 0f, 0.02f), new Vector3(-12f, 0f, 0f));
            k.Box(new Vector3(0f, 0.13f, 0f), new Vector3(0.2f, 0.26f, 0.02f), M.DarkWood, default, frame);
            k.Box(new Vector3(0f, 0.13f, -0.011f), new Vector3(0.16f, 0.21f, 0.004f), picture, default, frame);
            k.Box(new Vector3(0f, 0.08f, 0.05f), new Vector3(0.03f, 0.15f, 0.01f), M.DarkWood, new Vector3(-35f, 0f, 0f), frame);
        }

        static void Cups(ClueVisualKit k)
        {
            foreach (float x in new[] { -0.07f, 0.07f })
            {
                k.Cylinder(new Vector3(x, 0.004f, 0f), 0.13f, 0.008f, M.White);
                k.Cylinder(new Vector3(x, 0.053f, 0f), 0.075f, 0.09f, M.White);
                k.Box(new Vector3(x + 0.045f, 0.055f, 0f), new Vector3(0.015f, 0.045f, 0.012f), M.White);
            }
            k.Cylinder(new Vector3(0.07f, 0.094f, 0f), 0.065f, 0.002f, M.Mat("Kahve", new Color(0.18f, 0.1f, 0.05f), 0.9f));
        }

        static void Book(ClueVisualKit k)
        {
            k.Box(new Vector3(0f, 0.0175f, 0f), new Vector3(0.16f, 0.035f, 0.23f), M.Mat("Kitap_Kapak", new Color(0.45f, 0.1f, 0.12f), 0.3f), new Vector3(0f, 15f, 0f));
            k.Box(new Vector3(0.006f, 0.0175f, 0f), new Vector3(0.152f, 0.03f, 0.222f), M.Paper, new Vector3(0f, 15f, 0f));
            k.Box(new Vector3(0.02f, 0.036f, -0.04f), new Vector3(0.012f, 0.002f, 0.14f), M.Mat("Ayrac", new Color(0.8f, 0.2f, 0.2f)), new Vector3(0f, 15f, 0f));
        }

        static void Tickets(ClueVisualKit k)
        {
            var red = M.Mat("Bilet", new Color(0.7f, 0.15f, 0.15f), 0.2f);
            k.Box(new Vector3(0f, 0.001f, 0f), new Vector3(0.15f, 0.002f, 0.065f), M.Paper, new Vector3(0f, 10f, 0f));
            k.Box(new Vector3(0.02f, 0.003f, 0.025f), new Vector3(0.15f, 0.002f, 0.065f), M.Paper, new Vector3(0f, -12f, 0f));
            k.Box(new Vector3(-0.045f, 0.0045f, 0.03f), new Vector3(0.03f, 0.001f, 0.06f), red, new Vector3(0f, -12f, 0f));
        }

        static void Necklace(ClueVisualKit k)
        {
            k.Ring(new Vector3(0f, 0.006f, 0f), 0.055f, 18, 0.011f, M.Gold);
            k.Sphere(new Vector3(0f, 0.01f, -0.068f), new Vector3(0.024f, 0.012f, 0.03f), M.Mat("Kolye_Tas", new Color(0.3f, 0.6f, 0.9f), 0.9f));
        }

        static void Phone(ClueVisualKit k, bool broken)
        {
            k.Box(new Vector3(0f, 0.0045f, 0f), new Vector3(0.075f, 0.009f, 0.155f), M.Black, new Vector3(0f, 20f, 0f));
            if (broken)
            {
                var screen = k.Group("Ekran", new Vector3(0f, 0.0095f, 0f), new Vector3(0f, 20f, 0f));
                k.Box(Vector3.zero, new Vector3(0.068f, 0.001f, 0.145f), M.Mat("Ekran_Kapali", new Color(0.08f, 0.1f, 0.12f), 0.95f), default, screen);
                var crack = M.Mat("Catlak", new Color(0.85f, 0.88f, 0.9f), 0.9f);
                k.Box(new Vector3(0.005f, 0.001f, 0.02f), new Vector3(0.07f, 0.0008f, 0.0015f), crack, new Vector3(0f, 35f, 0f), screen);
                k.Box(new Vector3(-0.01f, 0.001f, -0.01f), new Vector3(0.06f, 0.0008f, 0.0015f), crack, new Vector3(0f, -50f, 0f), screen);
                k.Box(new Vector3(0.012f, 0.001f, -0.035f), new Vector3(0.05f, 0.0008f, 0.0015f), crack, new Vector3(0f, 80f, 0f), screen);
            }
            else
            {
                var glow = M.Mat("Ekran_Acik", new Color(0.75f, 0.85f, 1f), 0.9f, 0f, new Color(0.6f, 0.75f, 1f) * 1.5f);
                k.Box(new Vector3(0f, 0.0095f, 0f), new Vector3(0.068f, 0.001f, 0.145f), glow, new Vector3(0f, 20f, 0f));
            }
        }

        static void Trophy(ClueVisualKit k)
        {
            k.Box(new Vector3(0f, 0.015f, 0f), new Vector3(0.09f, 0.03f, 0.09f), M.DarkWood);
            k.Cylinder(new Vector3(0f, 0.065f, 0f), 0.025f, 0.07f, M.Gold);
            k.Sphere(new Vector3(0f, 0.13f, 0f), new Vector3(0.1f, 0.08f, 0.1f), M.Gold);
            k.Cylinder(new Vector3(0f, 0.165f, 0f), 0.1f, 0.01f, M.Gold);
            k.Box(new Vector3(0.058f, 0.135f, 0f), new Vector3(0.012f, 0.05f, 0.01f), M.Gold);
            k.Box(new Vector3(-0.058f, 0.135f, 0f), new Vector3(0.012f, 0.05f, 0.01f), M.Gold);
        }

        static void Letter(ClueVisualKit k, int pages)
        {
            k.Box(new Vector3(-0.02f, 0.002f, 0.03f), new Vector3(0.16f, 0.004f, 0.11f), M.Mat("Zarf", new Color(0.88f, 0.82f, 0.68f), 0.1f), new Vector3(0f, -8f, 0f));
            for (int i = 0; i < pages; i++)
                k.Box(new Vector3(0.02f * i, 0.0055f + 0.002f * i, -0.01f * i), new Vector3(0.15f, 0.002f, 0.21f), M.Paper, new Vector3(0f, 12f - 9f * i, 0f));
        }

        static void Perfume(ClueVisualKit k)
        {
            var glass = M.Mat("Parfum_Cam", new Color(0.95f, 0.65f, 0.75f), 0.95f);
            k.Cylinder(new Vector3(0f, 0.028f, 0f), 0.055f, 0.09f, glass, new Vector3(0f, 0f, 90f));
            k.Box(new Vector3(0.065f, 0.013f, 0.01f), new Vector3(0.025f, 0.025f, 0.025f), M.Gold, new Vector3(0f, 30f, 20f));
            var shards = new[] { new Vector3(-0.07f, 0.002f, 0.03f), new Vector3(-0.05f, 0.002f, -0.04f), new Vector3(0.02f, 0.002f, 0.06f), new Vector3(-0.09f, 0.002f, -0.01f) };
            for (int i = 0; i < shards.Length; i++)
                k.Box(shards[i], new Vector3(0.02f, 0.003f, 0.012f), glass, new Vector3(0f, i * 47f, 0f));
        }

        static void Ring(ClueVisualKit k, bool inBox)
        {
            float baseY = 0f;
            if (inBox)
            {
                var velvet = M.Mat("Kadife", new Color(0.35f, 0.05f, 0.08f), 0.2f);
                k.Box(new Vector3(0f, 0.022f, 0f), new Vector3(0.06f, 0.044f, 0.06f), velvet);
                k.Box(new Vector3(0f, 0.065f, 0.035f), new Vector3(0.06f, 0.04f, 0.01f), velvet, new Vector3(-15f, 0f, 0f));
                baseY = 0.044f;
            }
            k.Ring(new Vector3(0f, baseY + 0.016f, 0f), 0.014f, 14, 0.006f, M.Gold, upright: true);
            k.Sphere(new Vector3(0f, baseY + 0.034f, 0f), Vector3.one * 0.01f, M.Mat("Pirlanta", new Color(0.95f, 0.97f, 1f), 1f));
        }

        static void DiaryPage(ClueVisualKit k)
        {
            k.Box(new Vector3(0f, 0.001f, 0f), new Vector3(0.15f, 0.002f, 0.2f), M.Mat("Gunluk", new Color(0.93f, 0.88f, 0.74f), 0.1f), new Vector3(0f, 25f, 0f));
            var ink = M.Mat("Murekkep", new Color(0.15f, 0.2f, 0.4f));
            for (int i = 0; i < 5; i++)
                k.Box(new Vector3(0f, 0.0025f, 0.06f - i * 0.025f), new Vector3(0.11f - (i == 4 ? 0.05f : 0f), 0.0005f, 0.003f), ink, new Vector3(0f, 25f, 0f));
        }

        static void HouseKey(ClueVisualKit k)
        {
            k.Cylinder(new Vector3(-0.02f, 0.002f, 0f), 0.03f, 0.004f, M.Silver);
            k.Box(new Vector3(0.01f, 0.002f, 0f), new Vector3(0.025f, 0.004f, 0.025f), M.Silver);
            k.Box(new Vector3(0.045f, 0.002f, 0f), new Vector3(0.05f, 0.004f, 0.01f), M.Silver);
            k.Box(new Vector3(0.055f, 0.002f, -0.008f), new Vector3(0.025f, 0.004f, 0.008f), M.Silver);
            k.Box(new Vector3(0.01f, 0.0045f, 0f), new Vector3(0.018f, 0.002f, 0.018f), M.Mat("Anahtar_Kirmizi", new Color(0.75f, 0.2f, 0.25f)));
        }

        static void CarKey(ClueVisualKit k)
        {
            k.Box(new Vector3(0f, 0.0075f, 0f), new Vector3(0.035f, 0.015f, 0.06f), M.Black, new Vector3(0f, -25f, 0f));
            var blade = k.Group("Anahtar", Vector3.zero, new Vector3(0f, -25f, 0f));
            k.Box(new Vector3(0f, 0.005f, 0.055f), new Vector3(0.01f, 0.004f, 0.05f), M.Silver, default, blade);
            k.Cylinder(new Vector3(0f, 0.003f, -0.045f), 0.028f, 0.004f, M.Silver, default, blade);
        }

        static void Glove(ClueVisualKit k)
        {
            var leather = M.Mat("Eldiven", new Color(0.45f, 0.08f, 0.1f), 0.45f);
            var g = k.Group("Eldiven", Vector3.zero, new Vector3(0f, 30f, 0f));
            k.Box(new Vector3(0f, 0.012f, 0f), new Vector3(0.09f, 0.024f, 0.11f), leather, default, g);
            for (int i = 0; i < 4; i++)
                k.Box(new Vector3(-0.033f + i * 0.022f, 0.01f, 0.09f), new Vector3(0.018f, 0.018f, 0.07f - Mathf.Abs(i - 1.5f) * 0.012f), leather, default, g);
            k.Box(new Vector3(0.06f, 0.01f, 0.03f), new Vector3(0.02f, 0.018f, 0.055f), leather, new Vector3(0f, -35f, 0f), g);
            k.Box(new Vector3(0f, 0.013f, -0.07f), new Vector3(0.095f, 0.022f, 0.04f), leather, default, g);
        }

        static void Bracelet(ClueVisualKit k)
        {
            const int count = 16;
            const float radius = 0.035f;
            for (int i = 0; i < count; i++)
            {
                float a = i * 360f / count;
                var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                k.Box(new Vector3(0f, 0.008f, 0f) + dir * radius, new Vector3(0.015f, 0.016f, 0.003f), M.White, new Vector3(0f, a, 0f));
            }
            k.Box(new Vector3(0f, 0.008f, radius + 0.003f), new Vector3(0.035f, 0.017f, 0.003f), M.Mat("Bileklik_Etiket", new Color(0.55f, 0.75f, 0.95f)));
        }

        static void Umbrella(ClueVisualKit k)
        {
            var navy = M.Mat("Semsiye", new Color(0.08f, 0.1f, 0.2f), 0.4f);
            var u = k.Group("Şemsiye", Vector3.zero, new Vector3(0f, 35f, 0f));
            k.Cylinder(new Vector3(0f, 0.028f, 0f), 0.055f, 0.6f, navy, new Vector3(0f, 0f, 90f), u);
            k.Cylinder(new Vector3(0.36f, 0.028f, 0f), 0.025f, 0.12f, navy, new Vector3(0f, 0f, 90f), u);
            k.Cylinder(new Vector3(0.44f, 0.028f, 0f), 0.008f, 0.05f, M.Silver, new Vector3(0f, 0f, 90f), u);
            k.Cylinder(new Vector3(-0.35f, 0.028f, 0f), 0.012f, 0.1f, M.Silver, new Vector3(0f, 0f, 90f), u);
            k.Cylinder(new Vector3(-0.42f, 0.03f, 0f), 0.03f, 0.08f, M.DarkWood, new Vector3(0f, 0f, 90f), u);
        }
    }
}
