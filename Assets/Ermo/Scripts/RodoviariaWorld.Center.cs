using UnityEngine;

namespace Ermo
{
    public sealed partial class RodoviariaWorld
    {
        // The middle of the nave is where the terminal stops feeling like an
        // empty shed: a round information desk, heavy square columns, planted
        // islands, a closed newsstand and two hanging wayfinding boards.
        private void BuildCenter()
        {
            BuildInfoKiosk();
            BuildNaveColumns();
            BuildPlantIslands();
            BuildHallKiosks();
            BuildHallWayfinding();
            BuildMezzanineShops();
            BuildMezzanineDetails();
        }

        private void BuildMezzanineDetails()
        {
            // Lockers along the south wall, a closed cafe counter and two
            // benches that face the hall. This is the first place the player
            // stands, so it needs to feel used rather than empty.
            for (int i = 0; i < 12; i++)
            {
                float x = -31f + i * 5.2f;
                geo.Box("Locker body", new Vector3(x, MezzanineY + 1.05f, -114.25f),
                    new Vector3(4.6f, 2.1f, .55f), Art.DarkMetal);
                geo.Box("Locker door", new Vector3(x, MezzanineY + 1.05f, -113.95f),
                    new Vector3(4.3f, 1.9f, .06f), Art.Metal, false);
                geo.Box("Locker handle", new Vector3(x + 1.8f, MezzanineY + 1.05f, -113.88f),
                    new Vector3(.08f, .34f, .05f), Art.DarkPaint, false, false);
            }
            geo.Box("Locker top", new Vector3(0f, MezzanineY + 2.15f, -114.25f),
                new Vector3(62f, .12f, .62f), Art.Concrete, false);
            Signs.PlateWidth(props, "Locker sign", "GUARDA-VOLUMES",
                new Vector3(0f, MezzanineY + 2.55f, -114.15f), Vector3.forward, 5.4f,
                new Color(.86f, .82f, .66f), new Color(.08f, .17f, .13f));

            // Cafe counter on the west side of the mezzanine.
            float cx = -44f;
            geo.Box("Cafe counter", new Vector3(cx, MezzanineY + .55f, -108.5f),
                new Vector3(7.2f, 1.1f, 1.1f), Art.Wood);
            geo.Box("Cafe counter top", new Vector3(cx, MezzanineY + 1.13f, -108.5f),
                new Vector3(7.5f, .08f, 1.3f), Art.WhitePaint);
            geo.Box("Cafe back bar", new Vector3(cx, MezzanineY + 1.3f, -113.4f),
                new Vector3(7.4f, 2.6f, .5f), Art.Wood);
            for (int i = 0; i < 5; i++)
                geo.Cylinder("Cafe stool", new Vector3(cx - 3f + i * 1.5f, MezzanineY + .45f, -106.9f),
                    .28f, .9f, Art.DarkMetal);
            geo.Box("Cafe shutter", new Vector3(cx, MezzanineY + 1.95f, -113.1f),
                new Vector3(6.8f, 1.2f, .08f), Art.Shutter, false);
            Signs.Plate(props, "Cafe sign", "CAFE", new Vector3(cx, MezzanineY + 2.9f, -113.05f),
                Vector3.forward, .44f, new Color(.90f, .86f, .68f), new Color(.36f, .09f, .06f));
            AddPointLight("Cafe counter light", new Vector3(cx, MezzanineY + 2.6f, -108f),
                new Color(1f, .80f, .52f), 8f, 1.2f);

            foreach (float x in new[] { -16f, 16f })
            {
                var bench = Art.Place("Banco", props, new Vector3(x, 0f, -105f), Vector3.forward, 0f, MezzanineY,
                    new Color(.13f, .19f, .28f));
                if (bench != null) { bench.name = "Mezzanine bench"; BenchCount++; ModelsPlaced++; }
            }
            // Seats right at the rail, where someone would wait and watch the
            // hall. They also give the opening view a foreground of scale.
            foreach (float x in new[] { -9.5f, 9.5f })
            {
                var bench = Art.Place("Banco", props, new Vector3(x, 0f, -102.6f), Vector3.forward, 0f, MezzanineY,
                    new Color(.13f, .19f, .28f));
                if (bench != null) { bench.name = "Rail bench"; BenchCount++; ModelsPlaced++; }
            }
            // Tactile strip along the mezzanine edge.
            geo.Box("Mezzanine tactile strip", new Vector3(0f, MezzanineY + .012f, -99.55f),
                new Vector3(148f, .02f, .32f), Art.SafetyYellow, false, false);

            // One hanging board over the ring, facing the spawn point.
            geo.Box("Ring wayfinding backing", new Vector3(0f, 10.55f, -94.5f), new Vector3(7.6f, .92f, .14f),
                Art.DarkPaint, false);
            Signs.PlateWidth(props, "Ring wayfinding", "PLATAFORMAS  >", new Vector3(0f, 10.55f, -94.59f),
                Vector3.back, 7.1f, new Color(.90f, .86f, .68f), new Color(.07f, .16f, .13f), true, 1.1f);
            foreach (float x in new[] { -3f, 3f })
                geo.Beam("Ring wayfinding wire", new Vector3(x, 11.05f, -94.5f),
                    new Vector3(x, RoofHeight(x) - .6f, -94.5f), .028f, Art.DarkMetal);
            // A suitcase and a newspaper left where someone waited too long.
            var caseObject = geo.Box("Abandoned suitcase", new Vector3(-9f, MezzanineY + .35f, -107.5f),
                new Vector3(.7f, .7f, .45f), Art.Rubber);
            caseObject.transform.rotation = Quaternion.Euler(0f, 24f, 0f);
            var paper = geo.Box("Newspaper", new Vector3(10f, MezzanineY + .01f, -108.5f),
                new Vector3(.7f, .01f, .5f), Art.Paper, false, false);
            paper.transform.rotation = Quaternion.Euler(0f, -31f, 0f);
        }

