using UnityEngine;

namespace Ermo
{
    public sealed partial class RodoviariaWorld
    {
        private static readonly Color[] StallBands =
        {
            new Color(.50f, .13f, .07f), new Color(.09f, .26f, .22f), new Color(.42f, .33f, .08f),
            new Color(.12f, .20f, .35f), new Color(.36f, .12f, .16f)
        };

        // A small authoring record so the twelve food-court bars are not clones
        // of each other: different bands, awnings, tiles, menu boards and
        // lighting, all built from the same imported shell.
        private struct BarStyle
        {
            public string Name;
            public Material Accent;
            public Material Facade;
            public bool Awning;
            public bool Tiles;
            public bool MenuBoard;
            public bool Neon;
            public int Seams;
            public int FacadeKind;
        }

        private static readonly BarStyle[] AisleStyles =
        {
            new BarStyle { Name = "LANCHES", Awning = true, Tiles = true, Seams = 7, FacadeKind = 1 },
            new BarStyle { Name = "CAFE", MenuBoard = true, Neon = true, Seams = 9, FacadeKind = 2 },
            new BarStyle { Name = "PASTEL", Awning = true, MenuBoard = true, Seams = 7, FacadeKind = 3 },
            new BarStyle { Name = "SORVETES", Tiles = true, Neon = true, Seams = 11, FacadeKind = 0 },
            new BarStyle { Name = "SALGADOS", Awning = true, Seams = 7, FacadeKind = 4 },
            new BarStyle { Name = "SUCOS", Tiles = true, MenuBoard = true, Seams = 9, FacadeKind = 0 },
            new BarStyle { Name = "DOCES", Neon = true, Seams = 7, FacadeKind = 5 },
            new BarStyle { Name = "PIZZA", Awning = true, Tiles = true, Seams = 11, FacadeKind = 2 },
            new BarStyle { Name = "ACAI", MenuBoard = true, Neon = true, Seams = 9, FacadeKind = 6 },
            new BarStyle { Name = "MARMITA", Awning = true, Seams = 7, FacadeKind = 1 },
            new BarStyle { Name = "TAPIOCA", Tiles = true, MenuBoard = true, Seams = 11, FacadeKind = 7 },
            new BarStyle { Name = "PADARIA", Neon = true, Seams = 9, FacadeKind = 3 }
        };

        // The canteen in the service annex is the only bar that still carries
        // the painting. It is dressed as a staff canteen, not as a mall kiosk.
        private static readonly BarStyle CanteenStyle = new BarStyle
        {
            Name = "CANTINA", Tiles = true, MenuBoard = true, Seams = 7, FacadeKind = 5
        };

        private GameObject LocalBox(Transform parent, string name, Vector3 localPosition, Vector3 size,
            Material material, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider) Destroy(go.GetComponent<Collider>());
            return go;
        }

