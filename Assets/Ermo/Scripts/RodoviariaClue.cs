using UnityEngine;

namespace Ermo
{
    // A small diegetic note. Reading it once records the line in the notebook
    // and takes the seal key hanging beside it. The four notes are the four
    // keys to the canteen door; without all four the door cannot be opened.
    public sealed class RodoviariaClue : MonoBehaviour
    {
        public RodoviariaWorld World { get; set; }
        public string Title { get; set; }
        public string Note { get; set; }
        public GameObject KeyVisual { get; set; }
        public bool Found { get; private set; }

        public void Read()
        {
            if (Found || World == null) return;
            Found = true;
            if (KeyVisual != null) KeyVisual.SetActive(false);
            World.DiscoverClue(this);
        }
    }

    // The canteen door is chained with four padlocks. Each note carries one
    // key, and the door only unlocks once all four keys are in hand. The two
    // leaves slide into the partition walls, so the doorway clears completely.
    public sealed class RodoviariaSealedDoor : MonoBehaviour
    {
        private const float OpenSeconds = 1.35f;
        private const float Slide = 2.08f;

        public RodoviariaWorld World { get; set; }
        public bool IsOpen { get; private set; }

        private Transform leftLeaf, rightLeaf;
        private GameObject sealRig;
        private GameObject[] padlocks;
        private Vector3 leftClosed, rightClosed;
        private float openedAt;
        private bool finished;

        public void Configure(Transform left, Transform right, GameObject[] locks, GameObject rig)
        {
            leftLeaf = left;
            rightLeaf = right;
            padlocks = locks;
            sealRig = rig;
            if (leftLeaf != null) leftClosed = leftLeaf.position;
            if (rightLeaf != null) rightClosed = rightLeaf.position;
            RefreshSeals(0);
        }

        // Called whenever a note is read: one more padlock comes off the chain.
        public void RefreshSeals(int found)
        {
            if (padlocks == null) return;
            for (int i = 0; i < padlocks.Length; i++)
                if (padlocks[i] != null)
                    padlocks[i].SetActive(i >= found);
        }

        public bool Open()
        {
            if (IsOpen || World == null || World.CluesFound < World.ClueCount) return false;
            IsOpen = true;
            openedAt = Time.time;
            if (sealRig != null) sealRig.SetActive(false);
            return true;
        }

        // Used by the batch validation, which cannot wait for the animation.
        public void ForceOpen()
        {
            if (World != null && World.CluesFound < World.ClueCount) return;
            IsOpen = true;
            finished = true;
            if (sealRig != null) sealRig.SetActive(false);
            if (leftLeaf != null) leftLeaf.position = leftClosed + Vector3.left * Slide;
            if (rightLeaf != null) rightLeaf.position = rightClosed + Vector3.right * Slide;
        }

        private void Update()
        {
            if (!IsOpen || finished) return;
            float t = Mathf.Clamp01((Time.time - openedAt) / OpenSeconds);
            t = t * t * (3f - 2f * t);
            if (leftLeaf != null) leftLeaf.position = Vector3.Lerp(leftClosed, leftClosed + Vector3.left * Slide, t);
            if (rightLeaf != null) rightLeaf.position = Vector3.Lerp(rightClosed, rightClosed + Vector3.right * Slide, t);
            if (t >= 1f) finished = true;
        }
    }

    public struct RodoviariaNote
    {
        public string Title;
        public string Note;
    }
}
