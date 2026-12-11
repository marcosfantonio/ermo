using UnityEngine;

namespace Ermo
{
    public sealed partial class RodoviariaWorld
    {
        // Back-of-house block attached to the east side of the food court. It
        // is deliberately lower, flatter and grubbier than the wing: a service
        // spine with storage rooms, a defunct kitchen, a loading dock and, at
        // the far end, the forgotten staff canteen that holds the painting.
        private void BuildAnnex()
        {
            float cx = (AnnexWest + AnnexEast) * .5f;
            float cz = (AnnexSouth + AnnexNorth) * .5f;
            float width = AnnexEast - AnnexWest;
            float depth = AnnexNorth - AnnexSouth;
            var wall = Tiled(Art.WallPlaster, "annex-wall", width, 14f, 3.1f);
            var slab = Tiled(Art.FloorPlatform, "annex-floor", width, depth, 2.6f);
            var roof = Tiled(Art.Roof, "annex-roof", width, depth, 4f);

            geo.Box("Annex floor", new Vector3(cx, MezzanineY - .3f, cz), new Vector3(width, .6f, depth), slab);
            geo.Box("Annex roof", new Vector3(cx, AnnexEave + .22f, cz), new Vector3(width, .44f, depth), roof);
            for (float z = AnnexSouth + 4f; z < AnnexNorth; z += 9f)
                geo.Beam("Annex roof beam", new Vector3(AnnexWest + .4f, AnnexEave - .35f, z),
                    new Vector3(AnnexEast - .4f, AnnexEave - .35f, z), .18f, Art.DarkMetal);
            for (int i = 0; i < 4; i++)
                geo.Box("Annex skylight", new Vector3(187f, AnnexEave + .02f, -28f + i * 48f),
                    new Vector3(7f, .08f, 30f), Art.SkylightGlow, false, false);
            // A dropped ceiling over the spine and the rooms turns the tall
            // warehouse shell into cramped service spaces; the dock and the
            // canteen stay open to the roof.
            geo.Box("Annex spine ceiling", new Vector3(161f, 12.92f, cz),
                new Vector3(12.4f, .14f, depth - 2f), Art.Ceiling, false, false);
            geo.Box("Annex room ceiling", new Vector3(188.6f, 12.92f, 38.5f),
                new Vector3(42.4f, .14f, 146f), Art.Ceiling, false, false);

            // Outer shell. The west side mirrors the two service doors already
            // cut into the food court wall.
            WallAlongZ("Annex west wall south", AnnexWest + .25f, AnnexSouth, 18f, MezzanineY, AnnexEave, wall, .5f);
            WallAlongZ("Annex west wall middle", AnnexWest + .25f, 24f, 92f, MezzanineY, AnnexEave, wall, .5f);
            WallAlongZ("Annex west wall north", AnnexWest + .25f, 98f, AnnexNorth, MezzanineY, AnnexEave, wall, .5f);
            geo.Box("Annex west header south", new Vector3(AnnexWest + .25f, 15f, 21f),
                new Vector3(.5f, 8.4f, 6f), wall, false);
            geo.Box("Annex west header north", new Vector3(AnnexWest + .25f, 15f, 95f),
                new Vector3(.5f, 8.4f, 6f), wall, false);
            WallAlongZ("Annex east wall", AnnexEast - .25f, AnnexSouth, AnnexNorth, MezzanineY, AnnexEave, wall, .5f);
            WallAlongX("Annex south wall", AnnexSouth + .25f, AnnexWest, AnnexEast, MezzanineY, AnnexEave, wall, .5f);
            WallAlongX("Annex north wall", AnnexNorth - .25f, AnnexWest, AnnexEast, MezzanineY, AnnexEave, wall, .5f);

            // Faded concrete bands and pilasters keep the block from reading as
            // a plain box when seen from the platform side.
            foreach (float x in new[] { AnnexWest + .52f, AnnexEast - .52f })
                geo.Box("Annex wall band", new Vector3(x, 10.9f, cz), new Vector3(.06f, .55f, depth - 2f),
                    Art.WallBand, false);
            for (int i = 0; i < 8; i++)
                geo.Box("Annex pilaster", new Vector3(AnnexEast - .52f, 10.2f, AnnexSouth + 12f + i * 24f),
                    new Vector3(.5f, 6f, .6f), wall, false);

            BuildAnnexSpine(cx, cz, wall);
            BuildAnnexRooms(wall);
            BuildDock();
            BuildStaffCorridor();
        }