        private void BuildInfoKiosk()
        {
            Vector3 center = new Vector3(0f, 0f, -45f);
            const int sides = 8;
            const float radius = 3.4f;
            for (int i = 0; i < sides; i++)
            {
                float angle = (i + .5f) * Mathf.PI * 2f / sides;
                float sideLength = 2f * radius * Mathf.Sin(Mathf.PI / sides);
                var position = center + new Vector3(Mathf.Cos(angle) * radius, .55f, Mathf.Sin(angle) * radius);
                var rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg + 90f, 0f);
                geo.Box("Information counter", position, new Vector3(sideLength, 1.1f, .5f),
                    Art.Wood, rotation);
                geo.Box("Information counter top", position + Vector3.up * .58f,
                    new Vector3(sideLength + .1f, .08f, .68f), Art.WhitePaint, rotation);
            }
            // A low ring of drawers and a dark base make the desk read as a
            // piece of joinery rather than a stack of boxes.
            geo.Cylinder("Information base", center + Vector3.up * .18f, radius - .25f, .36f, Art.DarkPaint, false);
            for (int i = 0; i < 4; i++)
            {
                float angle = (i + .5f) * Mathf.PI * .5f;
                var post = center + new Vector3(Mathf.Cos(angle) * 3.9f, 2.2f, Mathf.Sin(angle) * 3.9f);
                geo.Cylinder("Information post", post, .13f, 4.4f, Art.DarkMetal, true);
            }
            geo.Cylinder("Information canopy", center + Vector3.up * 4.55f, 4.6f, .22f, Art.DarkMetal, false);
            geo.Cylinder("Information canopy rim", center + Vector3.up * 4.40f, 4.66f, .10f, Art.DarkMetal, false);
            AddPointLight("Information desk light", center + Vector3.up * 3.7f,
                new Color(1f, .86f, .60f), 9f, 1.1f);
            Signs.PlateWidth(props, "Information sign", "INFORMACOES",
                center + new Vector3(0f, 3.55f, -4.25f), Vector3.back, 3.6f,
                new Color(.90f, .86f, .68f), new Color(.07f, .16f, .13f), true, .8f);
            geo.Box("Information sign backing", center + new Vector3(0f, 3.55f, -4.19f),
                new Vector3(3.9f, .78f, .10f), Art.DarkPaint, false);
            foreach (float x in new[] { -1.5f, 1.5f })
                geo.Beam("Information sign wire", center + new Vector3(x, 3.9f, -4.19f),
                    center + new Vector3(x, 4.42f, -4.19f), .025f, Art.DarkMetal);