        private void BuildFoodCourt()
        {
            var wall = Tiled(Art.WallPlaster, "wing-wall", 170f, 14f, 3.2f);
            var band = Art.WallBand;

            // Lower mass: a windowless service podium the platform apron runs past.
            WallAlongZ("Wing west podium", WingWest + .3f, HallNorth, WingNorth, 0f, MezzanineY, wall, .6f);
            WallAlongZ("Wing east podium", WingEast - .3f, WingSouth, WingNorth, 0f, MezzanineY, wall, .6f);
            WallAlongX("Wing south podium", WingSouth + .3f, WingWest, WingEast, 0f, MezzanineY, wall, .6f);
            WallAlongX("Wing north podium", WingNorth - .3f, WingWest, WingEast, 0f, MezzanineY, wall, .6f);
            for (int i = 0; i < 8; i++)
            {
                float z = 30f + i * 12f;
                geo.Box("Service vent", new Vector3(WingWest + .01f, 4.4f, z), new Vector3(.12f, 1.4f, 3.2f),
                    Art.DarkMetal, false, false);
            }
            geo.Box("Food court threshold", new Vector3(HallEast + .2f, MezzanineY + .02f, -4f),
                new Vector3(1.6f, .05f, 16f), Art.Metal, false, false);

            // Upper walls and a high sawtooth gable.
            WallAlongZ("Wing west wall", WingWest + .3f, HallNorth, WingNorth, MezzanineY, WingEave, wall, .6f);
            // The east wall opens twice into the back-of-house annex. Both doors
            // are ordinary service doors, not signposted as the objective.
            WallAlongZ("Wing east wall south", WingEast - .3f, WingSouth, 18f, MezzanineY, WingEave, wall, .6f);
            WallAlongZ("Wing east wall middle", WingEast - .3f, 24f, 92f, MezzanineY, WingEave, wall, .6f);
            WallAlongZ("Wing east wall north", WingEast - .3f, 98f, WingNorth, MezzanineY, WingEave, wall, .6f);
            geo.Box("Wing east door header south", new Vector3(WingEast - .3f, 15.3f, 21f),
                new Vector3(.6f, 9.4f, 6f), wall, false);
            geo.Box("Wing east door header north", new Vector3(WingEast - .3f, 15.3f, 95f),
                new Vector3(.6f, 9.4f, 6f), wall, false);
            WallAlongX("Wing south wall", WingSouth + .3f, WingWest, WingEast, MezzanineY, WingEave, wall, .6f);
            WallAlongX("Wing north wall", WingNorth - .3f, WingWest, WingEast, MezzanineY, WingEave, wall, .6f);
            foreach (float x in new[] { WingWest + .3f, WingEast - .3f })
                geo.Box("Wing wall band", new Vector3(x, 11.1f, (WingSouth + WingNorth) * .5f),
                    new Vector3(.06f, .8f, 165f), band, false);
            float zs = (WingSouth + WingNorth) * .5f;
            geo.Box("Wing wall band south", new Vector3((WingWest + WingEast) * .5f, 11.1f, WingSouth + .32f),
                new Vector3(80f, .8f, .06f), band, false);
            geo.Box("Wing wall band north", new Vector3((WingWest + WingEast) * .5f, 11.1f, WingNorth - .32f),
                new Vector3(80f, .8f, .06f), band, false);

            var roof = Tiled(Art.Roof, "wing-roof", 80f, 165f, 3f);
            geo.Slab("Wing west roof", new Vector3(WingWest, WingEave, zs), new Vector3(115f, WingRidge, zs),
                165f, .5f, roof, false);
            geo.Slab("Wing east roof", new Vector3(115f, WingRidge, zs), new Vector3(WingEast, WingEave, zs),
                165f, .5f, roof, false);
            geo.Box("Wing ridge skylight", new Vector3(115f, WingRidge + .05f, zs), new Vector3(9f, .1f, 158f),
                Art.Skylight, false, false);
            geo.Box("Wing skylight glow", new Vector3(115f, WingRidge - .38f, zs), new Vector3(8.4f, .08f, 156f),
                Art.SkylightGlow, false, false);
            for (float z = WingSouth + 4f; z < WingNorth; z += 12f)
            {
                geo.Box("Wing skylight rib", new Vector3(115f, WingRidge + .15f, z), new Vector3(10f, .2f, .2f),
                    Art.DarkMetal, false, false);
                geo.Beam("Wing truss chord", new Vector3(78f, WingEave + .45f, z), new Vector3(152f, WingEave + .45f, z),
                    .3f, Art.DarkMetal);
                geo.Beam("Wing king post", new Vector3(115f, WingEave + .45f, z), new Vector3(115f, WingRidge - .2f, z),
                    .24f, Art.DarkMetal);
                foreach (float x in new[] { 90f, 140f })
                    geo.Beam("Wing rafter", new Vector3(x, WingEave + .45f, z),
                        new Vector3(115f, WingRidge - .2f, z), .2f, Art.DarkMetal);
            }
            BuildWingGable(WingSouth + .6f, "South");
            BuildWingGable(WingNorth - .6f, "North");

            for (int i = 0; i < 7; i++)
            {
                float z = WingSouth + 8f + i * 24f;
                foreach (float x in new[] { 80f, 150f })
                    geo.Cylinder("Wing column", new Vector3(x, (MezzanineY + WingEave) * .5f, z), .5f,
                        WingEave - MezzanineY, Art.OrangePaint, true);
            }

            // Two long rows of closed snack bars in deliberately different
            // styles. The bar with the painting is not here.
            int index = 0;
            for (int i = 0; i < 6; i++)
            {
                float z = -18f + i * 24f;
                PlaceSnackBar(new Vector3(100f, 0f, z), Vector3.right, index++, false, AisleStyles[index - 1]);
            }
            for (int i = 0; i < 6; i++)
            {
                float z = -16f + i * 24f;
                PlaceSnackBar(new Vector3(130f, 0f, z), Vector3.left, index++, false, AisleStyles[index - 1]);
            }

            BuildFoodCourtFurniture();
        }