        private void BuildAnnexSpine(float cx, float cz, Material wall)
        {
            const float spineX = 167.4f;
            float[,] doors = { { -22f, -17f }, { 10f, 15f }, { 47f, 52f }, { 87f, 92f }, { 116f, 122f } };
            float cursor = AnnexSouth + .3f;
            for (int i = 0; i < doors.GetLength(0); i++)
            {
                WallAlongZ("Annex spine wall " + i, spineX, cursor, doors[i, 0], MezzanineY, AnnexEave, wall, .5f);
                // Header over the opening so the wall still reaches the roof.
                geo.Box("Annex spine header " + i, new Vector3(spineX, 14.9f,
                        (doors[i, 0] + doors[i, 1]) * .5f),
                    new Vector3(.5f, 8.6f, doors[i, 1] - doors[i, 0]), wall, false);
                cursor = doors[i, 1];
            }
            WallAlongZ("Annex spine wall end", spineX, cursor, AnnexNorth - .3f, MezzanineY, AnnexEave, wall, .5f);

            // Pipes and cable trays run the length of the spine, one of the few
            // dense details that makes the back of house feel maintained.
            foreach (float x in new[] { 159.4f, 160.1f, 165.6f })
            {
                geo.Beam("Annex pipe", new Vector3(x, AnnexEave - .75f, AnnexSouth + 2f),
                    new Vector3(x, AnnexEave - .75f, AnnexNorth - 2f), .11f, Art.Rust);
            }
            geo.Beam("Annex cable tray", new Vector3(157.4f, AnnexEave - 1.25f, AnnexSouth + 2f),
                new Vector3(157.4f, AnnexEave - 1.25f, AnnexNorth - 2f), .32f, Art.DarkMetal);

            // Door frames at the two links to the food court.
            foreach (float z in new[] { 21f, 95f })
            {
                foreach (float dz in new[] { -3f, 3f })
                    geo.Box("Service door jamb", new Vector3(AnnexWest + .05f, 9.1f, z + dz),
                        new Vector3(.9f, 3.8f, .22f), Art.DarkMetal, false);
                geo.Box("Service door lintel", new Vector3(AnnexWest + .05f, 10.85f, z),
                    new Vector3(.9f, .28f, 6.3f), Art.DarkMetal, false);
                geo.Box("Service door threshold", new Vector3(AnnexWest + .05f, MezzanineY + .03f, z),
                    new Vector3(1.2f, .06f, 6.1f), Art.Metal, false, false);
            }
            // One leaf left ajar at the north door, half blocking the light.
            var leaf = geo.Box("Service door leaf", new Vector3(AnnexWest + .75f, 9.05f, 92.6f),
                new Vector3(.10f, 3.5f, 2.7f), Art.Shutter, false);
            if (leaf != null) leaf.transform.rotation = Quaternion.Euler(0f, -28f, 0f);

            geo.Box("Service sign backing", new Vector3(AnnexWest - .18f, 9.9f, 95f),
                new Vector3(.18f, 1.05f, 5.4f), Art.DarkPaint, false);
            Signs.PlateWidth(props, "Portao 3 sign", "PORTAO 3  /  SERVICO", new Vector3(AnnexWest - .28f, 9.9f, 95f),
                Vector3.left, 4.9f, new Color(.90f, .85f, .63f), new Color(.09f, .21f, .15f));

            // Lighting: tubes and a few failing bulbs down the spine.
            for (int i = 0; i < 12; i++)
            {
                float z = AnnexSouth + 8f + i * 16f;
                geo.Box("Annex spine tube", new Vector3(161f, 12.55f, z), new Vector3(2.4f, .08f, .22f),
                    Art.LightTube, false, false);
                if (i % 2 == 0)
                    AddPointLight("Annex spine light", new Vector3(161f, 11.9f, z),
                        new Color(.78f, .86f, .76f), 19f, 1.5f, i == 4);
            }
        }

