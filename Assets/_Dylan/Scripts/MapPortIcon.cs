using UnityEngine;

namespace Dylan
{
    public sealed class MapPortIcon : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private SpriteRenderer selectionOutline;
        [SerializeField] private SpriteRenderer destinationOutline;

        internal SpriteRenderer Sprite => sprite;
        internal SpriteRenderer SelectionOutline => selectionOutline;
        internal SpriteRenderer DestinationOutline => destinationOutline;
    }
}