        private void BuildWingGable(float z, string label)
        {
            int bands = 4;
            for (int i = 0; i < bands; i++)
            {
                float y0 = WingEave + (WingRidge - WingEave) * i / bands;
                float y1 = WingEave + (WingRidge - WingEave) * (i + 1) / bands;
                float mid = (y0 + y1) * .5f;
                float half = Mathf.Max(.4f, (1f - (mid - WingEave) / (WingRidge - WingEave)) * 40f);
                geo.Box(label + " wing gable", new Vector3(115f, mid, z), new Vector3(half * 2f, y1 - y0 + .02f, .5f),
                    Art.WallPlaster, false);
            }
        }

        private RodoviariaSnackBar PlaceSnackBar(Vector3 center, Vector3 front, int index, bool goal, BarStyle style)
        {
            var bar = Model("Lanchonete", goal ? "Closed snack bar - the painting" : "Closed snack bar " + (index + 1),
                center, front, MezzanineY);
            if (bar == null) return null;
            var marker = bar.AddComponent<RodoviariaSnackBar>();
            marker.Index = index;
            marker.IsGoal = goal;
            marker.AisleDirection = front;
            snackBars.Add(marker);

            var bandMaterial = goal ? Art.GreenPaint : PaintFor(index);

            // Upper facade above the shutter: the part seen from down the
            // aisle, so it carries most of the per-bar variation. Some units
            // are tiled, some repainted, some still show the original plaster.
            var upperMaterial = style.Tiles ? Art.FloorTile : FacadeMaterial(style.FacadeKind);
            LocalBox(bar.transform, "Upper facade", new Vector3(0f, 4.5f, 6.245f),
                new Vector3(10.45f, 2.0f, .06f), upperMaterial);
            if (style.Tiles)
            {
                for (int t = 0; t < 11; t++)
                    LocalBox(bar.transform, "Facade tile seam", new Vector3(-5f + t, 4.5f, 6.285f),
                        new Vector3(.035f, 2.0f, .02f), Art.DarkMetal);
                for (int r = 1; r < 3; r++)
                    LocalBox(bar.transform, "Facade tile course", new Vector3(0f, 3.83f + r * .67f, 6.285f),
                        new Vector3(10.45f, .035f, .02f), Art.DarkMetal);
            }

            // Side pilasters give each unit a slightly different silhouette
            // and read at the edges of the imported shell.
            foreach (float side in new[] { -1f, 1f })
                LocalBox(bar.transform, "Facade pilaster", new Vector3(side * 5.45f, 2.8f, 6.26f),
                    new Vector3(.30f, 4.9f, .38f), bandMaterial);

            LocalBox(bar.transform, "Sign band", new Vector3(0f, 3.18f, 6.22f), new Vector3(6.4f, .62f, .18f), bandMaterial);
            LocalBox(bar.transform, "Shutter housing", new Vector3(0f, 2.92f, 6.2f), new Vector3(8.9f, .22f, .3f), Art.DarkMetal);
            LocalBox(bar.transform, "Closed shutter", new Vector3(0f, 1.55f, 6.24f), new Vector3(8.5f, 2.72f, .08f),
                Art.Shutter);
            for (int s = 0; s < style.Seams; s++)
                LocalBox(bar.transform, "Shutter seam", new Vector3(0f, .28f + s * (2.6f / style.Seams), 6.285f),
                    new Vector3(8.45f, .032f, .02f), Art.DarkMetal);

            if (style.Awning)
            {
                // Project past the imported white canopy so the colour and the
                // shape of each bar read from the aisle, not just up close.
                var awning = LocalBox(bar.transform, "Awning", new Vector3(0f, 5.18f, 6.95f),
                    new Vector3(10.9f, .10f, 2.2f), bandMaterial);
                awning.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);
                LocalBox(bar.transform, "Awning valance", new Vector3(0f, 4.90f, 7.95f),
                    new Vector3(10.9f, .36f, .06f), bandMaterial);
            }
            if (style.Neon)
                LocalBox(bar.transform, "Neon strip", new Vector3(0f, 3.62f, 6.305f),
                    new Vector3(8.7f, .05f, .025f), Art.LightWarm);
            if (style.MenuBoard && !goal)
            {
                LocalBox(bar.transform, "Menu board", new Vector3(3.95f, 4.5f, 6.30f),
                    new Vector3(2.0f, 1.35f, .07f), Art.DarkPaint);
                for (int m = 0; m < 3; m++)
                    LocalBox(bar.transform, "Menu line", new Vector3(3.95f, 4.88f - m * .38f, 6.35f),
                        new Vector3(1.5f, .045f, .02f), Art.Paper);
            }