        private void BuildAnnexRooms(Material wall)
        {
            // Cross walls divide the east side into storage, staff rooms, a dead
            // kitchen and maintenance. The dock and canteen are built separately.
            WallAlongX("Annex room wall depot", -5f, 167.4f, AnnexEast - .3f, MezzanineY, AnnexEave, wall, .5f);
            WallAlongX("Annex room wall locker", 34f, 167.4f, AnnexEast - .3f, MezzanineY, AnnexEave, wall, .5f);
            WallAlongX("Annex room wall kitchen", 74f, 167.4f, AnnexEast - .3f, MezzanineY, AnnexEave, wall, .5f);
            WallAlongX("Annex room wall maintenance", 112f, 167.4f, AnnexEast - .3f, MezzanineY, AnnexEave, wall, .5f);

            // Storage: shelving units and shrink-wrapped pallets.
            for (int i = 0; i < 4; i++)
            {
                float z = -32f + i * 6.4f;
                geo.Box("Storage shelf", new Vector3(196f, MezzanineY + 1.1f, z),
                    new Vector3(8f, 2.2f, .6f), Art.DarkMetal);
                for (int s = 0; s < 3; s++)
                    geo.Box("Storage shelf level", new Vector3(196f, MezzanineY + .45f + s * .68f, z + .05f),
                        new Vector3(7.7f, .06f, .72f), Art.Metal, false);
                geo.Box("Storage box", new Vector3(196f, MezzanineY + .32f, z + .1f),
                    new Vector3(1.2f, .55f, .55f), i % 2 == 0 ? Art.Wood : Art.Paper, false);
            }
            for (int i = 0; i < 6; i++)
            {
                var pallet = geo.Box("Annex pallet", new Vector3(174f + (i % 3) * 2.6f, MezzanineY + .18f, -29f + (i / 3) * 3.2f),
                    new Vector3(2.2f, 1.5f, 1.6f), i % 2 == 0 ? Art.Wood : Art.Cardboard, false);
                pallet.transform.rotation = Quaternion.Euler(0f, i * 9f, 0f);
            }

            // Locker room: two ranks of lockers, a bench and a staff notice.
            for (int i = 0; i < 9; i++)
            {
                float z = 1.6f + i * 3.2f;
                geo.Box("Staff locker", new Vector3(204.4f, MezzanineY + 1.05f, z),
                    new Vector3(.62f, 2.1f, 2.7f), Art.DarkMetal);
                geo.Box("Staff locker door", new Vector3(204.0f, MezzanineY + 1.05f, z),
                    new Vector3(.06f, 1.92f, 2.4f), Art.Metal, false);
                geo.Box("Staff locker vent", new Vector3(203.94f, MezzanineY + 1.72f, z),
                    new Vector3(.04f, .18f, .7f), Art.DarkPaint, false, false);
            }
            geo.Box("Locker room bench", new Vector3(199f, MezzanineY + .42f, 16f),
                new Vector3(1.0f, .16f, 9f), Art.Wood);
            foreach (float z in new[] { 12f, 20f })
                geo.Box("Locker bench leg", new Vector3(199f, MezzanineY + .2f, z),
                    new Vector3(.8f, .4f, .12f), Art.DarkMetal, false);
            AddPointLight("Locker room light", new Vector3(196f, 11.9f, 14f),
                new Color(.72f, .84f, .80f), 20f, 1.4f, true);

            // Dead kitchen: counters, a hood, a cold room door.
            geo.Box("Kitchen counter", new Vector3(184f, MezzanineY + .5f, 70f),
                new Vector3(20f, 1f, 1.2f), Art.Metal);
            for (int i = 0; i < 4; i++)
                geo.Box("Kitchen cabinet", new Vector3(176f + i * 4.8f, MezzanineY + .48f, 69.4f),
                    new Vector3(4.2f, .9f, .8f), Art.Metal, false);
            geo.Box("Kitchen hood", new Vector3(190f, MezzanineY + 3.4f, 69f),
                new Vector3(12f, .7f, 3f), Art.Metal, false);
            geo.Beam("Kitchen hood duct", new Vector3(190f, MezzanineY + 3.75f, 69f),
                new Vector3(190f, AnnexEave - .3f, 69f), .55f, Art.Metal);
            geo.Box("Cold room door", new Vector3(207f, MezzanineY + 1.15f, 61f),
                new Vector3(.2f, 2.3f, 4f), Art.Metal, false);
            geo.Box("Cold room handle", new Vector3(206.82f, MezzanineY + 1.1f, 60f),
                new Vector3(.08f, .5f, .12f), Art.DarkMetal, false, false);
            AddPointLight("Kitchen light", new Vector3(188f, 11.9f, 62f),
                new Color(.74f, .86f, .82f), 22f, 1.6f, true);

            // Maintenance: boiler, valves, tool bench.
            geo.Cylinder("Boiler", new Vector3(203f, MezzanineY + 1.8f, 100f), 1.5f, 3.6f, Art.Rust);
            geo.Cylinder("Boiler cap", new Vector3(203f, MezzanineY + 3.7f, 100f), 1.1f, .5f, Art.DarkMetal, false);
            foreach (float x in new[] { 174f, 178f })
                geo.Beam("Maintenance pipe", new Vector3(x, AnnexEave - .8f, 76f),
                    new Vector3(x, AnnexEave - .8f, 110f), .16f, Art.Rust);
            geo.Box("Maintenance bench", new Vector3(178f, MezzanineY + .5f, 108f),
                new Vector3(8f, 1f, 1.4f), Art.Wood);
            AddPointLight("Maintenance light", new Vector3(190f, 11.9f, 96f),
                new Color(.70f, .82f, .86f), 20f, 1.2f, true);
        }

