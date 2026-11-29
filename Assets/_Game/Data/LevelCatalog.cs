using System.Collections.Generic;

namespace GoldenMend.Data
{
    /// <summary>
    /// The game's level list, in play order. Early vessels have few, large shards; later ones more and smaller.
    /// New ideas arrive one at a time: deeper racks, walls, a distant anchor, then hard levels with a locked bench
    /// slot about every four or five levels (levels 30, 52 and 60 very hard), each followed by an easier breather. From
    /// level 31, cracked shards (two placed neighbours needed) join in, one at first and three by the end. Most glazes are
    /// close-up crops of public-domain paintings; the busier traditional Japanese patterns are harder to read, so they
    /// appear only on the Hard and Very Hard levels (a quarter of the game). Each spec stores the deal the builder
    /// accepted, so loading a level runs the solver once.
    /// </summary>
    public static class LevelCatalog
    {
        static readonly LevelSpec[] Specs =
        {
            new LevelSpec
            {
                Name = "Tea Cup", Artwork = "morning-mist", ArtZoom = 2.2f, ArtFocusX = 0.35f, ArtFocusY = 0.5f,
                Seed = 11, Deal = 0, MinBenchPeak = 0, MaxBenchPeak = 0,
                PileShape = new[] { "ooooo" },
                Shape = new[]
                {
                    "XXX",
                    "XAX",
                },
            },
            new LevelSpec
            {
                Name = "Rice Bowl", Artwork = "bedroom", ArtZoom = 2.0f, ArtFocusX = 0.55f, ArtFocusY = 0.45f,
                Seed = 23, Deal = 0, MinBenchPeak = 0, MaxBenchPeak = 1,
                PileShape = new[] { "oooo", "ooo." },
                Shape = new[]
                {
                    "XXXX",
                    "XAXX",
                },
            },
            new LevelSpec
            {
                Name = "Sake Cup", Artwork = "great-wave", ArtZoom = 2.4f, ArtFocusX = 0.3f, ArtFocusY = 0.62f,
                Seed = 37, Deal = 1, MinBenchPeak = 1, MaxBenchPeak = 2,
                PileShape = new[] { "oooo", "oooo" },
                Shape = new[]
                {
                    "XXX",
                    "XXX",
                    "XAX",
                },
            },
            new LevelSpec
            {
                Name = "Tea Bowl", Artwork = "self-portrait", ArtZoom = 2.0f, ArtFocusX = 0.5f, ArtFocusY = 0.6f,
                Seed = 41, Deal = 0, MinBenchPeak = 1, MaxBenchPeak = 2,
                PileShape = new[] { "ooooo", "o#o#o", "o.o.." },
                Shape = new[]
                {
                    "XXXXX",
                    ".XXX.",
                    ".XAX.",
                },
            },
            new LevelSpec
            {
                Name = "Ikebana Vase", Artwork = "irises", ArtZoom = 2f, ArtFocusX = 0.45f, ArtFocusY = 0.45f,
                Seed = 43, Deal = 2, MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "o#o#o", "ooooo" },
                Shape = new[]
                {
                    ".XX.",
                    "XXXX",
                    "XXXX",
                    ".XX.",
                    ".AX.",
                },
            },
            new LevelSpec
            {
                Name = "Tea Caddy", Artwork = "great-wave", ArtZoom = 2.0f, ArtFocusX = 0.8f, ArtFocusY = 0.35f,
                Seed = 53, Deal = 1, MinBenchPeak = 1, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "ooooo", "#ooo#" },
                Shape = new[]
                {
                    "XXXXX",
                    "XXXXX",
                    ".XXX.",
                    "..A..",
                },
            },
            new LevelSpec
            {
                Name = "Lantern", Artwork = "water-lilies", ArtZoom = 1.7f, ArtFocusX = 0.55f, ArtFocusY = 0.5f,
                Seed = 61, Deal = 8, MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "ooooo", "#ooo#", ".oo.." },
                Shape = new[]
                {
                    "XXXX",
                    "XXXX",
                    "XXXX",
                    "XAXX",
                },
            },
            new LevelSpec
            {
                Name = "Amphora", Pattern = "kanoko", Palette = 5, Seed = 67, Deal = 45, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true,
                PileShape = new[] { "oooooo", "o#oo#o", "oooooo", "##oo##" },
                Shape = new[]
                {
                    ".XXX.",
                    "XXXXX",
                    ".XXX.",
                    "XXXXX",
                    ".XAX.",
                },
            },
            new LevelSpec
            {
                Name = "Incense Burner", Artwork = "bedroom", ArtZoom = 1.8f, ArtFocusX = 0.3f, ArtFocusY = 0.3f,
                Seed = 71, Deal = 1,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "oooooo", "o#oo#o", "oooooo", "..oo.." },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    ".XA.X.",
                },
            },
            new LevelSpec
            {
                Name = "Sake Flask", Artwork = "morning-mist", ArtZoom = 2.0f, ArtFocusX = 0.5f, ArtFocusY = 0.4f,
                Seed = 73, Deal = 0,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "ooooo", "o#o#o", "ooooo" },
                Shape = new[]
                {
                    "..XX..",
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Water Jar", Artwork = "self-portrait", ArtZoom = 2.2f, ArtFocusX = 0.35f, ArtFocusY = 0.45f,
                Seed = 79, Deal = 3,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "oooooo", "oo##oo", "oooooo", "..ooo." },
                Shape = new[]
                {
                    ".XXX.",
                    "XXXXX",
                    "XXXXX",
                    "XXXXX",
                    ".XA..",
                },
            },
            new LevelSpec
            {
                Name = "Plum Vase", Artwork = "irises", ArtZoom = 2.2f, ArtFocusX = 0.3f, ArtFocusY = 0.6f,
                Seed = 83, Deal = 0,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "o#o#o", "ooooo", "o#o#o", "ooo.." },
                Shape = new[]
                {
                    ".XX.",
                    "XXXX",
                    "XXXX",
                    "XXXX",
                    ".XX.",
                    "XAXX",
                },
            },
            new LevelSpec
            {
                Name = "Donabe Pot", Pattern = "kikko", Palette = 2, Seed = 89, Deal = 1, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true,
                PileShape = new[] { "oooooo", "#oooo#", "oooooo", "#oooo#" },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXA..",
                },
            },
            new LevelSpec
            {
                Name = "Teapot", Artwork = "water-lilies", ArtZoom = 2.0f, ArtFocusX = 0.75f, ArtFocusY = 0.7f,
                Seed = 97, Deal = 0,
                MinBenchPeak = 1, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "...o..." },
                Shape = new[]
                {
                    ".XXX..",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    "..XA..",
                },
            },
            new LevelSpec
            {
                Name = "Serving Platter", Artwork = "great-wave", ArtZoom = 1.8f, ArtFocusX = 0.6f, ArtFocusY = 0.4f,
                Seed = 101, Deal = 4,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "oooooo", "oooooo", "o####o", "oooooo" },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XA.X.",
                },
            },
            new LevelSpec
            {
                Name = "Moon Jar", Artwork = "bedroom", ArtZoom = 2.0f, ArtFocusX = 0.7f, ArtFocusY = 0.5f,
                Seed = 103, Deal = 3,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooo", "ooooo", "o#o#o", "ooooo", "o.o.o" },
                Shape = new[]
                {
                    "..XX..",
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXAX.",
                },
            },
            new LevelSpec
            {
                Name = "Brush Pot", Artwork = "self-portrait", ArtZoom = 2.6f, ArtFocusX = 0.5f, ArtFocusY = 0.5f,
                Seed = 107, Deal = 1,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "oooooo", "o#oo#o", "oooooo", "o#oo#o", ".o..o." },
                Shape = new[]
                {
                    "XXXX",
                    "XXXX",
                    "XXXX",
                    "XXXX",
                    "XXXX",
                    "XAX.",
                },
            },
            new LevelSpec
            {
                Name = "Storage Jar", Pattern = "kanoko", Palette = 4, Seed = 109, Deal = 1, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true,
                PileShape = new[] { "oooooo", "oo##oo", "oooooo", "oo##oo", "..oo.." },
                Shape = new[]
                {
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Gourd Bottle", Artwork = "morning-mist", ArtZoom = 1.8f, ArtFocusX = 0.65f, ArtFocusY = 0.6f,
                Seed = 113, Deal = 5,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#o#o#o", "ooooooo", "oo...oo" },
                Shape = new[]
                {
                    "..XX.",
                    ".XXX.",
                    "XXXXX",
                    "XXXXX",
                    "XXXXX",
                    ".XAX.",
                },
            },
            new LevelSpec
            {
                Name = "Celadon Ewer", Artwork = "water-lilies", ArtZoom = 2.2f, ArtFocusX = 0.3f, ArtFocusY = 0.3f,
                Seed = 127, Deal = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "oooooo", "oooooo", "oooooo", "oooo.." },
                Shape = new[]
                {
                    "XXXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    "..AX..",
                },
            },
            new LevelSpec
            {
                Name = "Lotus Bowl", Artwork = "irises", ArtZoom = 2.4f, ArtFocusX = 0.55f, ArtFocusY = 0.75f,
                Seed = 131, Deal = 0,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", ".oooo.." },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    ".XA...",
                },
            },
            new LevelSpec
            {
                Name = "Dragon Jar", Pattern = "shippo", Palette = 1,
                Seed = 137, Deal = 7, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true,
                PileShape = new[] { "oooooo", "o#oo#o", "oooooo", "o#oo#o", "oo..o." },
                Shape = new[]
                {
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "..XA..",
                },
            },
            new LevelSpec
            {
                Name = "Tea Kettle", Artwork = "self-portrait", ArtZoom = 1.8f, ArtFocusX = 0.4f, ArtFocusY = 0.35f,
                Seed = 139, Deal = 0,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "ooooooo", "o##o##o", "ooooooo" },
                Shape = new[]
                {
                    "..XX..",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Fish Plate", Pattern = "uroko", Palette = 0, Seed = 149, Deal = 4,
                MinBenchPeak = 2, MaxBenchPeak = 4, Hard = true,
                PileShape = new[] { "oooooo", "oooooo", "#oooo#", "oooooo", "..oo.." },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Garden Lantern", Artwork = "bedroom", ArtZoom = 2.4f, ArtFocusX = 0.4f, ArtFocusY = 0.6f,
                Seed = 151, Deal = 1,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#o#o#o", "ooooooo", "o#o#o#o", "..o.o.." },
                Shape = new[]
                {
                    ".XXXX.",
                    "XXXXXX",
                    ".XXXX.",
                    ".XXXX.",
                    "XXXXXX",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Tall Vase", Artwork = "great-wave", ArtZoom = 2.2f, ArtFocusX = 0.45f, ArtFocusY = 0.75f,
                Seed = 157, Deal = 0,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooooooo", "oo###oo", "ooooooo" },
                Shape = new[]
                {
                    ".XXX.",
                    "XXXXX",
                    "XXXXX",
                    "XXXXX",
                    "XXXXX",
                    ".XAX.",
                },
            },
            new LevelSpec
            {
                Name = "Offering Bowl", Pattern = "kanoko", Palette = 5, Seed = 163, Deal = 1, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true, VeryHard = true,
                PileShape = new[] { "oooooo", "o#oo#o", "oooooo", "o#oo#o", "oo.ooo" },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XA...",
                },
            },
            new LevelSpec
            {
                Name = "Crane Vase", Artwork = "irises", ArtZoom = 1.6f, ArtFocusX = 0.7f, ArtFocusY = 0.3f,
                Seed = 167, Deal = 0,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "..o.o.." },
                Shape = new[]
                {
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    "..A...",
                },
            },
            new LevelSpec
            {
                Name = "Imperial Jar", Artwork = "morning-mist", ArtZoom = 2.6f, ArtFocusX = 0.5f, ArtFocusY = 0.3f,
                Seed = 173, Deal = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooooooo", "o#o#o#o", "ooooooo", "..o...." },
                Shape = new[]
                {
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    "..XA..",
                    "..X...",
                },
            },
            new LevelSpec
            {
                Name = "Golden Urn", Pattern = "seigaiha", Palette = 7, Seed = 179, Deal = 2, LockedBenchSlots = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4, Hard = true, VeryHard = true,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "o..o..o" },
                Shape = new[]
                {
                    ".XXXX.",
                    "XXXXXX",
                    "XXXXXX",
                    "XXXXXX",
                    ".XXXX.",
                    "..AX..",
                },
            },
            new LevelSpec
            {
                Name = "Matcha Bowl", Artwork = "water-lilies", ArtZoom = 2.4f, ArtFocusX = 0.7f, ArtFocusY = 0.35f,
                Seed = 181, Deal = 0, CrackedCount = 1,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXX.", ".XXXXX.", "..XAX.." },
            },
            new LevelSpec
            {
                Name = "Soy Dish", Artwork = "great-wave", ArtZoom = 2.2f, ArtFocusX = 0.2f, ArtFocusY = 0.3f,
                Seed = 191, Deal = 1, CrackedCount = 1,
                MinBenchPeak = 2, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooo" },
                Shape = new[] { "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", ".XAXX." },
            },
            new LevelSpec
            {
                Name = "Bud Vase", Artwork = "irises", ArtZoom = 2.6f, ArtFocusX = 0.6f, ArtFocusY = 0.25f,
                Seed = 193, Deal = 0, CrackedCount = 1,
                MinBenchPeak = 2, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooo" },
                Shape = new[] { "..XX..", ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXX." },
            },
            new LevelSpec
            {
                Name = "Rain Jar", Pattern = "seigaiha", Palette = 3,
                Seed = 197, Deal = 6, LockedBenchSlots = 1, Hard = true, CrackedCount = 1,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#" },
                Shape = new[] { "XXXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Noodle Bowl", Artwork = "bedroom", ArtZoom = 2.2f, ArtFocusX = 0.75f, ArtFocusY = 0.4f,
                Seed = 199, Deal = 0, CrackedCount = 1,
                MinBenchPeak = 2, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "oooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", ".XXXXX.", "..XAX.." },
            },
            new LevelSpec
            {
                Name = "Koi Dish", Artwork = "water-lilies", ArtZoom = 2.6f, ArtFocusX = 0.45f, ArtFocusY = 0.75f,
                Seed = 211, Deal = 0, CrackedCount = 2,
                MinBenchPeak = 2, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooo" },
                Shape = new[] { "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Water Dropper", Artwork = "morning-mist", ArtZoom = 2.4f, ArtFocusX = 0.2f, ArtFocusY = 0.65f,
                Seed = 223, Deal = 10, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "oooooo" },
                Shape = new[] { ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "..AX.." },
            },
            new LevelSpec
            {
                Name = "Pickle Crock", Pattern = "kikko", Palette = 0,
                Seed = 227, Deal = 5, LockedBenchSlots = 1, Hard = true, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#o" },
                Shape = new[] { "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXXAXX" },
            },
            new LevelSpec
            {
                Name = "Bonsai Tray", Artwork = "self-portrait", ArtZoom = 2.2f, ArtFocusX = 0.65f, ArtFocusY = 0.7f,
                Seed = 229, Deal = 1, CrackedCount = 2,
                MinBenchPeak = 2, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "oooooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", "..XAX.." },
            },
            new LevelSpec
            {
                Name = "Sugar Pot", Artwork = "great-wave", ArtZoom = 2.6f, ArtFocusX = 0.85f, ArtFocusY = 0.75f,
                Seed = 233, Deal = 0, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "oooooo" },
                Shape = new[] { ".XXX..", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", ".XAXX." },
            },
            new LevelSpec
            {
                Name = "Flower Basin", Artwork = "irises", ArtZoom = 2.0f, ArtFocusX = 0.15f, ArtFocusY = 0.4f,
                Seed = 239, Deal = 0, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXX.", "XXXXXX.", ".XXAXX." },
            },
            new LevelSpec
            {
                Name = "Temple Jar", Pattern = "uroko", Palette = 4,
                Seed = 241, Deal = 3, LockedBenchSlots = 1, Hard = true, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#ooo" },
                Shape = new[] { ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", ".XAXX." },
            },
            new LevelSpec
            {
                Name = "Soup Tureen", Artwork = "bedroom", ArtZoom = 2.6f, ArtFocusX = 0.25f, ArtFocusY = 0.75f,
                Seed = 251, Deal = 7, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooooooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", ".XAXX.." },
            },
            new LevelSpec
            {
                Name = "Ink Pot", Artwork = "morning-mist", ArtZoom = 2.2f, ArtFocusX = 0.75f, ArtFocusY = 0.25f,
                Seed = 257, Deal = 3, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooooo" },
                Shape = new[] { ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", ".XXAX." },
            },
            new LevelSpec
            {
                Name = "Grain Jar", Artwork = "water-lilies", ArtZoom = 2.0f, ArtFocusX = 0.2f, ArtFocusY = 0.55f,
                Seed = 263, Deal = 2, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooooo", "oo" },
                Shape = new[] { "XXXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", ".XAXX." },
            },
            new LevelSpec
            {
                Name = "Shrine Vase", Pattern = "sakura", Palette = 1,
                Seed = 269, Deal = 0, LockedBenchSlots = 1, Hard = true, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#ooo", "o" },
                Shape = new[] { ".XXX..", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Plum Flask", Artwork = "self-portrait", ArtZoom = 2.8f, ArtFocusX = 0.35f, ArtFocusY = 0.3f,
                Seed = 271, Deal = 0, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooooooo", "o" },
                Shape = new[] { "..XX...", ".XXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXXX", ".XXAXX." },
            },
            new LevelSpec
            {
                Name = "Wine Ewer", Artwork = "great-wave", ArtZoom = 2.0f, ArtFocusX = 0.45f, ArtFocusY = 0.15f,
                Seed = 277, Deal = 1, CrackedCount = 2,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooooo", "oo" },
                Shape = new[] { ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Moon Dish", Artwork = "irises", ArtZoom = 2.4f, ArtFocusX = 0.85f, ArtFocusY = 0.7f,
                Seed = 281, Deal = 1, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooooo", "ooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXAXX." },
            },
            new LevelSpec
            {
                Name = "Lacquer Urn", Pattern = "shippo", Palette = 6,
                Seed = 283, Deal = 3, LockedBenchSlots = 1, Hard = true, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#ooo", "oo" },
                Shape = new[] { ".XXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXXAXX" },
            },
            new LevelSpec
            {
                Name = "Tea Jar", Artwork = "bedroom", ArtZoom = 2.0f, ArtFocusX = 0.5f, ArtFocusY = 0.2f,
                Seed = 293, Deal = 0, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooooooo", "ooo" },
                Shape = new[] { "XXXXX.", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Pilgrim Flask", Pattern = "kanoko", Palette = 2,
                Seed = 307, Deal = 5, LockedBenchSlots = 1, Hard = true, VeryHard = true, CrackedCount = 3,
                MinBenchPeak = 4, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooooo", "ooo" },
                Shape = new[] { ".XXXX..", "XXXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXX.", ".XXAXX." },
            },
            new LevelSpec
            {
                Name = "Hanging Vase", Artwork = "morning-mist", ArtZoom = 2.6f, ArtFocusX = 0.45f, ArtFocusY = 0.8f,
                Seed = 311, Deal = 1, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooooo", "oooo" },
                Shape = new[] { "..XXX..", ".XXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXAXX." },
            },
            new LevelSpec
            {
                Name = "Lotus Ewer", Artwork = "water-lilies", ArtZoom = 2.8f, ArtFocusX = 0.8f, ArtFocusY = 0.2f,
                Seed = 313, Deal = 0, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#ooo", "oooo" },
                Shape = new[] { "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXXXXX", "XXAXXX" },
            },
            new LevelSpec
            {
                Name = "Kiln Jar", Pattern = "seigaiha", Palette = 5,
                Seed = 317, Deal = 0, LockedBenchSlots = 1, Hard = true, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooooooo", "oooo" },
                Shape = new[] { ".XXXX..", "XXXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXX.", "XXAXXX." },
            },
            new LevelSpec
            {
                Name = "Willow Plate", Artwork = "irises", ArtZoom = 2.2f, ArtFocusX = 0.4f, ArtFocusY = 0.9f,
                Seed = 331, Deal = 6, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 3,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooooo", "oooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", ".XXXXX.", "..XAX.." },
            },
            new LevelSpec
            {
                Name = "Censer", Artwork = "self-portrait", ArtZoom = 2.4f, ArtFocusX = 0.2f, ArtFocusY = 0.85f,
                Seed = 337, Deal = 2, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "#ooooo#", "ooooooo", "o#o#o#o", "ooooooo", "oooooo" },
                Shape = new[] { ".XXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", ".XAXX.." },
            },
            new LevelSpec
            {
                Name = "Phoenix Vase", Artwork = "great-wave", ArtZoom = 2.4f, ArtFocusX = 0.65f, ArtFocusY = 0.55f,
                Seed = 347, Deal = 1, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "ooo#ooo", "o#ooo#o", "ooooooo", "ooo#ooo", "ooooo" },
                Shape = new[] { "..XXX..", "XXXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXAXXX" },
            },
            new LevelSpec
            {
                Name = "Garden Basin", Artwork = "bedroom", ArtZoom = 2.4f, ArtFocusX = 0.85f, ArtFocusY = 0.85f,
                Seed = 349, Deal = 1, CrackedCount = 3,
                MinBenchPeak = 3, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "o#ooo#o", "ooooooo", "o#ooo#o", "ooooooo", "ooooo" },
                Shape = new[] { "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXXXXX", "..AX..." },
            },
            new LevelSpec
            {
                Name = "Emperor's Urn", Pattern = "kikko", Palette = 7,
                Seed = 353, Deal = 5, LockedBenchSlots = 1, Hard = true, VeryHard = true, CrackedCount = 3,
                MinBenchPeak = 4, MaxBenchPeak = 4,
                PileShape = new[] { "ooooooo", "oo#o#oo", "ooooooo", "oo#o#oo", "ooooooo", "ooooo" },
                Shape = new[] { "..XXX..", "XXXXXX.", "XXXXXXX", "XXXXXXX", "XXXXXXX", "XXXAXXX" },
            },
        };

        static readonly Dictionary<int, BuiltLevel> Cache = new Dictionary<int, BuiltLevel>();

        public static int Count => Specs.Length;

        public static LevelSpec Spec(int index) => Specs[index];

        public static BuiltLevel Build(int index)
        {
            lock (Cache)
            {
                if (!Cache.TryGetValue(index, out var built))
                {
                    built = LevelBuilder.Build(Specs[index]);
                    Cache[index] = built;
                }
                return built;
            }
        }
    }
}
