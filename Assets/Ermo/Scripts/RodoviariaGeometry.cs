using System.Collections.Generic;
using UnityEngine;

namespace Ermo
{
    // Shared primitive vocabulary for the terminal. Every helper parents into
    // the supplied root so the completed architecture can be static-batched.
    public sealed class RodoviariaGeometry
    {
        public Transform Structure { get; }
        public Transform Props { get; }
        public Transform Models { get; }
        public Transform Lights { get; }
        private readonly RodoviariaAssets art;
        private readonly List<Object> owned = new List<Object>();

        public RodoviariaGeometry(RodoviariaAssets assets, Transform structure, Transform props, Transform models, Transform lights)
        {
            art = assets; Structure = structure; Props = props; Models = models; Lights = lights;
        }

        public GameObject Box(string name, Vector3 center, Vector3 size, Material material, bool collider = true,
            bool shadows = true, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent != null ? parent : Structure, false);
            go.transform.position = center;
            go.transform.localScale = size;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On
                : UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public GameObject Box(string name, Vector3 center, Vector3 size, Material material, Quaternion rotation,
            bool collider = true, bool shadows = true)
        {
            var go = Box(name, center, size, material, collider, shadows);
            go.transform.rotation = rotation;
            return go;
        }

        public GameObject Barrier(string name, Vector3 center, Vector3 size, Quaternion rotation = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Structure, false);
            go.transform.position = center;
            if (rotation != default) go.transform.rotation = rotation;
            go.AddComponent<BoxCollider>().size = Vector3.one;
            go.transform.localScale = size;
            return go;
        }