        private void BuildDock()
        {
            // Loading dock at the north-east end of the service spine.
            geo.Box("Dock platform", new Vector3(190f, MezzanineY + .05f, 125f),
                new Vector3(38f, .1f, 24f), Art.Concrete, false);
            geo.Box("Dock roll door", new Vector3(AnnexEast - .42f, MezzanineY + 2.6f, 123f),
                new Vector3(.12f, 5.2f, 7.5f), Art.Shutter);
            for (int i = 0; i < 8; i++)
                geo.Box("Dock door seam", new Vector3(AnnexEast - .52f, MezzanineY + .5f + i * .62f, 123f),
                    new Vector3(.05f, .06f, 7.2f), Art.DarkMetal, false, false);
            geo.Box("Dock bumper", new Vector3(AnnexEast - .7f, MezzanineY + .55f, 118f),
                new Vector3(.5f, .5f, .5f), Art.Rubber, false);
            geo.Box("Dock bumper", new Vector3(AnnexEast - .7f, MezzanineY + .55f, 128f),
                new Vector3(.5f, .5f, .5f), Art.Rubber, false);
            for (int i = 0; i < 7; i++)
            {
                var crate = geo.Box("Dock crate", new Vector3(175f + (i % 4) * 2.4f, MezzanineY + .6f, 118f + (i / 4) * 2.6f),
                    new Vector3(2f, 1.2f, 2f), i % 2 == 0 ? Art.Wood : Art.Cardboard);
                crate.transform.rotation = Quaternion.Euler(0f, i * 17f, 0f);
            }
            geo.Box("Dock stack", new Vector3(180f, MezzanineY + 1.65f, 120f),
                new Vector3(1.8f, 1.8f, 1.7f), Art.Cardboard);
            geo.Box("Dock stack", new Vector3(182.1f, MezzanineY + 1.1f, 120.2f),
                new Vector3(1.5f, .8f, 1.4f), Art.Wood);
            // A dead forklift, simplified to the height of its forks and mast.
            var forklift = new GameObject("Dead forklift");
            forklift.transform.SetParent(props, false);
            forklift.transform.position = new Vector3(197f, MezzanineY, 130f);
            geo.Box("Forklift body", new Vector3(197f, MezzanineY + .75f, 130f), new Vector3(2.2f, 1.5f, 3f), Art.OrangePaint);
            geo.Box("Forklift mast", new Vector3(197f, MezzanineY + 1.9f, 131.8f), new Vector3(.35f, 3.4f, .35f), Art.DarkMetal, false);
            geo.Box("Forklift fork", new Vector3(197f, MezzanineY + .35f, 133.2f), new Vector3(.25f, .12f, 2.2f), Art.DarkMetal, false);
            AddPointLight("Dock light", new Vector3(190f, 12.2f, 126f),
                new Color(.76f, .84f, .92f), 26f, 2.4f, true);
            Signs.PlateWidth(props, "Dock sign", "DOCA  /  EXPEDIENTE", new Vector3(AnnexEast - .55f, 10.3f, 123f),
                Vector3.left, 6f, new Color(.90f, .85f, .64f), new Color(.10f, .18f, .14f));
        }