            if (!goal)
            {
                Signs.Plate(bar.transform, "Snack bar sign", style.Name,
                    bar.transform.TransformPoint(new Vector3(0f, 3.18f, 6.33f)),
                    bar.transform.TransformDirection(Vector3.forward), .46f,
                    new Color(.86f, .82f, .66f), BandColor(index));
                if (index == 4 || index == 8)
                    Signs.Plate(bar.transform, "Closed notice", "FECHADO",
                        bar.transform.TransformPoint(new Vector3(0f, 2.25f, 6.32f)),
                        bar.transform.TransformDirection(Vector3.forward), .24f,
                        new Color(.52f, .07f, .05f), new Color(.78f, .75f, .62f));
            }
            else
            {
                Signs.Plate(bar.transform, "Canteen sign", "CANTINA",
                    bar.transform.TransformPoint(new Vector3(0f, 3.18f, 6.33f)),
                    bar.transform.TransformDirection(Vector3.forward), .46f,
                    new Color(.86f, .82f, .66f), new Color(.10f, .24f, .18f));
                Signs.Plate(bar.transform, "Canteen hours", "SERVICO  /  FUNCIONARIOS",
                    bar.transform.TransformPoint(new Vector3(0f, 2.25f, 6.32f)),
                    bar.transform.TransformDirection(Vector3.forward), .18f,
                    new Color(.62f, .58f, .44f), new Color(.14f, .16f, .12f));
            }