        public GameObject Cylinder(string name, Vector3 center, float radius, float height, Material material,
            bool collider = true, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent != null ? parent : Structure, false);
            go.transform.position = center;
            go.transform.localScale = new Vector3(radius * 2, height * .5f, radius * 2);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (collider) go.GetComponent<Collider>().isTrigger = false;
            else Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public GameObject Beam(string name, Vector3 a, Vector3 b, float thickness, Material material,
            Transform parent = null, bool collider = false)
        {
            Vector3 delta = b - a;
            if (delta.sqrMagnitude < .0001f) return null;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent != null ? parent : Structure, false);
            go.transform.rotation = Quaternion.LookRotation(delta,
                Mathf.Abs(delta.normalized.y) > .98f ? Vector3.right : Vector3.up);
            go.transform.position = (a + b) * .5f;
            go.transform.localScale = new Vector3(thickness, thickness, delta.magnitude);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public GameObject Slab(string name, Vector3 a, Vector3 b, float width, float thickness, Material material,
            bool collider = false)
        {
            Vector3 delta = b - a;
            var rotation = Quaternion.LookRotation(delta, Vector3.up);
            Vector3 up = rotation * Vector3.up;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(Structure, false);
            go.transform.rotation = rotation;
            go.transform.position = (a + b) * .5f - up * (thickness * .5f);
            go.transform.localScale = new Vector3(width, thickness, delta.magnitude);
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public void Railing(Vector3 a, Vector3 b, float height, Material material, float spacing = 3.2f)
        {
            Vector3 delta = b - a;
            float length = delta.magnitude;
            if (length < .1f) return;
            Vector3 direction = delta / length;
            int count = Mathf.Max(1, Mathf.CeilToInt(length / spacing));
            for (int i = 0; i <= count; i++)
            {
                Vector3 point = Vector3.Lerp(a, b, i / (float)count);
                Beam("Railing post", point, point + Vector3.up * height, .055f, material);
            }
            Beam("Railing top", a + Vector3.up * height, b + Vector3.up * height, .075f, material);
            Beam("Railing mid", a + Vector3.up * (height * .55f), b + Vector3.up * (height * .55f), .04f, material);
            Beam("Railing low", a + Vector3.up * (height * .16f), b + Vector3.up * (height * .16f), .035f, material);
            Vector3 center = (a + b) * .5f + Vector3.up * (height * .5f);
            var rotation = Quaternion.LookRotation(delta, Vector3.up);
            Barrier("Railing barrier", center, new Vector3(.12f, height, length), rotation);
        }

        // Inclined stair flight. Starts at the high edge and descends toward +Z.
        // The visible treads are decorative: the player walks on one smooth
        // ramp collider underneath them. Character-controller step handling is
        // unreliable at exactly stepOffset height, and a single ramp removes
        // the snagging and the "invisible wall" at the bottom of the flight.
        public void StairFlight(string name, Vector3 topCenter, float runLength, float width, float rise,
            int steps, Material tread, Material stringer)
        {
            Vector3 direction = Vector3.forward;
            float stepRun = runLength / steps, stepRise = rise / steps;
            for (int i = 0; i < steps; i++)
            {
                // stepTop is an absolute height, so it must replace the y of
                // topCenter instead of being added to it. Adding it used to
                // lift the visible treads a full mezzanine above the ramp.
                float stepTop = topCenter.y - i * stepRise;
                Vector3 center = topCenter + direction * (stepRun * (i + .5f));
                center.y = stepTop - stepRise * .5f;
                Box(name + " tread", center, new Vector3(width, stepRise, stepRun + .01f), tread, false);
            }
            // One walkable slope, flush with the mezzanine at the top and with
            // the floor at the bottom. Thickness keeps the underside solid.
            Vector3 top = topCenter;
            Vector3 bottom = topCenter + direction * runLength - Vector3.up * rise;
            Slab(name + " ramp", top, bottom, width, .5f, stringer, true);
            // A short flat apron at each end avoids a lip where the ramp meets
            // the floors. It sits a few centimetres *below* the walkable
            // surface: with its top flush with the floor/mezzanine the dark
            // stringer and the floor fight for the same depth and the ground
            // flashes black (z-fighting). The floor itself already supports
            // the joint, so the apron only needs to be hidden underneath.
            Box(name + " top landing", topCenter + direction * -.6f + Vector3.down * .30f,
                new Vector3(width, .5f, 1.3f), stringer);
            Box(name + " bottom landing", bottom + direction * .6f + Vector3.down * .30f,
                new Vector3(width, .5f, 1.3f), stringer);
            Railing(topCenter + Vector3.left * (width * .5f), topCenter + Vector3.left * (width * .5f) + direction * runLength - Vector3.up * rise,
                1.05f, stringer, 2.4f);
            Railing(topCenter + Vector3.right * (width * .5f), topCenter + Vector3.right * (width * .5f) + direction * runLength - Vector3.up * rise,
                1.05f, stringer, 2.4f);
        }

        public void Escalator(string name, Vector3 topCenter, float runLength, float width, float rise, Material metal, Material glass)
        {
            Vector3 bottom = topCenter + Vector3.forward * runLength - Vector3.up * rise;
            Slab(name + " ramp", topCenter, bottom, width, .5f, metal, true);
            for (int i = 1; i < 26; i++)
            {
                float t = i / 26f;
                Vector3 point = Vector3.Lerp(topCenter, bottom, t);
                Box(name + " step", point + Vector3.up * .03f, new Vector3(width - .2f, .05f, .34f), metal, false);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 offset = Vector3.right * (width * .5f * s);
                Beam(name + " handrail", topCenter + offset + Vector3.up * 1.05f,
                    bottom + offset + Vector3.up * 1.05f, .10f, metal);
                Beam(name + " balustrade", topCenter + offset, bottom + offset, .16f, glass);
                Vector3 mid = (topCenter + bottom) * .5f + offset + Vector3.up * .55f;
                var rotation = Quaternion.LookRotation(bottom - topCenter, Vector3.up);
                Barrier(name + " barrier", mid, new Vector3(.12f, 1.15f, Vector3.Distance(topCenter, bottom)), rotation);
            }
        }

        public void Dispose()
        {
            foreach (var item in owned) if (item != null) Object.Destroy(item);
            owned.Clear();
        }
    }
}
