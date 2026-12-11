using System;
using UnityEngine;

namespace Ermo
{
    // All terminal sound is generated: a fluorescent hum, the low room tone,
    // a PA chime without words, distant air brakes and cement footsteps. No
    // music, no narration. The phase should sound like a building at rest.
    public sealed class RodoviariaAudio : MonoBehaviour
    {
        public AudioSource Hum { get; private set; }
        public AudioSource Room { get; private set; }
        public AudioSource Footsteps { get; private set; }
        public bool HasClips => settings != null && settings.cementStepClip != null &&
                                humClip != null && roomClip != null && brakeClip != null && chimeClip != null;

        private FirstPersonWalker walker;
        private WorldSettings settings;
        private RodoviariaWorld world;
        private readonly StepCadence cadence = new StepCadence();
        private Vector3 previousPosition;
        private System.Random variation;
        private bool leftFoot;
        private float nextChime, nextBrake;
        private AudioClip humClip, roomClip, brakeClip, chimeClip, completionClip;
        private AudioSource chimeSource, completionSource;
        private AudioSource[] platformSources;
        private bool completionPlayed;
        private float completedFade = 1f;

        public void Initialize(FirstPersonWalker player, WorldSettings config, RodoviariaWorld busStation)
        {
            walker = player;
            settings = config;
            world = busStation;
            variation = new System.Random(941);
            previousPosition = transform.position;
            humClip = Loop("Fluorescent hum", 4f, HumSample);
            roomClip = Loop("Empty hall", 6f, RoomSample);
            brakeClip = OneShot("Distant air brakes", 2.4f, BrakeSample);
            chimeClip = OneShot("Terminal chime", 2.2f, ChimeSample);
            completionClip = OneShot("Painting tone", 5.5f, CompletionSample);

            Hum = CreateSource("Fluorescent hum", humClip, true, .12f);
            Room = CreateSource("Hall room tone", roomClip, true, .075f);
            Footsteps = CreateSource("Footsteps", null, false, 1f);
            Footsteps.spatialBlend = 0f;
            chimeSource = CreateSource("PA chime", chimeClip, false, 1f);
            chimeSource.spatialBlend = 0f;
            completionSource = CreateSource("Painting tone", completionClip, false, 1f);
            completionSource.spatialBlend = 0f;

            platformSources = new AudioSource[3];
            for (int i = 0; i < platformSources.Length; i++)
            {
                var source = new GameObject("Distant bus " + (i + 1)).AddComponent<AudioSource>();
                source.transform.SetParent(transform, false);
                source.playOnAwake = false;
                source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.minDistance = 10f;
                source.maxDistance = 170f;
                source.volume = 1f;
                source.clip = brakeClip;
                platformSources[i] = source;
            }
            nextChime = Time.time + 18f;
            nextBrake = Time.time + 9f;
            if (Hum.clip != null) Hum.Play();
            if (Room.clip != null) Room.Play();
        }

        private AudioSource CreateSource(string name, AudioClip clip, bool loop, float volume)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.clip = clip;
            source.volume = volume;
            return source;
        }

        private void LateUpdate()
        {
            if (settings == null || walker == null || Hum == null || Room == null || chimeSource == null) return;
            float master = Mathf.Clamp01(settings.audioVolume);
            float target = world != null && world.Completed ? .18f : 1f;
            completedFade = Mathf.MoveTowards(completedFade, target, Time.deltaTime * .22f);

            if (world != null && world.Completed && !completionPlayed)
            {
                completionPlayed = true;
                if (completionSource != null) completionSource.PlayOneShot(completionClip, .34f * master);
            }
            Hum.volume = .12f * master * completedFade;
            Room.volume = .075f * master * completedFade;

            Vector3 delta = transform.position - previousPosition;
            previousPosition = transform.position;
            float distance = new Vector2(delta.x, delta.z).magnitude;
            if (walker.MenuOpen && Footsteps.isPlaying) Footsteps.Stop();
            if (!cadence.Advance(distance, walker.Grounded, walker.MenuOpen, walker.IsRunning)) return;
            if (settings.cementStepClip == null || master <= .001f) return;
            leftFoot = !leftFoot;
            Footsteps.panStereo = leftFoot ? -.05f : .05f;
            Footsteps.pitch = .92f + (float)variation.NextDouble() * .12f + (walker.IsRunning ? .05f : 0f);
            float gain = master * .5f * (walker.IsRunning ? 1.2f : .8f);
            Footsteps.PlayOneShot(settings.cementStepClip, gain * (.9f + (float)variation.NextDouble() * .2f));

            if (Time.time > nextChime)
            {
                chimeSource.pitch = .98f + (float)variation.NextDouble() * .04f;
                chimeSource.PlayOneShot(chimeClip, .13f * master);
                nextChime = Time.time + (float)(48 + variation.NextDouble() * 55);
            }
            if (Time.time > nextBrake && platformSources != null)
            {
                var source = platformSources[variation.Next(platformSources.Length)];
                float x = -60f + (float)variation.NextDouble() * 120f;
                float z = 45f + (float)variation.NextDouble() * 105f;
                source.transform.position = new Vector3(x, 2.2f, z);
                source.pitch = .82f + (float)variation.NextDouble() * .22f;
                source.PlayOneShot(brakeClip, .28f * master);
                nextBrake = Time.time + (float)(14 + variation.NextDouble() * 26);
            }
        }

