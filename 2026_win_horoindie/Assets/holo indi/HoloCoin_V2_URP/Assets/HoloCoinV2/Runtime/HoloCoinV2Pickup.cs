using UnityEngine;
using UnityEngine.Events;

namespace HoloCoinV2
{
    [RequireComponent(typeof(SphereCollider))]
    public sealed class HoloCoinV2Pickup : MonoBehaviour
    {
        [Tooltip("Tag on collider, attached Rigidbody, or root. Empty accepts any matching layer.")]
        public string collectorTag = "Player";
        public LayerMask collectorLayers = ~0;
        [Min(0)] public int scoreValue = 1;
        public Transform visual;
        public HoloCoinV2Burst burstPrefab;
        public UnityEvent<int> onCollected = new UnityEvent<int>();
        bool collected;

        void Reset()
        {
            var c = GetComponent<SphereCollider>();
            c.isTrigger = true;
            c.radius = 0.25f;
        }

        void OnEnable()
        {
            collected = false;
            GetComponent<SphereCollider>().enabled = true;
            if (visual) visual.gameObject.SetActive(true);
        }

        void OnTriggerEnter(Collider other)
        {
            if (collected || !isActiveAndEnabled) return;
            if ((collectorLayers.value & (1 << other.gameObject.layer)) == 0) return;
            if (!string.IsNullOrEmpty(collectorTag) &&
                other.gameObject.tag != collectorTag &&
                (!other.attachedRigidbody || other.attachedRigidbody.gameObject.tag != collectorTag) &&
                other.transform.root.gameObject.tag != collectorTag) return;
            Collect();
        }

        public void Collect()
        {
            if (collected || !isActiveAndEnabled) return;
            collected = true;
            GetComponent<SphereCollider>().enabled = false;
            Transform pose = visual ? visual : transform;
            if (burstPrefab)
            {
                HoloCoinV2Burst burst = Instantiate(burstPrefab,pose.position,pose.rotation);
                burst.transform.localScale = pose.lossyScale;
            }
            if (visual) visual.gameObject.SetActive(false);
            try { onCollected.Invoke(scoreValue); }
            finally { Destroy(gameObject); }
        }
    }
}