            // Queue rails, mostly straightened, one knocked over.
            for (int i = 0; i < 6; i++)
            {
                float z = -36.5f + i * 3.2f;
                foreach (float x in new[] { -5.5f, 5.5f })
                {
                    geo.Cylinder("Queue post", new Vector3(x, .5f, z), .05f, 1f, Art.Metal, false);
                    geo.Cylinder("Queue base", new Vector3(x, .03f, z), .22f, .06f, Art.DarkMetal, false);
                }
                if (i < 5)
                    geo.Beam("Queue belt", new Vector3(-5.5f, .92f, z), new Vector3(-5.5f, .92f, z + 3.2f),
                        .03f, Art.DarkMetal);
            }
            var fallen = geo.Beam("Fallen queue rail", new Vector3(5.5f, .12f, -33f),
                new Vector3(5.5f, .12f, -27f), .05f, Art.Metal);
            if (fallen != null) fallen.transform.rotation *= Quaternion.Euler(0f, 0f, 12f);
        }

        private void BuildNaveColumns()
        {
            foreach (float z in new[] { -78f, -18f })
            {
                foreach (float x in new[] { -26f, 26f })
                {
                    geo.Box("Nave column", new Vector3(x, 10f, z), new Vector3(1.6f, 20f, 1.6f), Art.Concrete);
                    geo.Box("Nave column band", new Vector3(x, 2.6f, z), new Vector3(1.75f, .55f, 1.75f),
                        Art.OrangePaint, false);
                    geo.Box("Nave column foot", new Vector3(x, .2f, z), new Vector3(2.1f, .4f, 2.1f), Art.Concrete);
                    geo.Box("Nave column capital", new Vector3(x, 19.4f, z), new Vector3(2.2f, .5f, 2.2f),
                        Art.DarkMetal, false);
                }
            }
        }

        private void BuildPlantIslands()
        {
            for (int i = 0; i < 6; i++)
            {
                float z = -90f + i * 20f;
                foreach (float side in new[] { -1f, 1f })
                {
                    float x = side * 40f;
                    geo.Box("Planter kerb", new Vector3(x, .18f, z), new Vector3(3.6f, .36f, 2.4f), Art.Concrete);
                    geo.Box("Planter soil", new Vector3(x, .38f, z), new Vector3(3.2f, .1f, 2f), Art.Wood, false);
                    var plant = Art.Place("Planta", props, new Vector3(x, 0f, z), Vector3.forward, 0f, .4f);
                    if (plant != null) ModelsPlaced++;
                    if (i % 2 == 0)
                    {
                        var bench = Art.Place("Banco", props, new Vector3(x + side * 3.1f, 0f, z), Vector3.forward,
                            0f, 0f, new Color(.15f, .29f, .55f));
                        if (bench != null) { bench.name = "Planter bench"; BenchCount++; ModelsPlaced++; }
                    }
                }
            }
        }

        private void BuildHallKiosks()
        {
            // A shuttered newsstand on the west side and a flower stall on the
            // east. Both are closed; both keep the middle of the hall alive.
            BuildFloorKiosk(new Vector3(-50f, 0f, -28f), Vector3.right, "BANCA", 0);
            BuildFloorKiosk(new Vector3(50f, 0f, -28f), Vector3.left, "FLORES", 1);
        }

        private void BuildFloorKiosk(Vector3 center, Vector3 front, string name, int variant)
        {
            Vector3 right = Vector3.Cross(Vector3.up, front).normalized;
            float width = 6.4f, depth = 4.2f;
            var rotation = Quaternion.LookRotation(front);
            geo.Box(name + " body", center + Vector3.up * 1.65f, new Vector3(width, 3.3f, depth),
                Tiled(Art.WallPlaster, "kiosk", 6f, 3f, 2f), rotation);
            geo.Box(name + " shutter", center + front * (depth * .5f + .04f) + Vector3.up * 1.35f,
                new Vector3(width - .5f, 2.35f, .08f), Art.Shutter, rotation);
            for (int i = 0; i < 6; i++)
                geo.Box(name + " seam", center + front * (depth * .5f + .09f) + Vector3.up * (.4f + i * .38f),
                    new Vector3(width - .6f, .03f, .02f), Art.DarkMetal, rotation, false, false);
            geo.Box(name + " band", center + front * (depth * .5f + .06f) + Vector3.up * 3.15f,
                new Vector3(width, .62f, .16f), variant == 0 ? Art.RedPaint : Art.GreenPaint, rotation);
            geo.Box(name + " awning", center + front * (depth * .5f + .55f) + Vector3.up * 3.62f,
                new Vector3(width + .6f, .12f, 1.3f), Art.DarkMetal, rotation);
            Signs.Plate(props, name + " sign", name,
                center + front * (depth * .5f + .15f) + Vector3.up * 3.15f, front, .46f,
                new Color(.90f, .86f, .68f), variant == 0 ? new Color(.36f, .09f, .06f) : new Color(.07f, .21f, .14f));
            geo.Cylinder(name + " bin", center + front * (depth * .5f + 1.6f) + right * 2.1f + Vector3.up * .45f,
                .28f, .9f, Art.DarkMetal);
            if (variant == 1)
                for (int i = 0; i < 4; i++)
                    Art.Place("Planta", props, center + front * (depth * .5f + 1.4f) - right * (1.8f + i * .8f),
                        front, 0f, 0f);
        }