            // Crates and chairs left outside a few of them.
            if (index % 3 == 1)
            {
                LocalBox(bar.transform, "Crate", new Vector3(5.2f, .35f, 6.9f), new Vector3(.8f, .7f, .8f), Art.Wood, false);
                LocalBox(bar.transform, "Crate", new Vector3(5.2f, .95f, 6.9f), new Vector3(.7f, .55f, .7f), Art.Wood, false);
            }
            return marker;
        }

        private Color BandColor(int index) => StallBands[Mathf.Abs(index) % StallBands.Length];

        private Material PaintFor(int index)
        {
            switch (index % 5)
            {
                case 0: return Art.GreenPaint;
                case 1: return Art.BluePaint;
                case 2: return Art.RedPaint;
                case 3: return Art.OrangePaint;
                default: return Art.YellowPaint;
            }
        }

        // Muted upper-facade palette: the terminal is abandoned, so the panels
        // are dirtied white, wood, galvanised metal, shutter grey, institutional
        // green, wall band, rust and plaster rather than bright shop colours.
        private Material FacadeMaterial(int kind)
        {
            switch (kind)
            {
                case 1: return Art.WhitePaint;
                case 2: return Art.Wood;
                case 3: return Art.Metal;
                case 4: return Art.Shutter;
                case 5: return Art.GreenPaint;
                case 6: return Art.WallBand;
                case 7: return Art.Rust;
                default: return Art.WallPlaster;
            }
        }

        private void BuildFoodCourtFurniture()
        {
            for (int i = 0; i < 14; i++)
            {
                float x = 111f + (i % 2) * 8f;
                float z = -10f + (i / 2) * 15f;
                geo.Cylinder("Food court table top", new Vector3(x, MezzanineY + .74f, z), 1.05f, .08f, Art.WhitePaint, false);
                geo.Cylinder("Food court table leg", new Vector3(x, MezzanineY + .36f, z), .10f, .72f, Art.DarkMetal, false);
                geo.Cylinder("Food court table foot", new Vector3(x, MezzanineY + .04f, z), .48f, .06f, Art.DarkMetal, false);
                for (int s = 0; s < 3; s++)
                {
                    float angle = (s * 120f + i * 37f) * Mathf.Deg2Rad;
                    var seat = new Vector3(x + Mathf.Cos(angle) * 1.65f, MezzanineY, z + Mathf.Sin(angle) * 1.65f);
                    geo.Box("Stool", seat + Vector3.up * .44f, new Vector3(.46f, .07f, .46f), Art.WhitePaint, false);
                    geo.Cylinder("Stool leg", seat + Vector3.up * .21f, .055f, .42f, Art.DarkMetal, false);
                }
                TableCount++;
            }
            // Tipped chairs and a few forgotten trays.
            for (int i = 0; i < 12; i++)
            {
                float x = 108f + (i * 7) % 14f;
                float z = 2f + i * 7.4f;
                var chair = new GameObject("Tipped chair");
                chair.transform.SetParent(props, false);
                chair.transform.position = new Vector3(x, MezzanineY, z);
                chair.transform.rotation = Quaternion.Euler(i % 2 == 0 ? 78f : 0f, i * 41f, 0f);
                LocalBox(chair.transform, "Seat", new Vector3(0f, .42f, 0f), new Vector3(.46f, .06f, .46f), Art.GreenPaint);
                LocalBox(chair.transform, "Back", new Vector3(0f, .75f, .22f), new Vector3(.46f, .5f, .06f), Art.GreenPaint);
                LocalBox(chair.transform, "Leg", new Vector3(-.18f, .2f, -.18f), new Vector3(.05f, .4f, .05f), Art.DarkMetal);
                LocalBox(chair.transform, "Leg", new Vector3(.18f, .2f, .18f), new Vector3(.05f, .4f, .05f), Art.DarkMetal);
            }
            for (int i = 0; i < 8; i++)
            {
                var puddle = geo.Box("Food court puddle", new Vector3(108f + (i % 2) * 12f, MezzanineY + .012f, 8f + i * 12f),
                    new Vector3(5f + (i % 3), .01f, 2.5f + i % 2), Puddle(), false, false);
                puddle.transform.rotation = Quaternion.Euler(0, i * 23f, 0);
            }
            for (int i = 0; i < 5; i++)
                Art.Place("Planta", props, new Vector3(108.5f, 0f, 6f + i * 24f), Vector3.right, 0f, MezzanineY);
        }

        private void BuildGoal()
        {
            if (GoalSnackBar == null) return;
            float frontZ = GoalSnackBar.transform.position.z - 6.19f;
            var paintingObject = Art.Place("Quadro", models, new Vector3(GoalSnackBar.transform.position.x, 0f, frontZ - .36f),
                Vector3.back, 0f, MezzanineY + 1.32f);
            if (paintingObject != null) paintingObject.transform.localScale = Vector3.one * 1.5f;
            if (paintingObject == null)
            {
                Debug.LogWarning("Rodoviaria: the painting model is missing.");
                return;
            }
            paintingObject.name = "The painting";
            Painting = paintingObject.AddComponent<RodoviariaPainting>();
            Painting.World = this;
            PaintingPosition = paintingObject.transform.position;
            ModelsPlaced++;

            // A single working bulb, a bench and a reflection make the last
            // closed snack bar read differently without a single extra word.
            AddPointLight("Painting bulb", new Vector3(GoalSnackBar.transform.position.x, MezzanineY + 3.42f, frontZ - .72f),
                new Color(1f, .74f, .40f), 5.5f, 1.1f, true);
            geo.Cylinder("Painting bulb glow", new Vector3(GoalSnackBar.transform.position.x, MezzanineY + 3.42f, frontZ - .72f),
                .09f, .18f, Art.LightWarm, false);
            geo.Beam("Painting bulb wire", new Vector3(GoalSnackBar.transform.position.x, MezzanineY + 3.53f, frontZ - .72f),
                new Vector3(GoalSnackBar.transform.position.x, AnnexEave - .6f, frontZ - .72f), .025f, Art.Rubber);
            // The bench sits to the side of the shutter so the painting is seen
            // unobstructed from the aisle, the way a waiting seat would be.
            var bench = Art.Place("Banco", props, new Vector3(GoalSnackBar.transform.position.x + 3.4f, 0f, frontZ - 5.4f),
                new Vector3(-1f, 0f, .25f), 0f, MezzanineY, new Color(.13f, .19f, .28f));
            if (bench != null) { bench.name = "Bench facing the painting"; BenchCount++; ModelsPlaced++; }
        }
    }
}