        private static AudioClip Loop(string name, float seconds, Func<float, float> sample)
        {
            return Build(name, seconds, sample, true);
        }

        private static AudioClip OneShot(string name, float seconds, Func<float, float> sample)
        {
            return Build(name, seconds, sample, false);
        }

        private static AudioClip Build(string name, float seconds, Func<float, float> sample, bool loop)
        {
            const int rate = 22050;
            int count = Mathf.Max(1, Mathf.RoundToInt(seconds * rate));
            var data = new float[count];
            float peak = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float value = sample(t);
                if (loop)
                {
                    float edge = Mathf.Min(1f, Mathf.Min(t, seconds - t) / .08f);
                    value *= Mathf.Clamp01(edge);
                }
                data[i] = value;
                peak = Mathf.Max(peak, Mathf.Abs(value));
            }
            if (peak > .92f)
                for (int i = 0; i < count; i++) data[i] *= .92f / peak;
            var clip = AudioClip.Create(name, count, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float HumSample(float t)
        {
            double phase = 2 * Math.PI * t;
            double tone = Math.Sin(phase * 60) * .040 + Math.Sin(phase * 120) * .017 + Math.Sin(phase * 180) * .007;
            double flutter = .84 + .16 * Math.Sin(2 * Math.PI * .27 * t) + .03 * Math.Sin(2 * Math.PI * 4.3 * t);
            double noise = (UnityEngine.Random.value * 2 - 1) * .0025;
            return (float)(tone * flutter + noise);
        }

        private static float RoomSample(float t)
        {
            float noise = UnityEngine.Random.value * 2 - 1;
            double rumble = Math.Sin(2 * Math.PI * 31 * t) * .006 + Math.Sin(2 * Math.PI * 47.5 * t) * .003;
            return (float)(noise * .012 + rumble);
        }

        private static float BrakeSample(float t)
        {
            float envelope = Mathf.Exp(-t * 1.35f);
            float hiss = (UnityEngine.Random.value * 2 - 1) * .16f;
            float thump = (float)Math.Sin(2 * Math.PI * 66 * t) * .09f * Mathf.Exp(-t * 5.5f);
            float release = t > .5f ? (float)Math.Sin(2 * Math.PI * 210 * (t - .5f)) * .015f * Mathf.Exp(-(t - .5f) * 2.4f) : 0f;
            return (hiss + thump + release) * envelope;
        }

        private static float ChimeSample(float t)
        {
            float first = (float)Math.Sin(2 * Math.PI * 784f * t) * Mathf.Exp(-t * 3.2f) * .14f;
            float second = t > .52f ? (float)Math.Sin(2 * Math.PI * 1046.5f * (t - .52f)) * Mathf.Exp(-(t - .52f) * 2.6f) * .12f : 0f;
            float echo = t > .78f ? (float)Math.Sin(2 * Math.PI * 784f * (t - .78f)) * Mathf.Exp(-(t - .78f) * 2.2f) * .035f : 0f;
            return first + second + echo;
        }

        private static float CompletionSample(float t)
        {
            float swell = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / .9f)) * Mathf.Clamp01((5.5f - t) / 2.4f);
            return ((float)Math.Sin(2 * Math.PI * 55f * t) * .10f + (float)Math.Sin(2 * Math.PI * 82.5f * t) * .04f) * swell;
        }

        private void OnDestroy()
        {
            if (humClip != null) Destroy(humClip);
            if (roomClip != null) Destroy(roomClip);
            if (brakeClip != null) Destroy(brakeClip);
            if (chimeClip != null) Destroy(chimeClip);
            if (completionClip != null) Destroy(completionClip);
        }
    }
}