        private void BuildHallWayfinding()
        {
            foreach (float z in new[] { -20f, 6f })
            {
                bool platforms = z < 0f;
                string text = platforms ? "PLATAFORMAS  >" : "<  SAIDA";
                geo.Box("Hanging sign backing", new Vector3(0f, 8.8f, z), new Vector3(8.6f, 1.2f, .14f),
                    Art.DarkPaint, false);
                Signs.PlateWidth(props, "Hanging wayfinding", text, new Vector3(0f, 8.8f, z - .09f),
                    Vector3.back, 8.1f, new Color(.90f, .86f, .68f), new Color(.07f, .16f, .13f), true, 1.2f);
                foreach (float x in new[] { -3.4f, 3.4f })
                    geo.Beam("Hanging sign wire", new Vector3(x, 9.4f, z), new Vector3(x, RoofHeight(x) - .6f, z),
                        .028f, Art.DarkMetal);
            }
            // A floor medallion under the information desk gives the nave a
            // centre and a scale reference from the mezzanine.
            geo.Cylinder("Floor medallion outer", new Vector3(0f, .012f, -45f), 11f, .02f, Art.DarkPaint, false);
            geo.Cylinder("Floor medallion ring", new Vector3(0f, .02f, -45f), 10.4f, .02f, Art.FloorTerrazzo, false);
            geo.Cylinder("Floor medallion inner", new Vector3(0f, .028f, -45f), 8.9f, .02f, Art.WallBand, false);
            geo.Cylinder("Floor medallion centre", new Vector3(0f, .036f, -45f), 8.3f, .02f, Art.FloorTile, false);
        }

        private void BuildMezzanineShops()
        {
            // Small closed units along the outer edge of the east and west
            // mezzanines. They explain why the ring exists.
            string[] names = { "BANCA", "CAFE", "LOTERIAS", "ACHADOS" };
            for (int i = 0; i < 4; i++)
            {
                float z = -98f + i * 20f;
                foreach (float side in new[] { -1f, 1f })
                {
                    float x = side * (HallEast - .35f);
                    Vector3 facing = side > 0 ? Vector3.left : Vector3.right;
                    geo.Box("Mezzanine shop shutter", new Vector3(x, MezzanineY + 1.6f, z),
                        new Vector3(.12f, 3.2f, 7.2f), Art.Shutter, false);
                    for (int s = 0; s < 8; s++)
                        geo.Box("Mezzanine shop seam", new Vector3(x - side * .07f, MezzanineY + .4f + s * .38f, z),
                            new Vector3(.02f, .035f, 7.1f), Art.DarkMetal, false, false);
                    geo.Box("Mezzanine shop band", new Vector3(x - side * .04f, MezzanineY + 3.5f, z),
                        new Vector3(.20f, .7f, 7.6f), PaintFor(i + (side > 0 ? 1 : 0)), false);
                    Signs.Plate(props, "Mezzanine shop sign", names[i],
                        new Vector3(x - side * .17f, MezzanineY + 3.5f, z), facing, .42f,
                        new Color(.88f, .84f, .68f), BandColor(i + (side > 0 ? 1 : 0)));
                    geo.Box("Mezzanine shop awning", new Vector3(x - side * .75f, MezzanineY + 4.0f, z),
                        new Vector3(1.5f, .10f, 7.7f), Art.DarkMetal, false);
                }
            }
        }
    }
}