        private void BuildStaffCorridor()
        {
            // The canteen is behind the dock: a partition with a single door so
            // the bar is never visible from the main food court.
            const float partitionZ = 139f;
            WallAlongX("Canteen partition west", partitionZ, 167.6f, 188f, MezzanineY, AnnexEave, Art.WallPlaster, .5f);
            WallAlongX("Canteen partition east", partitionZ, 192f, AnnexEast - .3f, MezzanineY, AnnexEave, Art.WallPlaster, .5f);
            geo.Box("Canteen partition header", new Vector3(190f, 15f, partitionZ),
                new Vector3(4.2f, 8.4f, .5f), Art.WallPlaster, false);
            geo.Box("Canteen door frame", new Vector3(190f, 9.95f, partitionZ),
                new Vector3(4.2f, .22f, .62f), Art.DarkMetal, false);
            foreach (float x in new[] { 188f, 192f })
                geo.Box("Canteen door jamb", new Vector3(x, 9.55f, partitionZ),
                    new Vector3(.22f, 4.4f, .62f), Art.DarkMetal, false);

            // Peeling paint, a neutral room plate and one working strip light.
            // The room is not labelled as a canteen from the dock: until the
            // four seals are open it reads as another locked service room.
            geo.Box("Back room sign backing", new Vector3(190f, 12.35f, partitionZ - .38f),
                new Vector3(4.6f, .8f, .12f), Art.DarkPaint, false);
            Signs.PlateWidth(props, "Back room sign", "SALA TECNICA", new Vector3(190f, 12.35f, partitionZ - .46f),
                Vector3.back, 3.9f, new Color(.86f, .78f, .55f), new Color(.15f, .17f, .12f), true, .6f);
            geo.Box("Canteen seal backing", new Vector3(185.9f, MezzanineY + 2.75f, partitionZ - .38f),
                new Vector3(3.4f, .60f, .10f), Art.DarkPaint, false);
            Signs.PlateWidth(props, "Canteen seal sign", "ACESSO RESTRITO\n4 LACRES / 4 BILHETES",
                new Vector3(185.9f, MezzanineY + 2.75f, partitionZ - .45f), Vector3.back, 3.1f,
                new Color(.72f, .68f, .52f), new Color(.12f, .12f, .10f));
            // The rule is written on both sides of the doorway so the player
            // does not have to guess what the four padlocks are for.
            geo.Box("Canteen key backing", new Vector3(194.1f, MezzanineY + 2.75f, partitionZ - .38f),
                new Vector3(3.4f, .48f, .10f), Art.DarkPaint, false);
            Signs.PlateWidth(props, "Canteen key sign", "CADA BILHETE TEM UMA CHAVE",
                new Vector3(194.1f, MezzanineY + 2.75f, partitionZ - .45f), Vector3.back, 3.1f,
                new Color(.72f, .68f, .52f), new Color(.12f, .12f, .10f));
            geo.Box("Canteen strip", new Vector3(190f, 12.55f, 143f),
                new Vector3(3.2f, .07f, .2f), Art.LightTube, false, false);
            AddPointLight("Canteen room light", new Vector3(190f, 11.8f, 144f),
                new Color(.86f, .82f, .62f), 14f, .9f, true);

            // The canteen door is a real barrier: two steel leaves across the
            // only opening, chained with four padlocks. Each clue note carries
            // one key, so the door cannot open until all four are in hand.
            var doorObject = new GameObject("Canteen sealed door");
            doorObject.transform.SetParent(props, false);
            var door = doorObject.AddComponent<RodoviariaSealedDoor>();
            door.World = this;

            var leftLeaf = geo.Box("Canteen gate left", new Vector3(189.025f, MezzanineY + 2.275f, partitionZ),
                new Vector3(2.05f, 4.55f, .14f), Art.Shutter, true, true, doorObject.transform);
            var rightLeaf = geo.Box("Canteen gate right", new Vector3(190.975f, MezzanineY + 2.275f, partitionZ),
                new Vector3(2.05f, 4.55f, .14f), Art.Shutter, true, true, doorObject.transform);

            var sealRig = new GameObject("Canteen seal rig");
            sealRig.transform.SetParent(doorObject.transform, false);
            sealRig.transform.position = new Vector3(190f, MezzanineY + 1.25f, partitionZ - .13f);
            var chain = geo.Box("Seal chain", sealRig.transform.position,
                new Vector3(3.75f, .04f, .04f), Art.DarkMetal, false, true, sealRig.transform);
            chain.transform.localPosition = Vector3.zero;
            var padlocks = new GameObject[4];
            for (int i = 0; i < padlocks.Length; i++)
            {
                var lockObject = new GameObject("Lacre " + (i + 1));
                lockObject.transform.SetParent(sealRig.transform, false);
                lockObject.transform.localPosition = new Vector3(-1.32f + i * .88f, -.12f, .03f);
                var body = geo.Box("Padlock body", lockObject.transform.position,
                    new Vector3(.16f, .20f, .07f), Art.DarkMetal, false, true, lockObject.transform);
                body.transform.localPosition = Vector3.zero;
                var shackle = geo.Box("Padlock shackle", lockObject.transform.position,
                    new Vector3(.11f, .10f, .04f), Art.Metal, false, true, lockObject.transform);
                shackle.transform.localPosition = new Vector3(0f, .13f, 0f);
                padlocks[i] = lockObject;
            }
            // A warm line under the leaves would be ideal, but the pixel
            // dither turns a one-pixel emissive strip into an RGB tear; the
            // lit room is revealed only when the leaves slide away.
            door.Configure(leftLeaf.transform, rightLeaf.transform, padlocks, sealRig);
            CanteenDoor = door;

            // Crates stacked just inside the dock door keep the canteen hidden
            // until the player actually turns into the room.
            geo.Box("Canteen screening crates", new Vector3(185f, MezzanineY + .75f, 137f),
                new Vector3(3.8f, 1.5f, 1.6f), Art.Wood);
            geo.Box("Canteen screening crates", new Vector3(186f, MezzanineY + 1.9f, 137.2f),
                new Vector3(2.4f, .8f, 1.2f), Art.Cardboard);

            // The staff canteen itself. It is the thirteenth closed bar and the
            // only one that carries the painting, but it is tucked behind the
            // loading dock and never visible from the food court.
            GoalSnackBar = PlaceSnackBar(new Vector3(190f, 0f, 153.4f), Vector3.back, 12, true, CanteenStyle);
            geo.Box("Canteen serving counter", new Vector3(171f, MezzanineY + .55f, 151f),
                new Vector3(1.1f, 1.1f, 9f), Art.Wood);
            geo.Box("Canteen counter top", new Vector3(171f, MezzanineY + 1.12f, 151f),
                new Vector3(1.3f, .08f, 9.2f), Art.Metal, false);
            for (int i = 0; i < 3; i++)
            {
                float z = 146f + i * 4f;
                geo.Cylinder("Canteen stool", new Vector3(175.5f, MezzanineY + .42f, z), .22f, .08f, Art.DarkMetal, false);
                geo.Cylinder("Canteen stool leg", new Vector3(175.5f, MezzanineY + .21f, z), .05f, .42f, Art.DarkMetal, false);
            }
            geo.Box("Canteen table", new Vector3(203f, MezzanineY + .74f, 147f),
                new Vector3(5.5f, .08f, 1.3f), Art.Wood);
            foreach (float x in new[] { 201f, 205f })
                geo.Box("Canteen table leg", new Vector3(x, MezzanineY + .37f, 147f),
                    new Vector3(.10f, .74f, 1.1f), Art.DarkMetal, false);
            Signs.PlateWidth(props, "Canteen rule", "FUNCIONARIOS  /  NAO SERVIR",
                new Vector3(AnnexEast - .55f, 10.4f, 150f), Vector3.left, 4.6f,
                new Color(.78f, .74f, .58f), new Color(.18f, .15f, .10f), true, .5f);
        }
    }
}
