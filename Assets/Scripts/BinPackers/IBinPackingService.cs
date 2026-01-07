using System.Collections.Generic;
using UnityEngine;

namespace BinPackers
{
    public interface IBinPackingService
    {
        public PackingResult Pack(Vector3 containerSize, Vector3 itemSize);
        public PackingResult Pack(Vector3 containerSize, Vector3 itemSize, int quantity);
    }

    public struct PackingResult
    {
        public int UnpackedItemCount;
        public List<BinItem> Items;
        public Bounds Bounds;
    }

    public struct BinItem
    {
        public string Id;
        public Vector3 Position;
        public Vector3 Dimensions;
        public Vector3 Rotation;
    }
}